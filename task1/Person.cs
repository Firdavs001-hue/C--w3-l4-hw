namespace task1;

public abstract class Person
{
    public string Name{get; set;}

    public Person(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return $"Имя: {Name}";
    }

}
