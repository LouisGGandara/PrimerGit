// See https://aka.ms/new-console-template for more information
List<string> names = new List<string>();
int choice = 0;

do
{
    Console.Clear();
    Console.WriteLine("Menu");
    Console.WriteLine("1. Uno");
    Console.WriteLine("2. Dos");
    Console.WriteLine("3. Salir");
    choice = int.Parse(Console.ReadLine());
} while (choice != 3);