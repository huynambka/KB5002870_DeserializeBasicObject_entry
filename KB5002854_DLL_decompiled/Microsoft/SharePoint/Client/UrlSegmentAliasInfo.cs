using System;

namespace Microsoft.SharePoint.Client;

internal class UrlSegmentAliasInfo
{
	public string Target { get; set; }

	public Type ResourceType { get; set; }

	public bool ExcludedFromServiceDocument { get; set; }
}
