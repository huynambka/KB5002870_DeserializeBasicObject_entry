using System;

namespace Microsoft.Office.Server.Search.ClickPredict.Gaussians;

public class GaussianRandomSampler : ISampler
{
	private Random rand;

	private bool buffered;

	private double buffer;

	public GaussianRandomSampler(int seed)
	{
		rand = new Random(seed);
	}

	public double NextDouble()
	{
		if (buffered)
		{
			buffered = false;
			return buffer;
		}
		double num = rand.NextDouble();
		double num2 = rand.NextDouble();
		while (num == 0.0 || num2 == 0.0)
		{
			num = rand.NextDouble();
			num2 = rand.NextDouble();
		}
		double num3 = Math.Sqrt(-2.0 * Math.Log(num));
		double result = num3 * Math.Sin(Math.PI * 2.0 * num2);
		buffer = num3 * Math.Cos(Math.PI * 2.0 * num2);
		buffered = true;
		return result;
	}
}
