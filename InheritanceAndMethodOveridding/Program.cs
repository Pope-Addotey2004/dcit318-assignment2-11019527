namespace InheritanceAndMethodOveridding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();
            animal.MakeSound(); // Output: AN animal makes a sound
            dog.MakeSound();    // Output: Bark
            cat.MakeSound();    // Output: Meow
        }
    }
}