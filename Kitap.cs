namespace LibraryManagementSystem.Models
{
    
    public class Book
    {
       
        private int _id;
        private string _title = "";
        private string _author = "";
        private string _category = "";
        private int _stock;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kitap başlığı boş olamaz.");
                _title = value;
            }
        }

        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Yazar adı boş olamaz.");
                _author = value;
            }
        }

        public string Category
        {
            get { return _category; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kategori boş olamaz.");
                _category = value;
            }
        }

        public int Stock
        {
            get { return _stock; }
            set
            {
                
                if (value < 0)
                    throw new ArgumentException("Stok miktarı negatif olamaz.");
                _stock = value;
            }
        }

       
        public Book(int id, string title, string author, string category, int stock)
        {
            Id = id;
            Title = title;
            Author = author;
            Category = category;
            Stock = stock;
        }

      
        public Book() { }

        public override string ToString()
        {
            return $"[{Id,3}] {Title,-30} | {Author,-20} | {Category,-12} | Stok: {Stock}";
        }
    }
}

