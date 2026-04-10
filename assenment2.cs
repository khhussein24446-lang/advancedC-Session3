using System.Collections.Immutable;
using System.Linq;
namespace ConsoleApp22
    
{
    internal class Program
    {
        public class employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Department { get; set; }
            public int Age { get; set; }
            public decimal Salary { get; set; }
            public int Grade { get; set; }


        }
        static void Main(string[] args)
        {
            List<employee>employees = new List<employee>();
            var salary = employees.Select(x => x.Salary * 1.1m).ToList();
            var order =employees.OrderBy(x=>x.Age).ToList();
            var orderBySalary=employees.OrderBy(x=>x.Salary).ToList();
            var GroubDepartment = employees.GroupBy(x => x.Department).ToDictionary(y=>y.Key,y=>y.Count());
            var GroupGrade=employees.GroupBy(x=>x.Grade>=80?">=80":"<80").ToDictionary(c=>c.Key,c=>c.Select(e=>e.Name).ToList());
        }
    }
}
