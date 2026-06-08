using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Project;

[ClientCallableType(Name = "MyRecsCacheBlob", ServerTypeId = "{29F2BE9D-493F-433f-9F2E-ADBCB814FD36}", ValueObject = true)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CacheBlob
{
	[ClientCallable]
	public ProjectDiscoveryQueryInfo QueryInfo { get; set; }

	[ClientCallable]
	public string Query { get; set; }

	[ClientCallable]
	public string FillInQuery { get; set; }

	[ClientCallable]
	public string SortBy { get; set; }

	[ClientCallable]
	public string FillInSortBy { get; set; }

	[ClientCallable]
	public string Result { get; set; }

	[ClientCallable]
	public DateTime DateCached { get; set; }
}
