using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUserCodeWorkflowContext
{
	public string SiteUrl { get; set; }

	public string WebUrl { get; set; }

	public Guid ListId { get; set; }

	public int ItemId { get; set; }

	public int AssociatorUserId { get; set; }

	public int InitiatorUserId { get; set; }

	public string AssociationCategoryName { get; set; }

	public string AssociationTitle { get; set; }

	public DateTime LastRunDateTime { get; set; }

	public DateTime StartedDateTime { get; set; }

	public Guid WorkflowInstanceId { get; set; }

	public string WorkflowStatusUrl { get; set; }

	public string ItemName { get; set; }

	public bool AllowManual { get; set; }

	public bool PermissionsManual { get; set; }

	public bool AutoStartCreate { get; set; }

	public bool AutoStartChange { get; set; }

	public bool AllowDefaultContentApproval { get; set; }

	public string CurrentWebUrl { get; set; }

	public string CurrentItemUrl { get; set; }
}
