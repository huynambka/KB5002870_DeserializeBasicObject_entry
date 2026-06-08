using System;
using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ImplicitMeasureParser
{
	private const string patternMember = "^(?<memberAggregation>.*?)\\(('(?<memberTable>[^']+?)'\\[(?<memberColumn>.+?)\\])\\)$";

	private const string PATTERN_VARIABLE_AGGREGATION = "memberAggregation";

	private const string PATTERN_VARIABLE_COLUMN = "memberColumn";

	private const string PATTERN_VARIABLE_TABLE = "memberTable";

	private const string COUNTA = "COUNTA";

	private const string SUMA = "SUMA";

	private const string STDEVS = "STDEV.S";

	private const string STDEVP = "STDEV.P";

	private const string VARS = "VAR.S";

	private const string VARP = "VAR.P";

	internal static string ParseAggregation(string expression)
	{
		return ParseGroup(expression, "memberAggregation");
	}

	internal static string ParseAggregatedColumn(string expression)
	{
		string text = ParseGroup(expression, "memberColumn");
		return text.Replace("]]", "]");
	}

	internal static DAXAggregation GetAggregation(string expression)
	{
		string text = ParseGroup(expression, "memberAggregation");
		if (text.Equals("SUMA", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.Sum;
		}
		if (text.Equals("COUNTA", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.Count;
		}
		if (text.Equals("STDEV.S", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.StdDev;
		}
		if (text.Equals("STDEV.P", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.StdDevp;
		}
		if (text.Equals("VAR.S", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.Var;
		}
		if (text.Equals("VAR.P", StringComparison.OrdinalIgnoreCase))
		{
			return DAXAggregation.Varp;
		}
		DAXAggregation dAXAggregation = (DAXAggregation)Enum.Parse(typeof(DAXAggregation), text, ignoreCase: true);
		if (Enum.IsDefined(typeof(DAXAggregation), dAXAggregation))
		{
			return dAXAggregation;
		}
		throw new ArgumentException("Fail to parse the aggregation");
	}

	private static string ParseGroup(string expression, string groupParameter)
	{
		Regex regex = new Regex("^(?<memberAggregation>.*?)\\(('(?<memberTable>[^']+?)'\\[(?<memberColumn>.+?)\\])\\)$");
		Match match = regex.Match(expression);
		if (match != null && match.Groups[groupParameter] != null && match.Groups[groupParameter].Value != null)
		{
			return match.Groups[groupParameter].Value;
		}
		return string.Empty;
	}
}
