# -*- coding: utf-8 -*-
"""
Builds the printable AR anatomy book.

The illustrations in ../pic are the exact source images used to build the
Vuforia dataset, so each one is placed on its own page, uncropped and
undistorted, with nothing printed on top of it.

Output: Discover-the-Human-Body.pdf  (A4, 5 pages)
"""

import os

from PIL import Image as PILImage
from reportlab.lib.colors import Color, HexColor
from reportlab.lib.pagesizes import A4
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas

ROOT = os.path.dirname(os.path.abspath(__file__))
PIC = os.path.join(os.path.dirname(ROOT), "pic")
OUT = os.path.join(ROOT, "Discover-the-Human-Body.pdf")

MM = 72.0 / 25.4
W, H = A4

# ---------------------------------------------------------------- palette
NAVY = HexColor("#1C1210")
BODY = HexColor("#4A3B34")
MUTED = HexColor("#8A7568")
ACCENT = HexColor("#C2452F")
ACCENT_LT = HexColor("#E2543F")
RULE = HexColor("#E4D8CB")
PANEL = HexColor("#F7EFE5")
CAPTION = HexColor("#5C473D")
WHITE = HexColor("#FFFFFF")

# ---------------------------------------------------------------- fonts
FONTS = {
    "UI": "C:/Windows/Fonts/segoeui.ttf",
    "UIBold": "C:/Windows/Fonts/segoeuib.ttf",
    "UISemi": "C:/Windows/Fonts/segoeuib.ttf",
    "UILight": "C:/Windows/Fonts/segoeuil.ttf",
}
for name, path in FONTS.items():
    pdfmetrics.registerFont(TTFont(name, path))


def wrap(text, font, size, max_width):
    words = text.split()
    lines, line = [], ""
    for word in words:
        trial = word if not line else line + " " + word
        if pdfmetrics.stringWidth(trial, font, size) <= max_width:
            line = trial
        else:
            if line:
                lines.append(line)
            line = word
    if line:
        lines.append(line)
    return lines


def draw_paragraph(c, text, x, top, width, font, size, leading, color,
                   align="left"):
    c.setFillColor(color)
    c.setFont(font, size)
    y = top
    for line in wrap(text, font, size, width):
        if align == "center":
            c.drawCentredString(x + width / 2.0, y, line)
        else:
            c.drawString(x, y, line)
        y -= leading
    return y


def eyebrow(c, text, x, y, color=ACCENT, size=8.5, tracking=1.6):
    c.setFillColor(color)
    t = c.beginText(x, y)
    t.setFont("UISemi", size)
    t.setCharSpace(tracking)
    t.textOut(text.upper())
    t.setCharSpace(0)          # Tc persists in the content stream — reset it
    c.drawText(t)


def footer(c, page_no):
    c.setStrokeColor(RULE)
    c.setLineWidth(0.6)
    y = MM * 22
    c.line(MM * 18, y, W - MM * 18, y)

    c.setFillColor(MUTED)
    c.setFont("UI", 8)
    c.drawString(MM * 18, y - MM * 5, "Discover the Human Body")
    c.drawRightString(W - MM * 18, y - MM * 5, "%02d" % page_no)


# ---------------------------------------------------------------- content
CHAPTERS = [
    {
        "image": "02_Digestive_System.jpg",
        "label": "Chapter 01",
        "title": "The Digestive System",
        "lead": "Food spends close to a day inside this chain of organs, and almost "
                "all of the absorption happens in one long, coiled tube.",
        "caption": "The liver sits on top and the stomach beside it, while roughly "
                   "six metres of small intestine coil below. The colon frames the "
                   "coils and takes back the water the small intestine left behind.",
    },
    {
        "image": "03_Human_Heart.jpg",
        "label": "Chapter 02",
        "title": "The Human Heart",
        "lead": "A closed fist of muscle that beats about 100,000 times a day, "
                "pushing roughly five litres of blood through the body every minute.",
        "caption": "Red vessels carry oxygen-rich blood away from the heart; blue "
                   "vessels bring oxygen-poor blood back. The fine branches across "
                   "the surface are coronary arteries, feeding the muscle that does "
                   "the pumping.",
    },
    {
        "image": "04_Skeletal_System.jpg",
        "label": "Chapter 03",
        "title": "The Skeletal System",
        "lead": "A living frame of 206 bones holds the body upright, lets it move, "
                "and guards the soft organs inside.",
        "caption": "The skull caps the spine, the ribcage wraps the chest, and the "
                   "pelvis carries the weight of everything above it into the legs. "
                   "Bone is living tissue, rebuilt throughout life and storing the "
                   "calcium the rest of the body depends on.",
    },
]


