using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContentSourceDescr
{
	public string SearchServiceApplicationName { get; set; }

	public Guid SearchServiceApplicationId { get; set; }

	public string ContentSourceName { get; set; }

	public long ContentSourceId { get; set; }

	public string SearchServiceApplicationNameGuid { get; set; }
}
