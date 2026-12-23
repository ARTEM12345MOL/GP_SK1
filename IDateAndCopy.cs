namespace GP_SK1;

public interface IDateAndCopy
{
    object DeepCopy();
    DateTime Date { get; set; }
}