# ---------------------------------------------------------------- cover
def draw_cover(c, total):
    x = MM * 18

    eyebrow(c, "Augmented reality anatomy", x, H - MM * 30, size=9, tracking=2.4)

    c.setStrokeColor(ACCENT)
    c.setLineWidth(2.2)
    c.line(x, H - MM * 38, x + MM * 34, H - MM * 38)

    c.setFillColor(NAVY)
    c.setFont("UIBold", 47)
    c.drawString(x, H - MM * 60, "Discover the")
    c.drawString(x, H - MM * 80, "Human Body")

    draw_paragraph(c, "Three systems, three pages, three models that rise off the paper.",
                   x, H - MM * 95, MM * 172, "UILight", 13.5, 17.5, BODY)

    # ------------------------------------------------ how-to panel
    top = H - MM * 116
    height = MM * 78
    c.setFillColor(PANEL)
    c.setStrokeColor(RULE)
    c.setLineWidth(0.7)
    c.roundRect(x, top - height, MM * 174, height, MM * 3, stroke=1, fill=1)

    px = x + MM * 10
    eyebrow(c, "How to use this book", px, top - MM * 15, size=8.5, tracking=1.8)

    steps = [
        ("Open the app.", "Install Discover the Human Body on an Android phone and "
                          "allow the camera."),
        ("Point at a page.", "Hold the phone 25–35 cm above any chapter illustration "
                             "and fill the frame with it."),
        ("Walk around it.", "Hold still for a second while the model locks on. Then "
                            "move around the page to look at it from any side."),
    ]
    y = top - MM * 28
    for i, (head, body) in enumerate(steps, start=1):
        c.setFillColor(ACCENT)
        c.setFont("UISemi", 11)
        c.drawString(px, y, "%02d" % i)

        c.setFillColor(NAVY)
        c.setFont("UISemi", 11.5)
        c.drawString(px + MM * 13, y, head)

        y = draw_paragraph(c, body, px + MM * 13, y - MM * 6, MM * 138,
                           "UI", 10.2, 13.6, BODY)
        y -= MM * 5

    # ------------------------------------------------ print note
    c.setFillColor(BODY)
    c.setFont("UISemi", 9.5)
    c.drawString(x, MM * 82, "Print at 100% scale.")

    draw_paragraph(
        c,
        "Choose \u201cActual size\u201d in the print dialog and switch off \u201cFit to page\u201d. "
        "The app matches the printed picture, not the paper, so a scaled-down page loses "
        "tracking accuracy.",
        x, MM * 74, MM * 172, "UI", 9.5, 13.2, MUTED)

    c.setStrokeColor(RULE)
    c.setLineWidth(0.6)
    c.line(x, MM * 44, W - MM * 18, MM * 44)

    c.setFillColor(MUTED)
    c.setFont("UI", 8)
    c.drawString(x, MM * 37, "DiscoverHumanBody")
    c.drawRightString(W - MM * 18, MM * 37, "Edition 1.0")


