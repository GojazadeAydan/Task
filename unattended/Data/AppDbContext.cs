using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unattended.Model;

namespace unattended.Data
{
    internal static class AppDbContext
    {
        public static Employee[] GetAll()
        {
            Employee emp1 = new()
            {
                Id=1,
                FullName="Aydan Qocazade",
                Age=20,
                Email="aydan@gmail.com",
                Salary=900
            };
    
            Employee emp2 = new()
            {
                Id=2,
                FullName = "Rustem Qocayev",
                Age = 52,
                Email = "rustam@gmail.com",
                Salary = 3000
            };
            Employee emp3 = new()
            {
                Id=3,
                FullName = "Sema Pashazade",
                Age = 20,
                Email = "sema@gmail.com",
                Salary = 1000
            };
            Employee[] employees = [emp1,emp2, emp3];
            return employees;
        } 
       
    }
}
