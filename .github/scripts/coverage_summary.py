# Печатает покрытие из cobertura в виде аннотаций GitHub Actions
import glob
import xml.etree.ElementTree as ET

path = glob.glob("TestResults/**/coverage.cobertura.xml", recursive=True)[0]
root = ET.parse(path).getroot()
print("::notice title=Coverage::lines %.1f%%, branches %.1f%%"
      % (float(root.get("line-rate")) * 100, float(root.get("branch-rate")) * 100))

for cls in root.iter("class"):
    missed = [line.get("number") for line in cls.iter("line")
              if line.get("hits") == "0"
              or (line.get("condition-coverage") or "100%").split("%")[0] != "100"]
    if missed:
        print("::warning title=Not covered::%s, lines %s"
              % (cls.get("filename"), ", ".join(sorted(set(missed), key=int))))

# Сборка падает, если покрытие меньше 100%
if root.get("line-rate") != "1" or root.get("branch-rate") != "1":
    print("::error title=Coverage::coverage is below 100%")
    raise SystemExit(1)
