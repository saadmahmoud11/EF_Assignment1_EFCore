namespace EF_Assignment1_EFCore.Entities;

public class Course
{
    public int ID { get; set; }
    public double Duration { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Top_ID { get; set; }
    public int Credits { get; set; }
}
