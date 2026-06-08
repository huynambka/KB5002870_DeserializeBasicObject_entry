using System;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

internal static class ProfileManagerInstance
{
	internal static UserProfileApplicationProxy GetApplicationProxy()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new UserProfileApplicationNotAvailableException();
		}
		if (!((SPPersistedObject)current.Site.WebApplication).Farm.CurrentUserIsAdministrator())
		{
			throw new UnauthorizedAccessException();
		}
		UserProfileApplicationProxy userProfileApplicationProxy;
		if (current.Site.WebApplication.IsAdministrationWebApplication)
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "ApplicationID");
			if (!value.HasValue)
			{
				UserProfileApplication userProfileApplication = null;
				bool flag = false;
				Microsoft.Office.Server.Administration.UserProfileService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
				{
					foreach (UserProfileApplication item in (SPPersistedObjectCollection<UserProfileApplication>)(object)value2.Applications)
					{
						if (flag && (SPPersistedObject)(object)item != (SPPersistedObject)null)
						{
							userProfileApplication = null;
							break;
						}
						if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
						{
							userProfileApplication = item;
							flag = true;
						}
					}
				}
				if ((SPPersistedObject)(object)userProfileApplication == (SPPersistedObject)null)
				{
					if (flag)
					{
						throw new UserProfileApplicationNotAvailableException("Multiple User Profile Applications defined for this Farm: an application ID must be specified to access one of them.");
					}
					throw new UserProfileApplicationNotAvailableException("User Profile Application not found");
				}
				return UserProfileApplicationProxy.GetProxy(userProfileApplication);
			}
			if (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.ProfileImportExportServiceReadsUPAAppIdFromQueryString))
			{
				UserProfileApplication userProfileApplication2 = null;
				Microsoft.Office.Server.Administration.UserProfileService value3 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value3)
				{
					userProfileApplication2 = ((SPPersistedObjectCollection<UserProfileApplication>)(object)value3.Applications).GetValue<UserProfileApplication>(value.Value);
				}
				if ((SPPersistedObject)(object)userProfileApplication2 == (SPPersistedObject)null)
				{
					throw new UserProfileApplicationNotAvailableException("User Profile Application not found");
				}
				userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(userProfileApplication2);
			}
			else
			{
				userProfileApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			}
		}
		else
		{
			userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		}
		if (!userProfileApplicationProxy.CheckAdministrationAccess(UserProfileApplicationAdminRights.ManageProfiles))
		{
			throw new UnauthorizedAccessException();
		}
		return userProfileApplicationProxy;
	}

	internal static ProfileManagerBase GetProfileManager(UserProfileApplicationProxy applicationProxy, string objectClass, Guid PartitionId)
	{
		if (string.Equals(objectClass, "user", StringComparison.OrdinalIgnoreCase))
		{
			return new UserProfileManager(applicationProxy, PartitionId, IgnoreUserPrivacy: false, isWithinProfileSync: true);
		}
		if (string.Equals(objectClass, "organization", StringComparison.OrdinalIgnoreCase))
		{
			return new OrganizationProfileManager(applicationProxy, PartitionId, ignorePrivacy: false, isWithinProfileSync: true);
		}
		if (string.Equals(objectClass, "group", StringComparison.OrdinalIgnoreCase))
		{
			return new MemberGroupManager(new UserProfileManager(applicationProxy, PartitionId, IgnoreUserPrivacy: false, isWithinProfileSync: true));
		}
		return null;
	}
}
