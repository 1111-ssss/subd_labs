"""Render schematic UI figures for the lab handouts from the WPF layouts.

WPF runs only on Windows, so these are mockups of the expected screens
with the real column titles and sample data from database.sql.
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[1]
FONT = "/usr/share/fonts/liberation-sans-fonts/LiberationSans-%s.ttf"
GREEN = "#008000"
INK = "#1A1A1A"
BORDER = "#ABADB3"
FRAME = "#707070"


def font(size, bold=False):
    return ImageFont.truetype(FONT % ("Bold" if bold else "Regular"), size)


def new_window(width, height, title):
    image = Image.new("RGB", (width, height), "#F0F0F0")
    draw = ImageDraw.Draw(image)
    draw.rectangle([0, 0, width - 1, height - 1], outline=FRAME)
    draw.rectangle([1, 1, width - 2, 30], fill="white", outline=FRAME)
    draw.text((10, 8), title, fill=INK, font=font(13))
    x = width - 92
    draw.line([x, 15, x + 11, 15], fill=INK, width=1)
    draw.rectangle([x + 30, 10, x + 42, 21], outline=INK)
    draw.line([x + 62, 10, x + 72, 21], fill=INK)
    draw.line([x + 72, 10, x + 62, 21], fill=INK)
    return image, draw


def menu(draw, y, items, width):
    draw.rectangle([1, y, width - 2, y + 24], fill="#F5F5F5")
    x = 8
    for item in items:
        draw.text((x, y + 5), item, fill=INK, font=font(13))
        x += int(draw.textlength(item, font=font(13))) + 26
    draw.line([1, y + 24, width - 2, y + 24], fill="#D6D6D6")


def button(draw, box, text, enabled=True):
    x0, y0, x1, y1 = box
    draw.rectangle(box, fill="#E1E1E1" if enabled else "#F0F0F0", outline="#ADADAD")
    w = draw.textlength(text, font=font(13))
    draw.text(((x0 + x1 - w) / 2, y0 + (y1 - y0 - 16) / 2), text,
              fill=INK if enabled else "#A6A6A6", font=font(13))
    return (x0, y0, x1, y1)


def field(draw, box, text="", muted=None):
    x0, y0, x1, y1 = box
    draw.rectangle(box, fill="white", outline=BORDER)
    draw.text((x0 + 6, y0 + (y1 - y0 - 16) / 2), text, fill=muted or INK, font=font(13))


def label(draw, x, y, text):
    draw.text((x, y), text, fill=INK, font=font(13))
    return int(draw.textlength(text, font=font(13)))


def checkbox(draw, x, y, checked):
    draw.rectangle([x, y, x + 13, y + 13], fill="white", outline="#7A7A7A")
    if checked:
        draw.line([x + 3, y + 7, x + 6, y + 10, x + 11, y + 3], fill=GREEN, width=2)


def grid(draw, box, headers, rows, widths, selected=0, checks=()):
    x0, y0, x1, y1 = box
    draw.rectangle(box, fill="white", outline="#B5B5B5")
    draw.rectangle([x0, y0, x1, y0 + 28], fill=GREEN)
    x = x0
    for header, width in zip(headers, widths):
        draw.text((x + 8, y0 + 6), header, fill="white", font=font(13, True))
        draw.line([x, y0, x, y1], fill="#C8C8C8")
        x += width
    y = y0 + 28
    for index, row in enumerate(rows):
        if index == selected:
            draw.rectangle([x0 + 1, y + 1, x1 - 1, y + 27], fill=GREEN)
            colour = "white"
        else:
            colour = INK
            if index % 2:
                draw.rectangle([x0 + 1, y + 1, x1 - 1, y + 27], fill="#F5F5F5")
        x = x0
        for column, (value, width) in enumerate(zip(row, widths)):
            if column in checks:
                checkbox(draw, x + 8, y + 8, value == "1")
            else:
                draw.text((x + 8, y + 6), value, fill=colour, font=font(13))
            x += width
        draw.line([x0, y + 28, x1, y + 28], fill="#E2E2E2")
        y += 28


def save(image, name):
    target = ROOT / name
    target.parent.mkdir(parents=True, exist_ok=True)
    image.save(target, optimize=True)
    print(target.relative_to(ROOT))


def main_window():
    image, draw = new_window(940, 560, "Телефонная книжка")
    menu(draw, 31, ["Редактирование телефонов", "Редактирование контактов",
                    "Типы телефонов", "Сведения об оплате"], 940)
    grid(draw, (12, 68, 928, 250),
         ["Фамилия", "Имя", "Отчество", "Дата рождения", "Пол (м)", "Сведения"],
         [["Иванов", "Иван", "Иванович", "12.05.1990", "1", "Сотрудник организации"],
          ["Петрова", "Анна", "Сергеевна", "03.11.1995", "0", "Сотрудник организации"]],
         [150, 130, 150, 150, 80, 200], checks=(4,))
    draw.rectangle([12, 258, 928, 264], fill="#9A9A9A")
    grid(draw, (12, 272, 928, 548),
         ["Номер телефона", "Абонентская плата", "Стоимость за минуту", "Тип телефона"],
         [["111-11-11", "100,00 руб.", "2,50 руб.", "Мобильный"],
          ["222-22-22", "50,00 руб.", "1,00 руб.", "Домашний"]],
         [240, 230, 240, 194])
    save(image, "lab2/docs/images/main.png")


def contacts():
    image, draw = new_window(800, 450, "Редактирование контактов (3/3)")
    x, y = 20, 48
    label(draw, x, y, "Фамилия:")
    field(draw, (x + 110, y - 4, x + 350, y + 22), "Новый")
    label(draw, x + 390, y, "Пол:")
    checkbox(draw, x + 460, y + 2, False)
    label(draw, x, y + 40, "Имя:")
    field(draw, (x + 110, y + 36, x + 350, y + 62), "Человек")
    label(draw, x + 390, y + 40, "Дата рождения:")
    field(draw, (x + 520, y + 36, x + 680, y + 62), "09.12.2026")
    label(draw, x, y + 80, "Отчество:")
    field(draw, (x + 110, y + 76, x + 350, y + 102), "")
    label(draw, x, y + 120, "Сведения:")
    field(draw, (x + 110, y + 116, x + 680, y + 142), "Сотрудник организации")
    draw.rectangle([x + 110, y + 116, x + 680, y + 142], outline="#2F6FB5", width=2)
    for index, text in enumerate(["Предыдущий", "Следующий"]):
        button(draw, (x + index * 130, y + 158, x + 120 + index * 130, y + 186), text)
    grid(draw, (12, 260, 848, 400),
         ["Номер телефона", "Абон. плата", "Стоимость мин", "Тип"],
         [], [210, 210, 210, 206])
    for index, text in enumerate(["Сохранить", "Добавить", "Удалить"]):
        button(draw, (27 + index * 112, 416, 127 + index * 112, 446), text)
    save(image, "lab2/docs/images/defaults.png")


def phones():
    image, draw = new_window(860, 500, "Телефоны — Иванов Иван (1/2)")
    x, y = 20, 48
    for row, (name, value) in enumerate([("Фамилия:", "Иванов"), ("Имя:", "Иван"),
                                         ("Отчество:", "Иванович")]):
        label(draw, x, y + row * 36, name)
        field(draw, (x + 110, y + row * 36 - 4, x + 330, y + row * 36 + 22), value)
    label(draw, x + 370, y, "Пол:")
    checkbox(draw, x + 440, y + 2, True)
    label(draw, x + 370, y + 36, "Дата рождения:")
    field(draw, (x + 500, y + 32, x + 660, y + 58), "12.05.1990")
    label(draw, x, y + 108, "Сведения:")
    field(draw, (x + 110, y + 104, x + 660, y + 130), "Сотрудник организации")
    grid(draw, (12, 200, 848, 340),
         ["Номер телефона", "Абон. плата, руб.", "Стоимость мин., руб.", "Тип"],
         [["111-11-11", "100,00", "2,50", "Мобильный"],
          ["222-22-22", "50,00", "1,00", "Домашний"]], [230, 200, 210, 196], selected=1)
    draw.rectangle([652, 256, 846, 284], fill="white", outline="#2F6FB5", width=2)
    draw.text((660, 262), "Домашний", fill=INK, font=font(13))
    draw.polygon([(824, 267), (834, 267), (829, 273)], fill=INK)
    top = 284
    for index, item in enumerate(["Мобильный", "Домашний", "Рабочий"]):
        draw.rectangle([652, top + index * 26, 846, top + 26 + index * 26],
                       fill=GREEN if item == "Домашний" else "white", outline="#DADADA")
        draw.text((660, top + 6 + index * 26), item,
                  fill="white" if item == "Домашний" else INK, font=font(13))
    for index, text in enumerate(["Сохранить", "Отменить", "Добавить", "Удалить"]):
        button(draw, (27 + index * 112, 430, 127 + index * 112, 460), text)
    save(image, "lab2/docs/images/combo.png")


def payments():
    image, draw = new_window(1000, 560, "Сведения об оплате")
    label(draw, 14, 44, "Всего к оплате = абонентская плата + стоимость минуты × количество минут")
    rows = [["Иванов", "111-11-11", "Мобильный", "100,00 руб.", "2,50 руб.", "60",
             "01.01.2026", "31.01.2026", "250,00 руб."],
            ["Иванов", "222-22-22", "Домашний", "50,00 руб.", "1,00 руб.", "30",
             "01.01.2026", "31.01.2026", "80,00 руб."],
            ["Петрова", "333-33-33", "Мобильный", "120,00 руб.", "3,00 руб.", "100",
             "01.01.2026", "31.01.2026", "420,00 руб."]]
    grid(draw, (12, 70, 988, 540),
         ["Фамилия", "Телефон", "Тип", "Абон. плата", "Ст. мин", "Мин.", "Начало", "Конец", "Всего к оплате"],
         rows, [105, 115, 105, 115, 105, 60, 105, 105, 175], selected=2)
    save(image, "lab2/docs/images/total.png")


def types(view=False):
    image, draw = new_window(780, 500, "Типы телефонов")
    grid(draw, (12, 44, 768, 330), ["Название типа"],
         [["Домашний"], ["Мобильный"], ["Рабочий"]], [756],
         selected=1 if view else -1)
    if view:
        x0 = 12
    for index, text in enumerate(["Добавить", "Изменить", "Удалить"]):
        box = (27 + index * 112, 350, 127 + index * 112, 380)
        button(draw, box, text, view)
    if not view:
        label(draw, 20, 420, "Название типа:")
        field(draw, (135, 415, 520, 445), "Мобильный")
        button(draw, (150, 456, 250, 486), "Применить")
        button(draw, (260, 456, 360, 486), "Отменить")
    save(image, "lab3/docs/images/types-view.png" if view else "lab3/docs/images/types-edit.png")


def delete_dialog():
    image, draw = new_window(820, 420, "Сведения об оплате")
    rows = [["Иванов", "111-11-11", "Мобильный", "250,00 руб."],
            ["Петрова", "333-33-33", "Мобильный", "420,00 руб."]]
    grid(draw, (12, 44, 808, 400), ["Фамилия", "Телефон", "Тип", "Всего к оплате"],
         rows, [210, 190, 190, 206], selected=0)
    box = (150, 120, 690, 290)
    draw.rectangle([box[0] + 5, box[1] + 5, box[2] + 5, box[3] + 5], fill="#B4B4B4")
    draw.rectangle(box, fill="#F0F0F0", outline=FRAME)
    draw.rectangle([box[0], box[1], box[2], box[1] + 26], fill="white", outline=FRAME)
    draw.text((box[0] + 8, box[1] + 5), "Подтверждение удаления", fill=INK, font=font(13))
    draw.line([box[2] - 22, box[1] + 10, box[2] - 12, box[1] + 20], fill=INK)
    draw.line([box[2] - 12, box[1] + 10, box[2] - 22, box[1] + 20], fill=INK)
    draw.text((box[0] + 22, box[1] + 62),
              "Удалить оплату телефона 111-11-11 за 01.01.2026?",
              fill=INK, font=font(14))
    button(draw, (box[0] + 140, 232, box[0] + 240, 264), "Да")
    draw.rectangle([box[0] + 260, 232, box[0] + 360, 264], fill="#E1E1E1", outline="#2F6FB5")
    draw.text((box[0] + 300, 238), "Нет", fill=INK, font=font(13))
    save(image, "lab3/docs/images/confirm.png")


def payment_editor():
    image, draw = new_window(1100, 540, "Сведения об оплате")
    label(draw, 14, 42, "Всего к оплате = абонентская плата + стоимость минуты × количество минут")
    for index, text in enumerate(["Добавить", "Изменить", "Удалить"]):
        button(draw, (14 + index * 110, 66, 112 + index * 110, 96), text, False)
    button(draw, (344, 66, 444, 96), "Применить")
    button(draw, (454, 66, 554, 96), "Отменить")
    x = 14
    y = 112
    x += label(draw, x, y + 4, "Телефон:") + 6
    field(draw, (x, y, x + 240, y + 27), "Иванов Иван — 111-11-11")
    x += 248
    x += label(draw, x, y + 4, "Начало:") + 6
    field(draw, (x, y, x + 120, y + 27), "01.12.2026")
    x += 128
    x += label(draw, x, y + 4, "Конец:") + 6
    field(draw, (x, y, x + 120, y + 27), "31.12.2026")
    x += 128
    x += label(draw, x, y + 4, "Минуты:") + 6
    field(draw, (x, y, x + 80, y + 27), "60")
    draw.rectangle([x, y, x + 80, y + 27], outline="#2F6FB5", width=2)
    rows = [["Иванов", "111-11-11", "Мобильный", "100,00 руб.", "2,50 руб.", "60",
             "01.12.2026", "31.12.2026", "250,00 руб."],
            ["Петрова", "333-33-33", "Мобильный", "120,00 руб.", "3,00 руб.", "100",
             "01.01.2026", "31.01.2026", "420,00 руб."]]
    grid(draw, (12, 154, 1088, 520),
         ["Фамилия", "Телефон", "Тип", "Абон. плата", "Ст. мин", "Мин.", "Начало", "Конец", "Всего к оплате"],
         rows, [115, 125, 110, 120, 105, 60, 115, 115, 200], selected=-1)
    save(image, "lab3/docs/images/payment.png")


def error_dialog():
    image, draw = new_window(1000, 430, "Сведения об оплате")
    rows = [["Иванов", "111-11-11", "Мобильный", "60", "01.01.2026", "31.01.2026", "250,00 руб."]]
    grid(draw, (12, 44, 988, 410),
         ["Фамилия", "Телефон", "Тип", "Мин.", "Начало", "Конец", "Всего к оплате"],
         rows, [135, 150, 140, 80, 150, 150, 166], selected=-1)
    box = (200, 110, 840, 300)
    draw.rectangle([box[0] + 5, box[1] + 5, box[2] + 5, box[3] + 5], fill="#B4B4B4")
    draw.rectangle(box, fill="#F5F5F5", outline=FRAME)
    draw.rectangle([box[0], box[1], box[2], box[1] + 26], fill="white", outline=FRAME)
    draw.text((box[0] + 8, box[1] + 5), "Проверка данных", fill=INK, font=font(13))
    draw.line([box[2] - 22, box[1] + 10, box[2] - 12, box[1] + 20], fill=INK)
    draw.line([box[2] - 12, box[1] + 10, box[2] - 22, box[1] + 20], fill=INK)
    draw.polygon([(box[0] + 26, box[1] + 62), (box[0] + 70, box[1] + 62),
                  (box[0] + 48, box[1] + 26)], fill="#F2C94C", outline="#8A6D1A")
    draw.text((box[0] + 45, box[1] + 40), "!", fill=INK, font=font(16, True))
    draw.text((box[0] + 86, box[1] + 48), "Конец периода не может быть раньше начала.",
              fill=INK, font=font(14))
    button(draw, (box[0] + 520, 232, box[0] + 620, 264), "ОК")
    save(image, "lab3/docs/images/error.png")


if __name__ == "__main__":
    main_window()
    contacts()
    phones()
    payments()
    types(view=True)
    types(view=False)
    delete_dialog()
    payment_editor()
    error_dialog()
