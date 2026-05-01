class Program
{
    static void Main()
    {
        Bank bank = new Bank();

        bank.OnDeposit += amount => Console.WriteLine($"Deposit Successfull {amount}");
        bank.OnWithDraw += amount => Console.WriteLine($"Withdraw Successfull {amount}");

        bank.Deposit(5000);
        bank.Withdraw(1000);

        Console.WriteLine(bank.Balance);
    }
// }



//     static void Main()
//     {
//         Player player = new Player();
//         player.Movement = () => Console.WriteLine("Player moved");
//         player.Shooting = () => Console.WriteLine("Player shoots");
//         player.Jumping = () => Console.WriteLine("Player jumped");
//         player.Movement();
//         player.Shooting();
//         player.Jumping();

//     }
// }

// static void Main()
// {
//     Reverses reverses = (s) => new string(s.Reverse().ToArray());
//     Console.WriteLine(reverses("Hello"));   
// } 

// static void Main()
// {
//     Operation add = (a, b) => a + b;
//     Operation subtract = (a, b) => a - b;
//     Operation multiply = (a, b) => a * b;
//     Operation divide = (a, b) => b != 0 ? a / b : 0;

//     Console.WriteLine(add(1, 2));
//     Console.WriteLine(subtract(1, 5));
//     Console.WriteLine(multiply(1, 2));
//     Console.WriteLine(divide(5, 2));
// }

// static void Main()
// {
//     Transform transform = (s) => s.ToUpper();

//     Console.WriteLine(transform("hello"));
// }
}