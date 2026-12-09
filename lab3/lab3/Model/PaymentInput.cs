namespace lab3.Model;

public static class PaymentInput
{
    public static string? Error(int? phoneId, DateTime? start, DateTime? end, string minutes)
    {
        if (phoneId is null) return "Выберите телефон.";
        if (start is null || end is null) return "Укажите обе даты периода.";
        if (end < start) return "Конец периода не может быть раньше начала.";
        if (!int.TryParse(minutes, out var count) || count < 0)
            return "Минуты должны быть целым неотрицательным числом.";
        return null;
    }
}
