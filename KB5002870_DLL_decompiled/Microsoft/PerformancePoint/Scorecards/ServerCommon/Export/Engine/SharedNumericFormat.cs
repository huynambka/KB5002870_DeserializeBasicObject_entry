namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedNumericFormat : SpreadsheetMLSharedResource
{
	private string numericFormat;

	public string NumericFormat => numericFormat;

	public override bool IsEmpty => string.IsNullOrEmpty(numericFormat);

	public SharedNumericFormat(string numericFormat)
	{
		this.numericFormat = numericFormat;
		key = numericFormat;
	}
}
