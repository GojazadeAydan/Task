using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using unattended.Data;
using unattended.Model;

namespace unattended.Service
{
    internal class EmployeeServices
    {
        private Employee[] _employees;
        public EmployeeServices()
        {
            _employees = AppDbContext.GetAll();

        }
     

        public void Create(int id, string fullName, int age, string email, int salary)
        { Employee emp = new() {
            Id = id,
            FullName = fullName,
            Age = age,
            Email = email,
            Salary = salary,
        };
            Array.Resize(ref _employees, _employees.Length + 1);
            _employees[_employees.Length - 1] = emp;
        }

        public void Delete(int id)
        {
            Employee[] arr = [];
            foreach (var item in _employees)
            {
               if(item.Id!=id)
                {
                    Array.Resize(ref arr,arr.Length+1);
                    arr[arr.Length-1] = item;
                }
            }
            _employees = arr;
        }

        public Employee[] GetAll()
        {
            return _employees;
        }


        public Employee GetById(int id)
        {
            return Array.Find(_employees, x => x.Id == id);
        }
         
        public Employee[] Search(string fullName)
        {
            return Array.FindAll(_employees, x => x.FullName == fullName);
        }
        public Employee[] FilterByAge(int age)
        {
            return Array.FindAll(_employees, x => x.Age == age);
            
        }

        public Employee[] FilterBySalary(int salary)
        {
            return Array.FindAll(_employees, x=>x.Salary == salary);
        }

        public Employee[] SortByAge(string key)
        {
            switch (key)
            {
                case "asc":
                    Array.Sort(_employees,(x, y) => x.Age.CompareTo(y.Age));
                    return _employees;

                case "desc":
                    Array.Sort(_employees,(x, y) => y.Age.CompareTo(x.Age));
                    return _employees;

            }
            return _employees;
        }

        public Employee[] SortBySalary(string key)
        {
            switch (key)
            {
                case "asc":
                    Array.Sort(_employees, (x, y) => x.Salary.CompareTo(y.Salary));
                    return _employees;

                case "desc":
                    Array.Sort(_employees, (x, y) => y.Salary.CompareTo(x.Salary));
                    return _employees;

            }
            return _employees;
        }
    }
    
}
