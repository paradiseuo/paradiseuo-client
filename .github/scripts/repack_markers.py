"""Swap the bundled map markers inside a released client zip, without rebuilding the client.

Usage: python3 repack_markers.py ZIP MARKERS_DIR VERSION

Every entry under Data/Client/ParadiseMarkers/ and the old v.txt are dropped. The markers in
MARKERS_DIR (already laid out as they ship, manifest.txt included) and a new v.txt holding VERSION
are added. All other entries are copied over unchanged, file modes included.
"""
import os
import sys
import time
import zipfile

MARKERS_PREFIX = "Data/Client/ParadiseMarkers/"


def normalize(name):
    return name.replace("\\", "/")


def main():
    zip_path, markers_dir, version = sys.argv[1], sys.argv[2], sys.argv[3]
    tmp_path = zip_path + ".new"
    kept = dropped = added = 0

    with zipfile.ZipFile(zip_path) as src, zipfile.ZipFile(tmp_path, "w", zipfile.ZIP_DEFLATED) as dst:
        for info in src.infolist():
            name = normalize(info.filename)
            if name.startswith(MARKERS_PREFIX) or name == "v.txt":
                dropped += 1
                continue
            info.filename = name
            dst.writestr(info, src.read(info), compress_type=zipfile.ZIP_DEFLATED)
            kept += 1

        for root, _, files in os.walk(markers_dir):
            for file in sorted(files):
                path = os.path.join(root, file)
                rel = os.path.relpath(path, markers_dir).replace(os.sep, "/")
                dst.write(path, MARKERS_PREFIX + rel)
                added += 1

        v_txt = zipfile.ZipInfo("v.txt", date_time=time.gmtime()[:6])
        v_txt.external_attr = 0o100644 << 16
        dst.writestr(v_txt, version + "\n", compress_type=zipfile.ZIP_DEFLATED)

    os.replace(tmp_path, zip_path)
    print(f"{zip_path}: kept {kept}, replaced {dropped} marker files and v.txt with {added} marker files and v.txt {version}")


if __name__ == "__main__":
    main()
