namespace productTry.Model;

public class Student
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public override string ToString()
    {
        return base.ToString();
    }
}