using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal;

[ClientCallableType(Name = "FormsCustomization", ScriptClientNamespace = "SP.Internal", ServerTypeId = "{CF8E0D3E-5FE2-4C60-9A2B-FDB5A9D7DF45}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFormsCustomization
{
	public interface IFormsCustomization
	{
		SPConnectorResult SetApp(SPContext context, string listName, string appId);

		SPConnectorResult ClearApp(SPContext context, string listName);

		SPConnectorResult ActivateApp(SPContext context, string listName, AppRenderInfo appRenderInfo, string additionalData, string formsCacheInfo, string contentTypeId);

		SPConnectorResult DeactivateApp(SPContext context, string listName, string contentTypeId);

		IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow);

		SPConnectorResult CanCustomizeForms(SPContext context, string listName);

		SPConnectorResult GetPowerAppsFormDesignUrl(SPContext context, string listName, SPVisualizationAppTarget visualizationTarget);
	}

	private static IFormsCustomization FormsCustomization => CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FormsCustomization") as IFormsCustomization;

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult SetApp(string listName, string appId)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(22410913u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:SetApp - Calling FormsCustomization module.");
		sPConnectorResult = FormsCustomization.SetApp(SPContext.Current, listName, appId);
		ULS.SendTraceTag(22410914u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:SetApp - Returning from FormsCustomization module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult ClearApp(string listName)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(22410944u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ClearApp - Calling FormsCustomization module.");
		sPConnectorResult = FormsCustomization.ClearApp(SPContext.Current, listName);
		ULS.SendTraceTag(22410945u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ClearApp - Returning from FormsCustomization module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult ActivateApp(string listName, AppRenderInfo appRenderInfo = null, string additionalData = null, string formsCacheInfo = null)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(22410947u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ActivateApp - Calling FormsCustomization module.");
		sPConnectorResult = FormsCustomization.ActivateApp(SPContext.Current, listName, appRenderInfo, additionalData, formsCacheInfo, null);
		ULS.SendTraceTag(22410948u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ActivateApp - Returning from FormsCustomization module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static void DeactivateApp(string listName)
	{
		ULS.SendTraceTag(22410950u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DeactivateApp - Calling FormsCustomization module.");
		FormsCustomization.DeactivateApp(SPContext.Current, listName, null);
		ULS.SendTraceTag(22410951u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DeactivateApp - Returning from FormsCustomization module.");
	}

	internal static IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow = false)
	{
		ULS.SendTraceTag(22410953u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormData - Calling FormsCustomization module.");
		IPowerAppsFormInfo powerAppsFormData = FormsCustomization.GetPowerAppsFormData(list, noThrow);
		ULS.SendTraceTag(22410954u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormData - Returning from FormsCustomization module.");
		return powerAppsFormData;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static SPConnectorResult CanCustomizeForms(string listName)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(22410956u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DoesUserHavePermissions - Calling FormsCustomization module.");
		sPConnectorResult = FormsCustomization.CanCustomizeForms(SPContext.Current, listName);
		ULS.SendTraceTag(22410957u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DoesUserHavePermissions - Returning from FormsCustomization module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static SPConnectorResult GetPowerAppsFormDesignUrl(string listName, SPVisualizationAppTarget visualizationTarget)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(22561288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormDesignUrl - Calling FormsCustomization module.");
		sPConnectorResult = FormsCustomization.GetPowerAppsFormDesignUrl(SPContext.Current, listName, visualizationTarget);
		ULS.SendTraceTag(22561289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormDesignUrl - Returning from FormsCustomization module.");
		return sPConnectorResult;
	}
}
