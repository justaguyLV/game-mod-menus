import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.Reference;
import java.io.PrintWriter;
import java.util.LinkedHashSet;
import java.util.Set;

public class FindCallers extends GhidraScript {

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String outDir = args[0];
        String[] targets = args[1].split(",");
        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        PrintWriter out = new PrintWriter(outDir + "/callers.c");
        for (String t : targets) {
            Address a = toAddr(t.trim());
            Function target = getFunctionAt(a);
            out.println("##########################################################");
            out.println("## TARGET " + t + " " + (target == null ? "(no function)" : target.getName()));
            Set<Function> callers = new LinkedHashSet<>();
            for (Reference r : getReferencesTo(a)) {
                Function f = getFunctionContaining(r.getFromAddress());
                if (f != null && !f.equals(target)) callers.add(f);
            }
            out.println("## callers: " + callers.size());
            for (Function c : callers) out.println("##   " + c.getName() + " @ " + c.getEntryPoint() + " size=" + c.getBody().getNumAddresses());
            int shown = 0;
            for (Function c : callers) {
                if (shown++ >= 12) break;
                if (monitor.isCancelled()) break;
                out.println("// ===== CALLER " + c.getName() + " @ " + c.getEntryPoint() + " (calls " + t + ") =====");
                DecompileResults r = di.decompileFunction(c, 60, monitor);
                if (r != null && r.getDecompiledFunction() != null) out.println(r.getDecompiledFunction().getC());
                else out.println("// decompile failed");
            }
        }
        out.close();
        di.dispose();
    }
}
