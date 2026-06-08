using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class StringShrinker
{
	private string string1;

	private string string2;

	private int size;

	public static object ShrinkString(string value)
	{
		if (value != null && value.Length > 1020 && value.Length < 40000)
		{
			return new StringShrinker(value);
		}
		return value;
	}

	private StringShrinker(string value)
	{
		checked
		{
			int num = CachedObjectUtils.PreviousPowerOfTwo(value.Length) - 4;
			string1 = value.Substring(0, num);
			size += CachedObjectUtils.NextPowerOfTwo(num);
			if (string1.Length != value.Length)
			{
				string2 = value.Substring(num);
				size += CachedObjectUtils.NextPowerOfTwo(value.Length - num);
			}
		}
	}

	public override string ToString()
	{
		if (string2 != null)
		{
			return string1 + string2;
		}
		return string1;
	}

	public int GetEstimatedSize()
	{
		return checked(size * 2 + 3 * IntPtr.Size);
	}
}
