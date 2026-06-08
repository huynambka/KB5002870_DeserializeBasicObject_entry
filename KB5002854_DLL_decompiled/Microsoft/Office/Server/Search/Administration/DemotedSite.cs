using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DemotedSite
{
	private Uri url;

	internal DemotedSiteCollection parent;

	[DataMember]
	public Uri Url
	{
		get
		{
			return url;
		}
		private set
		{
			url = value;
		}
	}

	[Obsolete]
	public int CrawledDocumentCount => 0;

	internal DemotedSite(string url, DemotedSiteCollection parent)
	{
		this.url = new Uri(url);
		this.parent = parent;
	}

	public void Delete()
	{
		parent.Remove(this);
	}
}
