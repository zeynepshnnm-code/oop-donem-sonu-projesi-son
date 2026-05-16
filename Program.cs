
using LibraryManagementSystem.Models;
using LibraryManagementSystem;


LibraryManager manager = new LibraryManager();


Librarian librarian = new Librarian(1, "yönetici");
Student student = new Student(2, "öğrenci");

bool running = true;

while (running)
{
    ShowMainMenu();

    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            
            RunLibrarianMenu(librarian, manager);
            break;

        case "2":
            
            RunStudentMenu(student, manager);
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("HATA: Geçersiz seçenek. Lütfen tekrar deneyin.");
            break;
    }
}


manager.SaveData();
Console.WriteLine("\nProgram kapatıldı. Görüşmek üzere!");


void ShowMainMenu()
{
    Console.WriteLine();
    Console.WriteLine("╔════════════════════════════════╗");
    Console.WriteLine("║   KÜTÜPHANE YÖNETİM SİSTEMİ    ║");
    Console.WriteLine("╠════════════════════════════════╣");
    Console.WriteLine("║  1. Kütüphaneci Girişi         ║");
    Console.WriteLine("║  2. Öğrenci Girişi             ║");
    Console.WriteLine("║  0. Çıkış                      ║");
    Console.WriteLine("╚════════════════════════════════╝");
    Console.Write("Seçiminiz: ");
}



void RunLibrarianMenu(Librarian librarian, LibraryManager manager)
{
    bool inMenu = true;

    while (inMenu)
    {
        Console.WriteLine();

        
        librarian.DisplayMenu();

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                manager.AddBook();
                break;

            case "2":
                manager.DeleteBook();
                break;

            case "3":
                manager.UpdateBook();
                break;

            case "4":
                manager.ListBooks();
                break;

            case "0":
                inMenu = false;
                break;

            default:
                Console.WriteLine("HATA: Geçersiz seçenek.");
                break;
        }

        if (inMenu && choice != "0")
        {
            Console.WriteLine("\nDevam etmek için Enter'a basın...");
            Console.ReadLine();
        }
    }
}


void RunStudentMenu(Student student, LibraryManager manager)
{
    bool inMenu = true;

    while (inMenu)
    {
        Console.WriteLine();

        
        student.DisplayMenu();

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                manager.ListBooks();
                break;

            case "2":
                manager.SearchBook();
                break;

            case "3":
                
                manager.BorrowBook(student.Name);
                break;

            case "4":
                manager.ReturnBook(student.Name);
                break;

            case "0":
                inMenu = false;
                break;

            default:
                Console.WriteLine("HATA: Geçersiz seçenek.");
                break;
        }

        if (inMenu && choice != "0")
        {
            Console.WriteLine("\nDevam etmek için Enter'a basın...");
            Console.ReadLine();
        }
    }
}
