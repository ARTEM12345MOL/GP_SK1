namespace GP_SK1;

public class Person : IDateAndCopy
{
    protected string _firstName;
    protected string _lastName;
    protected DateTime _birthDate;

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

    public DateTime Date
    {
        get => BirthDate;
        set => BirthDate = value;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Person person || GetType() != person.GetType())
            return false;

        return _firstName == person._firstName
            && _lastName == person._lastName
            && _birthDate == person._birthDate;
    }

    public static bool operator ==(Person? p1, Person? p2)
    {
        return object.Equals(p1, p2);
    }

    public static bool operator !=(Person? p1, Person? p2)
    {
        return !(p1 == p2);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_firstName, _lastName, _birthDate);
    }

    public virtual object DeepCopy()
    {
        return new Person(_firstName, _lastName, _birthDate);
    }
}
