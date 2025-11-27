using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassifierHarness
{
    // Simple Gaussian Naive Bayes classifier adapted for the console harness.
    public class Classifier
    {
        private Dictionary<string, List<double[]>> _samples = new Dictionary<string, List<double[]>>();
        private Dictionary<string, double[]> _means = new Dictionary<string, double[]>();
        private Dictionary<string, double[]> _variances = new Dictionary<string, double[]>();
        private Dictionary<string, double> _priors = new Dictionary<string, double>();

        public void Train(IEnumerable<(string Label, double[] Features)> data)
        {
            _samples.Clear();
            foreach (var item in data)
            {
                if (!_samples.ContainsKey(item.Label)) _samples[item.Label] = new List<double[]>();
                _samples[item.Label].Add(item.Features);
            }

            int total = _samples.Values.Sum(l => l.Count);
            foreach (var kv in _samples)
            {
                string label = kv.Key;
                var list = kv.Value;
                int dims = list[0].Length;
                double[] mean = new double[dims];
                double[] var = new double[dims];

                for (int d = 0; d < dims; d++)
                {
                    var col = list.Select(f => f[d]);
                    mean[d] = Helper.Mean(col);
                    var[d] = Helper.Variance(col);
                }

                _means[label] = mean;
                _variances[label] = var;
                _priors[label] = (double)list.Count / (double)total;
            }
        }

        public string Classify(double[] features)
        {
            string best = null;
            double bestScore = double.NegativeInfinity;

            foreach (var label in _means.Keys)
            {
                double[] mean = _means[label];
                double[] var = _variances[label];
                double logProb = Math.Log(Math.Max(_priors[label], 1e-12));

                for (int d = 0; d < features.Length; d++)
                {
                    double pdf = Helper.NormalDist(features[d], mean[d], Helper.SquareRoot(var[d]));
                    if (double.IsNaN(pdf) || pdf <= 0) pdf = 1e-12;
                    logProb += Math.Log(pdf);
                }

                if (logProb > bestScore)
                {
                    bestScore = logProb;
                    best = label;
                }
            }

            return best;
        }
    }
}