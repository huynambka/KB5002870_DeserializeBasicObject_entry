using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyRefinementNodeInfo
{
	public string DisplayName { get; set; }

	public string TopicPageUrl { get; set; }

	public string TopicPageQueryString { get; set; }

	public Guid Id { get; set; }
}
