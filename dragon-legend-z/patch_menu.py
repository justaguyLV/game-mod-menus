import sys
p = sys.argv[1]
s = open(p, encoding="utf-8").read()
start = s.index("void Init(")
end = s.index("jstring Icon(")
new = '''void Init(JNIEnv *env, jobject thiz, jobject ctx, jobject title, jobject subtitle) {
    setText(env, title, OBFUSCATE("<b>Dragon Legend Z Mod Menu</b>"));
    setText(env, subtitle, OBFUSCATE("<b>Single-player mod</b>"));
    Toast(env, ctx, OBFUSCATE("Mod menu loaded"), ToastLength::LENGTH_SHORT);
}

'''
open(p, "w", encoding="utf-8").write(s[:start] + new + s[end:])
print("Menu.cpp Init patched")
