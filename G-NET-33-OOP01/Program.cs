using G_NET_33_OOP01.NewFolder;

namespace G_NET_33_OOP01
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            #region Part1
            //Class1 c1 = new Class1("Ahmed", 21, 2000);
            //Struct1 s1 = new Struct1();
            //s1.Name = "Ahmed";
                #region A1
            //Class1 c2 = c1;
            //Struct1 s2 = s1;
            //s2.Name = "Mohamed";
            //c2.Name = "Mohamed";
            //Console.WriteLine(c1.Name);
            //Console.WriteLine(c2.Name);
            //Console.WriteLine(s1.Name);
            //Console.WriteLine(s2.Name);
            //This because class is reference type and struct is value type
            #endregion

                #region A2
            //public modifier is used to make the members of the class or struct
            //accessible from outside
            //s1.Age = 30;
            //Private modifier is used to make the members of the class or struct
            //inaccessible from outside the class or struct
            //s1.Salary; This will cause an error because Salary is private in Class1
            #endregion

                #region A3
            /*
            1- First after creating a console app project, right click on the solution and choose 
                Add new project, then choose Class Library and name it 
                choose the same version of .NET, then click on create.
            2- Then it will create a dill file for you, after that you can add the reference
                of it to your project by right click on the project and choose add
                reference, then choose the project you created and click on OK.
            */
            #endregion

                #region A4
            /*
              A Class Library is a project type in C# 
              that contains reusable code (classes, methods, interfaces, logic) that can
              be shared across multiple applications.
              it can't run on its own, it needs to be referenced 
              by another project (like a console app or web app) to use its functionality.
            */
            #endregion

            #endregion

            #region Part2
            //Movie Name
            Console.WriteLine("Enter Movie Name: ");
            string movieName = Console.ReadLine()!;
            while (string.IsNullOrEmpty(movieName) || string.IsNullOrWhiteSpace(movieName))
            {
                Console.WriteLine("Movie Name can't be empty, please enter a valid movie name: ");
                movieName = Console.ReadLine()!;
            }

            //Ticket Type
            Console.WriteLine("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
            bool isParse = Enum.TryParse(Console.ReadLine(), out TicketType type);
            while(!isParse || !Enum.IsDefined<TicketType>(type))
            {
                Console.WriteLine("Enter a valid type: ");
                Console.WriteLine("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
                isParse = Enum.TryParse(Console.ReadLine(), out  type);
            }

            //Seat Row 
            Console.WriteLine("Enter Seat Row (A, B, C...)");
            bool isChar = char.TryParse(Console.ReadLine(), out char seatRow);
            while(!isChar || !char.IsLetter(seatRow))
            {
                Console.WriteLine("Enter Valid Seat Row: ");
                isChar = char.TryParse(Console.ReadLine(), out  seatRow);
            }

            //Seat Number 
            Console.WriteLine("Enter Seat Number From 1 to 10");
            bool isInt = int.TryParse(Console.ReadLine(), out int seatNumber);
            while (!isInt || seatNumber < 1 || seatNumber > 10)
            {
                Console.WriteLine("Enter Valid Seat Number: ");
                isInt = int.TryParse(Console.ReadLine(), out seatNumber);
            }

            //Price
            Console.WriteLine("Enter The Price: ");
            bool isDouble = double.TryParse(Console.ReadLine(), out double price);
            while (!isDouble)
            {
                Console.WriteLine("Enter Valid Price: ");
             isDouble = double.TryParse(Console.ReadLine(), out  price);
            }

            //Discount 
            Console.WriteLine("Enter Discount Amount: ");
            bool isDicount = double.TryParse(Console.ReadLine(), out double discount);
            while (!isDouble)
            {
                Console.WriteLine("Enter Valid Discount: ");
                isDouble = double.TryParse(Console.ReadLine(), out discount);
            }

            //Ticket Info
            var ticket = new TicketInfo(movieName, type, new SeatLocation(seatRow, seatNumber), price);

            Console.WriteLine("===== Ticket Info =====");
            ticket.PrintTicketInfo(14);

            Console.WriteLine("===== After Discount =====");
            Console.WriteLine($"Discount Before: {discount}");
            ticket.ApplyDiscount(ref discount);
            Console.WriteLine($"Discount After: {discount}");
            ticket.PrintTicketInfo(14);
            #endregion
        }
    }
}
