namespace lab2.Model
{
    // Строка окна "Сведения об оплате" (Задание 4, лаб. 13).
    // Total — вычисляемое поле: Абонплата + Цена_минуты * Минуты.
    public class OplataFull
    {
        public string Family { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SecName { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public decimal AbonentPlata { get; set; }
        public decimal Stoimost_Min { get; set; }
        public DateTime? Date_Start { get; set; }
        public DateTime? Date_End { get; set; }
        public int Kol_Min { get; set; }

        // Вычисляемое поле (аналог summa() из старой лабы 13)
        public decimal Total => AbonentPlata + Stoimost_Min * Kol_Min;
    }
}
