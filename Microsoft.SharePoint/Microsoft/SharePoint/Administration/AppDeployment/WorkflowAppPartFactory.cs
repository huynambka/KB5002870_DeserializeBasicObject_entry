using System;
using System.Globalization;
using System.IO.Packaging;
using System.Reflection;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D24 RID: 3364
	internal static class WorkflowAppPartFactory
	{
		// Token: 0x06008F99 RID: 36761 RVA: 0x003E55B4 File Offset: 0x003E37B4
		internal static SPAppPart Create(PackagePart workflowPackagePart, Package package)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			WorkflowAppPartTypePersistedObject workflowAppPartTypePersistedObject = localOrThrow.GetObject(WorkflowAppPartConstants.WorkflowAppPartTypePersistedObjectGuid) as WorkflowAppPartTypePersistedObject;
			if (workflowAppPartTypePersistedObject == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowAppPartNotRegistered", new object[0]));
			}
			string appPartAssemblyQualifiedTypeName = workflowAppPartTypePersistedObject.AppPartAssemblyQualifiedTypeName;
			if (string.IsNullOrEmpty(appPartAssemblyQualifiedTypeName))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowAppPartNotRegistered", new object[0]));
			}
			return ObjectInstanceCreator<SPAppPart>.CreateInstance(appPartAssemblyQualifiedTypeName, "WorkflowAppPartLoadError", new object[] { workflowPackagePart, package }, BindingFlags.Default);
		}
	}
}
