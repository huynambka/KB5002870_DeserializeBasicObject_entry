using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class QueryTransformFunctions
{
	public const string Replacement = "isDocument:1 OR isDocument:0";

	private const string Field = "recommendedfor";

	private static List<string> Operators = new List<string> { "OR", "AND", "NOT", "NEAR" };

	[FunctionInfo("Replace all occurences of input field with a single field.")]
	[Groups("QueryTransform")]
	public static string SubstituteRecommendedforFields(string input)
	{
		if (string.IsNullOrEmpty(input) || input.IndexOf("recommendedfor") < 0 || (input.IndexOf('(') >= 0 && input.IndexOf(')') >= 0))
		{
			return "isDocument:1 OR isDocument:0";
		}
		string text = input.Substring(0, input.IndexOf("recommendedfor"));
		string text2 = input.Substring(input.LastIndexOf("recommendedfor"));
		input = (text + text2).Trim();
		string[] array = input.Split(' ');
		int num = array.Length;
		bool flag = array[0].StartsWith("recommendedfor");
		if (!flag && !array[num - 1].StartsWith("recommendedfor"))
		{
			return "isDocument:1 OR isDocument:0";
		}
		if (flag)
		{
			array[0] = string.Empty;
			if (num > 1 && Operators.Contains(array[1]))
			{
				array[1] = string.Empty;
			}
		}
		else
		{
			array[num - 1] = string.Empty;
			if (num > 1 && Operators.Contains(array[num - 2]))
			{
				array[num - 2] = string.Empty;
			}
		}
		string text3 = string.Join(" ", array).Trim();
		if (!text3.Equals(string.Empty))
		{
			return text3;
		}
		return "isDocument:1 OR isDocument:0";
	}
}
