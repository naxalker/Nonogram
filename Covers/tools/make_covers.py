# Generates layered SVG covers (variants A and B) for every store format and language.
# Text uses the Nunito Bold font (Covers/Fonts), so SVGs open as editable text in Figma / Illustrator.
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
from png_pixels import decode

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PATTERNS = os.path.join(ROOT, '..', 'Assets', 'Nonogram', 'Visuals', 'Level Patterns')
SOURCE = os.path.join(ROOT, 'Source')

FONT = 'Nunito'
# Text widths in Nunito Bold at 100px, measured in Chrome.
TEXT_WIDTH = {
    'NONOGRAM': 608.7, 'НОНОГРАМ': 586.4,
    'JAPANESE PUZZLE': 901.4, 'ЯПОНСКИЙ КРОССВОРД': 1245.7,
    'N': 74.8, 'O': 78.5, 'G': 73.6, 'R': 68.6, 'A': 74.4, 'M': 86.8,
    'Н': 77.3, 'О': 78.5, 'Г': 55.9, 'Р': 65.2, 'Ā': 74.4, 'М': 86.8, 'А': 74.4,
}
DIGIT_WIDTH = 0.6
CAP_CENTER = 0.355  # baseline offset from the visual center of capitals, in em

TITLES = {
    'en': ('NONOGRAM', 'JAPANESE PUZZLE'),
    'ru': ('НОНОГРАМ', 'ЯПОНСКИЙ КРОССВОРД'),
    'notext': None,
}

FORMATS = {
    'landscape_1920x1080': (1920, 1080),
    'landscape_1280x720': (1280, 720),
    'cover_800x470': (800, 470),
    'hero_1560x520': (1560, 520),
    'portrait_800x1200': (800, 1200),
    'portrait_1080x1920': (1080, 1920),
    'square_800x800': (800, 800),
    'square_512x512': (512, 512),
    'classic_512x384': (512, 384),
}

# Game palette
SKY_TOP, SKY_BOTTOM = '#d9f4ff', '#9fd8f3'
BOARD_BG = '#ffffff'
CLUE_A, CLUE_B = '#a6e6e2', '#bfeeeb'
CELL_EMPTY = '#c7f9fa'
CELL_FILLED = '#0f3b4b'
CELL_MARK = '#5f97ad'
TITLE_FILL, TITLE_OUTLINE, TITLE_SHADOW = '#ffffff', '#2a78a8', '#1b5579'
ACCENT = '#ff5a6e'
NAVY_TOP, NAVY_BOTTOM = '#243b8f', '#4a2a86'
TILE_COLORS = ['#ff6b6b', '#ffa94d', '#ffd43b', '#51cf66', '#339af0', '#845ef7', '#f06595', '#22b8cf']

_art_cache = {}


def art(name):
    if name not in _art_cache:
        for folder in ('Easy', 'Medium', 'Hard'):
            path = os.path.join(PATTERNS, folder, name + '.png')
            if os.path.exists(path):
                px = decode(path)
                half = len(px) // 2
                colored = px[:half]
                solution = [[c is not None for c in row] for row in px[half:]]
                _art_cache[name] = (colored, solution)
                break
        else:
            raise FileNotFoundError(name)
    return _art_cache[name]


def f(v):
    return f'{v:.2f}'.rstrip('0').rstrip('.')


def rect(x, y, w, h, fill, rx=0, extra=''):
    r = f' rx="{f(rx)}"' if rx else ''
    return f'<rect x="{f(x)}" y="{f(y)}" width="{f(w)}" height="{f(h)}"{r} fill="{fill}"{extra}/>'


def text(s, x, center_y, size, fill, extra=''):
    return (f'<text x="{f(x)}" y="{f(center_y + size * CAP_CENTER)}" font-family="{FONT}" font-weight="700" '
            f'font-size="{f(size)}" fill="{fill}"{extra}>{s}</text>')


def text_width(s, size):
    if s.isdigit():
        return len(s) * DIGIT_WIDTH * size
    return TEXT_WIDTH[s] * size / 100


def pixel_art(name, x, y, cell, layer, colored=True):
    pixels, solution = art(name)
    grid = pixels if colored else [[CELL_FILLED if v else None for v in row] for row in solution]
    parts = [f'<g id="{layer}" shape-rendering="crispEdges">']
    for j, row in enumerate(grid):
        i = 0
        while i < len(row):
            c = row[i]
            if c is None:
                i += 1
                continue
            k = i
            while k + 1 < len(row) and row[k + 1] == c:
                k += 1
            parts.append(rect(x + i * cell, y + j * cell, (k - i + 1) * cell, cell, c))
            i = k + 1
    parts.append('</g>')
    return ''.join(parts)


