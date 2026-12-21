# Renders every SVG in Covers/Source to PNG in Covers/Export with headless Chrome (Nunito is loaded from Covers/Fonts).
import os
import re
import subprocess
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SOURCE = os.path.join(ROOT, 'Source')
EXPORT = os.path.join(ROOT, 'Export')
FONT_URL = 'file:///' + os.path.join(ROOT, 'Fonts', 'Nunito-Bold.ttf').replace('\\', '/')
CHROME = r'C:\Program Files\Google\Chrome\Application\chrome.exe'

PAGE = ('<html><head><style>@font-face{{font-family:Nunito;font-weight:700;src:url("{font}")}}'
        'html,body{{margin:0;overflow:hidden;background:transparent}}</style></head><body>{svg}</body></html>')


def render(svg_path, png_path, tmp):
    svg = open(svg_path, encoding='utf-8').read()
    w, h = map(int, re.search(r'width="(\d+)" height="(\d+)"', svg).groups())
    page = os.path.join(tmp, 'page.html')
    with open(page, 'w', encoding='utf-8') as fh:
        fh.write(PAGE.format(font=FONT_URL, svg=svg))
    os.makedirs(os.path.dirname(png_path), exist_ok=True)
    subprocess.run([CHROME, '--headless=new', '--disable-gpu', '--hide-scrollbars', '--default-background-color=00000000', '--allow-file-access-from-files',
                    '--force-device-scale-factor=1', '--virtual-time-budget=2000', f'--window-size={w},{h}',
                    f'--screenshot={png_path}', 'file:///' + page.replace('\\', '/')],
                   check=True, capture_output=True)


def main():
    with tempfile.TemporaryDirectory() as tmp:
        for folder, _, files in os.walk(SOURCE):
            for name in files:
                if name.endswith('.svg'):
                    rel = os.path.relpath(os.path.join(folder, name), SOURCE)
                    render(os.path.join(folder, name), os.path.join(EXPORT, rel[:-4] + '.png'), tmp)
                    print(rel)


if __name__ == '__main__':
    main()
