namespace LibrarySystem
{
    public class Magazine : LibraryItem
    {
        // 私有只读字段
        public int IssueNumber { get; }

        // 构造函数
        public Magazine(int id, string title, int issueNumber)
            : base(id, title, ItemType.Magazine) // 调用父类构造函数
        {
            IssueNumber = issueNumber;
        }

        // 实现 GetDetails 方法
        public override string GetDetails()
        {
            return $"Magazine: {Title}, Issue Number: {IssueNumber}";
        }
    }
}
