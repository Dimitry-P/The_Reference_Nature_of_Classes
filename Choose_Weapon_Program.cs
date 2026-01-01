using System;
using System.Xml.Linq;

class Program
{
    public static string[] Array1 = new string[8] { "Острый клинок", "Молот", "Ржавый меч", "Обычный меч", "Двуручный меч", "Лук", "Топор", "Нож" };
    public static string chosenWeapon;

    class Name
    {
        public string name;
    }

    static void Shuffle(Name[] arr)
    {
        Random rand = new Random();
        for (int i = arr.Length - 1; i >= 0; i--)
        {
            int j = rand.Next(1, i + 1);
            Name tmp = arr[j];
            arr[j] = arr[i];
            arr[i] = tmp;
        }
    }

    static void Main()
    {
        Name[] arrayOfObjects = new Name[8];
        for (int i = 0; i < arrayOfObjects.Length; i++)
        {
            arrayOfObjects[i] = new Name();
            arrayOfObjects[i].name = Array1[i];
        }
        for (int i = 0; i < 8; i++)
        {
            Console.Write(i + 1 + ". " + arrayOfObjects[i].name + " ");
        }
        Console.SetCursorPosition(0, 5);
        Console.WriteLine("оружие в руке: " + arrayOfObjects[0].name);
        while (true)
        {
            Console.SetCursorPosition(0, 0);
            Console.Write("                                                                           ");

            Console.SetCursorPosition(0, 0);
            for (int i = 0; i < 8; i++)
            {
                Console.Write(i + 1 + ". " + arrayOfObjects[i].name + " ");
            }

            Console.WriteLine("                                                        ");
            Console.SetCursorPosition(0, 1);
            int number;
            number = int.Parse(Console.ReadLine());
            if (number > 0 && number < 9)
            {
                chosenWeapon = arrayOfObjects[number - 1].name;
                Console.SetCursorPosition(0, 5);
                Console.WriteLine("                                                        ");
                Console.SetCursorPosition(0, 5);
                Console.WriteLine("оружие в руке: " + chosenWeapon);
                Shuffle(arrayOfObjects);
                Console.SetCursorPosition(0, 2);
                Console.WriteLine("                                                        ");
                Console.SetCursorPosition(0, 2);
            }
            else
            {
                Shuffle(arrayOfObjects);
                Console.SetCursorPosition(0, 0);
                for (int i = 0; i < 8; i++)
                {
                    Console.Write(i + 1 + ". " + arrayOfObjects[i].name + " ");
                }
                Console.SetCursorPosition(0, 5);
                Console.WriteLine("оружие в руке: " + chosenWeapon);
            }
        }
    }
}