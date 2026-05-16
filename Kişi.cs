namespace LibraryManagementSystem.Models
{
    
    public class Person
    {
        
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public Person(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public Person() { }

        public virtual void DisplayMenu()
        {
            Console.WriteLine("Menü yükleniyor...");
        }
    }
}