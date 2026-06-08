namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal abstract class SpreadsheetMLSharedResource
{
	protected string key;

	public string Key => key;

	public abstract bool IsEmpty { get; }
}
