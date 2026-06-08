using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FullTextCrawlStopped : SqlDenaliExtendedEvent
{
	public int ObjectId { get; set; }

	public uint DatabaseId { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.full_text_crawl_stopped";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseName = value;
			break;
		}
	}
}
