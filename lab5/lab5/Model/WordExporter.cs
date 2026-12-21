using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;
using System.IO;
using System.Linq;

namespace lab5.Model
{
    // Экспорт по готовому шаблону: таблица шаблона заполняется в копии файла.
    public static class WordExporter
    {
        private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

        public static void Export(string templatePath, string outputPath, IReadOnlyList<OplataFull> rows)
        {
            if (rows.Count == 0)
                throw new InvalidOperationException("Нет данных для экспорта. Измените фильтр или добавьте записи.");
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Шаблон не найден.", templatePath);
            if (Path.GetFullPath(templatePath) == Path.GetFullPath(outputPath))
                throw new InvalidOperationException("Новый файл должен отличаться от шаблона: шаблон не перезаписывается.");

            File.Copy(templatePath, outputPath, overwrite: true);

            using var doc = WordprocessingDocument.Open(outputPath, true);
            var body = doc.MainDocumentPart?.Document?.Body
                ?? throw new InvalidOperationException("В шаблоне нет основного документа Word.");

            ReplaceTokens(body, rows.Count);

            var table = body.Descendants<Table>().FirstOrDefault()
                ?? throw new InvalidOperationException("В шаблоне нет таблицы. Добавьте таблицу с шапкой в файл-шаблон.");
            var tableRows = table.Elements<TableRow>().ToList();
            if (tableRows.Count == 0)
                throw new InvalidOperationException("В таблице шаблона нет строки с шапкой.");

            int headerCells = tableRows[0].Elements<TableCell>().Count();
            if (headerCells < 10)
                throw new InvalidOperationException($"В шаблоне нужно не меньше 10 столбцов таблицы, найдено: {headerCells}.");

            var prototype = tableRows.Count > 1
                ? (TableRow)tableRows[1].CloneNode(true)
                : (TableRow)tableRows[0].CloneNode(true);

            foreach (var oldRow in tableRows.Skip(1).ToList())
                oldRow.Remove();

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var newRow = (TableRow)prototype.CloneNode(true);
                string[] values =
                {
                    (i + 1).ToString(Ru),
                    row.Family,
                    row.Number,
                    row.TypeName,
                    row.AbonentPlata.ToString("0.00", Ru),
                    row.Stoimost_Min.ToString("0.00", Ru),
                    row.Kol_Min.ToString(Ru),
                    row.Date_Start?.ToString("dd.MM.yyyy", Ru) ?? string.Empty,
                    row.Date_End?.ToString("dd.MM.yyyy", Ru) ?? string.Empty,
                    row.Total.ToString("0.00", Ru)
                };
                var cells = newRow.Elements<TableCell>().ToList();
                for (int c = 0; c < cells.Count; c++)
                    SetCellText(cells[c], c < values.Length ? values[c] : string.Empty);
                table.Append(newRow);
            }
        }

        private static void ReplaceTokens(Body body, int count)
        {
            var replacements = new Dictionary<string, string>
            {
                { "{{Дата}}", DateTime.Today.ToString("dd.MM.yyyy", Ru) },
                { "{{Количество}}", count.ToString(Ru) }
            };
            foreach (var text in body.Descendants<Text>())
            {
                var value = text.Text;
                if (string.IsNullOrEmpty(value)) continue;
                foreach (var pair in replacements)
                    value = value.Replace(pair.Key, pair.Value);
                text.Text = value;
            }
        }

        private static void SetCellText(TableCell cell, string value)
        {
            var paragraphs = cell.Elements<Paragraph>().ToList();
            var paragraph = paragraphs.FirstOrDefault() ?? cell.AppendChild(new Paragraph());
            foreach (var extra in paragraphs.Skip(1))
                extra.Remove();

            var runProperties = paragraph.GetFirstChild<Run>()?.GetFirstChild<RunProperties>();
            foreach (var run in paragraph.Elements<Run>().ToList())
                run.Remove();

            var newRun = new Run();
            if (runProperties != null)
                newRun.PrependChild((RunProperties)runProperties.CloneNode(true));
            newRun.Append(new Text(value) { Space = SpaceProcessingModeValues.Preserve });
            paragraph.Append(newRun);
        }
    }
}
