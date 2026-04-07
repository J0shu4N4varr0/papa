using System;

public class Auto
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public string Color { get; set; }

    public Auto(string marca, string modelo, string color)
    {
        this.Marca = marca;
        this.Modelo = modelo;
        this.Color = color;
    }

    public void Encender()
    {
        Console.WriteLine("El "+ Marca + " " + Modelo+" de color "+ Color +" está encendido.");
    }

    public void Acelerar()
    {
        Console.WriteLine("El "+Marca + " " + Modelo+" de color "+ Color +" está acelerando.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Auto auto1 = new Auto("Ford", "Mustang", "Rojo");
        Auto auto2 = new Auto("Toyota", "Corolla", "Azul");

        auto1.Encender();
        auto1.Acelerar();

        Console.WriteLine("----------------");

        auto2.Encender();
        auto2.Acelerar();
        Console.ReadKey();
    }
}
