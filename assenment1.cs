using System.Linq;

namespace ConsoleApp21

{
    internal class Program
    {
        static void Main(string[] args)
        {//even
            var result =Enumerable.Range(2,19).Where( x=> x%2==0 ).ToList();
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            //repeated
           var repeated= Enumerable.Repeat("Hello", 5).ToList();
            foreach (var item in repeated)
            {
                Console.WriteLine(item);

            }
        }
    }
}
