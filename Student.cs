namespace GP_SK1;

public class Student
{
    private Person _person;
    private Education _education;
    private int _groupNumber;
    private Exam[] _exams;

    public Student() : this(new Person(), Education.Specialist, 101)
    {
    }

    public Student(Person person, Education education, int groupNumber)
    {
        if (person == null)
        {
            throw new ArgumentNullException(nameof(person));
        }

        _person = person;
        _education = education;
        _groupNumber = groupNumber;
        _exams = new Exam[0];
    }

    public Person Person
    {
        get { return _person; }
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            _person = value;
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
        set { _groupNumber = value; }
    }

    public Exam[] Exams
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
            if (_exams.Length == 0)
            {
                return 0;
            }

            long sum = 0;
            foreach (Exam exam in _exams)
            {
                sum += exam.Grade;
            }

            return (double)sum / _exams.Length;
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

        if (exams.Length == 0)
        {
            return;
        }

        Exam[] allExams = new Exam[_exams.Length + exams.Length];
        Array.Copy(_exams, allExams, _exams.Length);
        Array.Copy(exams, 0, allExams, _exams.Length, exams.Length);
        _exams = allExams;
    }

    public override string ToString()
    {
        string text = FormatDetails() + Environment.NewLine + "Экзамены";
        if (_exams.Length == 0)
        {
            return text + Environment.NewLine + "Список пуст.";
        }

        string[] examLines = new string[_exams.Length];
        for (int i = 0; i < _exams.Length; i++)
        {
            examLines[i] = _exams[i].ToString();
        }

        return text + Environment.NewLine + string.Join(Environment.NewLine, examLines);
    }

    public virtual string ToShortString()
    {
        return FormatDetails() + Environment.NewLine + $"Средний балл - {AverageGrade:F2}";
    }

    private string FormatDetails()
    {
        return $"Студент - {_person}{Environment.NewLine}" +
               $"Форма обучения - {_education}{Environment.NewLine}" +
               $"Номер группы - {_groupNumber}";
    }
}
