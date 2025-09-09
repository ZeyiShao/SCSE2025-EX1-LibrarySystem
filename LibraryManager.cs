using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class LibraryManager
    {
        // 私有字段
        private List<LibraryItem> catalog;
        private List<Member> members;

        // 构造函数
        public LibraryManager()
        {
            catalog = new List<LibraryItem>();
            members = new List<Member>();
        }

        // 添加图书
        public void AddItem(LibraryItem item)
        {
            catalog.Add(item);
            Console.WriteLine($"Added to catalog: {item.Title}");
        }

        // 注册成员
        public void RegisterMember(Member member)
        {
            members.Add(member);
            Console.WriteLine($"Registered member: {member.Name}");
        }

        // 显示目录
        public void ShowCatalog()
        {
            Console.WriteLine("\n=== Catalog ===");
            foreach (var item in catalog)
            {
                Console.WriteLine(item.GetDetails());
            }
            Console.WriteLine("================\n");
        }

        // 按 ID 查找书籍
        public LibraryItem? FindItemById(int id)
        {
            return catalog.Find(i => i.Id == id);
        }

        // 按名字查找成员
        public Member? FindMemberByName(string name)
        {
            return members.Find(m => m.Name == name);
        }
    }
}
