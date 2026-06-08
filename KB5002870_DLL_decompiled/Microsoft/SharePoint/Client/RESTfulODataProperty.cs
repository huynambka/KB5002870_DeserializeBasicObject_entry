using System;

namespace Microsoft.SharePoint.Client;

internal class RESTfulODataProperty
{
	public string Name { get; set; }

	public object Value { get; set; }

	internal Type CollectionChildItemType { get; set; }
}
