namespace Class_0331_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person(123, "AAA");

            Student s = new Student(567, "BBB", 90);

            Console.WriteLine(p.Info());

            Console.WriteLine(s.StudentInfo());

            Console.WriteLine(s.Grade);
        }
    }
}