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
}
