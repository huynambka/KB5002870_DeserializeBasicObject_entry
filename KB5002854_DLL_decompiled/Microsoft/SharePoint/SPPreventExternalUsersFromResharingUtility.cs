using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPPreventExternalUsersFromResharingUtility
{
	internal static bool IsPreventExternalUsersFromResharingFlightOn()
	{
		bool result = false;
		if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPGlobal.IsSPO)
		{
			result = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PreventExternalUsersFromResharing);
		}
		ULS.SendTraceTag(19255874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingFlightOn(): Flight IsPreventExternalUsersFromResharingFlightOn is turned ON: {0}", result.ToString());
		return result;
	}

	internal static bool IsUserExternalUser(SPUser user)
	{
		ULS.SendTraceTag(19255875u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): Checking if user is external user");
		bool result = false;
		if (user == null)
		{
			result = false;
			ULS.SendTraceTag(19255876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): user passed in is null.");
		}
		else if (user.IsShareByEmailGuestUser)
		{
			result = true;
			ULS.SendTraceTag(19255877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): user <name>{0}</name> is external user.", user.LoginName);
		}
		return result;
	}

	internal static bool DoesUserHaveManagePermissions(SPUser user, SPListItem document)
	{
		ULS.SendTraceTag(19255878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::DoesUserHaveManagePermissions(): Checking if user has Manage Permissions.");
		bool result = false;
		if (user != null && document != null)
		{
			result = SPUtility.DoesUserHavePermissions(user, SPBasePermissions.ManagePermissions, document);
		}
		ULS.SendTraceTag(19255879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPPreventExternalUsersFromResharingUtility::DoesUserHaveManagePermissions(): user <name>{0}</name> has ManagePermissions: {1}.", user.LoginName, result.ToString());
		return result;
	}

	internal static bool IsPreventExternalUsersFromResharingSettingTrue(SPSiteSubscription siteSubscription)
	{
		bool flag = true;
		if (!IsPreventExternalUsersFromResharingFlightOn())
		{
			return false;
		}
		try
		{
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(19255880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): siteSubscription is null.");
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(19255881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Retrieving property from siteSubscription");
			flag = SPCollaborationTypesHelper.GetPreventExternalUsersFromResharing(siteSubscription);
			ULS.SendTraceTag(19715012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Value of PreventExternalUsersFromResharing from siteSubscription is: {0}", flag.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19255882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Exception while Retrieving property from siteSubscription: {0}", ex.StackTrace.ToString());
			throw;
		}
		ULS.SendTraceTag(19732058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Returning property from siteSubscription as {0}", flag.ToString());
		return flag;
	}

	internal static bool CanExternalUserEditGroupMembers(SPWeb web, SPUser externalUser, SPGroup group, SPSiteSubscription subscription)
	{
		ULS.SendTraceTag(19255883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserEditGroupMembers(): Checking whether user <name>{0}</name>, can edit group members", externalUser.LoginName);
		if (!SPUtility.DoesUserHavePermissions(externalUser, SPBasePermissions.ManagePermissions, web) && IsPreventExternalUsersFromResharingSettingTrue(subscription) && externalUser.ID != group.Owner.ID)
		{
			ULS.SendTraceTag(19255884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserEditGroupMembers(): ExternalUser <name>{0}</name>, can edit group members", externalUser.LoginName);
			return false;
		}
		return true;
	}

	internal static bool CanExternalUserReshareWeb(SPWeb web, SPUser externalUser, SPSiteSubscription subscription)
	{
		ULS.SendTraceTag(19255885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshareWeb(): Checking whether user <name>{0}</name>, can reshare web {1}", externalUser.LoginName, web.ID);
		if (!SPUtility.DoesUserHavePermissions(externalUser, SPBasePermissions.ManagePermissions, web) && IsPreventExternalUsersFromResharingSettingTrue(subscription))
		{
			ULS.SendTraceTag(19255886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshareWeb(): ExternalUser <name>{0}</name>, can reshare web {1}", externalUser.LoginName, web.ID);
			return false;
		}
		return true;
	}

	internal static bool CanExternalUserReshare(SPUser user, SPListItem item, SPSiteSubscription subscription)
	{
		ULS.SendTraceTag(19255887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshare(): Checking whether user <name>{0}</name>, can share document {1}", user.LoginName, item.ID);
		if (IsUserExternalUser(user) && !DoesUserHaveManagePermissions(user, item) && IsPreventExternalUsersFromResharingSettingTrue(subscription))
		{
			ULS.SendTraceTag(19255888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshare(): user <name>{0}</name>, cannot share document {1}", user.LoginName, item.ID);
			return false;
		}
		return true;
	}

	internal static bool CanUserShareSecurable(SPSecurableObject securable)
	{
		if (securable == null)
		{
			throw new ArgumentNullException();
		}
		if (securable is SPListItem sPListItem && IsUserExternalUser(sPListItem.Web.CurrentUser) && !CanExternalUserReshare(sPListItem.Web.CurrentUser, sPListItem, sPListItem.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(19732059u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanUserShareSecurable(): External Users with no Manage Permissions are not allowed to reshare document {0}.", sPListItem.ID);
			return false;
		}
		if (securable is SPWeb sPWeb && IsUserExternalUser(sPWeb.CurrentUser) && !CanExternalUserReshareWeb(sPWeb, sPWeb.CurrentUser, sPWeb.Site.SiteSubscription))
		{
			ULS.SendTraceTag(19732060u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanUserShareSecurable(): External Users with no Manage Permissions are not allowed to reshare web {0}.", sPWeb.ID);
			return false;
		}
		return true;
	}
}
