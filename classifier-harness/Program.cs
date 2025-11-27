using System;
using System.Collections.Generic;
using ClassifierHarness;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Classifier harness starting...");

        // Create a tiny synthetic dataset with two classes
        var data = new List<(string Label, double[] Features)>()
        {
            ("Science", new double[]{85, 90, 78}),
            ("Science", new double[]{88, 92, 80}),
            ("Science", new double[]{75, 85, 70}),
            ("Arts", new double[]{60, 55, 65}),
            ("Arts", new double[]{58, 62, 60}),
            ("Arts", new double[]{65, 60, 63}),
        };

        var clf = new Classifier();
        clf.Train(data);

        var test = new double[] { 80, 88, 75 };
        var result = clf.Classify(test);

        Console.WriteLine($"Test features: [{string.Join(", ", test)}]");
        Console.WriteLine($"Predicted label: {result}");
    }
}