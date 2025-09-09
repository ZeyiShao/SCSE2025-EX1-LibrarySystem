namespace LibrarySystem
{
    // 定义 ItemType 枚举
    public enum ItemType
    {
        Novel,
        Magazine,
        TextBook
    }

    // 基类 LibraryItem
    public abstract class LibraryItem
    {
        // 只读属性
        public int Id { get; }
        public string Title { get; }
        public ItemType Type { get; }

        // 构造函数
        public LibraryItem(int id, string title, ItemType type)
        {
            Id = id;
            Title = title;
            Type = type;
        }

        // 抽象方法（子类必须实现）
        public abstract string GetDetails();
    }
}
