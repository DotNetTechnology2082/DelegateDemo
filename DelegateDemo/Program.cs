namespace DelegateDemo
{
    //Step 1: Declare Delagate
    public delegate int Operations(int a, int b);

    class Program
    {
        //step 2 : Create Methods
        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Subtract(int a, int b)
        {
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            return a * b;
        }
        public static int Divide(int a, int b)
        {
            return a / b;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Delegate Demo");

            Console.WriteLine("Enter first number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            //Step 3: Delegate object
            Operations op;

            Console.WriteLine("\n Choose Options:");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Division");

            int choice = Convert.ToInt32(Console.ReadLine());

            //Step 4: Assign method to delegate

            switch(choice)
            {
                case 1:
                    op = Add;
                    break;
                case 2:
                    op = Subtract;
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    return;
            }
            //Step 5: call delegate

            int result = op(num1, num2);

            Console.WriteLine($"\n Result = {result}");

        }
    }
}