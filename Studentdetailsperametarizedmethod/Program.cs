using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentdetailsperametarizedmethod
{
    internal class Program
    {
        class Student
        {
            internal void std(int sid, string sname)
            {
                Console.WriteLine("Student ID: " + sid);
                Console.WriteLine("Student Name: " + sname);
            }
            internal void stdresult(int m1, int m2, int m3)
            {
                Console.WriteLine("Enter m1 marks: " + m1);
                Console.WriteLine("Enter m2 marks: " + m2);
                Console.WriteLine("Enter m3 marks: " + m3);
                int total = m1 + m2 + m3;
                Console.WriteLine("Total Marks: " + total);
                float avg = total / 3;
                Console.WriteLine("Average Marks: " + avg);
                if(m1<=35 || m2<=35 || m3<=35)
                {
                    Console.WriteLine("Student is Failed");
                }
                else if(avg>=60)
                {
                    Console.WriteLine("Result: First Class");
                }
                else if(avg>=50)
                {
                    Console.WriteLine("Result: Second Class");
                }
                else
                {
                    Console.WriteLine("Result: Third Class");
                }
            }
        }
        static void Main(string[] args)
        {
            Student stu = new Student();
            Console.WriteLine("Enter Student ID:");
            int sid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Student Name:");
            string sname = Console.ReadLine();
            stu.std(sid, sname);
            Console.WriteLine("Enter m1 marks:");
            int m1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter m2 marks:");
            int m2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter m3 marks:");
            int m3 = Convert.ToInt32(Console.ReadLine());
            stu.stdresult(m1, m2, m3);
        }
    }
}
