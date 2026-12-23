import sys, json
rel_path, out_name_path, out_id_path = sys.argv[1], sys.argv[2], sys.argv[3]
d = json.load(open(rel_path))
for a in d.get('assets', []):
    if a['name'].endswith('.apks'):
        open(out_name_path, 'w').write(a['name'])
        open(out_id_path, 'w').write(str(a['id']))
        sys.exit(0)
sys.exit("no .apks asset found")
