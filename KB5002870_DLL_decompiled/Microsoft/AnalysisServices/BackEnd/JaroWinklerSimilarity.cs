using System;
using System.Collections;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class JaroWinklerSimilarity : ITokenSimilarityFunction
{
	public double GetTokenSimilarity(string x, string y)
	{
		if (string.IsNullOrEmpty(x))
		{
			return 0.0;
		}
		if (string.IsNullOrEmpty(y))
		{
			return 0.0;
		}
		int length = x.Length;
		int length2 = y.Length;
		int num = Math.Max(length, length2) / 2 - 1;
		if (num < 0)
		{
			num = 0;
		}
		BitArray bitArray = new BitArray(length);
		BitArray bitArray2 = new BitArray(length2);
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			int num3 = ((i >= num) ? (i - num) : 0);
			int num4 = i + num;
			if (num4 >= length2)
			{
				num4 = length2 - 1;
			}
			char c = x[i];
			for (int j = num3; j <= num4; j++)
			{
				if (c == y[j] && !bitArray2[j])
				{
					bitArray[i] = true;
					bitArray2[j] = true;
					num2++;
					break;
				}
			}
		}
		if (num2 == 0)
		{
			return 0.0;
		}
		int num5 = 0;
		int k = 0;
		int l = 0;
		for (int m = 0; m < num2; m++)
		{
			for (; !bitArray[k]; k++)
			{
			}
			for (; !bitArray2[l]; l++)
			{
			}
			if (x[k] != y[l])
			{
				num5++;
			}
			k++;
			l++;
		}
		num5 /= 2;
		double num6 = ((double)num2 / (double)length + (double)num2 / (double)length2 + (double)(num2 - num5) / (double)num2) / 3.0;
		if (num6 > 0.7)
		{
			int num7 = Math.Min(Math.Min(length, length2), 4);
			int n;
			for (n = 0; n < num7 && x[n] == y[n]; n++)
			{
			}
			if (n > 0)
			{
				num6 += (double)n * 0.1 * (1.0 - num6);
			}
		}
		return num6;
	}
}
