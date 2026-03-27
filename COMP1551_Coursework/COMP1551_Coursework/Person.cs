using System;
using System.Collections.Generic;
using System.Text;

namespace COMP1551_Coursework
{
    public abstract class Person
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public Person(string name, string telephone, string email, string role)
        {
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        public abstract string GetDetails();
    }

    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher(string name, string tel, string email, double salary, string s1, string s2)
            : base(name, tel, email, "Teacher")
        {
            Salary = salary;
            Subject1 = s1;
            Subject2 = s2;
        }

        public override string GetDetails() => $"Salary: {Salary} | Subjects: {Subject1}, {Subject2}";
    }

    public class Admin : Person
    {
        public double Salary { get; set; }
        public string JobType { get; set; }
        public int WorkingHours { get; set; }

        public Admin(string name, string tel, string email, double salary, string jobType, int hours)
            : base(name, tel, email, "Admin")
        {
            Salary = salary;
            JobType = jobType;
            WorkingHours = hours;
        }

        public override string GetDetails() => $"Salary: {Salary} | Job Type: {JobType} | Hours: {WorkingHours}";
    }

    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student(string name, string tel, string email, string s1, string s2, string s3)
            : base(name, tel, email, "Student")
        {
            Subject1 = s1;
            Subject2 = s2;
            Subject3 = s3;
        }

        public override string GetDetails() => $"Subjects: {Subject1}, {Subject2}, {Subject3}";
    }
}
