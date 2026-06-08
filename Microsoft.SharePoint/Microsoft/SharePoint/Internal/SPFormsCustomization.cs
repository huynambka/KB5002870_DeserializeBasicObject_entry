using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200149A RID: 5274
	[ClientCallableType(Name = "FormsCustomization", ScriptClientNamespace = "SP.Internal", ServerTypeId = "{CF8E0D3E-5FE2-4C60-9A2B-FDB5A9D7DF45}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPFormsCustomization
	{
		// Token: 0x17004160 RID: 16736
		// (get) Token: 0x0600D5D0 RID: 54736 RVA: 0x00549C43 File Offset: 0x00547E43
		private static SPFormsCustomization.IFormsCustomization FormsCustomization
		{
			get
			{
				return CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FormsCustomization") as SPFormsCustomization.IFormsCustomization;
			}
		}

		// Token: 0x0600D5D1 RID: 54737 RVA: 0x00549C54 File Offset: 0x00547E54
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult SetApp(string listName, string appId)
		{
			ULS.SendTraceTag(22410913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:SetApp - Calling FormsCustomization module.");
			SPConnectorResult spconnectorResult = SPFormsCustomization.FormsCustomization.SetApp(SPContext.Current, listName, appId);
			ULS.SendTraceTag(22410914U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:SetApp - Returning from FormsCustomization module.");
			return spconnectorResult;
		}

		// Token: 0x0600D5D2 RID: 54738 RVA: 0x00549CA4 File Offset: 0x00547EA4
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult ClearApp(string listName)
		{
			ULS.SendTraceTag(22410944U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ClearApp - Calling FormsCustomization module.");
			SPConnectorResult spconnectorResult = SPFormsCustomization.FormsCustomization.ClearApp(SPContext.Current, listName);
			ULS.SendTraceTag(22410945U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ClearApp - Returning from FormsCustomization module.");
			return spconnectorResult;
		}

		// Token: 0x0600D5D3 RID: 54739 RVA: 0x00549CF4 File Offset: 0x00547EF4
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult ActivateApp(string listName, AppRenderInfo appRenderInfo = null, string additionalData = null, string formsCacheInfo = null)
		{
			ULS.SendTraceTag(22410947U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ActivateApp - Calling FormsCustomization module.");
			SPConnectorResult spconnectorResult = SPFormsCustomization.FormsCustomization.ActivateApp(SPContext.Current, listName, appRenderInfo, additionalData, formsCacheInfo, null);
			ULS.SendTraceTag(22410948U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:ActivateApp - Returning from FormsCustomization module.");
			return spconnectorResult;
		}

		// Token: 0x0600D5D4 RID: 54740 RVA: 0x00549D45 File Offset: 0x00547F45
		[ClientCallableMethod(IsBeta = true)]
		internal static void DeactivateApp(string listName)
		{
			ULS.SendTraceTag(22410950U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DeactivateApp - Calling FormsCustomization module.");
			SPFormsCustomization.FormsCustomization.DeactivateApp(SPContext.Current, listName, null);
			ULS.SendTraceTag(22410951U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DeactivateApp - Returning from FormsCustomization module.");
		}

		// Token: 0x0600D5D5 RID: 54741 RVA: 0x00549D88 File Offset: 0x00547F88
		internal static IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow = false)
		{
			ULS.SendTraceTag(22410953U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormData - Calling FormsCustomization module.");
			IPowerAppsFormInfo powerAppsFormData = SPFormsCustomization.FormsCustomization.GetPowerAppsFormData(list, noThrow);
			ULS.SendTraceTag(22410954U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormData - Returning from FormsCustomization module.");
			return powerAppsFormData;
		}

		// Token: 0x0600D5D6 RID: 54742 RVA: 0x00549DD0 File Offset: 0x00547FD0
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal static SPConnectorResult CanCustomizeForms(string listName)
		{
			ULS.SendTraceTag(22410956U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DoesUserHavePermissions - Calling FormsCustomization module.");
			SPConnectorResult spconnectorResult = SPFormsCustomization.FormsCustomization.CanCustomizeForms(SPContext.Current, listName);
			ULS.SendTraceTag(22410957U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:DoesUserHavePermissions - Returning from FormsCustomization module.");
			return spconnectorResult;
		}

		// Token: 0x0600D5D7 RID: 54743 RVA: 0x00549E20 File Offset: 0x00548020
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal static SPConnectorResult GetPowerAppsFormDesignUrl(string listName, SPVisualizationAppTarget visualizationTarget)
		{
			ULS.SendTraceTag(22561288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormDesignUrl - Calling FormsCustomization module.");
			SPConnectorResult powerAppsFormDesignUrl = SPFormsCustomization.FormsCustomization.GetPowerAppsFormDesignUrl(SPContext.Current, listName, visualizationTarget);
			ULS.SendTraceTag(22561289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormsCustomization:GetPowerAppsFormDesignUrl - Returning from FormsCustomization module.");
			return powerAppsFormDesignUrl;
		}

		// Token: 0x0200149B RID: 5275
		public interface IFormsCustomization
		{
			// Token: 0x0600D5D9 RID: 54745
			SPConnectorResult SetApp(SPContext context, string listName, string appId);

			// Token: 0x0600D5DA RID: 54746
			SPConnectorResult ClearApp(SPContext context, string listName);

			// Token: 0x0600D5DB RID: 54747
			SPConnectorResult ActivateApp(SPContext context, string listName, AppRenderInfo appRenderInfo, string additionalData, string formsCacheInfo, string contentTypeId);

			// Token: 0x0600D5DC RID: 54748
			SPConnectorResult DeactivateApp(SPContext context, string listName, string contentTypeId);

			// Token: 0x0600D5DD RID: 54749
			IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow);

			// Token: 0x0600D5DE RID: 54750
			SPConnectorResult CanCustomizeForms(SPContext context, string listName);

			// Token: 0x0600D5DF RID: 54751
			SPConnectorResult GetPowerAppsFormDesignUrl(SPContext context, string listName, SPVisualizationAppTarget visualizationTarget);
		}
	}
}
