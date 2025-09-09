using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Member
    {
        // 私有只读字段
        public string Name { get; }

        // 私有列表
        private List<LibraryItem> borrowedItems;

        // 构造函数
        public Member(string name)
        {
            Name = name;
            borrowedItems = new List<LibraryItem>();
        }

        // 借书方法
        public void BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                Console.WriteLine($"{Name}: You cannot borrow more than 3 items.");
            }
            else
            {
                borrowedItems.Add(item);
                Console.WriteLine($"{Name} borrowed: {item.Title}");
            }
        }

        // 还书方法
        public void ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                Console.WriteLine($"{Name} returned: {item.Title}");
            }
            else
            {
                Console.WriteLine($"{Name}: The item was not in the borrowed list.");
            }
        }

        // 获取已借书籍
        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }
}
