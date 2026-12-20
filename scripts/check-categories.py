"""Opcjonalna kontrola spójności SQL, miniatur i mapy grup. Python 3."""
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
app = root / "RentalCompany/RentalCompany"
seed = (root / "database/seed.sql").read_text(encoding="utf-8")
bulk = (root / "database/seed-bulk.sql").read_text(encoding="utf-8")
cards = (app / "Components/Pages/ModelCard.cs").read_text(encoding="utf-8")
groups = re.findall(r"^    \(\d+, '([^']+)'\)[,;]", seed, re.M)
families = re.findall(r"^\('([^']+)','[A-Z]+',ARRAY\[([^\]]+)\]", bulk, re.M)
images = dict(re.findall(r'\["([^"]+)"\] = "/obieg/(\d+.webp)"', cards))
if len(groups) != 20 or set(groups) != set(images) or set(groups) != {f for f, _ in families}:
    raise ValueError("Niezgodne rodziny w seed.sql, seed-bulk.sql lub ModelCard.cs")
names = set(groups)
for family, variants in families:
    for label in re.findall(r"'([^']+)'", variants):
        names.add(f"{family} – {label}")
    data = (app / "wwwroot/obieg" / images[family]).read_bytes()
    if data[:4] != b"RIFF" or data[8:12] != b"WEBP" or len(data) < 30:
        raise ValueError(family)
if len(names) != 120 or len(set(images.values())) != 20:
    raise ValueError("Brak rodziny lub podkategorii")
print(f"{len(names)} kategorii, {len(images)} miniatur WebP")