def art_size(name):
    pixels, _ = art(name)
    return len(pixels[0]), len(pixels)


def clues(line):
    runs, n = [], 0
    for v in line:
        if v:
            n += 1
        elif n:
            runs.append(n)
            n = 0
    if n:
        runs.append(n)
    return runs or [0]


def shadow(x, y, w, h, rx, dy, opacity=0.18, color='#0b2f4a'):
    return rect(x, y + dy, w, h, color, rx, f' opacity="{opacity}"')


# ---------- Variant A: a puzzle being solved reveals a colored picture ----------

def board(name, x, y, cell, reveal, with_clues=True, layer='Board'):
    """Nonogram board; cells left of the slanted reveal line show the colored picture."""
    pixels, solution = art(name)
    w, h = len(solution[0]), len(solution)
    row_clues = [clues(r) for r in solution]
    col_clues = [clues([solution[j][i] for j in range(h)]) for i in range(w)]
    cw = max(len(c) for c in row_clues) * cell * 0.62 + cell * 0.3 if with_clues else 0
    ch = max(len(c) for c in col_clues) * cell * 0.62 + cell * 0.3 if with_clues else 0
    pad = cell * 0.45
    bw, bh = cw + w * cell + pad * 2, ch + h * cell + pad * 2
    out = [f'<g id="{layer}">', shadow(x, y, bw, bh, cell * 0.6, cell * 0.35),
           rect(x, y, bw, bh, BOARD_BG, cell * 0.6)]
    gx, gy = x + pad + cw, y + pad + ch
    if with_clues:
        out.append('<g id="Clues">')
        for i, col in enumerate(col_clues):
            out.append(rect(gx + i * cell, y + pad, cell, ch, CLUE_A if i % 2 == 0 else CLUE_B))
            size = cell * 0.5
            for k, n in enumerate(col):
                cy = y + pad + ch - (len(col) - k - 0.5) * cell * 0.62 - cell * 0.15
                out.append(text(str(n), gx + i * cell + (cell - text_width(str(n), size)) / 2, cy, size, CELL_FILLED))
        for j, row in enumerate(row_clues):
            out.append(rect(x + pad, gy + j * cell, cw, cell, CLUE_A if j % 2 == 0 else CLUE_B))
            size = cell * 0.5
            for k, n in enumerate(row):
                cx = x + pad + cw - (len(row) - k) * cell * 0.62 - cell * 0.15
                out.append(text(str(n), cx + (cell * 0.62 - text_width(str(n), size)) / 2, gy + j * cell + cell / 2, size, CELL_FILLED))
        out.append('</g>')
    out.append(rect(gx - cell * 0.08, gy - cell * 0.08, w * cell + cell * 0.16, h * cell + cell * 0.16, CELL_FILLED, cell * 0.12))
    out.append('<g id="Cells" shape-rendering="crispEdges">')
    gap = cell * 0.07
    cursor_cell = None
    for j in range(h):
        line = reveal(j, h) * w
        for i in range(w):
            cx, cy = gx + i * cell, gy + j * cell
            if i < line:
                out.append(rect(cx, cy, cell, cell, pixels[j][i] or '#f4feff'))
                continue
            out.append(rect(cx + gap, cy + gap, cell - gap * 2, cell - gap * 2, CELL_EMPTY))
            progress = i - line
            if solution[j][i] and progress < 2.2:
                out.append(rect(cx + gap * 2, cy + gap * 2, cell - gap * 4, cell - gap * 4, CELL_FILLED, cell * 0.08))
                if cursor_cell is None and j >= h // 2:
                    cursor_cell = (cx, cy)
            elif not solution[j][i] and progress < 3.2:
                m, sw = cell * 0.3, cell * 0.11
                out.append(f'<path d="M{f(cx + m)} {f(cy + m)}L{f(cx + cell - m)} {f(cy + cell - m)}M{f(cx + cell - m)} {f(cy + m)}L{f(cx + m)} {f(cy + cell - m)}" '
                           f'stroke="{CELL_MARK}" stroke-width="{f(sw)}" stroke-linecap="round"/>')
    out.append('</g>')
    if cursor_cell:
        cw_, chh = art_size('2058_cursor')
        cc = cell * 1.9 / cw_
        out.append(pixel_art('2058_cursor', cursor_cell[0] + cell * 0.35, cursor_cell[1] + cell * 0.45, cc, 'Cursor'))
    out.append('</g>')
    return ''.join(out), bw, bh


