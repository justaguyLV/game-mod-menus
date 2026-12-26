// SFG2 Money Pinner - FULLY AUTONOMOUS, no adb/PC needed.
// Scans writable memory for plausible money-like int32 values, watches
// which ones change naturally as you play (earn/spend), narrows down to
// the real counter(s), then pins them to a huge number forever.
// Writes everything to a log file you can open with any file manager at:
//   /sdcard/Android/data/com.ForgeGames.SpecialForcesGroup2/files/sfg2_money_log.txt

var TAG = "MoneyPin";
var LOG_PATH = "/sdcard/Android/data/com.ForgeGames.SpecialForcesGroup2/files/sfg2_money_log.txt";
var MIN_PLAUSIBLE = 0;
var MAX_PLAUSIBLE = 9999999;   // adjust if your money can be higher
var PIN_VALUE = 999999999;
var SNAPSHOT_DELAY_MS = 9000;  // give yourself time to earn/spend between snapshots
var ROUNDS = 3;                // number of narrowing passes before pinning

function log(s) {
    var line = "[" + TAG + "] " + new Date().toISOString() + " " + s;
    console.log(line);
    try {
        var f = new File(LOG_PATH, "a");
        f.write(line + "\n");
        f.flush();
        f.close();
    } catch (e) { /* external storage not ready yet, just console-log */ }
}

function getWritableRanges() {
    return Process.enumerateRanges('rw-').filter(function (r) {
        return r.size > 0x1000 && r.size < 0x10000000;
    });
}

// snapshot: map "address string" -> current u32 value, only within plausible range
function takeSnapshot(addrList) {
    var snap = {};
    var ranges = getWritableRanges();
    if (addrList === null) {
        // first pass: scan everything, filter by plausible value range
        ranges.forEach(function (r) {
            try {
                for (var off = 0; off + 4 <= r.size; off += 4) {
                    var addr = r.base.add(off);
                    var v;
                    try { v = addr.readU32(); } catch (e) { continue; }
                    if (v >= MIN_PLAUSIBLE && v <= MAX_PLAUSIBLE) {
                        snap[addr.toString()] = v;
                    }
                }
            } catch (e) { /* skip unreadable range */ }
        });
    } else {
        // subsequent pass: only re-check known candidate addresses (fast)
        addrList.forEach(function (addrStr) {
            try {
                var v = ptr(addrStr).readU32();
                snap[addrStr] = v;
            } catch (e) { /* page gone, drop it */ }
        });
    }
    return snap;
}

function keys(obj) { var k = []; for (var p in obj) if (obj.hasOwnProperty(p)) k.push(p); return k; }

function runAutoDetect() {
    log("=== Starting autonomous scan. Play normally (earn/spend money) for the next ~" +
        Math.round(SNAPSHOT_DELAY_MS * ROUNDS / 1000) + " seconds. ===");

    var snap1 = takeSnapshot(null);
    log("Initial scan: " + keys(snap1).length + " plausible candidates. Waiting " + SNAPSHOT_DELAY_MS + "ms...");

    var round = 1;
    var currentAddrs = keys(snap1);
    var lastSnap = snap1;

    function nextRound() {
        setTimeout(function () {
            var snap2 = takeSnapshot(currentAddrs);
            // keep only addresses whose value CHANGED since last snapshot
            // (a real money counter moves when you earn/spend; dead memory doesn't)
            var changed = [];
            currentAddrs.forEach(function (a) {
                if (snap2.hasOwnProperty(a) && snap2[a] !== lastSnap[a]) {
                    changed.push(a);
                }
            });
            log("Round " + round + ": " + changed.length + " candidate(s) changed value.");
            currentAddrs = changed;
            lastSnap = snap2;
            round++;

            if (currentAddrs.length === 0) {
                log("No candidates survived narrowing. Try again: open the shop / kill someone to change your money, then reload this gadget.");
                return;
            }
            if (round > ROUNDS || currentAddrs.length <= 8) {
                finalizePin(currentAddrs, snap2);
                return;
            }
            nextRound();
        }, SNAPSHOT_DELAY_MS);
    }
    nextRound();
}

function finalizePin(addrs, snap) {
    log("=== FINAL candidates (" + addrs.length + "): pinning all to " + PIN_VALUE + " ===");
    addrs.forEach(function (a) { log("  " + a + " (was " + snap[a] + ")"); });

    setInterval(function () {
        addrs.forEach(function (a) {
            try { ptr(a).writeU32(PIN_VALUE); } catch (e) { /* page gone */ }
        });
    }, 500);

    log("Pinning active. If money still doesn't look infinite in-game, the real counter " +
        "may be duplicated/cached elsewhere (common in UE4 with replication) - check the log " +
        "file, note which address actually worked if you can tell from in-game display, and " +
        "report back.");
}

// Also expose manual RPC controls in case a computer becomes available later.
rpc.exports = {
    status: function () { return "alive, pid=" + Process.id; },
    rerun: function () { runAutoDetect(); return true; }
};

setTimeout(runAutoDetect, 4000); // let the game finish booting first
log("Money pinner loaded. Autonomous scan will begin in 4s. Log file: " + LOG_PATH);
