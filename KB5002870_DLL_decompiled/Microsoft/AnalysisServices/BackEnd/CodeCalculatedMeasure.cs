using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CodeCalculatedMeasure
{
	private const string pattern = "CREATE MEASURE.*?['](?<tableName>.*?)[']\\[(?<measureName>.*?)\\]=.*?";

	internal const string PATTERN_VARIABLE_MEASURE_NAME = "measureName";

	internal const string PATTERN_VARIABLE_TABLE_NAME = "tableName";

	internal string Name { get; set; }

	internal string Table { get; set; }

	internal string Expression { get; set; }

	internal int ExpressionStartOffset { get; set; }

	internal int ExpressionEndOffset { get; set; }

	private void ParseForTableAndMeasureName(string commandText)
	{
		Regex regex = new Regex("CREATE MEASURE.*?['](?<tableName>.*?)[']\\[(?<measureName>.*?)\\]=.*?");
		Match match = regex.Match(commandText);
		if (match != null && match.Groups["tableName"] != null && match.Groups["tableName"].Value != null)
		{
			Table = match.Groups["tableName"].Value.ToString();
		}
		if (match != null && match.Groups["measureName"] != null && match.Groups["measureName"].Value != null)
		{
			Name = match.Groups["measureName"].Value.ToString();
		}
	}

	private void GetExpression(string commandText)
	{
		string expression = string.Empty;
		int num = commandText.IndexOf('=');
		int length = commandText.Length;
		if (num > 0 && length > 0 && length > num)
		{
			expression = commandText.Substring(num + 1, length - num - 1);
		}
		Expression = expression;
		ExpressionStartOffset = num + 1;
		ExpressionEndOffset = length;
	}

	internal static CodeCalculatedMeasure ParseMeasure(string commandText)
	{
		CodeCalculatedMeasure codeCalculatedMeasure = new CodeCalculatedMeasure();
		string commandText2 = commandText.Replace("----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n", "").Replace("\r\n", "");
		codeCalculatedMeasure.ParseForTableAndMeasureName(commandText);
		codeCalculatedMeasure.GetExpression(commandText2);
		return codeCalculatedMeasure;
	}
}
