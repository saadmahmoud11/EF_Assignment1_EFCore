namespace EF_Assignment1_EFCore.Entities;

public class Student
{
    public int ID { get; set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string Address { get; set; }
    public int Age { get; set; }
    public int Dep_Id { get; set; }
    public string Email { get; set; }
}