# ---------------------------------------------------------------- chapter page
def draw_chapter(c, ch, page_no):
    x = MM * 18
    art = os.path.join(PIC, ch["image"])

    eyebrow(c, ch["label"], x, H - MM * 26, size=9, tracking=2.2)

    c.setFillColor(NAVY)
    c.setFont("UIBold", 31)
    c.drawString(x, H - MM * 41, ch["title"])

    # accent tick + hairline under the title
    c.setStrokeColor(ACCENT)
    c.setLineWidth(2.2)
    c.line(x, H - MM * 47, x + MM * 16, H - MM * 47)
    c.setStrokeColor(RULE)
    c.setLineWidth(0.6)
    c.line(x + MM * 16, H - MM * 47, W - MM * 18, H - MM * 47)

    draw_paragraph(c, ch["lead"], x, H - MM * 55, MM * 168,
                   "UILight", 11.6, 15.6, BODY)

    # ------------------------------------------------ the target image
    with PILImage.open(art) as im:
        iw, ih = im.size
    aspect = iw / float(ih)

    img_w = MM * 170
    img_h = img_w / aspect
    img_x = (W - img_w) / 2.0
    img_top = H - MM * 96
    img_y = img_top - img_h
    c.drawImage(ImageReader(art), img_x, img_y, img_w, img_h,
                preserveAspectRatio=True, anchor="c", mask="auto")

    # ------------------------------------------------ caption
    cap_y = img_y - MM * 12
    c.setFillColor(CAPTION)
    c.setFont("UI", 9.6)
    y = cap_y
    for line in wrap(ch["caption"], "UI", 9.6, MM * 150):
        c.drawString(img_x, y, line)
        y -= 13.2

    footer(c, page_no)


# ---------------------------------------------------------------- back page
def draw_notes(c, page_no):
    x = MM * 18

    eyebrow(c, "Printing notes", x, H - MM * 26, size=9, tracking=2.2)

    c.setFillColor(NAVY)
    c.setFont("UIBold", 31)
    c.drawString(x, H - MM * 41, "Before you scan")

    c.setStrokeColor(ACCENT)
    c.setLineWidth(2.2)
    c.line(x, H - MM * 47, x + MM * 16, H - MM * 47)
    c.setStrokeColor(RULE)
    c.setLineWidth(0.6)
    c.line(x + MM * 16, H - MM * 47, W - MM * 18, H - MM * 47)

    tips = [
        ("Print at 100%.", "Turn off \u201cFit to page\u201d and any automatic scaling. Every "
                           "illustration is sized so the whole page can be held in one hand."),
        ("Use matte paper.", "Glossy stock throws a hard reflection straight back into the "
                             "camera. Plain 80–100 gsm office paper tracks better."),
        ("Keep the sheet flat.", "A crease, a curl or a thumb over the picture breaks the "
                                 "match. Smooth the page and hold it by the edge."),
        ("Light it evenly.", "Bright, diffuse light works; a lamp on one side or a shadow "
                             "across the page does not."),
    ]

    y = H - MM * 60
    for i, (head, body) in enumerate(tips, start=1):
        c.setFillColor(ACCENT)
        c.setFont("UISemi", 11)
        c.drawString(x, y, "%02d" % i)

        c.setFillColor(NAVY)
        c.setFont("UISemi", 12)
        c.drawString(x + MM * 13, y, head)

        y = draw_paragraph(c, body, x + MM * 13, y - MM * 7, MM * 145,
                           "UI", 10.4, 14.2, BODY)
        y -= MM * 13

    c.setFillColor(PANEL)
    c.setStrokeColor(RULE)
    c.setLineWidth(0.7)
    box_top = y - MM * 2
    box_h = MM * 27
    c.roundRect(x, box_top - box_h, MM * 174, box_h, MM * 3, stroke=1, fill=1)

    eyebrow(c, "What the app looks for", x + MM * 10, box_top - MM * 11,
            size=8.5, tracking=1.6)

    draw_paragraph(
        c,
        "The app matches the illustration itself, not the page number or the caption. "
        "As long as the picture is whole and unobstructed, the page will be recognised.",
        x + MM * 10, box_top - MM * 20, MM * 154, "UI", 10, 13.6, BODY)

    footer(c, page_no)


# ---------------------------------------------------------------- build
def main():
    c = canvas.Canvas(OUT, pagesize=A4)
    c.setTitle("Discover the Human Body \u2014 AR Anatomy Book")
    c.setAuthor("DiscoverHumanBody")
    c.setSubject("Printable image-target pages for the Discover the Human Body AR app")
    c.setCreator("build_book.py")

    draw_cover(c, 0)
    c.showPage()

    for i, ch in enumerate(CHAPTERS, start=1):
        draw_chapter(c, ch, i)
        c.showPage()

    draw_notes(c, len(CHAPTERS) + 1)
    c.showPage()

    c.save()
    print("wrote", OUT)


if __name__ == "__main__":
    main()
