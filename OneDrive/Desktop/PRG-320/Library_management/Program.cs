using System;
using Model;
using Service;
using CustomException;

class Program
{
    static void Main()
    {
        LibraryService library = new LibraryService();

        try
        {
            Book book = new Book
            {
                Title = "The Great Gatsby",
                Author = "Fitzgerald",
                Publisher = "Penguin",
                PublicationYear = 1925
            };

            Magazine magazine = new Magazine
            {
                Title = "Time Weekly",
                IssueNumber = 45,
                Publisher = "TimeInc",
                PublicationYear = 2022
            };

            library.AddItem(book);
            library.AddItem(magazine);

            Console.WriteLine("\nLibrary Items:");
            library.DisplayAllItems();
        }
        catch (InvalidItemDataException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
        catch (DuplicateEntryException ex)
        {
            Console.WriteLine("Duplicate Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("\nProgram execution completed.");
        }
    }
}
