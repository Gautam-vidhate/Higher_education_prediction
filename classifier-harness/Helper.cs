using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassifierHarness
{
    public static class Helper
    {
        public static double Mean(this IEnumerable<double> source)
        {
            var arr = source as double[] ?? source.ToArray();
            if (arr.Length < 1) return 0.0;
            return arr.Sum() / arr.Length;
        }

        public static double Variance(this IEnumerable<double> source)
        {
            var arr = source as double[] ?? source.ToArray();
            int count = arr.Length;
            if (count < 2) return 1e-6;
            double avg = arr.Average();
            double d = arr.Aggregate(0.0, (total, next) => total + Math.Pow(next - avg, 2));
            return d / (count - 1);
        }

        public static double NormalDist(double x, double mean, double standard_dev)
        {
            double sd = standard_dev;
            if (sd <= 0) sd = 1e-6;
            double fact = sd * Math.Sqrt(2.0 * Math.PI);
            double expo = (x - mean) * (x - mean) / (2.0 * sd * sd);
            return Math.Exp(-expo) / fact;
        }

        public static double SquareRoot(double source) => Math.Sqrt(source);
    }
}