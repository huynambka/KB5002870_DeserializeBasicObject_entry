using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public class DefaultFormattingAlgorithm : NumberFormattingAlgorithm
{
	public override string FormatValue(decimal raw, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		base.FormatValue(raw, properties, currentCulture);
		return string.Format(currentCulture.NumberFormat, "{0:G}", new object[1] { raw });
	}
}
