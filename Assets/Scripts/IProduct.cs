public interface IProduct
{
    public string Question { get; set; }
    public string Answer { get; set; }
    public string[] Distractors { get; set; }

    public void Initialize();
}
