import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Data;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionIterator;
import ghidra.program.model.symbol.Reference;
import java.io.PrintWriter;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.Map;
import java.util.Set;
import java.util.regex.Pattern;

public class DumpZT extends GhidraScript {

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String outDir = args.length > 0 ? args[0] : ".";
        boolean all = args.length > 1 && args[1].equals("all");
        Pattern kw = Pattern.compile("(?i)coin|diamond|gem|brain|money|wallet|reward|purchase|revive|currency|save|userdata|score|shop|price|bonus");

        // 1) all functions
        PrintWriter fl = new PrintWriter(outDir + "/functions_all.txt");
        FunctionIterator it = currentProgram.getFunctionManager().getFunctions(true);
        int n = 0;
        while (it.hasNext()) {
            Function f = it.next();
            fl.println(f.getEntryPoint() + "\t" + f.getName() + "\t" + f.getBody().getNumAddresses());
            n++;
        }
        fl.close();
        println("functions: " + n);

        // 2) strings of interest and the functions that reference them
        PrintWriter sx = new PrintWriter(outDir + "/strings_xrefs.txt");
        Map<Function, Set<String>> targets = new LinkedHashMap<>();
        for (Data d : currentProgram.getListing().getDefinedData(true)) {
            if (monitor.isCancelled()) break;
            if (!d.hasStringValue()) continue;
            Object v = d.getValue();
            if (v == null) continue;
            String s = v.toString();
            if (s.length() < 3 || !kw.matcher(s).find()) continue;
            StringBuilder refs = new StringBuilder();
            for (Reference r : getReferencesTo(d.getAddress())) {
                Function f = getFunctionContaining(r.getFromAddress());
                if (f == null) continue;
                refs.append(" ").append(f.getName()).append("@").append(f.getEntryPoint());
                targets.computeIfAbsent(f, k -> new LinkedHashSet<>()).add(s);
            }
            sx.println(d.getAddress() + "\t\"" + s.replace("\n", "\\n") + "\"\t->" + refs);
        }
        sx.close();
        println("target functions: " + targets.size());

        // 3) decompile
        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        PrintWriter out = new PrintWriter(outDir + "/decompiled_targeted.c");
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

        if (all) {
            PrintWriter oa = new PrintWriter(outDir + "/decompiled_all.c");
            FunctionIterator it2 = currentProgram.getFunctionManager().getFunctions(true);
            while (it2.hasNext()) {
                if (monitor.isCancelled()) break;
                Function f = it2.next();
                if (f.getBody().getNumAddresses() > 6000) continue;
                oa.println("// ===== " + f.getName() + " @ " + f.getEntryPoint() + " =====");
                DecompileResults r = di.decompileFunction(f, 30, monitor);
                if (r != null && r.getDecompiledFunction() != null) oa.println(r.getDecompiledFunction().getC());
            }
            oa.close();
        }
        di.dispose();
        println("done");
    }
}
