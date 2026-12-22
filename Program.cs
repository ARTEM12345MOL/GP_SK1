using System.Text;

namespace GP_SK1;

internal static class Program
{
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var student = new Student();
        Console.WriteLine("Студент по умолчанию");
        Console.WriteLine(student.ToShortString());
        Console.WriteLine();

        Console.WriteLine("Проверка формы обучения");
        foreach (Education education in Enum.GetValues<Education>())
        {
            Console.WriteLine($"{education} — {student[education]}");
        }

        student.Person = new Person("Алексей", "Соколов", new DateTime(2006, 4, 12));
        student.Education = Education.Bachelor;
        student.GroupNumber = 204;
        student.Exams =
        [
            new Exam("Математика", 9, new DateTime(2026, 1, 15)),
            new Exam("Программирование", 10, new DateTime(2026, 1, 20))
        ];

        Console.WriteLine();
        Console.WriteLine("Студент после изменения свойств");
        Console.WriteLine(student.ToString());

        student.AddExams(
            new Exam("Информатика", 8, new DateTime(2026, 1, 24)),
            new Exam("Английский язык", 9, new DateTime(2026, 1, 27)));

        Console.WriteLine();
        Console.WriteLine("Студент после добавления экзаменов");
        Console.WriteLine(student.ToString());
        Console.WriteLine();

        return 0;
    }
}
