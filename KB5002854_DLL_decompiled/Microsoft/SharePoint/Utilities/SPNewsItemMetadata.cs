using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "NewsItemMetaData", ServerTypeId = "97fd8a65-2b4d-4d93-a8bf-f2e9952ab5a0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPNewsItemMetadata
{
	[ClientCallable]
	internal string url { get; set; }

	[ClientCallable]
	internal Guid siteId { get; set; }

	[ClientCallable]
	internal Guid webId { get; set; }

	[ClientCallable]
	internal Guid uniqueId { get; set; }

	[ClientCallable]
	internal string title { get; set; }

	[ClientCallable]
	internal SPNewsItemType newsType { get; set; }

	[ClientCallable]
	internal string fileExtension { get; set; }

	[ClientCallable]
	internal string progId { get; set; }

	internal SPNewsItemMetadata()
	{
	}

	internal SPNewsItemMetadata(string url)
	{
		this.url = url;
		siteId = Guid.Empty;
		webId = Guid.Empty;
		uniqueId = Guid.Empty;
		title = string.Empty;
		newsType = SPNewsItemType.Link;
		fileExtension = string.Empty;
		progId = string.Empty;
	}

	internal SPNewsItemMetadata(string url, Guid siteId, Guid webId, Guid uniqueId, string title, SPNewsItemType newsType, string fileExtension, string progId)
	{
		this.url = url;
		this.siteId = siteId;
		this.webId = webId;
		this.uniqueId = uniqueId;
		this.title = title;
		this.newsType = newsType;
		this.fileExtension = fileExtension;
		this.progId = progId;
	}
}
