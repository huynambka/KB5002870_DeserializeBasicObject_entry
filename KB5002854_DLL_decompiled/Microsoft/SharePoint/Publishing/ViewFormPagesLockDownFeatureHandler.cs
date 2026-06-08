using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ViewFormPagesLockDownFeatureHandler : SPFeatureReceiver
{
	internal const string ViewFormPagesAnonymousStateKey = "vti_cmsviewformpagesanonstate";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ULS.SendTraceTag(946305647u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "ViewFormPagesLockDown Feature activation event handled.");
		try
		{
			object parent = receiverProperties.Feature.Parent;
			SPSite site = (SPSite)((parent is SPSite) ? parent : null);
			LockDownViewFormPages(site, lockDown: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946305648u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "ViewFormPagesLockDown Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ULS.SendTraceTag(946305649u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "ViewFormPagesLockDown Feature deactivation event handled.");
		try
		{
			object parent = receiverProperties.Feature.Parent;
			SPSite site = (SPSite)((parent is SPSite) ? parent : null);
			LockDownViewFormPages(site, lockDown: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946305650u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "ViewFormPagesLockDown Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(946305651u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "ViewFormPagesLockDown features installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(946305652u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "ViewFormPagesLockDown features uninstalling.");
	}

	internal static void StoreViewFormPagesAnonymousState(SPWeb rootWeb, SPBasePermissions permissions)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(6607197u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Storing ViewFormPages anonymous permission state: '{0}'", (object)(SPBasePermissions)(permissions & 0x1000));
		((StringDictionary)(object)rootWeb.Properties)["vti_cmsviewformpagesanonstate"] = ((object)(SPBasePermissions)(permissions & 0x1000)).Equals((object)(SPBasePermissions)4096).ToString();
		rootWeb.Properties.Update();
	}

	internal static SPBasePermissions ViewFormPagesAnonymousPermission(SPWeb rootWeb)
	{
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("vti_cmsviewformpagesanonstate"))
		{
			bool result = false;
			if (bool.TryParse(((StringDictionary)(object)rootWeb.Properties)["vti_cmsviewformpagesanonstate"], out result) && result)
			{
				return (SPBasePermissions)4096;
			}
			return (SPBasePermissions)0;
		}
		return (SPBasePermissions)4096;
	}

	internal static void LockDownViewFormPages(SPSite site, bool lockDown)
	{
		CmsSecurityUtilities.RunWithWebCulture(site.RootWeb, delegate
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			CommonUtilities.ConfirmNotCentralAdminWebApp(site.RootWeb);
			SPRoleDefinitionCollection roleDefinitions = site.RootWeb.RoleDefinitions;
			SPRoleDefinition byType = roleDefinitions.GetByType((SPRoleType)1);
			if (lockDown)
			{
				ULS.SendTraceTag(946305653u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removing ViewFormPages right from Limited Access role.");
				byType.BasePermissions = (SPBasePermissions)(byType.BasePermissions & -4097);
				byType.BasePermissions = (SPBasePermissions)(byType.BasePermissions & -137438953473L);
				StoreViewFormPagesAnonymousState(site.RootWeb, site.RootWeb.AnonymousPermMask64);
				SPWeb rootWeb = site.RootWeb;
				rootWeb.AnonymousPermMask64 = (SPBasePermissions)(rootWeb.AnonymousPermMask64 & -137438957569L);
				site.RootWeb.Update();
			}
			else
			{
				ULS.SendTraceTag(946305654u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Restoring ViewFormPages right from Limited Access role.");
				byType.BasePermissions = (SPBasePermissions)(byType.BasePermissions | 0x1000);
				byType.BasePermissions = (SPBasePermissions)(byType.BasePermissions | 0x2000000000L);
				SPWeb rootWeb2 = site.RootWeb;
				rootWeb2.AnonymousPermMask64 |= ViewFormPagesAnonymousPermission(site.RootWeb);
				site.RootWeb.Update();
			}
			byType.Update();
			ULS.SendTraceTag(946305655u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Completed modifying ViewFormPages right for Limited Access role.");
		});
	}
}
