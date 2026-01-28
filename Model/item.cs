using System;
using CustomException;

namespace Model
{
    public abstract class Item
    {
        // ✅ Initialize private fields to remove warnings
        private string _title = string.Empty;
        private string _publisher = string.Empty;
        private int _publicationYear; // ints default to 0

        // Public properties with validation
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new InvalidItemDataException("Title cannot be null.");
                if (value.Length < 5)
                    throw new InvalidItemDataException("Title must be at least 5 characters long.");
                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Title must start with a capital letter.");

                _title = value;
            }
        }

        public string Publisher
        {
            get { return _publisher; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new InvalidItemDataException("Publisher cannot be null.");
                if (value.Length < 6)
                    throw new InvalidItemDataException("Publisher must be at least 6 characters long.");
                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Publisher must start with a capital letter.");

                _publisher = value;
            }
        }

        public int PublicationYear
        {
            get { return _publicationYear; }
            set
            {
                if (value.ToString().Length != 4)
                    throw new InvalidItemDataException("Publication Year must be 4 digits.");

                _publicationYear = value;
            }
        }

        // Polymorphic method
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
