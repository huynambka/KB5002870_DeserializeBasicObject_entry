using System;

namespace Microsoft.SharePoint.Client;

internal class RESTfulODataNavigationLink
{
	public bool? IsCollection { get; set; }

	public string Name { get; set; }

	public Uri Url { get; set; }
}
