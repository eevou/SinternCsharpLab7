namespace lab07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Lab 7 Assignment
            ///class hiredate  day month year  
            ///class department deptid deptname
            ///class Employee id name age salary hiredate department

            ///in main
            ///one employee read and write
            ///array of 10 employees 
            ///sort that array based on hiredate


            ////Try
            /////try Generic collections(List and Dictionary)
            //////try singleTon
            //////try check equals  point
            #endregion


            Employee employee = new Employee
            {
                Id = 0,
                Name = "evou ",
                Salary = 45000,
                Age = 22,
                HireDate = null

            };

            ///array of 10 employees 
            Employee[] employees = {
                new Employee(),
                new Employee { Id = 1, Name = "Ali",   Salary = 7000, Age = 28, HireDate = new HireDate(5, 3, 2023)},
                new Employee { Id = 2, Name = "Ahmed", Salary = 6000, Age = 25, HireDate = new HireDate(6, 3, 2023)},
                new Employee { Id = 3, Name = "Sally", Salary = 5000, Age = 30, HireDate = new HireDate(12, 8, 2019)},
                new Employee { Id = 4, Name = "Noah",  Salary = 3000, Age = 27, HireDate = new HireDate(25, 12, 2022)},
                new Employee { Id = 5, Name = "Basma", Salary = 8000, Age = 26, HireDate = new HireDate(1, 10, 2023)},
                new Employee { Id = 6, Name = "Omar",  Salary = 4500, Age = 29, HireDate = new HireDate(3, 6, 2018)},
                new Employee { Id = 7, Name = "Mona",  Salary = 7500, Age = 31, HireDate = new HireDate(18, 1, 2021)},
                new Employee { Id = 8, Name = "Nour",  Salary = 5200, Age = 24, HireDate = new HireDate(14, 11, 2020)},
                new Employee { Id = 9, Name = "Evo",   Salary = 9000, Age = 27, HireDate = new HireDate(10, 5, 2022)},
                new Employee { Id = 10, Name = "Khaled", Salary = 4000, Age = 35, HireDate = new HireDate(22, 9, 2017)}

                };
            Array.Sort(employees);

            foreach (var item in employees)
            {
                Console.WriteLine(item);

            }

            #region List
            List<int> nums = new List<int>(5);
            nums.Add(1);
            nums.Add(2);
            nums.Add(3);
            nums.Add(4);
            nums.Add(5);
            Console.WriteLine(nums.Capacity);
            nums.Add(6);
            Console.WriteLine(nums.Capacity);
            Console.WriteLine(nums.Average());
            foreach (var item in nums)
            {
                Console.Write($"\t{item}");

            }

            nums.Clear();
            for (int i = 0; i < nums.Count; i++)
            {
                nums.Add(i * 2);
            }
            Console.WriteLine(nums.Count);




            nums.Clear();
            nums.AddRange(new int[] { 6, 7, 8, 9, 10 });
            foreach (int i in nums)
            {
                Console.WriteLine(i);
            }
            #endregion


            #region Dictionary
            Dictionary<int, string> dict = new Dictionary<int, string>();

            dict.Add(1, "omar");
            dict.Add(2, "ahmed");
            dict.Add(3, "sara");
            dict.Add(4, "noha");

            dict.Add(8, "ali");
            dict[1] = "ali"; //update
            dict[5] = "mona"; //insert

            foreach (var item in dict)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");

            }
            #endregion

            #region SingleObject   
            Employee e1 = new Employee();
            Employee e2 = new Employee();
            Employee e3 = new Employee();

            Console.WriteLine(e1.GetHashCode());
            Console.WriteLine(e2.GetHashCode());
            Console.WriteLine(e3.GetHashCode());

            FTP o1 = FTP.Createobj();
            FTP o2 = FTP.Createobj();
            FTP o3 = FTP.Createobj();

            Console.WriteLine(o1.GetHashCode());
            Console.WriteLine(o2.GetHashCode());
            Console.WriteLine(o3.GetHashCode());

            #endregion
            #region
            Point p1 = new Point { X = 3, Y = 5 };
            Point p2 = new Point { X = 8, Y = 8 };
            Point p3 = new Point { X = 3, Y = 5 };
            Point p4 = p1;

            Console.WriteLine(object.ReferenceEquals(p1, p3));
            Console.WriteLine(p1 == p3);                   
            Console.WriteLine(p1.Equals(p3));               
            Console.WriteLine(p1.Equals(p2));


            #endregion
        }

    }

}