def board_size(name, cell, with_clues=True):
    _, solution = art(name)
    w, h = len(solution[0]), len(solution)
    rows = max(len(clues(r)) for r in solution)
    cols = max(len(clues([solution[j][i] for j in range(h)])) for i in range(w))
    cw = rows * cell * 0.62 + cell * 0.3 if with_clues else 0
    ch = cols * cell * 0.62 + cell * 0.3 if with_clues else 0
    return cw + w * cell + cell * 0.9, ch + h * cell + cell * 0.9


def fit_board(name, max_w, max_h, with_clues=True):
    bw, bh = board_size(name, 1, with_clues)
    return min(max_w / bw, max_h / bh)


def title_a(lang, x, y, width, max_size):
    """Title block; (x, y) is the top-left corner. Returns svg and height."""
    title, subtitle = TITLES[lang]
    size = min(max_size, width / (TEXT_WIDTH[title] / 100))
    tw = text_width(title, size)
    sub_size = size * 0.3
    sw = text_width(subtitle, sub_size)
    pill_w, pill_h = sw + sub_size * 1.6, sub_size * 1.9
    cy = y + size * 0.5
    ox = x + (width - tw) / 2
    out = ['<g id="Title">',
           text(title, ox, cy + size * 0.07, size, TITLE_SHADOW, f' stroke="{TITLE_SHADOW}" stroke-width="{f(size * 0.16)}" stroke-linejoin="round"'),
           text(title, ox, cy, size, TITLE_OUTLINE, f' stroke="{TITLE_OUTLINE}" stroke-width="{f(size * 0.16)}" stroke-linejoin="round"'),
           text(title, ox, cy, size, TITLE_FILL)]
    py = y + size * 1.12
    px = x + (width - pill_w) / 2
    out += [shadow(px, py, pill_w, pill_h, pill_h / 2, sub_size * 0.18, 0.25, '#a3283a'),
            rect(px, py, pill_w, pill_h, ACCENT, pill_h / 2),
            text(subtitle, px + (pill_w - sw) / 2, py + pill_h / 2, sub_size, '#ffffff'),
            '</g>']
    return ''.join(out), size * 1.12 + pill_h + sub_size * 0.2


def sky(W, H, layer='Background'):
    s = max(W, H) / 22
    lines = []
    for i in range(int(W / s) + 2):
        lines.append(f'M{f(i * s)} 0V{f(H)}')
    for j in range(int(H / s) + 2):
        lines.append(f'M0 {f(j * s)}H{f(W)}')
    return (f'<g id="{layer}"><defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">'
            f'<stop offset="0" stop-color="{SKY_TOP}"/><stop offset="1" stop-color="{SKY_BOTTOM}"/></linearGradient></defs>'
            f'<rect width="{W}" height="{H}" fill="url(#sky)"/>'
            f'<path d="{"".join(lines)}" stroke="#ffffff" stroke-width="{f(s * 0.05)}" opacity="0.35"/></g>')


DECOR_A = ['1_Heart', '6_star', '1012_cherry', '1045_diamond', '2048_clover', '1011_strawberry']


def decor(items, W, H, rng, size, layer='Decorations'):
    out = [f'<g id="{layer}">']
    for name, (cx, cy) in items:
        w, h = art_size(name)
        cell = size / max(w, h)
        rot = rng.uniform(-14, 14)
        out.append(f'<g transform="rotate({f(rot)} {f(cx)} {f(cy)})" opacity="0.95">')
        out.append(pixel_art(name, cx - w * cell / 2, cy - h * cell / 2, cell, f'Decor_{name}'))
        out.append('</g>')
    out.append('</g>')
    return ''.join(out)


def reveal_line(j, h):
    return 0.74 - 0.3 * (j / max(1, h - 1) - 0.5)


