using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogImmediacyInfo
{
	public string QueryString { get; set; }

	public string Title { get; set; }

	public string Url { get; set; }

	public string UserName { get; set; }

	public Guid TenantId { get; set; }

	public int LCID { get; set; }

	public Guid SiteGuid { get; set; }

	public Guid WebGuid { get; set; }

	public Guid SourceId { get; set; }
}
