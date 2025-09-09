namespace LibrarySystem
{
    public class TextBook : LibraryItem
    {
        // 私有只读字段
        public string Publisher { get; }

        // 构造函数
        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook) // 调用父类构造函数
        {
            Publisher = publisher;
        }

        // 实现 GetDetails 方法
        public override string GetDetails()
        {
            return $"TextBook: {Title}, Publisher: {Publisher}";
        }
    }
}
