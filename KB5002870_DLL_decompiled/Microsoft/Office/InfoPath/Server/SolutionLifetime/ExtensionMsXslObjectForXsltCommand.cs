using System;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionMsXslObjectForXsltCommand
{
	internal ExtensionMsXslObjectForXsltCommand()
	{
	}

	public static object string_compare(string arg1)
	{
		return StringCompareInternal(new object[1] { arg1 });
	}

	public static object string_compare(string arg1, string arg2)
	{
		return StringCompareInternal(new object[2] { arg1, arg2 });
	}

	public static object string_compare(string arg1, string arg2, string arg3)
	{
		return StringCompareInternal(new object[3] { arg1, arg2, arg3 });
	}

	public static object string_compare(string arg1, string arg2, string arg3, string arg4)
	{
		return StringCompareInternal(new object[4] { arg1, arg2, arg3, arg4 });
	}

	internal static object StringCompareInternal(object[] args)
	{
		string[] array = new string[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] is XPathNodeIterator xPathNodeIterator)
			{
				if (xPathNodeIterator.Count == 0)
				{
					array[i] = string.Empty;
					continue;
				}
				if (!xPathNodeIterator.MoveNext())
				{
					throw new InvalidOperationException();
				}
				array[i] = xPathNodeIterator.Current.Value;
			}
			else if (args[i] == null)
			{
				array[i] = string.Empty;
			}
			else
			{
				array[i] = args[i].ToString();
			}
		}
		return Math.Sign(string.Compare(array[0], array[1], StringComparison.Ordinal));
	}
}
