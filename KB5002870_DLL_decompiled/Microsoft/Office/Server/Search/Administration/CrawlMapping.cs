using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawlMapping
{
	private CrawlMappingCollection parent;

	private Uri source;

	private Uri target;

	public Uri Source => source;

	public Uri Target => target;

	internal CrawlMapping(CrawlMappingCollection parent, string source, string target)
	{
		this.parent = parent;
		this.source = new Uri(source);
		this.target = new Uri(target);
	}

	public void Delete()
	{
		parent.Remove(this);
	}
}
