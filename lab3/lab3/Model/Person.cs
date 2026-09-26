namespace lab3.Model
{
    public class Person
    {
        public int IDPeople { get; set; }
        public string Family { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SecName { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public bool Sex { get; set; } 
        public string Notes { get; set; } = string.Empty;
    }
}
    