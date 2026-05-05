using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
	static void Main()
	{
		int[] data = {

		 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193,
		 188, 199, 62, 109, 105, 183, 110 };

		Array.Sort(data);
		int n = data.Length;
		//MEAN
		double sum = 0;
		for (int i = 0; i < n; i++)
			sum += data[i];
		double mean = sum / n;


		Console.WriteLine("MEAN =" + mean);

		//MEDIAN
		double median = 0;
		if (n % 2 == 0)
		{
			median = (data[n / 2 - 1] + data[n / (2)]) / 2.0;

		}
		else
		{
			median = data[n / 2];
		}
		Console.WriteLine("MEDIAN=" + median);

		//MODE

		int max = data[0];
		for (int i = 1; i < data.Length; i++)
		{
			if (data[i] > max)
				max = data[i];
		}


		int[] freq = new int[max + 1];


		for (int i = 0; i < data.Length; i++)
		{
			freq[data[i]]++;
		}


		int mode = data[0];
		int maxFreq = freq[mode];

		for (int i = 0; i < freq.Length; i++)
		{
			if (freq[i] > maxFreq)
			{
				maxFreq = freq[i];
				mode = i;
			}
		}

		Console.WriteLine("Mode = " + mode);


		// Variance
		double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();

		Console.WriteLine(" VAR=" + variance);
		//Percentile
		//int p= 20;

		//double pos = (p / 100.0) * (n - 1);
		//int index = (int)pos;

		//double percentile = data[index];
		// p = 50;

		//double pos2 = (p / 100.0) * (n - 1);
		//int index2 = (int)pos;

		//double percentile2 = data[index];


		//Console.WriteLine("P20=" + pos);
		//Console.WriteLine("P50=" + pos2);
		//PERCENTLE
		double GetPercentile(int[] data, double p)
		{
			Array.Sort(data);
			int n = data.Length;

			double pos = (p / 100.0) * (n - 1);
			int index = (int)pos;

			return data[index];
		}

		double P20 = GetPercentile(data, 20);
		double P50 = GetPercentile(data, 50);
		Console.WriteLine("P20 = " + P20);
		Console.WriteLine("P50 = " + P50);



		//Q
		double Q1 = GetPercentile(data, 25);
		double Q2 = median;
		double Q3 = GetPercentile(data, 75);
		Console.WriteLine("Q1=" + Q1);
		Console.WriteLine("Q2= " + Q2);
		Console.WriteLine("Q3 = " + Q3);

		//RANGE
		double range = data.Max() - data.Min();
		Console.WriteLine("RANGE=" + range);


		//IQR
		double iqr = Q3 - Q1;
		Console.WriteLine("IQR = " + iqr);

		//////double stdDev = variance
		//////for (int i = 0; i < n; i++)
		//////{
		//////	stdDev = 0.5 * (stdDev + variance / stdDev);
		//////}

		//////Console.WriteLine("stdDev = " + stdDev);
		double stdDev = Math.Sqrt(variance);
		Console.WriteLine("stdDev = " + stdDev);

		double sumDeviations = 0;

		for (int i = 0; i < data.Length; i++)
		{
			sumDeviations += (data[i] - mean);
		}



		Console.WriteLine("Sum of Deviations = " + sumDeviations);
		


		//second project


		double lower = Q1 - 1.5 * iqr;
		double upper = Q3 + 1.5 * iqr;
		Console.WriteLine("\nOUTLIERS:");

		for (int i = 0; i < n; i++)
		{
			if (data[i] < lower || data[i] > upper)
				Console.WriteLine(data[i] + " → OUTLIER");
			else
				Console.WriteLine(data[i] + " → NORMAL");
		}
	}



}
