namespace LibrarySystem
{
    public class Novel : LibraryItem
    {
        // 私有只读字段
        public string Author { get; }

        // 构造函数
        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novel) // 调用父类构造函数
        {
            Author = author;
        }

        // 实现 GetDetails 方法
        public override string GetDetails()
        {
            return $"Novel: {Title}, Author: {Author}";
        }
    }
}
