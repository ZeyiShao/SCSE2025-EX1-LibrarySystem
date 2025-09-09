namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Library System ===");

            // 1. 创建 LibraryManager
            LibraryManager library = new LibraryManager();

            // 2. 添加书籍
            library.AddItem(new Novel(1, "Pride and Prejudice", "Jane Austen"));
            library.AddItem(new Magazine(2, "National Geographic", 202));
            library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));

            // 3. 创建并注册成员
            Member alice = new Member("Alice");
            Member bob = new Member("Bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            // 4. 显示目录
            library.ShowCatalog();

            // 5. Alice 借 ID=1,2,3 的书
            var item1 = library.FindItemById(1);
            if (item1 != null) alice.BorrowItem(item1);

            var item2 = library.FindItemById(2);
            if (item2 != null) alice.BorrowItem(item2);

            var item3 = library.FindItemById(3);
            if (item3 != null) alice.BorrowItem(item3);

            // 6. 再添加一本新小说，并让 Alice 借（应该提示超出限制）
            library.AddItem(new Novel(4, "1984", "George Orwell"));
            var item4 = library.FindItemById(4);
            if (item4 != null) alice.BorrowItem(item4);

            // 打印 Alice 的借书列表
            Console.WriteLine("\nAlice's borrowed items:");
            foreach (var b in alice.GetBorrowedItems())
            {
                Console.WriteLine(b.GetDetails());
            }
        }
    }
}