def cover_a(W, H, lang, hero='1009_fox'):
    rng = random.Random(7)
    ratio = W / H
    m = min(W, H) * 0.06
    parts = [sky(W, H)]
    has_text = TITLES[lang] is not None
    if ratio >= 1.4:
        board_h = H * (0.84 if ratio < 2.5 else 0.86)
        cell = fit_board(hero, W * (0.5 if has_text else 0.62), board_h)
        bw, bh = board_size(hero, cell)
        bx = W - m * (1.4 if ratio < 2.5 else 2.5) - bw if has_text else (W - bw) / 2
        by = (H - bh) / 2
        if has_text:
            region = bx - m * 2.2
            block, th = title_a(lang, m * 1.2, 0, region, H * 0.22)
            ty = (H - th) / 2 - H * 0.02
            parts.append(f'<g transform="translate(0 {f(ty)})">{block}</g>')
            s = min(H, region) * 0.15
            spots = [(m * 1.2 + region * 0.12, H * 0.16), (m * 1.2 + region * 0.88, H * 0.14),
                     (m * 1.2 + region * 0.1, H * 0.84), (m * 1.2 + region * 0.85, H * 0.86)]
        else:
            s = H * 0.13
            spots = [(bx * 0.5, H * 0.25), (bx * 0.5, H * 0.72), (W - bx * 0.5, H * 0.3), (W - bx * 0.5, H * 0.75)]
        parts.insert(1, decor(list(zip(DECOR_A, spots)), W, H, rng, s))
    else:
        top = 0
        if has_text:
            block, th = title_a(lang, m, 0, W - m * 2, H * (0.13 if ratio < 0.9 else 0.15))
            top = m * (1.6 if ratio < 0.9 else 0.8)
            parts.append(f'<g transform="translate(0 {f(top)})">{block}</g>')
            top += th + m * 0.6
        bottom = H * 0.2 if ratio < 0.9 else m
        cell = fit_board(hero, W - m * 2, H - top - bottom - m)
        bw, bh = board_size(hero, cell)
        bx, by = (W - bw) / 2, top + (H - top - bottom - bh) / 2
        s = min(W, H) * 0.14
        if ratio < 0.9:
            s = min(W, H) * 0.17
            spots = [(W * 0.15, H - bottom / 2), (W * 0.38, H - bottom * 0.42), (W * 0.62, H - bottom * 0.55), (W * 0.85, H - bottom / 2)]
        else:
            spots = [(m * 1.3, H * 0.55), (W - m * 1.3, H * 0.62)]
        parts.insert(1, decor(list(zip(DECOR_A, spots)), W, H, rng, s))
    svg, _, _ = board(hero, bx, by, cell, reveal_line)
    parts.append(svg)
    return parts


def icon_a(S, hero='1009_fox'):
    parts = [sky(S, S)]
    cell = fit_board(hero, S * 0.86, S * 0.86, with_clues=False)
    bw, bh = board_size(hero, cell, with_clues=False)
    svg, _, _ = board(hero, (S - bw) / 2, (S - bh) / 2, cell, reveal_line, with_clues=False)
    parts.append(svg)
    return parts


# ---------- Variant B: a colorful wall of the picture collection ----------

WALL = ['1009_fox', '2059_dog', '2001_owl', '1074_axolotl', '1049_capybara', '2052_koala', '2024_frog',
        '2010_watermelon', '1012_cherry', '1035_burger', '1033_rainbow', '1045_diamond', '1051_mandarin',
        '1062_kiwi', '2043_dragon', '1057_pumpkin', '2048_clover', '1095_elephant', '2006_duck', '1031_pig',
        '1056_parrot', '1075_whale', '1005_rabbit', '2047_alien', '1015_sushi', '2019_carrot', '2032_bee',
        '40_penguin', '31_turtle', '18_octopus', '2021_teddy_bear', '1082_mushroom', '1098_crystal',
        '1055_avocado', '1086_flamingo', '2054_umbrella', '1011_strawberry', '2037_cupcake']


def navy(W, H):
    return (f'<g id="Background"><defs><linearGradient id="navy" x1="0" y1="0" x2="1" y2="1">'
            f'<stop offset="0" stop-color="{NAVY_TOP}"/><stop offset="1" stop-color="{NAVY_BOTTOM}"/></linearGradient>'
            f'<radialGradient id="focus" cx="0.5" cy="0.5" r="0.55"><stop offset="0" stop-color="#140c3a" stop-opacity="0.78"/>'
            f'<stop offset="1" stop-color="#140c3a" stop-opacity="0"/></radialGradient></defs>'
            f'<rect width="{W}" height="{H}" fill="url(#navy)"/></g>')


