"""Rebuild the renamed static game fonts from the Google Fonts OFL sources."""
import sys
from pathlib import Path

from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

root = Path(__file__).resolve().parents[2]
source = Path(sys.argv[1])
dest = root / "Assets/Resources/Fonts"
dest.mkdir(parents=True, exist_ok=True)
licenses = root / "Assets/StreamingAssets/Notices"
licenses.mkdir(parents=True, exist_ok=True)
chars = set()
for script in (root / "Assets/Scripts").rglob("*.cs"):
    if not script.name.startswith("."):
        chars.update(script.read_text(encoding="utf8"))
latin = set(range(32, 127)) | {ord(c) for c in "·“”‘’…—–"}
for original, name, weight in (
    ("Nunito", "CreekSans", 575),
    ("Lora", "JuneSerif", 510),
    ("NotoSansSC", "PorchSC", 510),
):
    font = TTFont(source / f"{original}.ttf", recalcTimestamp=False)
    glyphs = latin | ({ord(c) for c in chars if ord(c) > 126} if name == "PorchSC" else set())
    missing = glyphs - font.getBestCmap().keys()
    if missing:
        raise ValueError(f"{name} missing {''.join(chr(c) for c in missing)}")
    opts = subset.Options()
    opts.name_IDs = ["*"]
    opts.name_languages = ["*"]
    opts.name_legacy = True
    opts.layout_features = ["kern", "liga", "locl"]
    sub = subset.Subsetter(options=opts)
    sub.populate(unicodes=glyphs)
    sub.subset(font)
    instantiateVariableFont(font, {"wght": weight}, inplace=True)
    table = font["name"]
    names = {1: name, 2: "Regular", 3: f"1.0;Porch;{name}", 4: name, 6: name,
             16: name, 17: "Regular", 18: name, 21: name, 22: "Regular", 25: name}
    for record in table.names:
        if record.nameID in names:
            record.string = names[record.nameID].encode(record.getEncoding())
    for key in [1, 2, 3, 4, 6]:
        table.setName(names[key], key, 3, 1, 0x409)
    font.save(dest / f"{name}.ttf")
    (licenses / f"{name}.txt").write_bytes((source / f"{original}.txt").read_bytes())
    print(name, len(font.getBestCmap()), "characters")
