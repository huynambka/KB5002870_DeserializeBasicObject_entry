using System;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200354F RID: 13647
	internal sealed class MySiteUtility
	{
		// Token: 0x0601FC31 RID: 130097 RVA: 0x00B005F0 File Offset: 0x00AFE7F0
		internal static SPList GetMySiteDocumentLibrary()
		{
			SPList splist = null;
			object[] mySiteInformation = MySiteUtility.GetMySiteInformation(MySiteUtility.MySiteInformationType.MySiteDocumentLibrary);
			if (mySiteInformation != null && mySiteInformation[3] != null)
			{
				splist = (SPList)mySiteInformation[3];
			}
			return splist;
		}

		// Token: 0x0601FC32 RID: 130098 RVA: 0x00B00618 File Offset: 0x00AFE818
		internal static string GetMySiteUrl()
		{
			string text = string.Empty;
			object[] mySiteInformation = MySiteUtility.GetMySiteInformation(MySiteUtility.MySiteInformationType.MySiteUrl);
			if (mySiteInformation != null && mySiteInformation[4] != null)
			{
				text = mySiteInformation[4].ToString();
			}
			return text;
		}

		// Token: 0x0601FC33 RID: 130099 RVA: 0x00B00644 File Offset: 0x00AFE844
		internal static string GetMySiteHostUrl()
		{
			string text = string.Empty;
			object[] mySiteInformation = MySiteUtility.GetMySiteInformation(MySiteUtility.MySiteInformationType.MySiteHostUrl);
			if (mySiteInformation != null && mySiteInformation[1] != null)
			{
				text = mySiteInformation[1].ToString();
			}
			return text;
		}

		// Token: 0x0601FC34 RID: 130100 RVA: 0x00B00670 File Offset: 0x00AFE870
		internal static bool GetOfficeGraphEnabled()
		{
			bool[] array = new bool[1];
			bool[] array2 = array;
			try
			{
				DelegateControl delegateControl = new DelegateControl();
				delegateControl.ControlId = "WopiMySiteInfoNode";
				delegateControl.CreateChildControlsInternal();
				delegateControl.CallFormSaveForChildren(array2);
			}
			catch (Exception)
			{
			}
			return array2[0];
		}

		// Token: 0x0601FC35 RID: 130101 RVA: 0x00B006BC File Offset: 0x00AFE8BC
		private static object[] GetMySiteInformation(MySiteUtility.MySiteInformationType mySiteIncludeType)
		{
			object[] array = new object[(int)(mySiteIncludeType + 1)];
			try
			{
				DelegateControl delegateControl = new DelegateControl();
				delegateControl.ControlId = "WopiMySiteInfoNode";
				delegateControl.CreateChildControlsInternal();
				delegateControl.CallFormSaveForChildren(array);
			}
			catch (Exception)
			{
			}
			return array;
		}

		// Token: 0x0601FC36 RID: 130102 RVA: 0x00B00708 File Offset: 0x00AFE908
		internal static bool ShouldSyncButtonUseNGSC(SPWeb personalWeb)
		{
			SPSiteSubscriptionCache siteSubscriptionSettingsCache = personalWeb.SiteSubscriptionSettingsCache;
			if (siteSubscriptionSettingsCache.IsEnabled)
			{
				siteSubscriptionSettingsCache.EnsureCache();
				return siteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnODB || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BlockODBGroove) && !siteSubscriptionSettingsCache.OptOutOfGrooveBlock && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SoftBlockODBGroove) && !siteSubscriptionSettingsCache.OptOutOfGrooveSoftBlock);
			}
			return false;
		}

		// Token: 0x0601FC37 RID: 130103 RVA: 0x00B0077C File Offset: 0x00AFE97C
		internal static bool ShouldSyncButtonOnTSUseNGSC(SPWeb web)
		{
			SPSiteSubscriptionCache siteSubscriptionSettingsCache = web.SiteSubscriptionSettingsCache;
			if (siteSubscriptionSettingsCache.IsEnabled)
			{
				siteSubscriptionSettingsCache.EnsureCache();
				bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BlockODBGroove) && !siteSubscriptionSettingsCache.OptOutOfGrooveBlock;
				return siteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnTS || (flag && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncClientRamp_frcesmbtako));
			}
			return false;
		}

		// Token: 0x0601FC38 RID: 130104 RVA: 0x00B007EC File Offset: 0x00AFE9EC
		internal static string GetMySiteUrl(string loginName)
		{
			DirectorySession directorySession = new DirectorySession();
			UserRequestSchema userRequestSchema = new UserRequestSchema();
			userRequestSchema.Resources.Add(User.BuiltInSchema.Resources.MySite);
			Guid userId = directorySession.GetUserId(User.BuiltInSchema.Properties.PrincipalName, loginName);
			if (userId == Guid.Empty)
			{
				ULS.SendTraceTag(21071131U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find user '{0}' in current tenant.", new object[] { loginName });
				return null;
			}
			User user = directorySession.GetUser(userId, userRequestSchema);
			IResource resource = user.GetResource(User.BuiltInSchema.Resources.MySite);
			if (resource != null && resource.Value != null)
			{
				return resource.Value.ToString();
			}
			ULS.SendTraceTag(21071132U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find ODB site for user '{0}'.", new object[] { loginName });
			return null;
		}

		// Token: 0x0601FC39 RID: 130105 RVA: 0x00B008CC File Offset: 0x00AFEACC
		internal static string GetMySiteUrl(string propertyValue, UserObjectTypeEnum userObjectType)
		{
			DirectorySession directorySession = new DirectorySession();
			UserRequestSchema userRequestSchema = new UserRequestSchema();
			userRequestSchema.Resources.Add(User.BuiltInSchema.Resources.MySite);
			string text;
			switch (userObjectType)
			{
			case UserObjectTypeEnum.LoginName:
				text = User.BuiltInSchema.Properties.PrincipalName;
				break;
			case UserObjectTypeEnum.Email:
				text = User.BuiltInSchema.Properties.Mail;
				break;
			default:
				ULS.SendTraceTag(24175313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not supported userOjbectType, '{0}'.", new object[] { userObjectType });
				return null;
			}
			Guid userId = directorySession.GetUserId(text, propertyValue);
			if (userId == Guid.Empty)
			{
				ULS.SendTraceTag(24175314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find user '{0}' in current tenant.", new object[] { propertyValue });
				return null;
			}
			User user = directorySession.GetUser(userId, userRequestSchema);
			IResource resource = user.GetResource(User.BuiltInSchema.Resources.MySite);
			if (resource != null && resource.Value != null)
			{
				return resource.Value.ToString();
			}
			ULS.SendTraceTag(24175315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find ODB site for user '{0}'.", new object[] { propertyValue });
			return null;
		}

		// Token: 0x02003550 RID: 13648
		private enum MySiteInformationType
		{
			// Token: 0x04019F35 RID: 106293
			MySiteTitle,
			// Token: 0x04019F36 RID: 106294
			MySiteHostUrl,
			// Token: 0x04019F37 RID: 106295
			MySiteDocumentLibraryUrl,
			// Token: 0x04019F38 RID: 106296
			MySiteDocumentLibrary,
			// Token: 0x04019F39 RID: 106297
			MySiteUrl
		}
	}
}
