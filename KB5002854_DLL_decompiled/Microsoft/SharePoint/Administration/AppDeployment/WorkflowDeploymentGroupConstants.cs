using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class WorkflowDeploymentGroupConstants
{
	private static Guid workflowDeploymentGroupTypePersistedObjectGuid = new Guid("F0F5A80E-9FEB-4AAF-9E86-ABCF973D7881");

	public static Guid WorkflowDeploymentGroupTypePersistedObjectGuid => workflowDeploymentGroupTypePersistedObjectGuid;

	public static string WorkflowDeploymentGroupTypePersistedObjectName => "WorkflowDeploymentGroupTypePersistedObject";
}
