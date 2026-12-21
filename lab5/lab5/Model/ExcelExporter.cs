using ClosedXML.Excel;

namespace lab5.Model
{
    // Экспорт выбранных оплат в Excel. «Всего к оплате» и итог записываются формулами.
    public static class ExcelExporter
    {
        public static void Export(string path, IReadOnlyList<OplataFull> rows)
        {
            if (rows.Count == 0)
                throw new InvalidOperationException("Нет данных для экспорта. Измените фильтр или добавьте записи.");

            using var book = new XLWorkbook();
            var sheet = book.Worksheets.Add("Оплаты");

            string[] headers =
            {
                "№", "Фамилия", "Телефон", "Тип", "Абон. плата",
                "Ст. минуты", "Минуты", "Начало", "Конец", "Всего к оплате"
            };
            for (int c = 0; c < headers.Length; c++)
                sheet.Cell(1, c + 1).Value = headers[c];

            var header = sheet.Range(1, 1, 1, headers.Length);
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor = XLColor.Green;
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                int r = i + 2;
                sheet.Cell(r, 1).Value = i + 1;
                sheet.Cell(r, 2).Value = row.Family;
                sheet.Cell(r, 3).Value = row.Number;
                sheet.Cell(r, 4).Value = row.TypeName;
                sheet.Cell(r, 5).Value = row.AbonentPlata;
                sheet.Cell(r, 6).Value = row.Stoimost_Min;
                sheet.Cell(r, 7).Value = row.Kol_Min;
                if (row.Date_Start is DateTime start) sheet.Cell(r, 8).Value = start;
                if (row.Date_End is DateTime end) sheet.Cell(r, 9).Value = end;
                sheet.Cell(r, 10).FormulaA1 = $"E{r}+F{r}*G{r}";
            }

            int last = rows.Count + 1;
            int totalRow = last + 1;

            sheet.Range(2, 5, last, 6).Style.NumberFormat.Format = "#,##0.00";
            sheet.Range(2, 10, last, 10).Style.NumberFormat.Format = "#,##0.00";
            sheet.Range(2, 8, last, 9).Style.NumberFormat.Format = "dd.MM.yyyy";
            sheet.Range(1, 1, last, 10).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            sheet.Range(1, 1, last, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            sheet.Cell(totalRow, 1).Value = "Итого";
            sheet.Range(totalRow, 1, totalRow, 9).Merge();
            sheet.Cell(totalRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            sheet.Cell(totalRow, 10).FormulaA1 = $"SUM(J2:J{last})";
            sheet.Range(totalRow, 1, totalRow, 10).Style.Font.Bold = true;
            sheet.Range(totalRow, 1, totalRow, 10).Style.Fill.BackgroundColor = XLColor.LightGray;
            sheet.Range(totalRow, 1, totalRow, 10).Style.NumberFormat.Format = "#,##0.00";
            sheet.Range(totalRow, 1, totalRow, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            sheet.Range(1, 1, last, 10).SetAutoFilter();
            sheet.SheetView.FreezeRows(1);
            sheet.Columns().AdjustToContents();
            sheet.Column(2).Width = Math.Max(sheet.Column(2).Width, 16);
            sheet.Column(4).Width = Math.Max(sheet.Column(4).Width, 14);

            book.SaveAs(path);
        }
    }
}
