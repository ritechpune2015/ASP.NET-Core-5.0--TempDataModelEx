using System;
using System.Collections.Generic;

namespace TempDataModelEx.Models
{
    public class Emp
    {
        public Int64    EmpID { get; set; }
        public string EmpName { get; set; }
        public string DeptName { get; set; }
        public decimal Salary { get; set; }

        public static List<Emp> GetEmps()
        {
            List<Emp> emps = new List<Emp>();
           
            emps.Add(new Emp() { EmpID = 1, EmpName = "Sunil", DeptName = "Computer", Salary = 56000 });
            
            emps.Add(new Emp() { EmpID = 2, EmpName = "Ajit", DeptName = "Sales", Salary = 61000 });

            emps.Add(new Emp() { EmpID = 3, EmpName = "Akash", DeptName = "Computer", Salary = 7000 });

            emps.Add(new Emp() { EmpID = 4, EmpName = "Amit", DeptName = "Marketing", Salary = 17000 });

            emps.Add(new Emp() { EmpID = 5, EmpName = "Sudhir", DeptName = "Sales", Salary = 61000 });

            return emps;
        }
    }
}
