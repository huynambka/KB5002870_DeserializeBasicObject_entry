using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class WorkflowDeploymentGroupFactory
{
	internal static SPAppDeploymentGroup Create(List<SPAppPart> workflowAppParts)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		WorkflowDeploymentGroupTypePersistedObject workflowDeploymentGroupTypePersistedObject = localOrThrow.GetObject(WorkflowDeploymentGroupConstants.WorkflowDeploymentGroupTypePersistedObjectGuid) as WorkflowDeploymentGroupTypePersistedObject;
		if (workflowDeploymentGroupTypePersistedObject == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowDeploymentGroupNotRegistered"));
		}
		string deploymentGroupAssemblyQualifiedTypeName = workflowDeploymentGroupTypePersistedObject.DeploymentGroupAssemblyQualifiedTypeName;
		if (string.IsNullOrEmpty(deploymentGroupAssemblyQualifiedTypeName))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowDeploymentGroupNotRegistered"));
		}
		return ObjectInstanceCreator<SPAppDeploymentGroup>.CreateInstance(deploymentGroupAssemblyQualifiedTypeName, "WorkflowDeploymentGroupLoadError", new object[1] { workflowAppParts }, BindingFlags.Default);
	}
}
