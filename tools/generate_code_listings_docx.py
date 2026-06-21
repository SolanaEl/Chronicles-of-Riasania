# -*- coding: utf-8 -*-
"""Export all project C# sources to a Word document."""

import os
from datetime import datetime
from docx import Document
from docx.shared import Pt, Mm, Cm
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.oxml.ns import qn

BASE_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS_DIR = os.path.join(BASE_DIR, "Assets")
OUTPUT = os.path.join(BASE_DIR, "Chronicles_of_Riasania_исходный_код.docx")
OUTPUT_ASCII = os.path.join(BASE_DIR, "Chronicles_of_Riasania_source_code.docx")

SKIP_PARTS = (
    os.path.join("TextMesh Pro", "Examples & Extras"),
    os.path.join("TextMesh Pro", "Examples"),
)


def should_include(path: str) -> bool:
    if not path.endswith(".cs"):
        return False
    rel = os.path.relpath(path, ASSETS_DIR)
    for part in SKIP_PARTS:
        if part.replace("/", os.sep) in rel:
            return False
    return True


def collect_files():
    files = []
    for root, _dirs, names in os.walk(ASSETS_DIR):
        for name in names:
            full = os.path.join(root, name)
            if should_include(full):
                files.append(full)
    files.sort(key=lambda p: os.path.relpath(p, ASSETS_DIR).lower())
    return files


def set_document_style(doc):
    section = doc.sections[0]
    section.top_margin = Mm(20)
    section.bottom_margin = Mm(20)
    section.left_margin = Mm(30)
    section.right_margin = Mm(15)

    style = doc.styles["Normal"]
    style.font.name = "Times New Roman"
    style.font.size = Pt(14)
    style.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    style.paragraph_format.first_line_indent = Cm(1.25)


def add_title_page(doc, file_count, line_count):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    for line in [
        "ПРИЛОЖЕНИЕ",
        "",
        "Листинги программного кода",
        "игры Chronicles of Riasania",
        "",
        f"Файлов: {file_count}",
        f"Строк кода: {line_count}",
        "",
        f"Дата формирования: {datetime.now().strftime('%d.%m.%Y')}",
    ]:
        run = p.add_run(line + "\n")
        run.font.name = "Times New Roman"
        run.font.size = Pt(14)
        run.bold = line in ("ПРИЛОЖЕНИЕ", "Листинги программного кода", "игры Chronicles of Riasania")
    doc.add_page_break()


def add_file_heading(doc, rel_path, index, total):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(18)
    p.paragraph_format.space_after = Pt(6)
    run = p.add_run(f"Листинг {index} — {rel_path.replace(chr(92), '/')}")
    run.bold = True
    run.font.name = "Times New Roman"
    run.font.size = Pt(14)


def add_code_block(doc, text):
    for line in text.splitlines():
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.left_indent = Cm(0.5)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        p.paragraph_format.space_after = Pt(0)
        run = p.add_run(line if line else " ")
        run.font.name = "Courier New"
        run.font.size = Pt(9)


def build():
    files = collect_files()
    total_lines = 0
    contents = []

    for path in files:
        with open(path, "r", encoding="utf-8", errors="replace") as f:
            text = f.read()
        lines = text.count("\n") + (1 if text and not text.endswith("\n") else 0)
        total_lines += lines
        rel = os.path.relpath(path, BASE_DIR)
        contents.append((rel, text))

    doc = Document()
    set_document_style(doc)
    add_title_page(doc, len(files), total_lines)

    for i, (rel, text) in enumerate(contents, 1):
        add_file_heading(doc, rel, i, len(files))
        add_code_block(doc, text)
        if i < len(contents):
            doc.add_page_break()

    doc.save(OUTPUT_ASCII)
    try:
        doc.save(OUTPUT)
    except PermissionError:
        print("Note: Cyrillic filename not saved (file may be open).")
    print("Saved:", OUTPUT_ASCII)
    print("Files:", len(files), "Lines:", total_lines)


if __name__ == "__main__":
    build()