def tile(name, x, y, T, rot, solved, layer):
    w, h = art_size(name)
    cell = T * 0.74 / max(w, h)
    ax, ay = x + (T - w * cell) / 2, y + (T - h * cell) / 2
    out = [f'<g id="{layer}" transform="rotate({f(rot)} {f(x + T / 2)} {f(y + T / 2)})">',
           shadow(x, y, T, T, T * 0.16, T * 0.05, 0.35, '#0c0626'),
           rect(x, y, T, T, '#ffffff' if solved else '#e6fbfc', T * 0.16)]
    if solved:
        out.append(pixel_art(name, ax, ay, cell, layer + '_Art'))
    else:
        out.append(f'<g opacity="0.9">{pixel_art(name, ax, ay, cell, layer + "_Solution", colored=False)}</g>')
    out.append('</g>')
    return ''.join(out)


def wall(W, H, T, rng, skip=None, layer='Wall'):
    gap = T * 0.2
    step = T + gap
    cols, rows = int(W / step) + 3, int(H / step) + 3
    ox = (W - cols * step) / 2
    oy = (H - rows * step) / 2
    out = [f'<g id="{layer}">']
    names = WALL[:]
    rng.shuffle(names)
    k = 0
    for r in range(rows):
        for c in range(cols):
            x = ox + c * step + (step / 2 if r % 2 else 0)
            y = oy + r * step
            if skip and skip(x + T / 2, y + T / 2):
                continue
            name = names[k % len(names)]
            k += 1
            out.append(tile(name, x, y, T, rng.uniform(-6, 6), rng.random() > 0.28, f'Tile_{r}_{c}'))
    out.append('</g>')
    return ''.join(out)


