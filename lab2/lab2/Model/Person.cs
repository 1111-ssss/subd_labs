namespace lab2.Model
{
    public class Person
    {
        public const string DefaultNotes = "Сотрудник организации";
        public int IDPeople { get; set; }
        public string Family { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SecName { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; }
        public bool Sex { get; set; } 
        public string Notes { get; set; } = DefaultNotes;
    }
}
    
