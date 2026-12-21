# Minimal PNG decoder (8-bit, non-interlaced) that dumps pixel grids of the game's level patterns to JSON.
import json, struct, sys, zlib


def decode(path):
    data = open(path, 'rb').read()
    pos, idat, palette, trns = 8, b'', None, None
    while pos < len(data):
        length, kind = struct.unpack('>I4s', data[pos:pos + 8])
        chunk = data[pos + 8:pos + 8 + length]
        if kind == b'IHDR':
            width, height, depth, color_type, _, _, interlace = struct.unpack('>IIBBBBB', chunk)
        elif kind == b'PLTE':
            palette = [tuple(chunk[i:i + 3]) for i in range(0, len(chunk), 3)]
        elif kind == b'tRNS':
            trns = chunk
        elif kind == b'IDAT':
            idat += chunk
        pos += 12 + length
        if kind == b'IEND':
            break
    assert depth == 8 and interlace == 0, (path, depth, interlace)
    channels = {6: 4, 2: 3, 3: 1, 4: 2, 0: 1}[color_type]
    raw = zlib.decompress(idat)
    stride = width * channels
    rows, prev = [], bytearray(stride)
    for y in range(height):
        f = raw[y * (stride + 1)]
        line = bytearray(raw[y * (stride + 1) + 1:(y + 1) * (stride + 1)])
        for i in range(stride):
            a = line[i - channels] if i >= channels else 0
            b = prev[i]
            c = prev[i - channels] if i >= channels else 0
            if f == 1: line[i] = (line[i] + a) & 255
            elif f == 2: line[i] = (line[i] + b) & 255
            elif f == 3: line[i] = (line[i] + (a + b) // 2) & 255
            elif f == 4:
                p = a + b - c
                pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
                line[i] = (line[i] + (a if pa <= pb and pa <= pc else b if pb <= pc else c)) & 255
        rows.append(line)
        prev = line
    pixels = []
    for line in rows:
        row = []
        for x in range(width):
            px = line[x * channels:(x + 1) * channels]
            if color_type == 6: r, g, b_, al = px
            elif color_type == 2: r, g, b_, al = *px, 255
            elif color_type == 4: r = g = b_ = px[0]; al = px[1]
            elif color_type == 0: r = g = b_ = px[0]; al = 255
            else:
                r, g, b_ = palette[px[0]]
                al = trns[px[0]] if trns and px[0] < len(trns) else 255
            row.append(None if al < 128 else '#%02x%02x%02x' % (r, g, b_))
        pixels.append(row)
    return pixels


if __name__ == '__main__':
    out = {p.replace('\\', '/').split('/')[-1].rsplit('.', 1)[0]: decode(p) for p in sys.argv[2:]}
    json.dump(out, open(sys.argv[1], 'w'))
    for name, px in out.items():
        print(name, len(px[0]), 'x', len(px))
