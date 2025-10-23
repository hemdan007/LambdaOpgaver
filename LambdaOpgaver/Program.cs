using System;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static LambdaOpgaver.Program;

namespace LambdaOpgaver
{
    internal class Program
    {
        //Opgave 1 : Dobbelt op Opret en delegeret, der tager et int-tal og returnerer det dobbelte af inputtet.
        //Brug lambda til at definere denne funktion.
        public delegate int DoubleDelegate(int x);

        //Opgave 2 : Sammenlign 2 tal Definer en delegeret Compare, der tager to int’s som parameter og returnerer en bool.
        //Brug lambda til at tildele delegeret en funktion,der sammenligner de to tal og som returnerer enten sandt eller falsk
        public delegate bool CompareDelegate(int x, int y);

        //Opgave 3 : Vær hilset Opret en delegeret, der tager en persons navn og returnerer en hilsen.
        //Brug lambda til at tildele delegeret en funktion, der returnerer en hilsen.
        public delegate string Greet(string name);

        //Opgave 4 :Beregn volumen Opret en delegeret, der tager 3 parameter af typen int og som returnerer en int.
        //Brug lambda til at beregne volumen (V) for en kasse -> højde, længde, bredde.
        public delegate  int Volume(int L, int W, int H);

        static void Main(string[] args)
        {
            
            //1
            DoubleDelegate DoubleIt = x => x * 2;
            Console.WriteLine(DoubleIt(5));
            //2
            CompareDelegate isGreater = (x,y) => x>y;
            Console.WriteLine(isGreater(10,9));
            //3
            Greet greet = name=> $"Hi {name} welcome";
            Console.WriteLine(greet("Ahmed"));
            //4
            Volume calcVolume = (h, l, w) => h * l * w;
            Console.WriteLine(calcVolume(2,5,4));

            Console.WriteLine("_________________________");



            //Opgave 1 : Beregn omkredsen af en cirkel Opret en Func, der tager radius af en cirkel som parameter og returnerer omkredsen.
            //Definer en Func<double, double> til beregning af omkredsen. Brug formlen omkreds = 2 * Math.PI * radius
            Func<double, double> circleCircumference = raduis => 2 * Math.PI * raduis;
            double radius = 5;
            double Circumference = circleCircumference(radius);
            Console.WriteLine($"The circleCircumference is {Circumference}");

            //Opgave 2 :Beregn længden af 2 strenge lagt sammen Opret en Func, der tager to string-parametre og returnerer længden af de sammenlagte strenge.
            //Definer en Func<string, string, int> til at beregne længden af to sammenlagte strenge.
            //Brug Func-en til at beregne længden af forskellige strengekombinationer.
            Func<string, string, int> lenghtOfStrings =(str1, str2) => (str1 + str2).Length;
            string str1 = "Hello";
            string str2 = "World";
            int lenght = lenghtOfStrings(str1, str2);
            Console.WriteLine($"The lenght is {lenght}");

            //Opgave 3 : Beregn aldersforskel Opret en Func, der tager to fødselsår som input og returnerer forskellen mellem dem.
            Func<int, int, int> ageDifference = ( a,  b) => Math.Abs(a - b)  ;
            int a = 1992;
            int b = 1980;
            int difference = ageDifference (a,b);
            Console.WriteLine($"The age difference is {difference} years.");

            //Opgave 4 : Go BIG. Opret en Action, der tager et navn som parameter og udskriver det i store bogstaver(KAPITÆLER).
            Action<string> big = (name) => Console.WriteLine($"the big name is {name.ToUpper()}");
            big("ahmed");

            //Opgave 5 : GO BIGGER Opret en action som tager en liste af navne med som parameter, omform og udskrive alle navne med store bogstaver.
            Action<List<string>> lisOfNames = names =>
            {
                foreach (var name in names)
                {
                    Console.WriteLine($"One of the big names is {name.ToUpper()} ");
                }
            };
            List<string> names = new List<string> { "amr", "ali", "adam"};
            lisOfNames(names);

            //Opgave 6 : Size does matter. Opret en Predicate<string> - funktion, der tester, om længden af et navn er større end 5 tegn.
                //Opret en liste med 8 navne af forskellige længde og brug Predicate til at finde alle navne med mere end 5 bogstaver.
                //Husk at FindAll giver dig en sub - liste tilbage, som du kan loope igennem
            Predicate<string> longerThanFive = (name) => name.Length > 5;
            List<string> list = new() { "ahmed", "amr", "ali", "adaaaam", "anas", "aymaaaan", "mo", "zioooo" };
            List<string> longNames = list.FindAll(longerThanFive);
            Console.WriteLine("The long names are : ");
            foreach (var name in longNames)
                Console.WriteLine(name);

            //Opgave 7 : Opret en Predicate<Person>-funktion, der tester, om en persons alder er over 18.
            //Brug Predicate til at finde alle voksne i en liste af personer.
            //• Opret en Person - klasse med en Age - egenskab.
            //• Definer en Predicate<Person>, der tester alderen.
            //• Lav en liste med en rækker personer i new Person("Alice", 17), new Person("Bob", 19), new Person("Charlie", 16), new Person("Diana", 22)
            //• Brug FindAll til at finde alle voksne personer.
            Predicate<Person> isAdult = person => person.Age >= 18;
            List<Person> people = new()
            {
                new Person("Alice", 17), 
                new Person("Bob", 19), 
                new Person("Charlie", 16), 
                new Person("Diana", 22)
            };
            List<Person> adults = people.FindAll(isAdult);
            Console.WriteLine("The adults members are : ");
            foreach (var adult in adults)
                Console.WriteLine($"{adult.Name}, Age: {adult.Age}");


            Console.ReadLine();
        }
        public class Person
        { 
            public string Name { get; set; }
            public int Age { get; set; }
            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }

    }
}
