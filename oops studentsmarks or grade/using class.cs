using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection.Configuration;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace oops_studentsmarks_or_grade
{
    class student
    {
        int sid;
        string sname;
        int age;
        static string college = "ABC College";



        public void GetDetails()
        {
            Console.WriteLine("Enter student ID:");
            sid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Student Name:");
            sname = Console.ReadLine();
            Console.WriteLine("Enter Student Age:");
            age = Convert.ToInt32(Console.ReadLine());
        }

        public static void DisplayCollege()
        {
            Console.WriteLine("College Name:"+college);
        }

        public  void DisplayDetails()
        {
            Console.WriteLine("student Id:" + sid);
            Console.WriteLine("Student Name:" + sname);
            Console.WriteLine("Student Age:" + age);
            Console.WriteLine("College Name:" + college);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //student student = new student();
            //student.GetDetails();
            //student.DisplayDetails();
            //student.DisplayCollege();
            //Console.ReadLine();

            // Let me call for 5 students

            student[] students = new student[2];
            for (int i = 0; i < students.Length; i++)
            {
                students[i] = new student();
                students[i].GetDetails();
            }
            for(int i= 0; i < students.Length; i++)
            {
                students[i].DisplayDetails();
            }
            student.DisplayCollege();
            
        }
    }
}
