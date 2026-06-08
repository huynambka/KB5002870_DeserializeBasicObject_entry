using System;

namespace Microsoft.SharePoint.Utilities;

internal class NegativeArray
{
	private int[] positive;

	private int[] negative;

	public int MaxIndex => positive.Length - 1;

	public int this[int index]
	{
		get
		{
			if (index >= 0 && index <= MaxIndex)
			{
				return positive[index];
			}
			if (index >= -MaxIndex)
			{
				return negative[-index - 1];
			}
			throw new ArgumentOutOfRangeException();
		}
		set
		{
			if (index >= 0 && index <= MaxIndex)
			{
				positive[index] = value;
				return;
			}
			if (index >= -MaxIndex)
			{
				negative[-index - 1] = value;
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public NegativeArray(int maxIndex)
	{
		positive = new int[maxIndex + 1];
		negative = new int[maxIndex];
	}

	public NegativeArray(int maxIndex, NegativeArray source)
	{
		positive = new int[maxIndex + 1];
		negative = new int[maxIndex];
		for (int i = -source.MaxIndex; i <= source.MaxIndex; i++)
		{
			this[i] = source[i];
		}
	}
}
