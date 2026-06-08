using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E20 RID: 7712
	internal static class SPPreventExternalUsersFromResharingUtility
	{
		// Token: 0x06012FF7 RID: 77815 RVA: 0x00751F08 File Offset: 0x00750108
		internal static bool IsPreventExternalUsersFromResharingFlightOn()
		{
			bool flag = false;
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPGlobal.IsSPO)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PreventExternalUsersFromResharing);
			}
			ULS.SendTraceTag(19255874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingFlightOn(): Flight IsPreventExternalUsersFromResharingFlightOn is turned ON: {0}", new object[] { flag.ToString() });
			return flag;
		}

		// Token: 0x06012FF8 RID: 77816 RVA: 0x00751F68 File Offset: 0x00750168
		internal static bool IsUserExternalUser(SPUser user)
		{
			ULS.SendTraceTag(19255875U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): Checking if user is external user");
			bool flag = false;
			if (user == null)
			{
				flag = false;
				ULS.SendTraceTag(19255876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): user passed in is null.");
			}
			else if (user.IsShareByEmailGuestUser)
			{
				flag = true;
				ULS.SendTraceTag(19255877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPPreventExternalUsersFromResharingUtility::IsUserExternalUser(): user <name>{0}</name> is external user.", new object[] { user.LoginName });
			}
			return flag;
		}

		// Token: 0x06012FF9 RID: 77817 RVA: 0x00751FDC File Offset: 0x007501DC
		internal static bool DoesUserHaveManagePermissions(SPUser user, SPListItem document)
		{
			ULS.SendTraceTag(19255878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::DoesUserHaveManagePermissions(): Checking if user has Manage Permissions.");
			bool flag = false;
			if (user != null && document != null)
			{
				flag = SPUtility.DoesUserHavePermissions(user, SPBasePermissions.ManagePermissions, document);
			}
			ULS.SendTraceTag(19255879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPPreventExternalUsersFromResharingUtility::DoesUserHaveManagePermissions(): user <name>{0}</name> has ManagePermissions: {1}.", new object[]
			{
				user.LoginName,
				flag.ToString()
			});
			return flag;
		}

		// Token: 0x06012FFA RID: 77818 RVA: 0x00752048 File Offset: 0x00750248
		internal static bool IsPreventExternalUsersFromResharingSettingTrue(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (!SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
			{
				return false;
			}
			try
			{
				if (siteSubscription == null)
				{
					ULS.SendTraceTag(19255880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): siteSubscription is null.");
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(19255881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Retrieving property from siteSubscription");
				flag = SPCollaborationTypesHelper.GetPreventExternalUsersFromResharing(siteSubscription);
				ULS.SendTraceTag(19715012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Value of PreventExternalUsersFromResharing from siteSubscription is: {0}", new object[] { flag.ToString() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19255882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Exception while Retrieving property from siteSubscription: {0}", new object[] { ex.StackTrace.ToString() });
				throw;
			}
			ULS.SendTraceTag(19732058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::IsPreventExternalUsersFromResharingSettingTrue(): Returning property from siteSubscription as {0}", new object[] { flag.ToString() });
			return flag;
		}

		// Token: 0x06012FFB RID: 77819 RVA: 0x00752134 File Offset: 0x00750334
		internal static bool CanExternalUserEditGroupMembers(SPWeb web, SPUser externalUser, SPGroup group, SPSiteSubscription subscription)
		{
			ULS.SendTraceTag(19255883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserEditGroupMembers(): Checking whether user <name>{0}</name>, can edit group members", new object[] { externalUser.LoginName });
			if (!SPUtility.DoesUserHavePermissions(externalUser, SPBasePermissions.ManagePermissions, web) && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingSettingTrue(subscription) && externalUser.ID != group.Owner.ID)
			{
				ULS.SendTraceTag(19255884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserEditGroupMembers(): ExternalUser <name>{0}</name>, can edit group members", new object[] { externalUser.LoginName });
				return false;
			}
			return true;
		}

		// Token: 0x06012FFC RID: 77820 RVA: 0x007521BC File Offset: 0x007503BC
		internal static bool CanExternalUserReshareWeb(SPWeb web, SPUser externalUser, SPSiteSubscription subscription)
		{
			ULS.SendTraceTag(19255885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshareWeb(): Checking whether user <name>{0}</name>, can reshare web {1}", new object[] { externalUser.LoginName, web.ID });
			if (!SPUtility.DoesUserHavePermissions(externalUser, SPBasePermissions.ManagePermissions, web) && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingSettingTrue(subscription))
			{
				ULS.SendTraceTag(19255886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshareWeb(): ExternalUser <name>{0}</name>, can reshare web {1}", new object[] { externalUser.LoginName, web.ID });
				return false;
			}
			return true;
		}

		// Token: 0x06012FFD RID: 77821 RVA: 0x00752250 File Offset: 0x00750450
		internal static bool CanExternalUserReshare(SPUser user, SPListItem item, SPSiteSubscription subscription)
		{
			ULS.SendTraceTag(19255887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshare(): Checking whether user <name>{0}</name>, can share document {1}", new object[] { user.LoginName, item.ID });
			if (SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(user) && !SPPreventExternalUsersFromResharingUtility.DoesUserHaveManagePermissions(user, item) && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingSettingTrue(subscription))
			{
				ULS.SendTraceTag(19255888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanExternalUserReshare(): user <name>{0}</name>, cannot share document {1}", new object[] { user.LoginName, item.ID });
				return false;
			}
			return true;
		}

		// Token: 0x06012FFE RID: 77822 RVA: 0x007522E4 File Offset: 0x007504E4
		internal static bool CanUserShareSecurable(SPSecurableObject securable)
		{
			if (securable == null)
			{
				throw new ArgumentNullException();
			}
			SPListItem splistItem = securable as SPListItem;
			if (splistItem != null && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(splistItem.Web.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(splistItem.Web.CurrentUser, splistItem, splistItem.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(19732059U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanUserShareSecurable(): External Users with no Manage Permissions are not allowed to reshare document {0}.", new object[] { splistItem.ID });
				return false;
			}
			SPWeb spweb = securable as SPWeb;
			if (spweb != null && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(spweb.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshareWeb(spweb, spweb.CurrentUser, spweb.Site.SiteSubscription))
			{
				ULS.SendTraceTag(19732060U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPPreventExternalUsersFromResharingUtility::CanUserShareSecurable(): External Users with no Manage Permissions are not allowed to reshare web {0}.", new object[] { spweb.ID });
				return false;
			}
			return true;
		}
	}
}