def title_b(lang, cx, top, width, max_tile, rows=1):
    title, subtitle = TITLES[lang]
    n = len(title) // rows
    T = min(max_tile, width / (n + (n - 1) * 0.12))
    g = T * 0.12
    total = n * T + (n - 1) * g
    x0 = cx - total / 2
    out = ['<g id="Title">']
    for i, ch in enumerate(title):
        x = x0 + (i % n) * (T + g)
        y = top + (i // n) * (T + g)
        rot = (-4, 3, -2, 4, -3, 2, -4, 3)[i % 8]
        size = T * 0.72
        cw = TEXT_WIDTH.get(ch, 75) * size / 100
        out.append(f'<g id="Letter_{i + 1}" transform="rotate({rot} {f(x + T / 2)} {f(y + T / 2)})">')
        out.append(shadow(x, y, T, T, T * 0.2, T * 0.08, 0.45, '#0c0626'))
        out.append(rect(x, y, T, T, TILE_COLORS[i % len(TILE_COLORS)], T * 0.2))
        out.append(text(ch, x + (T - cw) / 2, y + T / 2 + T * 0.04, size, '#3a1f5c', ' opacity="0.35"'))
        out.append(text(ch, x + (T - cw) / 2, y + T / 2, size, '#ffffff'))
        out.append('</g>')
    sub_size = T * 0.34
    sw = text_width(subtitle, sub_size)
    pw, ph = sw + sub_size * 1.6, sub_size * 1.9
    py = top + rows * T + (rows - 1) * g + T * 0.28
    out += [shadow(cx - pw / 2, py, pw, ph, ph / 2, sub_size * 0.2, 0.4, '#0c0626'),
            rect(cx - pw / 2, py, pw, ph, '#ffffff', ph / 2),
            text(subtitle, cx - sw / 2, py + ph / 2, sub_size, NAVY_TOP),
            '</g>']
    return ''.join(out), py - top + ph


def hero_tile(name, cx, cy, T, layer='Hero'):
    """Big tile with a half solved picture and the cursor."""
    pixels, solution = art(name)
    w, h = len(pixels[0]), len(pixels)
    cell = T * 0.8 / max(w, h)
    x, y = cx - T / 2, cy - T / 2
    ax, ay = cx - w * cell / 2, cy - h * cell / 2
    out = [f'<g id="{layer}" transform="rotate(-3 {f(cx)} {f(cy)})">',
           shadow(x, y, T, T, T * 0.12, T * 0.04, 0.45, '#0c0626'),
           rect(x, y, T, T, '#ffffff', T * 0.12),
           '<g shape-rendering="crispEdges">']
    for j in range(h):
        line = (0.55 - 0.25 * (j / (h - 1) - 0.5)) * w
        for i in range(w):
            px, py = ax + i * cell, ay + j * cell
            if i < line:
                if pixels[j][i]:
                    out.append(rect(px, py, cell, cell, pixels[j][i]))
            else:
                out.append(rect(px + cell * 0.06, py + cell * 0.06, cell * 0.88, cell * 0.88,
                                CELL_FILLED if solution[j][i] and i - line < 2 else CELL_EMPTY))
    out.append('</g>')
    cw_, _ = art_size('2058_cursor')
    i = int((0.55 - 0.25 * 0.1) * w) + 1
    out.append(pixel_art('2058_cursor', ax + i * cell, ay + h * 0.55 * cell, cell * 2.4 / cw_ * 1.6, 'Cursor'))
    out.append('</g>')
    return ''.join(out)


def cover_b(W, H, lang):
    rng = random.Random(11)
    T = max(W, H) / (7.2 if W / H > 1.4 else 5.4)
    parts = [navy(W, H)]
    has_text = TITLES[lang] is not None
    if has_text:
        parts.append(wall(W, H, T, rng))
        parts.append(f'<rect id="Focus" width="{W}" height="{H}" fill="url(#focus)"/>')
        rows = 2 if W / H < 1.25 else 1
        width = min(W * 0.84, H * 2.1)
        block, th = title_b(lang, W / 2, 0, width, H * 0.2, rows)
        parts.append(f'<g transform="translate(0 {f((H - th) / 2)})">{block}</g>')
    else:
        big = min(W, H) * 0.62
        parts.append(wall(W, H, T, rng, skip=lambda x, y: abs(x - W / 2) < big * 0.7 and abs(y - H / 2) < big * 0.7))
        parts.append(f'<rect id="Focus" width="{W}" height="{H}" fill="url(#focus)" opacity="0.6"/>')
        parts.append(hero_tile('2059_dog', W / 2, H / 2, big))
    return parts


def icon_b(S):
    rng = random.Random(5)
    parts = [navy(S, S), wall(S, S, S * 0.34, rng, skip=lambda x, y: abs(x - S / 2) < S * 0.36 and abs(y - S / 2) < S * 0.36),
             f'<rect id="Focus" width="{S}" height="{S}" fill="url(#focus)" opacity="0.7"/>',
             hero_tile('2059_dog', S / 2, S / 2, S * 0.7)]
    return parts


def logo(S, hero='1009_fox'):
    """Transparent board for the main menu logo."""
    cell = fit_board(hero, S * 0.94, S * 0.9)
    bw, bh = board_size(hero, cell)
    board_svg, _, _ = board(hero, (S - bw) / 2, (S - bh) / 2 - cell * 0.2, cell, reveal_line)
    return [board_svg]


def menu_logo(lang, hero='1009_fox'):
    """Transparent title for the main menu: letter tiles in two rows, a pixel fox looks out from behind them.
    The subtitle is there because Yandex Games requires the same full name in the game and in the store."""
    title, subtitle = TITLES[lang]
    T, g = 200, 22
    x0, y0 = (1024 - 4 * T - 3 * g) / 2, 262
    w, _ = art_size(hero)
    cell = 24
    out = ['<g transform="translate(51.2 0) scale(0.9)">', pixel_art(hero, 512 - w * cell / 2, 8, cell, 'Fox')]
    for i, ch in enumerate(title):
        x, y = x0 + (i % 4) * (T + g), y0 + (i // 4) * (T + g)
        rot = (-4, 3, -2, 4, 3, -3, 4, -2)[i]
        size = T * 0.74
        cw = TEXT_WIDTH[ch] * size / 100
        color = TILE_COLORS[i]
        out += [f'<g id="Letter_{i + 1}" transform="rotate({rot} {f(x + T / 2)} {f(y + T / 2)})">',
                rect(x, y + 16, T, T, color, 46),
                rect(x, y + 16, T, T, '#0b2f4a', 46, ' opacity="0.28"'),
                rect(x, y, T, T, color, 46),
                text(ch, x + (T - cw) / 2, y + T / 2 + 7, size, '#0b2f4a', ' opacity="0.2"'),
                text(ch, x + (T - cw) / 2, y + T / 2, size, '#ffffff'),
                '</g>']
    sub_size, ph, py = 58, 104, 646
    sw = text_width(subtitle, sub_size)
    pw = sw + 96
    out += ['</g>', '<g id="Subtitle">',
            rect(512 - pw / 2, py + 10, pw, ph, '#b9cfe0', ph / 2),
            rect(512 - pw / 2, py, pw, ph, '#ffffff', ph / 2),
            text(subtitle, 512 - sw / 2, py + ph / 2, sub_size, NAVY_TOP),
            '</g>']
    return out


# ---------- Android app icon ----------

def app_icon_background(S):
    """Layer of the adaptive icon. Phones show only the middle 2/3 of it, cut to their own shape."""
    n = 27
    lines = ''.join(f'M{f(i * S / n)} 0V{S}M0 {f(i * S / n)}H{S}' for i in range(n + 1))
    return [f'<defs><linearGradient id="app" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#4db5f2"/>'
            f'<stop offset="1" stop-color="#1f7fc4"/></linearGradient></defs><rect width="{S}" height="{S}" fill="url(#app)"/>'
            f'<path d="{lines}" stroke="#ffffff" stroke-width="{f(S / 288)}" opacity="0.16"/>']


def app_icon_foreground(S, hero='1009_fox'):
    """A sticker of a half solved picture, fits the circle that is visible on every phone."""
    pixels, solution = art(hero)
    w, h = art_size(hero)
    cell = S / 27
    x, y = (S - w * cell) / 2, (S - h * cell) / 2 - cell * 0.2
    border, gap = cell * 0.44, cell * 0.08
    out = []
    for color, dy in (('#0f4f80', cell * 0.38), ('#ffffff', 0)):
        for j in range(h):
            for i in range(w):
                if solution[j][i]:
                    out.append(rect(x + i * cell - border, y + j * cell + dy - border, cell + border * 2, cell + border * 2,
                                    color, border * 0.6))
    for j in range(h):
        line = w * (1 - 0.62 * max(0, j - 3.5) / (h - 4.5))
        for i in range(w):
            cx, cy = x + i * cell, y + j * cell
            if i < line and pixels[j][i]:
                out.append(rect(cx, cy, cell, cell, pixels[j][i], 0, ' shape-rendering="crispEdges"'))
            elif i >= line and solution[j][i]:
                out.append(rect(cx + gap, cy + gap, cell - gap * 2, cell - gap * 2, CELL_FILLED, cell * 0.14))
    return out


def app_icon(S):
    """The whole icon as a square, for stores and old Android versions."""
    full = S * 1.5
    offset = (S - full) / 2
    parts = app_icon_background(full) + app_icon_foreground(full)
    return [f'<g transform="translate({f(offset)} {f(offset)})">', *parts, '</g>']


def svg(W, H, parts):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}">'
            f'<defs><clipPath id="frame"><rect width="{W}" height="{H}"/></clipPath></defs>'
            f'<g clip-path="url(#frame)">{"".join(parts)}</g></svg>\n')


