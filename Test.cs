namespace GP_SK1;

public class Test
{
    public Test() : this("Без названия", false)
    {
    }

    public Test(string subject, bool isPassed)
    {
        Subject = subject;
        IsPassed = isPassed;
    }

    public string Subject { get; set; }
    public bool IsPassed { get; set; }

    public override string ToString()
    {
        return $"{Subject}, зачет - {(IsPassed ? "сдан" : "не сдан")}";
    }
}
