using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FullTextCrawlStarted : SqlDenaliExtendedEvent
{
	public SqlserverFullTextCrawlOperation CrawlOperation { get; set; }

	public int ObjectId { get; set; }

	public uint DatabaseId { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.full_text_crawl_started";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CrawlOperation = (SqlserverFullTextCrawlOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseName = value;
			break;
		}
	}
}
