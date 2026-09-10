namespace lab1.Model
{
    public class Telephone
    {
        public int IDTel { get; set; }
        public int IDPeople { get; set; } 
        public string Number { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public int IDType { get; set; } 
        public decimal AbonentPlata { get; set; }
        public decimal Stoimost_Min { get; set; }
    }
}
