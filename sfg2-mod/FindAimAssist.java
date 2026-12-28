// Ghidra headless script: find xrefs to bNeedAim / bSecondNeedAim / GetBaseAimRotation
// strings in SFG2's libUE4.so, decompile every function that references them,
// to locate the subtle aim-assist blending logic the player noticed in-game.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.data.*;
import ghidra.app.decompiler.*;
import ghidra.util.task.ConsoleTaskMonitor;
import java.io.*;
import java.util.*;

public class FindAimAssist extends GhidraScript {
    String[] targets = {"bNeedAim", "bSecondNeedAim", "GetBaseAimRotation", "InputYawScale", "InputPitchScale"};

    @Override
    public void run() throws Exception {
        PrintWriter out = new PrintWriter(new FileWriter("/tmp/aim_analysis.txt"));
        DecompInterface decomp = new DecompInterface();
        decomp.openProgram(currentProgram);

        Listing listing = currentProgram.getListing();
        DataIterator dataIt = listing.getDefinedData(true);

        Map<String, List<Address>> stringAddrs = new HashMap<>();
        for (String t : targets) stringAddrs.put(t, new ArrayList<>());

        out.println("=== Scanning defined strings for targets ===");
        int scanned = 0;
        while (dataIt.hasNext() && !monitor.isCancelled()) {
            Data d = dataIt.next();
            scanned++;
            if (scanned % 500000 == 0) out.println("scanned " + scanned + " data items...");
            Object val = d.getValue();
            if (val instanceof String) {
                String s = (String) val;
                for (String t : targets) {
                    if (s.equals(t)) {
                        stringAddrs.get(t).add(d.getAddress());
                    }
                }
            }
        }

        Set<Address> decompiledFuncs = new HashSet<>();

        for (String t : targets) {
            out.println("\n=== String '" + t + "' found at " + stringAddrs.get(t).size() + " location(s) ===");
            for (Address a : stringAddrs.get(t)) {
                out.println("  data @ " + a);
                ReferenceIterator refs = currentProgram.getReferenceManager().getReferencesTo(a);
                while (refs.hasNext()) {
                    Reference r = refs.next();
                    Address fromAddr = r.getFromAddress();
                    Function f = listing.getFunctionContaining(fromAddr);
                    out.println("    xref from " + fromAddr + " in function: " + (f != null ? f.getName() + " @ " + f.getEntryPoint() : "NONE"));
                    if (f != null && !decompiledFuncs.contains(f.getEntryPoint())) {
                        decompiledFuncs.add(f.getEntryPoint());
                        DecompileResults res = decomp.decompileFunction(f, 60, new ConsoleTaskMonitor());
                        if (res != null && res.decompileCompleted()) {
                            out.println("    --- decompiled " + f.getName() + " @ " + f.getEntryPoint() + " ---");
                            out.println(res.getDecompiledFunction().getC());
                            out.println("    --- end ---");
                        } else {
                            out.println("    (decompile failed/timeout)");
                        }
                    }
                }
            }
        }
        out.close();
        println("Done, wrote /tmp/aim_analysis.txt");
    }
}
