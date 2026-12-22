"""Build lab5 handout from its adjacent Markdown source; figures may be TODO placeholders (caption only)."""

from pathlib import Path
import re

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

TITLE_TEXT = 'Лабораторная работа № 5. Экспорт данных в Word по готовому шаблону'
SUBJECT_TEXT = 'Экспорт оплат в Word по шаблону библиотекой DocumentFormat.OpenXml'
SOURCE_NAME = 'Лабораторная работа №5.md'
FIRST_LINE = 'Лабораторная работа № 5'

def build(source):
    doc = Document()
    section = doc.sections[0]
    section.page_width, section.page_height = Cm(21), Cm(29.7)
    section.top_margin, section.bottom_margin = Cm(1), Cm(2.54)
    section.left_margin = section.right_margin = Cm(1.9)
    section.header_distance, section.footer_distance = Cm(0.5), Cm(1)
    normal = doc.styles["Normal"]
    normal.font.name, normal.font.size = "Times New Roman", Pt(14)
    normal.font.color.rgb = RGBColor(0, 0, 0)
    normal.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    normal.paragraph_format.first_line_indent = Cm(1.25)
    normal.paragraph_format.space_after = Pt(0)
    normal.paragraph_format.line_spacing = 1
    for name, size, color, alignment, before, after in [
        ("Title", 20, RGBColor(0x2F, 0x54, 0x96), WD_ALIGN_PARAGRAPH.CENTER, 0, 12),
        ("Heading 1", 16, RGBColor(0x2F, 0x54, 0x96), WD_ALIGN_PARAGRAPH.CENTER, 12, 6),
        ("Heading 2", 14, RGBColor(0x44, 0x72, 0xC4), WD_ALIGN_PARAGRAPH.LEFT, 10, 4),
    ]:
        style = doc.styles[name]
        style.font.name, style.font.size = "Times New Roman", Pt(size)
        fonts = style.element.get_or_add_rPr().rFonts
        for attribute in ("asciiTheme", "hAnsiTheme", "eastAsiaTheme", "cstheme"):
            fonts.attrib.pop(qn(f"w:{attribute}"), None)
        fonts.set(qn("w:eastAsia"), "Times New Roman")
        fonts.set(qn("w:cs"), "Times New Roman")
        borders = style.element.get_or_add_pPr().find(qn("w:pBdr"))
        if borders is not None:
            borders.getparent().remove(borders)
        style.font.color.rgb = color
        style.font.bold = True
        style.paragraph_format.first_line_indent = Cm(0)
        style.paragraph_format.alignment = alignment
        style.paragraph_format.line_spacing = 1
        style.paragraph_format.space_before = Pt(before)
        style.paragraph_format.space_after = Pt(after)
        style.paragraph_format.keep_with_next = True
    code_style = doc.styles.add_style("Code Block", 1)
    code_style.font.name, code_style.font.size = "DejaVu Sans Mono", Pt(9)
    code_style.paragraph_format.space_after = Pt(0)
    code_style.paragraph_format.line_spacing = 1
    code_style.paragraph_format.left_indent = Cm(0.2)
    code_style.paragraph_format.first_line_indent = Cm(0)
    code_style.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    code_style.paragraph_format.keep_together = True

    footer = section.footer.paragraphs[0]
    footer.alignment = WD_ALIGN_PARAGRAPH.CENTER
    footer.paragraph_format.first_line_indent = Cm(0)
    footer.paragraph_format.line_spacing = 1
    field = OxmlElement("w:fldSimple")
    field.set(qn("w:instr"), "PAGE")
    footer._p.append(field)

    lines = source.read_text(encoding="utf-8").splitlines()
    assert not any(line.startswith("```") for line in lines), (
        "Code must be included as screenshots, not as text code blocks"
    )
    code, rows = False, []
    code_paragraphs = []
    pictures = 0

    def table():
        if not rows:
            return
        t = doc.add_table(rows=0, cols=len(rows[0]))
        t.style = "Table Grid"
        for index, row in enumerate(rows):
            cells = t.add_row().cells
            for cell, text in zip(cells, row):
                cell.text = text
                for paragraph in cell.paragraphs:
                    paragraph.paragraph_format.space_after = Pt(5)
                    paragraph.paragraph_format.space_before = Pt(5)
                    paragraph.paragraph_format.first_line_indent = Cm(0)
                    paragraph.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
                    paragraph.paragraph_format.line_spacing = 1
                    if index == 0:
                        paragraph.paragraph_format.keep_with_next = True
                    for run in paragraph.runs:
                        run.font.name = "Times New Roman"
                        run.font.size = Pt(12)
                        if index == 0:
                            run.bold = True
            tr_pr = t.rows[-1]._tr.get_or_add_trPr()
            tr_pr.append(OxmlElement("w:cantSplit"))
        rows.clear()
        doc.add_paragraph().paragraph_format.space_after = Pt(0)

    for line in lines:
        if line.startswith("!["):
            table()
            match = re.match(r"!\[(.*?)\]\((.*?)\)$", line)
            assert match, line
            image = source.parent / match.group(2)
            if match.group(2) == "TODO" or not image.exists():
                # Пока без скриншота (снимем позже): только подпись под будущий рисунок.
                placeholder = doc.add_paragraph("(место для скриншота)")
                placeholder.alignment = WD_ALIGN_PARAGRAPH.CENTER
                placeholder.paragraph_format.first_line_indent = Cm(0)
                placeholder.paragraph_format.keep_with_next = True
                for run in placeholder.runs:
                    run.font.name = "Times New Roman"
                    run.font.size = Pt(12)
                    run.italic = True
            else:
                doc.add_picture(str(image), width=Cm(16))
                picture = doc.paragraphs[-1]
                picture.alignment = WD_ALIGN_PARAGRAPH.CENTER
                picture.paragraph_format.first_line_indent = Cm(0)
                picture.paragraph_format.keep_with_next = True
            pictures += 1
            caption = doc.add_paragraph(f"Рисунок {pictures} - {match.group(1)}")
            caption.alignment = WD_ALIGN_PARAGRAPH.CENTER
            caption.paragraph_format.first_line_indent = Cm(0)
            caption.paragraph_format.space_after = Pt(10)
            continue
        if line.startswith("```"):
            table()
            code = not code
            if not code:
                for paragraph in code_paragraphs[:-1]:
                    paragraph.paragraph_format.keep_with_next = True
                code_paragraphs.clear()
                doc.add_paragraph().paragraph_format.space_after = Pt(2)
            continue
        if code:
            p = doc.add_paragraph(line, "Code Block")
            code_paragraphs.append(p)
            continue
        if line.startswith("|"):
            if not re.match(r"^\|[\s:|\-]+$", line):
                rows.append([value.strip() for value in line.strip("|").split("|")])
            continue
        table()
        if not line:
            continue
        if line.startswith("# "):
            p = doc.add_paragraph(line[2:], "Title")
            p.paragraph_format.space_before = Pt(0)
        elif line.startswith("## "):
            p = doc.add_paragraph(line[3:], "Heading 1")
        elif line.startswith("### "):
            doc.add_paragraph(line[4:], "Heading 2")
        else:
            doc.add_paragraph(line)
    table()
    assert not code, "Unclosed code block"
    assert len(doc.tables) >= 1, "Expected teaching tables"
    assert any("Контрольные вопросы" in p.text for p in doc.paragraphs)
    assert pictures >= 4, "Expected screenshots"
    assert normal.font.name == "Times New Roman"
    assert normal.font.size == Pt(14)
    assert abs(section.left_margin.cm - 1.9) < 0.01
    doc.core_properties.title = TITLE_TEXT
    doc.core_properties.subject = SUBJECT_TEXT
    doc.core_properties.language = "ru-RU"
    output = source.with_suffix(".docx")
    doc.save(output)
    assert Document(output).paragraphs[0].text == FIRST_LINE
    print(output)


if __name__ == "__main__":
    build(Path(__file__).with_name(SOURCE_NAME))
