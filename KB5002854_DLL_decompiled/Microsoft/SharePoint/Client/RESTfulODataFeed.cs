using System;

namespace Microsoft.SharePoint.Client;

internal class RESTfulODataFeed : RESTfulODataItem
{
	public long? Count { get; set; }

	public Uri Id { get; set; }

	public Uri NextPageLink { get; set; }
}
