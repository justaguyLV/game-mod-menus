import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.listing.Data;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.Reference;
import java.io.PrintWriter;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.Map;
import java.util.Set;

public class FindUE4Anchors extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String outDir = args[0];
        String[] needles = args[1].split(",");
        PrintWriter sx = new PrintWriter(outDir + "/anchors_strings.txt");
        Map<Function, Set<String>> targets = new LinkedHashMap<>();
        for (Data d : currentProgram.getListing().getDefinedData(true)) {
            if (monitor.isCancelled()) break;
            if (!d.hasStringValue()) continue;
            Object v = d.getValue();
            if (v == null) continue;
            String s = v.toString();
            boolean match = false;
            for (String n : needles) if (s.equals(n)) match = true;
            if (!match) continue;
            StringBuilder refs = new StringBuilder();
            for (Reference r : getReferencesTo(d.getAddress())) {
                Function f = getFunctionContaining(r.getFromAddress());
                if (f == null) continue;
                refs.append(" ").append(f.getName()).append("@").append(f.getEntryPoint());
                targets.computeIfAbsent(f, k -> new LinkedHashSet<>()).add(s);
            }
            sx.println(d.getAddress() + "\t\"" + s + "\"\t->" + refs);
        }
        sx.close();
        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        PrintWriter out = new PrintWriter(outDir + "/anchors_decompiled.c");
        for (Map.Entry<Function, Set<String>> e : targets.entrySet()) {
            if (monitor.isCancelled()) break;
            Function f = e.getKey();
            out.println("// ===== " + f.getName() + " @ " + f.getEntryPoint() + " =====");
            out.println("// strings: " + e.getValue());
            DecompileResults r = di.decompileFunction(f, 60, monitor);
            if (r != null && r.getDecompiledFunction() != null) out.println(r.getDecompiledFunction().getC());
            else out.println("// decompile failed");
        }
        out.close();
        di.dispose();
        println("done, targets=" + targets.size());
    }
}
