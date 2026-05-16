namespace LibraryManagementSystem.Models
{
    
    public class BorrowRecord
    {
        public int BookId { get; set; }

        
        public string StudentName { get; set; } = "";

       
        public DateTime BorrowDate { get; set; }

        
        public DateTime? ReturnDate { get; set; }

        
        public BorrowRecord(int bookId, string studentName, DateTime borrowDate)
        {
            BookId = bookId;
            StudentName = studentName;
            BorrowDate = borrowDate;
            ReturnDate = null; 
        }

        
        public BorrowRecord() { }

        
        public override string ToString()
        {
            string returnInfo = ReturnDate.HasValue
                ? ReturnDate.Value.ToShortDateString()
                : "Henüz iade edilmedi";

            return $"Kitap ID: {BookId} | Öğrenci: {StudentName,-15} | " +
                   $"Alış: {BorrowDate.ToShortDateString()} | İade: {returnInfo}";
        }
    }
}