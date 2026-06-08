using System;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

internal sealed class MySiteUtility
{
	private enum MySiteInformationType
	{
		MySiteTitle,
		MySiteHostUrl,
		MySiteDocumentLibraryUrl,
		MySiteDocumentLibrary,
		MySiteUrl
	}

	internal static SPList GetMySiteDocumentLibrary()
	{
		SPList result = null;
		object[] mySiteInformation = GetMySiteInformation(MySiteInformationType.MySiteDocumentLibrary);
		if (mySiteInformation != null && mySiteInformation[3] != null)
		{
			result = (SPList)mySiteInformation[3];
		}
		return result;
	}

	internal static string GetMySiteUrl()
	{
		string result = string.Empty;
		object[] mySiteInformation = GetMySiteInformation(MySiteInformationType.MySiteUrl);
		if (mySiteInformation != null && mySiteInformation[4] != null)
		{
			result = mySiteInformation[4].ToString();
		}
		return result;
	}

	internal static string GetMySiteHostUrl()
	{
		string result = string.Empty;
		object[] mySiteInformation = GetMySiteInformation(MySiteInformationType.MySiteHostUrl);
		if (mySiteInformation != null && mySiteInformation[1] != null)
		{
			result = mySiteInformation[1].ToString();
		}
		return result;
	}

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

	private static object[] GetMySiteInformation(MySiteInformationType mySiteIncludeType)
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

	internal static bool ShouldSyncButtonUseNGSC(SPWeb personalWeb)
	{
		SPSiteSubscriptionCache siteSubscriptionSettingsCache = personalWeb.SiteSubscriptionSettingsCache;
		if (siteSubscriptionSettingsCache.IsEnabled)
		{
			siteSubscriptionSettingsCache.EnsureCache();
			if (!siteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnODB)
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BlockODBGroove) && !siteSubscriptionSettingsCache.OptOutOfGrooveBlock && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SoftBlockODBGroove))
				{
					return !siteSubscriptionSettingsCache.OptOutOfGrooveSoftBlock;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool ShouldSyncButtonOnTSUseNGSC(SPWeb web)
	{
		SPSiteSubscriptionCache siteSubscriptionSettingsCache = web.SiteSubscriptionSettingsCache;
		if (siteSubscriptionSettingsCache.IsEnabled)
		{
			siteSubscriptionSettingsCache.EnsureCache();
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BlockODBGroove) && !siteSubscriptionSettingsCache.OptOutOfGrooveBlock;
			if (!siteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnTS)
			{
				if (flag && SPContext.Current != null)
				{
					return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncClientRamp_frcesmbtako);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static string GetMySiteUrl(string loginName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DirectorySession val = new DirectorySession();
		UserRequestSchema val2 = new UserRequestSchema();
		((RequestSchema)val2).Resources.Add(User.BuiltInSchema.Resources.MySite);
		Guid userId = val.GetUserId(((BuiltInProperties)User.BuiltInSchema.Properties).PrincipalName, (object)loginName);
		if (userId == Guid.Empty)
		{
			ULS.SendTraceTag(21071131u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find user '{0}' in current tenant.", loginName);
			return null;
		}
		User user = val.GetUser(userId, val2);
		IResource resource = ((DirectoryObject)user).GetResource(User.BuiltInSchema.Resources.MySite);
		if (resource != null && ((IDirectoryObjectAttribute)resource).Value != null)
		{
			return ((IDirectoryObjectAttribute)resource).Value.ToString();
		}
		ULS.SendTraceTag(21071132u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find ODB site for user '{0}'.", loginName);
		return null;
	}

	internal static string GetMySiteUrl(string propertyValue, UserObjectTypeEnum userObjectType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DirectorySession val = new DirectorySession();
		UserRequestSchema val2 = new UserRequestSchema();
		((RequestSchema)val2).Resources.Add(User.BuiltInSchema.Resources.MySite);
		string text;
		switch (userObjectType)
		{
		case UserObjectTypeEnum.LoginName:
			text = ((BuiltInProperties)User.BuiltInSchema.Properties).PrincipalName;
			break;
		case UserObjectTypeEnum.Email:
			text = ((BuiltInProperties)User.BuiltInSchema.Properties).Mail;
			break;
		default:
			ULS.SendTraceTag(24175313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not supported userOjbectType, '{0}'.", userObjectType);
			return null;
		}
		Guid userId = val.GetUserId(text, (object)propertyValue);
		if (userId == Guid.Empty)
		{
			ULS.SendTraceTag(24175314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find user '{0}' in current tenant.", propertyValue);
			return null;
		}
		User user = val.GetUser(userId, val2);
		IResource resource = ((DirectoryObject)user).GetResource(User.BuiltInSchema.Resources.MySite);
		if (resource != null && ((IDirectoryObjectAttribute)resource).Value != null)
		{
			return ((IDirectoryObjectAttribute)resource).Value.ToString();
		}
		ULS.SendTraceTag(24175315u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot find ODB site for user '{0}'.", propertyValue);
		return null;
	}
}
