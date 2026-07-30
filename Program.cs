namespace Session3Tasks
{
    internal class Program
    {
        // Identfying the struct

        struct Points
        {
           public double xPoint { get; }
           public double yPoint { get; }
            public Points(double x, double y)
            {
                xPoint = x;
                yPoint = y;
            }
        }


        enum Days
        {
            Saturday,
            Sunday,
            Monday,
            Tuesday,
            Wednseday,
            Thursday,
            Friday
        }

        static void Main(string[] args)
        {
            Points point1 = new Points(2.3, 2.4);
            Points point2 = new Points(2.8, 3.4);



            double distance = CalcultatingDistance(point1, point2);

            Console.WriteLine($"The distance between these two point is {distance}");







            // Switch Statment using Enums 

            Console.WriteLine("Please, Enter A number from 1 to 7");
            int enumInput;
            
            
            if(int.TryParse(Console.ReadLine(), out enumInput))
            {
                switch (enumInput)
                {
                    case 1:

                        Console.WriteLine($"\nHi, Its {Days.Saturday}");
                            break;
                    case 2:

                        Console.WriteLine($"\nHi, Its {Days.Sunday}");
                        break;

                    case 3:

                        Console.WriteLine($"\nHi, Its {Days.Monday}");
                        break;

                    case 4:

                        Console.WriteLine($"\nHi, Its {Days.Tuesday}");
                        break;

                    case 5:

                        Console.WriteLine($"\nHi, Its {Days.Wednseday}");
                        break;

                    case 6:

                        Console.WriteLine($"\nHi, Its {Days.Thursday}");
                        break;

                    case 7:

                        Console.WriteLine($"\nHi, Its {Days.Friday}");
                        break;

                    default:

                        Console.WriteLine(" Invalid Input ");

                        break;
                }
            }
            else
            {

                Console.WriteLine("\n =========================================== Invalid Input! =========================================== ");

            }





        }

        static double CalcultatingDistance(Points A, Points B )
        {

            double result = Math.Sqrt(Math.Pow(B.xPoint - A.xPoint, 2) + Math.Pow(B.yPoint - A.yPoint, 2));

            return result;
        }



    }
}
