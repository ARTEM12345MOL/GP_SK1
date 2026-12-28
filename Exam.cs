namespace GP_SK1;

public class Exam : IDateAndCopy
{
    public Exam() : this("Без названия", 0, new DateTime(2025, 1, 1))
    {
    }

    public Exam(string subject, int grade, DateTime examDate)
    {
        Subject = subject;
        Grade = grade;
        ExamDate = examDate;
    }

    public string Subject { get; set; }

    public int Grade { get; set; }

    public DateTime ExamDate { get; set; }

    public override string ToString() =>
        $"{Subject}, оценка — {Grade}, дата экзамена — {ExamDate:dd.MM.yyyy}";

    public DateTime Date
    {
        get => ExamDate;
        set => ExamDate = value;
    }

    public virtual object DeepCopy()
    {
        return new Exam(Subject, Grade, ExamDate);
    }
}
