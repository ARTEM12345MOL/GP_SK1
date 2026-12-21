namespace GP_SK1;

public class Person
{
    private string _firstName;
    private string _lastName;
    private DateTime _birthDate;

    public Person() : this("Иван", "Иванов", new DateTime(2005, 1, 1))
    {
    }

    public Person(string firstName, string lastName, DateTime birthDate)
    {
        _firstName = firstName;
        _lastName = lastName;
        _birthDate = birthDate;
    }

    public string FirstName
    {
        get => _firstName;
        set => _firstName = value;
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = value;
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set => _birthDate = value;
    }

    public int BirthYear
    {
        get => _birthDate.Year;
        set
        {
            if (value < 1 || value > 9999)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            _birthDate = _birthDate.AddYears(value - _birthDate.Year);
        }
    }

    public override string ToString() =>
        $"{_firstName} {_lastName}, дата рождения — {_birthDate:dd.MM.yyyy}";

    public virtual string ToShortString() => $"{_firstName} {_lastName}";
}
