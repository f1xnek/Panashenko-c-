using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("Иван", "ИС-1");
        AdvancedStudent advanced = new AdvancedStudent("Анна", "ИС-2");

        student.AddGrade(4);
        student.AddGrade(3);
        student.AddGrade(7);
        advanced.AddGrade(5);
        advanced.AddGrade(5);

        StudentManager manager = new StudentManager();
        manager.Register(student);
        manager.Register(advanced);
        manager.Promote(advanced);
        Console.WriteLine($"Всего студентов: {manager.count}");

        student.PrintInfo();
        advanced.PrintInfo();
        advanced.CheckScholarship();

        Console.WriteLine("student.CheckGrade(5) вызвать нельзя, метод private");
        Console.WriteLine("student.GetAverage() вызвать нельзя, метод protected");
    }
}

public class Student
{
    public string Name;
    private List<int> grades = new List<int>();
    protected string group;
    internal int id;
    protected internal int course = 1;

    public Student(string name, string groupName)
    {
        Name = name;
        group = groupName;
    }

    public void AddGrade(int grade)
    {
        if (CheckGrade(grade))
        {
            grades.Add(grade);
        }
        else
        {
            Console.WriteLine("Неверная оценка");
        }
    }

    private bool CheckGrade(int grade)
    {
        return grade >= 1 && grade <= 5;
    }

    protected double GetAverage()
    {
        if (grades.Count == 0)
        {
            return 0;
        }

        int sum = 0;
        foreach (int grade in grades)
        {
            sum += grade;
        }
        return (double)sum / grades.Count;
    }

    internal void SetId(int newId)
    {
        id = newId;
    }

    protected internal void NextCourse()
    {
        course++;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Студент: {Name}, группа: {group}, курс: {course}, средний балл: {GetAverage():F2}");
    }
}

public class AdvancedStudent : Student
{
    public AdvancedStudent(string name, string groupName) : base(name, groupName)
    {
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Продвинутый студент из группы {group}");
    }

    public void CheckScholarship()
    {
        if (GetAverage() >= 4.5)
        {
            Console.WriteLine($"{Name} получает повышенную стипендию");
        }
        else
        {
            Console.WriteLine($"{Name} не получает повышенную стипендию");
        }
    }
}

class StudentManager
{
    internal int count = 0;

    internal void Register(Student student)
    {
        count++;
        student.SetId(count);
        Console.WriteLine($"{student.Name} зарегистрирован, id: {student.id}");
    }

    internal void Promote(Student student)
    {
        student.NextCourse();
        Console.WriteLine($"{student.Name} переведен на курс {student.course}");
    }
}