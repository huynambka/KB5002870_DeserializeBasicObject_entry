namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedString : SpreadsheetMLSharedResource
{
	private string stringValue;

	public string StringValue => stringValue;

	public override bool IsEmpty => string.IsNullOrEmpty(stringValue);

	public SharedString(string stringValue)
	{
		this.stringValue = stringValue;
		if (this.stringValue == null)
		{
			this.stringValue = string.Empty;
		}
		key = this.stringValue;
	}
}
