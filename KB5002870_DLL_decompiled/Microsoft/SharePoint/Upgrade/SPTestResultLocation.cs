using System;

namespace Microsoft.SharePoint.Upgrade;

public sealed class SPTestResultLocation
{
	public string Path { get; internal set; }

	public Guid SiteId { get; internal set; }

	public Guid WebId { get; internal set; }

	internal SPTestResultLocation(Guid siteId, Guid webId, string path)
	{
		SiteId = siteId;
		WebId = webId;
		Path = path;
	}
}
