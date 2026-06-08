using System;

namespace Microsoft.Office.Web.Common.Util;

public static class BuildVersionUtil
{
	public const string HeaderName = "X-OfficeVersion";

	public const string QueryParamName = "build";

	public const string Automation = "13.0.0.0";

	public const string Office14 = "14.0.0.0";

	public const string Office15 = "15.0.0.0";

	public static bool IsAutomation(string build)
	{
		return "13.0.0.0".Equals(build, StringComparison.InvariantCulture);
	}

	public static int CompareTo(string buildA, string buildB, bool ignoreMinorBuildNumber = true)
	{
		string[] array = buildA.Split('.');
		string[] array2 = buildB.Split('.');
		if (array.Length != 4 || array2.Length != 4)
		{
			throw new ArgumentException($"The builds should both have 4 arguments.  buildA:{buildA} has {array.Length} arguments, buildB:{buildB} has {array2.Length} arguments");
		}
		checked
		{
			int num = (ignoreMinorBuildNumber ? (array.Length - 1) : array.Length);
			for (int i = 0; i < num; i++)
			{
				ParseTerms(array, array2, i, out var termA, out var termB);
				int num2 = termA.CompareTo(termB);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return 0;
		}
	}

	private static void ParseTerms(string[] termsA, string[] termsB, int index, out int termA, out int termB)
	{
		termA = ParseTerm(termsA, index);
		termB = ParseTerm(termsB, index);
	}

	private static int ParseTerm(string[] terms, int index)
	{
		if (!int.TryParse(terms[index], out var result))
		{
			throw new ArgumentException(string.Format("Argument {0} is not a valid build", string.Join(".", terms)));
		}
		return result;
	}
}
