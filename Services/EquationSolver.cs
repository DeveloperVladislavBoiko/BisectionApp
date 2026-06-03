using System;

namespace BisectionApp.Services;

public static class EquationSolver
{
    public static double F(double x) => x * x * x - x - 2;

    public static double Bisection(double a, double b, double eps)
    {
        if (F(a) * F(b) > 0)
            throw new ArgumentException("На концах интервала функция имеет одинаковые знаки. Корня нет или их несколько.");
        while (b - a > eps)
        {
            double m = (a + b) / 2;
            if (F(a) * F(m) <= 0) b = m;
            else a = m;
        }
        return (a + b) / 2;
    }
}
