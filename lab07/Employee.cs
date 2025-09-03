using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab07
{
    class Employee : IComparable<Employee>, ICloneable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
        public int Age { get; set; }
        public HireDate HireDate { get; set; }

        public Employee()
        {
            Id = 1;
            Name = "omar";
            Salary = 1000;
            Age = 18;
            HireDate = new HireDate();
        }
        public Employee(int _id, string _name, double _salary, int _age, HireDate _hireDate)
        {
            Id = _id;
            Name = _name;
            Salary = _salary;
            Age = _age;
            HireDate = _hireDate;

        }

        public override string ToString()
        {
            return $"Id:{Id} Name:{Name} Salary:{Salary} Age:{Age} HireDate:{HireDate?.ToString()}";
        }

        public object Clone()
        {
            return new Employee
            {
                Id = this.Id,
                Name = this.Name,
                Salary = this.Salary,
                Age = this.Age,
                HireDate = new HireDate
                {
                    Day = this.HireDate.Day,
                    Month = this.HireDate.Month,
                    Year = this.HireDate.Year
                }
            };
        }

        public int CompareTo(Employee? other)
        {
            if (other == null) return 1;
            return this.HireDate.CompareTo(other.HireDate);
        }
    }
}
