using System;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

public static class AuditOpticsUtils
{
	public static string Format<T>(T[] vals) where T : struct, IComparable, IFormattable, IConvertible
	{
		return Format(vals, 80);
	}

	public static string Format<T>(T[] vals, int bufferSize) where T : struct, IComparable, IFormattable, IConvertible
	{
		StringBuilder stringBuilder = new StringBuilder(bufferSize);
		if (vals != null)
		{
			bool flag = false;
			for (int i = 0; i < vals.Length; i++)
			{
				T val = vals[i];
				if (flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(val.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	public static string Format(bool val)
	{
		if (!val)
		{
			return "0";
		}
		return "1";
	}
}
