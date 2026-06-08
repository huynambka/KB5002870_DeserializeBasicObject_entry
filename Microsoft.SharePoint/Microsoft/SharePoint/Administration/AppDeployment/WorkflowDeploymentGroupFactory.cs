using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D27 RID: 3367
	internal static class WorkflowDeploymentGroupFactory
	{
		// Token: 0x06008FA1 RID: 36769 RVA: 0x003E5688 File Offset: 0x003E3888
		internal static SPAppDeploymentGroup Create(List<SPAppPart> workflowAppParts)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			WorkflowDeploymentGroupTypePersistedObject workflowDeploymentGroupTypePersistedObject = localOrThrow.GetObject(WorkflowDeploymentGroupConstants.WorkflowDeploymentGroupTypePersistedObjectGuid) as WorkflowDeploymentGroupTypePersistedObject;
			if (workflowDeploymentGroupTypePersistedObject == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowDeploymentGroupNotRegistered", new object[0]));
			}
			string deploymentGroupAssemblyQualifiedTypeName = workflowDeploymentGroupTypePersistedObject.DeploymentGroupAssemblyQualifiedTypeName;
			if (string.IsNullOrEmpty(deploymentGroupAssemblyQualifiedTypeName))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowDeploymentGroupNotRegistered", new object[0]));
			}
			return ObjectInstanceCreator<SPAppDeploymentGroup>.CreateInstance(deploymentGroupAssemblyQualifiedTypeName, "WorkflowDeploymentGroupLoadError", new object[] { workflowAppParts }, BindingFlags.Default);
		}
	}
}
