using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "a6ab19cb-851d-4daf-b22c-dcbd221860bf", ValueObject = true)]
public class EnterpriseProjectTypeCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public Guid WorkflowAssociationId { get; set; }

	[ClientCallableProperty]
	public string WorkflowAssociationName { get; set; }

	[ClientCallableProperty]
	public bool IsDefault { get; set; }

	[ClientCallableProperty]
	public Guid ProjectPlanTemplateId { get; set; }

	[ClientCallableProperty]
	public string WorkspaceTemplateName { get; set; }

	[ClientCallableProperty]
	public int Order { get; set; }

	[ClientCallableProperty]
	public string ImageUrl { get; set; }

	[ClientCallableProperty]
	public bool IsManaged { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<ProjectDetailPageCreationInformation> ProjectDetailPages { get; set; }

	[ClientCallableProperty]
	public EnterpriseProjectTypeSiteCreationOptions SiteCreationOption { get; set; }

	[ClientCallableProperty]
	public string SiteCreationURL { get; set; }

	[ClientCallableProperty]
	public bool PermissionSyncEnable { get; set; }

	[ClientCallableProperty]
	public bool TaskListSyncEnable { get; set; }

	[ClientCallableProperty]
	public uint WorkspaceTemplateLCID { get; set; }

	[ClientCallableProperty]
	public int ProjectIdMinDigit { get; set; }

	[ClientCallableProperty]
	public int ProjectIdSeed { get; set; }

	[ClientCallableProperty]
	public string ProjectIdPostfix { get; set; }

	[ClientCallableProperty]
	public string ProjectIdPrefix { get; set; }
}
