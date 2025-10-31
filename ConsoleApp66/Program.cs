namespace ConsoleApp66
{
    internal class Program
    {
        static void Main(string[] args)
        {
           int x=Convert.ToInt32(Console.ReadLine());
            if(x>0 && x < 5)
            {
                Reng y = (Reng)x;
                Console.WriteLine(y);
            }
            else
            {
                Console.WriteLine("Yanlis reqem daxil edilib");
            }
        }
    } 
    enum Reng
    {
        Red=1,
            Green,
            Blue,
            Yellow

        
    }
}
