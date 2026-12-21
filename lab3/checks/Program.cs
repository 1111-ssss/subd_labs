using lab3.Model;
using Microsoft.EntityFrameworkCore;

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
Environment.SetEnvironmentVariable("ConnectionString", "Server=localhost;Database=lab3;Integrated Security=True;TrustServerCertificate=True");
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
