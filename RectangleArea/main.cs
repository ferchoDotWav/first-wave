using System;

class Program {
  //Se le pide al usuario ingresar lado A del rectángulo1
  public static void Main (string[] args) {
    Console.WriteLine ("Please enter the side A of the rectangle ");
    float sideA = float.Parse(Console.ReadLine());

    Console.WriteLine ("Please enter the side B of the rectangle ");
    float sideB = float.Parse(Console.ReadLine());
    
    var area = sideA * sideB;
    Console.WriteLine("The area of the rectangle is: " + area + " m2 ");
    
  }
}