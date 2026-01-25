using System;
using System.Collections.Generic;
using Model;
using CustomException;

namespace Service
{
    public class LibraryService
    {
        private List<Item> _items = new List<Item>();

        public void AddItem(Item item)
        {
            foreach (var existingItem in _items)
            {
                if (existingItem.Title == item.Title &&
                    existingItem.Publisher == item.Publisher &&
                    existingItem.PublicationYear == item.PublicationYear)
                {
                    throw new DuplicateEntryException("Item already exists in the library.");
                }
            }

            _items.Add(item);
            Console.WriteLine("Item added successfully.");
        }

        public void DisplayAllItems()
        {
            foreach (var item in _items)
            {
                item.DisplayInfo();
            }
        }
    }
}
