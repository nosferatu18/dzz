using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat Cat = new Cat();
            Cat.Voice();
            Cat.lives();
            Cat.norma();
            Dog Dog = new Dog();
            Dog.Voice();
            parrot parrot = new parrot();
            parrot.Voice();
        }
    }
    interface IAnimal
    {
        void Voice();
    }
    class Cat : IAnimal
    {
        public void Voice()
        {
            Console.WriteLine("мяу");
        }
        public void lives()
        {
            Console.WriteLine("Сколько раз покинул нас кот?");
            int jizn = 9;
            int jizn2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"у кота осталось {jizn - jizn2} жизней");
        }
        public void norma()
        {
            Console.WriteLine("Возраст кота");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Вес кота");
            int weight = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"дневная норма корма {weight * 30} грамм");
            Console.WriteLine($"дневная норма корма {weight * 40} миллилитров");
        }
    }

    class Dog : IAnimal
    {
        public void Voice()
        {
            Console.WriteLine("гав");
        }
    }

    class parrot : IAnimal
    {
        public void Voice()
        {
            Console.WriteLine("что он делает вообще?");
        }
    }

}
