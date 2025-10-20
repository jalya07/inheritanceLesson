namespace inheritance.Lesson;
using Message
class Program
{
    static void Main(string[] args)
    {
        //Console.WriteLine("Hello, World!");
        A person = new A();
        A.Info("jalya","hesenli",18);
        A.PersonalInfo(9942896446);//private
        Message message=new Message();
        Console.WriteLine(123);
        

    }
}
public class A
{
    public int name;
    public int surname;
    private int age;

    public static void Info(string name,string  surname,int age)
    {
        Console.WriteLine($"Name - {name}, Surname - {surname}, Age - {age}");
    }
    private void PersonalInfo(int phone)
    {
        Console.WriteLine( $"phone - {phone}");
    }
}


