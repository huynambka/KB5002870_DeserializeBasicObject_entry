using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

internal class RESTfulODataEntry : RESTfulODataItem
{
	public Uri EditLink { get; set; }

	public string ETag { get; set; }

	public Uri Id { get; set; }

	public IEnumerable<RESTfulODataProperty> Properties { get; set; }

	public Uri ReadLink { get; set; }

	public string TypeName { get; set; }
}
