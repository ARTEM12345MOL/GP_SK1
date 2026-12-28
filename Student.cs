using System.Collections;

namespace GP_SK1;

public class Student : Person
{
    private Education _education;
    private int _groupNumber;
    private ArrayList _tests;
    private ArrayList _exams;

    public Student() : this(new Person(), Education.Specialist, 491)
    {
    }

    public Student(Person person, Education education, int groupNumber)
    {
        Person = person;
        _education = education;
        GroupNumber = groupNumber;
        _tests = new ArrayList();
        _exams = new ArrayList();
    }

    public Person Person
    {
        get { return new Person(_firstName, _lastName, _birthDate); }
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            _firstName = value.FirstName;
            _lastName = value.LastName;
            _birthDate = value.BirthDate;
        }
    }

    public Education Education
    {
        get { return _education; }
        set { _education = value; }
    }

    public int GroupNumber
    {
        get { return _groupNumber; }
        set
        {
            if (value <= 100 || value > 599)
            {
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Номер группы должен быть от 101 до 599.");
            }

            _groupNumber = value;
        }
    }

    public ArrayList Tests
    {
        get { return _tests; }
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            _tests = value;
        }
    }

    public ArrayList Exams
    {
        get { return _exams; }
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            _exams = value;
        }
    }

    public double AverageGrade
    {
        get
        {
            if (_exams.Count == 0)
            {
                return 0;
            }

            long sum = 0;
            foreach (Exam exam in _exams)
            {
                sum += exam.Grade;
            }

            return (double)sum / _exams.Count;
        }
    }

    public bool this[Education education]
    {
        get { return _education == education; }
    }

    public void AddExams(params Exam[] exams)
    {
        if (exams == null)
        {
            throw new ArgumentNullException(nameof(exams));
        }

        _exams.AddRange(exams);
    }

    public void AddTests(params Test[] tests)
    {
        if (tests == null)
        {
            throw new ArgumentNullException(nameof(tests));
        }

        _tests.AddRange(tests);
    }

    public override string ToString()
    {
        string text = FormatDetails() + Environment.NewLine + "Зачеты:";
        if (_tests.Count == 0)
        {
            text += Environment.NewLine + "Список пуст.";
        }
        else
        {
            foreach (Test test in _tests)
            {
                text += Environment.NewLine + test;
            }
        }

        text += Environment.NewLine + "Экзамены:";
        if (_exams.Count == 0)
        {
            text += Environment.NewLine + "Список пуст.";
        }
        else
        {
            foreach (Exam exam in _exams)
            {
                text += Environment.NewLine + exam;
            }
        }

        return text;
    }

    public override string ToShortString()
    {
        return FormatDetails() + Environment.NewLine + $"Средний балл - {AverageGrade:F2}";
    }

    public override object DeepCopy()
    {
        Student copy = new Student(Person, _education, _groupNumber);

        foreach (Exam exam in _exams)
            copy._exams.Add((Exam)exam.DeepCopy());

        foreach (Test test in _tests)
            copy._tests.Add(new Test(test.Subject, test.IsPassed));

        return copy;
    }

    private string FormatDetails()
    {
        return $"Студент - {base.ToString()}{Environment.NewLine}" +
               $"Форма обучения - {_education}{Environment.NewLine}" +
               $"Номер группы - {_groupNumber}";
    }
}