def main():
    for variant, make, make_icon in (('A', cover_a, icon_a), ('B', cover_b, icon_b)):
        for lang in TITLES:
            folder = os.path.join(SOURCE, variant, lang)
            os.makedirs(folder, exist_ok=True)
            for fmt, (W, H) in FORMATS.items():
                with open(os.path.join(folder, f'{fmt}.svg'), 'w', encoding='utf-8') as fh:
                    fh.write(svg(W, H, make(W, H, lang)))
        with open(os.path.join(SOURCE, variant, 'icon_512x512.svg'), 'w', encoding='utf-8') as fh:
            fh.write(svg(512, 512, make_icon(512)))
    with open(os.path.join(SOURCE, 'logo_1024x1024.svg'), 'w', encoding='utf-8') as fh:
        fh.write(svg(1024, 1024, logo(1024)))
    for name, S, make in (('background_432x432', 432, app_icon_background), ('foreground_432x432', 432, app_icon_foreground),
                          ('icon_512x512', 512, app_icon)):
        os.makedirs(os.path.join(SOURCE, 'Android'), exist_ok=True)
        with open(os.path.join(SOURCE, 'Android', f'{name}.svg'), 'w', encoding='utf-8') as fh:
            fh.write(svg(S, S, make(S)))
    for lang in ('en', 'ru'):
        with open(os.path.join(SOURCE, f'menu_logo_{lang}.svg'), 'w', encoding='utf-8') as fh:
            fh.write(svg(1024, 768, menu_logo(lang)))
    print('ok')


if __name__ == '__main__':
    main()
