using System.Runtime.InteropServices;

namespace CrossesAndCircles.Cli;

internal class Program
{
    static void Main(string[] args)
    {
        //Писал ЛК
        //string fieldView = @"
        //o|o|o
        //-+-+-
        //o|o|o
        //-+-+-
        //o|o|{arg}
        //";
        //string input = "";

        //do
        //{
        //    Console.WriteLine(fieldView);
        //    input = Console.ReadLine();
        //} while (input != "exit");
        //Писал ЛК
        Console.WriteLine("Для выхода напишите: exit");
        Console.WriteLine(@"
Введите координаты и X/O построчно, как в примере 
Пример: 
       x:1
       у:1
значение:X
");

        string nothing = "-";
        string indx1, indx2, indx3, indx4, indx5, indx6, indx7, indx8, indx9;
        indx1 = indx2 = indx3 = indx4 = indx5 = indx6 = indx7 = indx8 = indx9 = nothing;
        // Метод для простановки значения в поле

        void installation(int x, int y, string meaningInstall)
        {
            if (meaningInstall == "X" | meaningInstall == "O" & x <= 9 & y <= 9 & x > 0 & y > 0)
            {
                switch (x, y)
                {
                    case (1, 1):
                        indx7 = meaningInstall;
                        break;
                    case (1, 2):
                        indx8 = meaningInstall;
                        break;
                    case (1, 3):
                        indx9 = meaningInstall;
                        break;
                    case (2, 1):
                        indx4 = meaningInstall;
                        break;
                    case (2, 2):
                        indx5 = meaningInstall;
                        break;
                    case (2, 3):
                        indx6 = meaningInstall;
                        break;
                    case (3, 1):
                        indx1 = meaningInstall;
                        break;
                    case (3, 2):
                        indx2 = meaningInstall;
                        break;
                    case (3, 3):
                        indx3 = meaningInstall;
                        break;
                    default:
                        break;

                }
                
            }
            else
            {
                Console.WriteLine("Введены не корректные значения.");
            }

        }

        

        string fieldView = string.Format (@"







                                                 y
                                                  ^ 
                                                  |
                                                  3   {0} | {1} | {2} 
                                                  |  ---+---+---
                                                  2   {3} | {4} | {5}
                                                  |  ---+---+---
                                                  1   {6} | {7} | {8}
                                                  |
                                                  0---1---2---3--->x 







        ", indx1, indx2, indx3, indx4, indx5, indx6, indx7, indx8, indx9 );
        string input = "";
        Console.WriteLine(fieldView);



        



        // Блок кода отвечающий за ввод
        bool gameOn = true;
        while (gameOn)
        {
            int inputX = Convert.ToInt32(Console.ReadLine());
            int inputY = Convert.ToInt32(Console.ReadLine());
            string inputMeaning = Console.ReadLine();
            installation(inputX, inputY, inputMeaning);
            Console.WriteLine(fieldView);

           
        }       

        // Остановка приложения - цикла
        do
        {
            input = Console.ReadLine();
        } while (input != "exit");









    }
}
