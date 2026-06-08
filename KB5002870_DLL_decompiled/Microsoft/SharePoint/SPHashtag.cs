using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Hashtag", ServerTypeId = "{CDD68411-BC1E-46F6-ACC6-9FB857454976}", ValueObject = true, IsBeta = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHashtag
{
	[ClientCallable]
	public string Actor { get; set; }

	[ClientCallable]
	public string Application { get; set; }

	[ClientCallable]
	public DateTime Timestamp { get; set; }

	[ClientCallable]
	public string Label { get; set; }
}
