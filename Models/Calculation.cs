using System;

namespace BisectionApp.Models;

public class Calculation
{
    public int Id { get; set; }
    public double A { get; set; }
    public double B { get; set; }
    public double Epsilon { get; set; }
    public double Root { get; set; }
    public DateTime Date { get; set; }
}
