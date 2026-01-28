using System;
using CustomException;

namespace Model
{
    public class Book : Item
    {
        // ✅ Initialize to remove warning
        private string _author = string.Empty;

        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new InvalidItemDataException("Author cannot be null.");
                if (value.Length < 5)
                    throw new InvalidItemDataException("Author name must be at least 5 characters.");
                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Author name must start with a capital letter.");

                _author = value;
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Book] Title: {Title}, Author: {Author}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
