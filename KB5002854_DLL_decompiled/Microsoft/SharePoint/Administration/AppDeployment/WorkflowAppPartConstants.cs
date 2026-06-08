using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class WorkflowAppPartConstants
{
	private static Guid workflowAppPartTypePersistedObjectGuid = new Guid("4527F25C-501E-41E6-9DDF-67FF26BB9100");

	public static Guid WorkflowAppPartTypePersistedObjectGuid => workflowAppPartTypePersistedObjectGuid;

	public static string WorkflowAppPartTypePersistedObjectName => "WorkflowAppPartTypePersistedObject";
}
