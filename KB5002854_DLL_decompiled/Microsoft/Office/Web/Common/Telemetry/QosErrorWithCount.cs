namespace Microsoft.Office.Web.Common.Telemetry;

internal class QosErrorWithCount
{
	public long Count { get; set; }

	public QosError Error { get; set; }

	public QosErrorWithCount(QosError error)
	{
		Error = error;
		Count = 0L;
	}
}
