using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class MdxSupportKpi
{
	public string Goal { get; set; }

	public string Status { get; set; }

	public string Trend { get; set; }

	public string StatusGraphic { get; set; }

	public string TrendGraphic { get; set; }

	public static string MdxKpiReference(string kpiName)
	{
		return string.Format(CultureInfo.InvariantCulture, "KPIs.[{0}]", SandboxNameValidators.EscapeCharacters(kpiName, ']'));
	}
}
