public class Program
{
    public static void Main(string[] arg)
    {
        Console.WriteLine("Hello word uday");
 
        //Data typs 
        //<dataType> varible_name =  value 

        int a=10;
        Console.WriteLine(a);
        int b = 90;
        int c = a + b;
        Console.WriteLine( c);

        //swapping of number
        int temp = a;
        Console.WriteLine("Temp "+temp);
        a = a + b;
        Console.WriteLine("a " + a);
        b = temp;
        Console.WriteLine("b " + b);




    }
}