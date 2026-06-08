using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CodeScriptKPI
{
	private const string patternKpiName = "CREATE KPI CURRENTCUBE.*?\\[(?<kpiName>.*?)\\] AS Measures.*?";

	private const string patternAssociatedMeasureGroup = "CREATE KPI CURRENTCUBE.*?, ASSOCIATED_MEASURE_GROUP = '(?<annotationValue>.*?)'.*?";

	private const string patternGoal = "CREATE KPI CURRENTCUBE.*?, GOAL = Measures.\\[(?<annotationValue>.*?)\\].*?";

	private const string patternStatus = "CREATE KPI CURRENTCUBE.*?, STATUS = Measures.\\[(?<annotationValue>.*?)\\].*?";

	private const string patternTrend = "CREATE KPI CURRENTCUBE.*?, TREND = Measures.\\[(?<annotationValue>.*?)\\].*?";

	private const string patternStatusGraphic = "CREATE KPI CURRENTCUBE.*?, STATUS_GRAPHIC = '(?<annotationValue>.*?)'.*?";

	private const string patternTrendGraphic = "CREATE KPI CURRENTCUBE.*?, TREND_GRAPHIC = '(?<annotationValue>.*?)'.*?";

	internal const string ASSOCIATED_MEASURE_GROUP = "ASSOCIATED_MEASURE_GROUP";

	internal const string GOAL = "GOAL";

	internal const string STATUS = "STATUS";

	internal const string TREND = "TREND";

	internal const string STATUS_GRAPHIC = "STATUS_GRAPHIC";

	internal const string TREND_GRAPHIC = "TREND_GRAPHIC";

	internal const string PATTERN_VARIABLE_ANNOTATION_VALUE = "annotationValue";

	internal const string PATTERN_VARIABLE_KPI_NAME = "kpiName";

	internal string Name { get; set; }

	internal string AssociatedMeasureGroup { get; set; }

	internal string Expression { get; set; }

	internal string Goal { get; set; }

	internal string Status { get; set; }

	internal string StatusGraphic { get; set; }

	internal string Trend { get; set; }

	internal string TrendGraphic { get; set; }

	private string GetKPIAnnotationValue(string commandText, string annotationName, string patternAnnotation)
	{
		if (patternAnnotation != null)
		{
			Regex regex = new Regex(patternAnnotation, RegexOptions.Compiled);
			Match match = regex.Match(commandText);
			return match.Groups["annotationValue"].Value.ToString();
		}
		return null;
	}

	private string GetKpiName(string commandText)
	{
		Regex regex = new Regex("CREATE KPI CURRENTCUBE.*?\\[(?<kpiName>.*?)\\] AS Measures.*?", RegexOptions.Compiled);
		Match match = regex.Match(commandText);
		return match.Groups["kpiName"].Value.ToString();
	}

	internal static CodeScriptKPI ParseKpi(string commandText)
	{
		CodeScriptKPI codeScriptKPI = new CodeScriptKPI();
		codeScriptKPI.Name = codeScriptKPI.GetKpiName(commandText);
		codeScriptKPI.AssociatedMeasureGroup = codeScriptKPI.GetKPIAnnotationValue(commandText, "ASSOCIATED_MEASURE_GROUP", "CREATE KPI CURRENTCUBE.*?, ASSOCIATED_MEASURE_GROUP = '(?<annotationValue>.*?)'.*?");
		codeScriptKPI.Goal = codeScriptKPI.GetKPIAnnotationValue(commandText, "GOAL", "CREATE KPI CURRENTCUBE.*?, GOAL = Measures.\\[(?<annotationValue>.*?)\\].*?");
		codeScriptKPI.Status = codeScriptKPI.GetKPIAnnotationValue(commandText, "STATUS", "CREATE KPI CURRENTCUBE.*?, STATUS = Measures.\\[(?<annotationValue>.*?)\\].*?");
		codeScriptKPI.Trend = codeScriptKPI.GetKPIAnnotationValue(commandText, "TREND", "CREATE KPI CURRENTCUBE.*?, TREND = Measures.\\[(?<annotationValue>.*?)\\].*?");
		codeScriptKPI.StatusGraphic = codeScriptKPI.GetKPIAnnotationValue(commandText, "STATUS_GRAPHIC", "CREATE KPI CURRENTCUBE.*?, STATUS_GRAPHIC = '(?<annotationValue>.*?)'.*?");
		codeScriptKPI.TrendGraphic = codeScriptKPI.GetKPIAnnotationValue(commandText, "TREND_GRAPHIC", "CREATE KPI CURRENTCUBE.*?, TREND_GRAPHIC = '(?<annotationValue>.*?)'.*?");
		return codeScriptKPI;
	}
}
