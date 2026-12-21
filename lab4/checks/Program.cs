using lab4.Model;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

foreach (var (fee, price, minutes, expected) in new[]
{
    (100m, 2.5m, 60, 250m), (50m, 1m, 30, 80m),
    (120m, 3m, 100, 420m), (100m, 2.5m, 0, 100m), (0m, 0.1m, 3, 0.3m)
})
{
    var row = new OplataFull { AbonentPlata = fee, Stoimost_Min = price, Kol_Min = minutes };
    Check(row.Total == expected, "Неверный итог оплаты");
}
Check(new Person().Notes == Person.DefaultNotes, "Нет значения по умолчанию");
Check(new Person().Birthday == null, "Пустая дата должна быть null");
Environment.SetEnvironmentVariable("ConnectionString", "Server=localhost;Database=lab4;Integrated Security=True;TrustServerCertificate=True");
using var db = new PhoneBookContext();
var person = db.Model.FindEntityType(typeof(Person))!;
Check(person.GetTableName() == "People", "Неверная таблица People");
Check((string?)person.FindProperty(nameof(Person.Notes))!.GetDefaultValue() == Person.DefaultNotes, "Неверный DEFAULT EF");
Check(db.Model.FindEntityType(typeof(Telephone))!.FindProperty("TypeName") == null, "TypeName не должен сохраняться в Tel");
var details = db.Model.FindEntityType(typeof(OplataFull))!;
Check(details.FindPrimaryKey() == null && details.GetViewName() == "View_Oplata_Full", "Неверная модель представления");
Check(details.FindProperty("Total") == null, "Total не должен храниться в БД");
Check(details.FindProperty(nameof(OplataFull.Sex)) != null && details.FindProperty(nameof(OplataFull.IDType)) != null,
    "Для фильтров нужны поля Sex и IDType");
Check(db.PaymentDetails.Where(o => o.IDType == 1 && o.Sex).ToQueryString().Contains("View_Oplata_Full"),
    "Фильтрация по полу и типу не переводится в SQL");
Check(db.PaymentDetails.OrderBy(o => o.Family).ToQueryString().Contains("View_Oplata_Full"), "Запрос представления не переводится в SQL");
var lookup = from phone in db.Phones
             join type in db.Types on phone.IDType equals type.IDType
             where phone.IDPeople == 1
             select new { phone.Number, type.TypeTelName };
Check(lookup.ToQueryString().Contains("INNER JOIN"), "Подстановка не переводится в JOIN");
Console.WriteLine("OK: 5 расчётов, значение по умолчанию, nullable-дата, модель EF Core, фильтрация Sex/IDType и перевод LINQ в SQL. Подключение к серверу не выполнялось.");

// Экспорт в Excel выполняется без окна и без базы: две строки в памяти -> файл -> чтение обратно.
var sampleRows = new List<OplataFull>
{
    new OplataFull { Family = "Иванов", Number = "111-11-11", TypeName = "Мобильный",
        AbonentPlata = 100m, Stoimost_Min = 2.5m, Kol_Min = 60,
        Date_Start = new DateTime(2024, 1, 1), Date_End = new DateTime(2024, 1, 31) },
    new OplataFull { Family = "Петрова", Number = "333-33-33", TypeName = "Мобильный",
        AbonentPlata = 120m, Stoimost_Min = 3m, Kol_Min = 100,
        Date_Start = new DateTime(2024, 1, 1), Date_End = new DateTime(2024, 1, 31) }
};
var emptyPath = Path.Combine(Path.GetTempPath(), "lab4_checks_empty_" + Guid.NewGuid().ToString("N") + ".xlsx");
bool emptyThrew = false;
try { ExcelExporter.Export(emptyPath, new List<OplataFull>()); }
catch (InvalidOperationException) { emptyThrew = true; }
Check(emptyThrew, "Пустой список должен запрещать экспорт");
if (File.Exists(emptyPath)) File.Delete(emptyPath);

var xlsxPath = Path.Combine(Path.GetTempPath(), "lab4_checks_" + Guid.NewGuid().ToString("N") + ".xlsx");
ExcelExporter.Export(xlsxPath, sampleRows);
using (var book = new XLWorkbook(xlsxPath))
{
    var sheet = book.Worksheet("Оплаты");
    Check(sheet != null, "Нет листа Оплаты");
    Check(sheet!.Cell(1, 1).GetString() == "№", "Неверная шапка Excel");
    Check(sheet.Cell(1, 10).GetString() == "Всего к оплате", "Нет столбца Всего к оплате");
    Check(sheet.Cell(2, 2).GetString() == "Иванов", "Неверная фамилия в Excel");
    Check(sheet.Cell(2, 5).GetValue<decimal>() == 100m, "Неверная абонплата в Excel");
    var formula = sheet.Cell(2, 10).FormulaA1 ?? "";
    Check(formula.Replace("=", "").Contains("E2+F2*G2"), "В столбце Всего к оплате должна быть формула E2+F2*G2, а не число: " + formula);
    var formula3 = sheet.Cell(3, 10).FormulaA1 ?? "";
    Check(formula3.Replace("=", "").Contains("E3+F3*G3"), "В строке 3 должна быть формула E3+F3*G3: " + formula3);
    var totalFormula = sheet.Cell(4, 10).FormulaA1 ?? "";
    Check(totalFormula.Replace("=", "").Contains("SUM(J2:J3)"), "Итог должен быть формулой SUM(J2:J3): " + totalFormula);
    Check(sheet.Cell(4, 1).GetString() == "Итого", "Нет итоговой строки");
}
File.Delete(xlsxPath);
Console.WriteLine("OK: экспорт в Excel создаёт формулы Всего к оплате (=E+F*G) и итог SUM, пустой список запрещён.");
