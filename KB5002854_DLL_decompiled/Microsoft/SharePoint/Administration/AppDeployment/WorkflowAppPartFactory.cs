using System.Globalization;
using System.IO.Packaging;
using System.Reflection;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class WorkflowAppPartFactory
{
	internal static SPAppPart Create(PackagePart workflowPackagePart, Package package)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		WorkflowAppPartTypePersistedObject workflowAppPartTypePersistedObject = localOrThrow.GetObject(WorkflowAppPartConstants.WorkflowAppPartTypePersistedObjectGuid) as WorkflowAppPartTypePersistedObject;
		if (workflowAppPartTypePersistedObject == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowAppPartNotRegistered"));
		}
		string appPartAssemblyQualifiedTypeName = workflowAppPartTypePersistedObject.AppPartAssemblyQualifiedTypeName;
		if (string.IsNullOrEmpty(appPartAssemblyQualifiedTypeName))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "WorkflowAppPartNotRegistered"));
		}
		return ObjectInstanceCreator<SPAppPart>.CreateInstance(appPartAssemblyQualifiedTypeName, "WorkflowAppPartLoadError", new object[2] { workflowPackagePart, package }, BindingFlags.Default);
	}
}
