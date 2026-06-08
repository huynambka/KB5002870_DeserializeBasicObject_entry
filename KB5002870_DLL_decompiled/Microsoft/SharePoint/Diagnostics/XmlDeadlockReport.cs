namespace Microsoft.SharePoint.Diagnostics;

internal sealed class XmlDeadlockReport : SqlExtendedEvent
{
	public string XmlReport { get; set; }

	public override string EventName => "sqlserver.xml_deadlock_report";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			XmlReport = value;
		}
	}
}
