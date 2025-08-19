//Faça um programa que receba duas notas, calcule e mostre a média ponderada dessas notas,
//considerando peso 2 para a primeira nota e peso 3 para a segunda nota

double mp, p1, p2;
Console.WriteLine("digite o peso 1: ");
p1 = double.Parse(Console.ReadLine());
Console.WriteLine("digite o peso 2:");
p2 = double.Parse(Console.ReadLine());
mp = (p1 * 2 + p2 * 3) / 5;
Console.WriteLine("média sera:" + mp);
