"""Генерирует lab5/templates/Платежи_шаблон.docx: заголовок + таблица с шапкой и одной строкой-образцом.

Запуск: python lab5/docs/build_template.py
"""
from pathlib import Path

from docx import Document
from docx.enum.section import WD_ORIENTATION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.shared import Cm, Pt

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'templates' / 'Платежи_шаблон.docx'

HEADERS = ['№', 'Фамилия', 'Телефон', 'Тип', 'Абон. плата', 'Ст. минуты',
           'Минуты', 'Начало', 'Конец', 'Всего к оплате']
EXAMPLE = ['1', 'Пример', '000-00-00', 'Пример', '0,00', '0,00', '0',
          '01.01.2024', '31.01.2024', '0,00']


def main():
    doc = Document()
    section = doc.sections[0]
    section.orientation = WD_ORIENTATION.LANDSCAPE
    section.left_margin = Cm(1.5)
    section.right_margin = Cm(1.5)
    section.top_margin = Cm(2)
    section.bottom_margin = Cm(2)

    title = doc.add_paragraph('Отчёт по оплатам')
    title.style.font.size = Pt(16)

    doc.add_paragraph('Дата формирования: {{Дата}}. Количество записей: {{Количество}}.')

    table = doc.add_table(rows=2, cols=len(HEADERS))
    table.style = 'Table Grid'
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    for i, header in enumerate(HEADERS):
        cell = table.cell(0, i)
        cell.text = ''
        run = cell.paragraphs[0].add_run(header)
        run.bold = True
    for i, value in enumerate(EXAMPLE):
        table.cell(1, i).text = value

    doc.add_paragraph('Таблица заполняется программой при экспорте из окна «Сведения об оплате». '
                      'Шапку таблицы не удаляйте: первая строка — заголовки столбцов.')

    OUT.parent.mkdir(parents=True, exist_ok=True)
    doc.save(OUT)
    print('saved:', OUT)


if __name__ == '__main__':
    main()
