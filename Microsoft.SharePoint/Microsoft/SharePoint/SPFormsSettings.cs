using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200149F RID: 5279
	public class SPFormsSettings
	{
		// Token: 0x17004169 RID: 16745
		// (get) Token: 0x0600D5F1 RID: 54769 RVA: 0x00549EB1 File Offset: 0x005480B1
		private static SPFormsSettings.IFormsSettings FormsSettings
		{
			get
			{
				return CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FormsCustomization") as SPFormsSettings.IFormsSettings;
			}
		}

		// Token: 0x0600D5F2 RID: 54770 RVA: 0x00549EC4 File Offset: 0x005480C4
		public static bool HasPowerAppsFormSet(SPList list)
		{
			ULS.SendTraceTag(23475722U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormSet - Calling FormsCustomization module.");
			bool flag = SPFormsSettings.FormsSettings.HasPowerAppsFormSet(list);
			ULS.SendTraceTag(23475723U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormSet - Returning from FormsCustomization module.");
			return flag;
		}

		// Token: 0x0600D5F3 RID: 54771 RVA: 0x00549F0C File Offset: 0x0054810C
		public static bool HasPowerAppsFormActivated(SPList list)
		{
			bool flag = false;
			bool flag2;
			if (!SPKillSwitch.IsActivated(SPFormsSettings.PowerAppsDependsOnOidcKillSwitch, "08/31/2017", "Check if OIDC is enabled"))
			{
				flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenUseOpenIdConnectProtocol);
			}
			else
			{
				flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps);
			}
			if (flag2)
			{
				if (list != null)
				{
					ULS.SendTraceTag(23475725U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - Calling FormsCustomization module.");
					flag = SPFormsSettings.FormsSettings.HasPowerAppsFormActivated(list);
					ULS.SendTraceTag(23475726U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - Returning from FormsCustomization module.");
				}
				else
				{
					ULS.SendTraceTag(23475727U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - List is null.");
				}
			}
			else
			{
				ULS.SendTraceTag(23978841U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - PowerApps flight not enabled.");
			}
			return flag;
		}

		// Token: 0x0600D5F4 RID: 54772 RVA: 0x0054A004 File Offset: 0x00548204
		public static void ActivateApp(SPList list)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ActivatePowerApps", TaggingUtilities.ReserveTag(23475728U), TaggingUtilities.ReserveTag(23475729U), TaggingUtilities.ReserveTag(23475730U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(23475731U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ActivateApp - Calling FormsCustomization module.");
				SPFormsSettings.FormsSettings.ActivateApp(list, null);
				spreliabilityMonitor.Success(null);
				ULS.SendTraceTag(23475732U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ActivateApp - Returning from FormsCustomization module.");
			}
		}

		// Token: 0x0600D5F5 RID: 54773 RVA: 0x0054A098 File Offset: 0x00548298
		public static void DeactivateApp(SPList list)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeactivatePowerApps", TaggingUtilities.ReserveTag(23475735U), TaggingUtilities.ReserveTag(23475736U), TaggingUtilities.ReserveTag(23475737U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(23475738U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:DeactivateApp - Calling FormsCustomization module.");
				SPFormsSettings.FormsSettings.DeactivateApp(list, null);
				spreliabilityMonitor.Success(null);
				ULS.SendTraceTag(23475739U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:DeactivateApp - Returning from FormsCustomization module.");
			}
		}

		// Token: 0x0600D5F6 RID: 54774 RVA: 0x0054A12C File Offset: 0x0054832C
		public static string GetPowerAppsFormDesignUrl(SPList list)
		{
			ULS.SendTraceTag(23475742U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormDesignUrl - Calling FormsCustomization module.");
			string powerAppsFormDesignUrl = SPFormsSettings.FormsSettings.GetPowerAppsFormDesignUrl(list);
			ULS.SendTraceTag(23475743U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormDesignUrl - Returning from FormsCustomization module.");
			return powerAppsFormDesignUrl;
		}

		// Token: 0x0600D5F7 RID: 54775 RVA: 0x0054A174 File Offset: 0x00548374
		public static bool CanCustomizeForms(SPList list)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CanCustomizePowerAppsForms", TaggingUtilities.ReserveTag(23475745U), TaggingUtilities.ReserveTag(23475746U), TaggingUtilities.ReserveTag(23475747U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(23475776U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanCustomizeForms - Calling FormsCustomization module.");
				flag = SPFormsSettings.FormsSettings.CanCustomizeForms(list);
				spreliabilityMonitor.Success(null);
				ULS.SendTraceTag(23475777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanCustomizeForms - Returning from FormsCustomization module.");
			}
			return flag;
		}

		// Token: 0x0600D5F8 RID: 54776 RVA: 0x0054A208 File Offset: 0x00548408
		public static void ClearApp(SPList list)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CanCustomizePowerAppsForms", TaggingUtilities.ReserveTag(23475780U), TaggingUtilities.ReserveTag(23475781U), TaggingUtilities.ReserveTag(23475782U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(23475783U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ClearApp - Calling FormsCustomization module.");
				SPFormsSettings.FormsSettings.ClearApp(list, true);
				spreliabilityMonitor.Success(null);
				ULS.SendTraceTag(23475784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ClearApp - Returning from FormsCustomization module.");
			}
		}

		// Token: 0x0600D5F9 RID: 54777 RVA: 0x0054A29C File Offset: 0x0054849C
		public static string GetPowerAppsFormData(SPList list)
		{
			string text = string.Empty;
			ULS.SendTraceTag(23475787U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormData - Calling FormsCustomization module.");
			text = SPFormsSettings.FormsSettings.GetPowerAppsFormDebugData(list);
			ULS.SendTraceTag(23475788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormData - Returning from FormsCustomization module.");
			return text;
		}

		// Token: 0x0600D5FA RID: 54778 RVA: 0x0054A2E8 File Offset: 0x005484E8
		public static string GetPowerAppsId(SPList list)
		{
			string text = string.Empty;
			ULS.SendTraceTag(34436643U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsId - Calling FormsCustomization module.");
			IPowerAppsFormInfo powerAppsFormData = SPFormsSettings.FormsSettings.GetPowerAppsFormData(list, true);
			if (powerAppsFormData != null)
			{
				text = powerAppsFormData.AppId;
			}
			ULS.SendTraceTag(34436672U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsId - Returning from FormsCustomization module.");
			return text;
		}

		// Token: 0x0600D5FB RID: 54779 RVA: 0x0054A340 File Offset: 0x00548540
		public static bool CanActivatePowerApp(SPList list)
		{
			ULS.SendTraceTag(24516488U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanActivatePowerApp - Calling FormsCustomization module.");
			bool flag = SPFormsSettings.FormsSettings.CanActivatePowerApp(list);
			ULS.SendTraceTag(24516489U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanActivatePowerApp - Returning from FormsCustomization module.");
			return flag;
		}

		// Token: 0x0400872F RID: 34607
		internal static readonly Guid PowerAppsDependsOnOidcKillSwitch = new Guid("bd274ed6-5ac3-4f8f-a74b-2e3232627da7");

		// Token: 0x020014A0 RID: 5280
		internal interface IFormsSettings
		{
			// Token: 0x0600D5FE RID: 54782
			bool HasPowerAppsFormSet(SPList list);

			// Token: 0x0600D5FF RID: 54783
			bool HasPowerAppsFormActivated(SPList list);

			// Token: 0x0600D600 RID: 54784
			void ActivateApp(SPList list, string contentTypeId);

			// Token: 0x0600D601 RID: 54785
			void DeactivateApp(SPList list, string contentTypeId);

			// Token: 0x0600D602 RID: 54786
			string GetPowerAppsFormDesignUrl(SPList list);

			// Token: 0x0600D603 RID: 54787
			bool CanCustomizeForms(SPList list);

			// Token: 0x0600D604 RID: 54788
			void ClearApp(SPList list, bool deleteAppInRP);

			// Token: 0x0600D605 RID: 54789
			string GetPowerAppsFormDebugData(SPList list);

			// Token: 0x0600D606 RID: 54790
			bool CanActivatePowerApp(SPList list);

			// Token: 0x0600D607 RID: 54791
			IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow);
		}
	}
}
