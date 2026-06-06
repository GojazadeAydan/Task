using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unattended.Service;

namespace unattended.Controller
{
    internal class EmployeeController
    {
        public EmployeeServices services = new();

        public void Result()
        {
            
            while (1 > 0)
            {
                Console.WriteLine("GetAll-1 Create-2 Delete-3 GetById-4 FilterByAge-6 FilterBySalary-7 SortByAge-8 SortBySalary-9");
                int key = int.Parse(Console.ReadLine());
                switch (key)
                {
                    case 1:
                        ShowAllEmployees();
                        break;
                    case 2:
                        CreateEmployee();
                        break;

                    case 3: DeleteEmployee(); 
                        break;
                    case 4:
                        IdSearch(); 
                        break;
                    case 5:
                        Search();
                        break;
                    case 6:
                        FilterByAge(); 
                        break;
                    case 7:
                        FilterBySalary();
                        break;
                    case 8:
                        SortByAge();
                        break;
                    case 9:
                        SortBySalary();
                        break;
                }
            }
        }
        public void ShowAllEmployees()
        {
            foreach (var item in services.GetAll())
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");

            }

        }
        public void CreateEmployee()
        {
            Console.WriteLine("Input Id:");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Input FullName:");
            string fullName = Console.ReadLine();
            Console.WriteLine("Input Age:");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Input Email: ");
            string email = Console.ReadLine();
            Console.WriteLine("Inout Salary:");
            int salary = int.Parse(Console.ReadLine());
            services.Create(id,fullName,age,email,salary);

        }
        public void DeleteEmployee()
        {
            Console.WriteLine("Input Id of the employee you want to delete:");
            int id = int.Parse(Console.ReadLine());
            services.Delete(id);
        }

        public void IdSearch()
        {
            Console.WriteLine("Input id:");
            int id=int.Parse(Console.ReadLine());
            var data=services.GetById(id);
            
            Console.WriteLine($"{data.Id} {data.FullName} {data.Age} {data.Email} {data.Salary} ");
        }
        public void Search()
        {
            Console.WriteLine("Input fullname:");
            string fullName=Console.ReadLine();
            foreach(var item in services.Search(fullName))
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");
            }
        }

        public void FilterByAge()
        {
            Console.WriteLine("Input age:");
            int age=int.Parse(Console.ReadLine());
            foreach (var item in services.FilterByAge(age))
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");
            }
        }

        public void FilterBySalary()
        {
            Console.WriteLine("Input salary:");
            int salary=int.Parse(Console.ReadLine());
            foreach (var item in services.FilterBySalary(salary))
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");
            }
        }

        public void SortByAge()
        {
            Console.WriteLine("Input key:");
            string key= Console.ReadLine();
            foreach (var item in services.SortByAge(key))
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");
            }
        }

        public void SortBySalary()
        {
            Console.WriteLine("Input key:");
            string key = Console.ReadLine();
            foreach (var item in services.SortBySalary(key))
            {
                Console.WriteLine($"{item.Id} {item.FullName} {item.Age} {item.Email} {item.Salary} ");
            }
        }

    }

   
        
    
}
