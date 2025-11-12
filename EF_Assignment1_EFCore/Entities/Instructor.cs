namespace EF_Assignment1_EFCore.Entities;

public class Instructor
{
    public int ID { get; set; }
    public string Name { get; set; }
    public decimal Bonus { get; set; }
    public decimal Salary { get; set; }
    public string Address { get; set; }
    public double HourRate { get; set; }
    public int Dept_ID { get; set; }
}
