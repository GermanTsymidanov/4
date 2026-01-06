using System;

class PersonalInfo
{
    public string FirstName;
    public string Surname;
    public string Lastname;
    public int BirthDay;
    public int BirthMonth;
    public int BirthYear;
    public string ZodiacSign;
}

class Address
{
    public string Country;
    public string Region;
    public string City;
    public string Street;
    public int HouseNumber;
    public char Building;
    public short PostalCode;
}

class AcademicInfo
{
    public int StartDay;
    public int StartMonth;
    public int StartYear;
    public int Course;
    public string GroupName;
    public string Specialization;
    public int StudentsCount;
}

class Attendance
{
    public int LessonsVisited;
    public int LessonsLate;
}

class Subject
{
    public string TeacherName;
    public string SubjectName;
    public int[] HomeworkRates;
    public float HomeworkAverage;
    public int[] PracticeRates;
    public float PracticeAverage;
    public int[] ExamRates;
    public float ExamAverage;
    public int[] ZachetRates;
    public int ZachetCount;
    public float ZachetAverage;
}

class Student
{
    public PersonalInfo Personal = new PersonalInfo();
    public Address Address = new Address();
    public AcademicInfo Academic = new AcademicInfo();
    public Attendance Attendance = new Attendance();
    public Subject Subject = new Subject();
    public double TotalAverageRate;
}

class Program
{
    static void Main()
    {
        Student student = new Student();

        student.Personal.FirstName = "Ivan";
        student.Personal.Surname = "Ivanov";
        student.Personal.BirthDay = 12;
        student.Personal.BirthMonth = 5;
        student.Personal.BirthYear = 2004;

        student.Address.City = "Kyiv";
        student.Address.Street = "Shevchenko";
        student.Address.HouseNumber = 12;

        student.Academic.Course = 2;
        student.Academic.GroupName = "CS-21";

        student.Attendance.LessonsVisited = 50;
        student.Attendance.LessonsLate = 3;

        student.Subject.SubjectName = "Mathematics";
        student.Subject.HomeworkAverage = 9.5f;

        student.TotalAverageRate = student.Subject.HomeworkAverage;

        Console.WriteLine("Student: " + student.Personal.FirstName + " " + student.Personal.Surname);
        Console.WriteLine("Course: " + student.Academic.Course + ", Group: " + student.Academic.GroupName);
        Console.WriteLine("Total Average Rate: " + student.TotalAverageRate);
    }
}
