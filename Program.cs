namespace BankApp
{
    internal class Program
    {
        static void Main(string[] args)
        {


            string storedAccountNumber="Saving2345678";

            int storedBalance = 5000;

            Console.WriteLine("Enter the amount to withdraw:");
            int amount=int.Parse(Console.ReadLine());

            Console.WriteLine("Enter account number:");
            string accountNumber=Console.ReadLine();

            if (accountNumber == storedAccountNumber)
            {
                if (storedBalance >= amount)
                {

                    Console.WriteLine("take your cash");
                    storedBalance = amount;
                    //send sms

                }
                else
                {
                    Console.WriteLine("sorry Insufficient balance");
                }

            }
            else 
            {
                Console.WriteLine("Invalid account number");  


               
            
            
            
            
            }
        }
    }
}
break;


