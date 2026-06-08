using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "PromotedSites", ServerTypeId = "{3704CCFC-2B1B-4b46-B681-12C72E4A635C}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class PromotedSitesViewWorker
{
	private static UserProfileApplicationProxy CurrentApplicationProxy => GetUserProfileApplicationProxy(SPServiceContext.Current);

	private static Guid CurrentPartitionID => GetPartitionID(SPServiceContext.Current);

	private static bool IsProfileAdmin(SPServiceContext serviceContext = null)
	{
		bool result = false;
		UserProfileManager userProfileManager = ((serviceContext == (SPServiceContext)null) ? new UserProfileManager() : new UserProfileManager(serviceContext));
		UserProfile userProfile = userProfileManager.GetUserProfile(bCreateIfNotExist: false);
		if (userProfile != null)
		{
			result = userProfile.IsProfileAdmin;
		}
		return result;
	}

	private static bool IsSystemAccount(SPUser user)
	{
		return ((SPMember)user).ID == 1073741823;
	}

	private static bool IsTenantAdmin()
	{
		return SPTenantAdmin.IsCurrentUserTenantAdministrator();
	}

	private static bool IsMySiteHostAdmin(SPServiceContext serviceContext = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		bool result = false;
		UserProfileManager userProfileManager = ((serviceContext == (SPServiceContext)null) ? new UserProfileManager() : new UserProfileManager(serviceContext));
		if (!string.IsNullOrEmpty(userProfileManager.MySiteHostUrl))
		{
			try
			{
				SPSite val = new SPSite(userProfileManager.MySiteHostUrl);
				try
				{
					SPWeb rootWeb = val.RootWeb;
					if (((SPSecurableObject)rootWeb).DoesUserHavePermissions((SPBasePermissions)1073741824))
					{
						result = true;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(4251653u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Skipped checking if user is the MySite Host Admin because the MySite host at '{0}' could not be found.", userProfileManager.MySiteHostUrl);
			}
		}
		else
		{
			ULS.SendTraceTag(4251654u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Skipped checking if user is the MySite Host Admin because there is no MySite host defined for the current User Profile service context.");
		}
		return result;
	}

	private static bool HasAdminPermissions(SPServiceContext serviceContext = null)
	{
		if (!IsProfileAdmin(serviceContext) && !IsTenantAdmin())
		{
			return IsMySiteHostAdmin(serviceContext);
		}
		return true;
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None, OperationType = OperationType.Read)]
	public static void AddSiteLink(string url, string title, string description, string imageUrl)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (string.IsNullOrEmpty(title))
		{
			throw new ArgumentNullException("title");
		}
		if (SPServiceContext.Current == (SPServiceContext)null || SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
		{
			throw new InvalidOperationException();
		}
		if (!HasAdminPermissions())
		{
			throw new UnauthorizedAccessException();
		}
		ProfileLinkList profileLinkList = new PersonalizationLinksList(CurrentApplicationProxy, CurrentPartitionID);
		profileLinkList.AddListData(url, title, description, imageUrl, ((object)SPContext.Current.Web.CurrentUser).ToString(), string.Empty, 0L);
	}

	public static void AddSiteLink(SPServiceContext serviceContext, SPUser owner, string url, string title, string description, string imageUrl)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (string.IsNullOrEmpty(title))
		{
			throw new ArgumentNullException("title");
		}
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (!IsSystemAccount(owner) && !HasAdminPermissions(serviceContext))
		{
			throw new UnauthorizedAccessException();
		}
		UserProfileApplicationProxy userProfileApplicationProxy = GetUserProfileApplicationProxy(serviceContext);
		Guid partitionID = GetPartitionID(serviceContext);
		ProfileLinkList profileLinkList = new PersonalizationLinksList(userProfileApplicationProxy, partitionID);
		DataTable listData = profileLinkList.GetListData();
		foreach (DataRow row in listData.Rows)
		{
			if (row["Url"].ToString() == url)
			{
				ULS.SendTraceTag(2373781u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Skipped adding promoted tile for URL '{0}' because it already exists", url);
				return;
			}
		}
		profileLinkList.AddListData(url, title, description, imageUrl, ((object)owner).ToString(), string.Empty, 0L);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None, OperationType = OperationType.Read)]
	public static void DeleteSiteLink(int itemID)
	{
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			throw new InvalidOperationException();
		}
		if (!HasAdminPermissions())
		{
			throw new UnauthorizedAccessException();
		}
		ProfileLinkList profileLinkList = new PersonalizationLinksList(CurrentApplicationProxy, CurrentPartitionID);
		profileLinkList.DeleteListData(new long[1] { itemID });
	}

	public static bool DoesSiteLinkExist(SPServiceContext serviceContext, string url)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		UserProfileApplicationProxy userProfileApplicationProxy = GetUserProfileApplicationProxy(serviceContext);
		Guid partitionID = GetPartitionID(serviceContext);
		ProfileLinkList profileLinkList = new PersonalizationLinksList(userProfileApplicationProxy, partitionID);
		DataTable listData = profileLinkList.GetListData();
		foreach (DataRow row in listData.Rows)
		{
			if (row["Url"].ToString() == url)
			{
				return true;
			}
		}
		return false;
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None, OperationType = OperationType.Read)]
	public static TileData[] GetPromotedLinksAsTiles()
	{
		if (SPServiceContext.Current == (SPServiceContext)null || SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new InvalidOperationException();
		}
		if (SPContext.Current.Web.CurrentUser == null || SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			throw new UnauthorizedAccessException();
		}
		return GetPromotedLinksAsTiles(null);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None, OperationType = OperationType.Read)]
	public static void UpdateSiteLink(int itemID, string url, string title, string description, string imageUrl)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (string.IsNullOrEmpty(title))
		{
			throw new ArgumentNullException("title");
		}
		if (SPServiceContext.Current == (SPServiceContext)null || SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
		{
			throw new InvalidOperationException();
		}
		if (!HasAdminPermissions())
		{
			throw new UnauthorizedAccessException();
		}
		ProfileLinkList profileLinkList = new PersonalizationLinksList(CurrentApplicationProxy, CurrentPartitionID);
		profileLinkList.UpdateListData(itemID, url, title, description, imageUrl, ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name, string.Empty, 0L);
	}

	internal static TileData[] GetPromotedLinksAsTiles(Page page)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		List<TileData> list = new List<TileData>();
		ProfileLinkList profileLinkList = new PersonalizationLinksList(CurrentApplicationProxy, CurrentPartitionID);
		DataTable listData = profileLinkList.GetListData();
		int num = 1;
		UserProfile userProfile = null;
		Privacy privacyLevel;
		if (page is IPersonalPage personalPage)
		{
			privacyLevel = AsSeenBy.GetEffectivePrivacy(page);
			userProfile = personalPage.Profile;
		}
		else
		{
			privacyLevel = Privacy.Private;
			UserProfileManager userProfileManager = new UserProfileManager();
			try
			{
				userProfile = userProfileManager.GetUserProfile(bCreateIfNotExist: false);
			}
			catch (UserNotFoundException)
			{
			}
		}
		checked
		{
			if (userProfile != null)
			{
				PersonalizationLinkManager personalizationLinkManager = null;
				try
				{
					personalizationLinkManager = userProfile.PersonalizationLinks;
				}
				catch (UnauthorizedAccessException ex2)
				{
					ULS.SendTraceTag(2422862u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "PromotedSitesViewWorker:GetPromotedLinksAsTiles: attempt to access personalization links by another user or non-admin: {0}", ex2);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2422863u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PromotedSitesViewWorker:GetPromotedLinksAsTiles: unknown error attempting to access personalization links: {0}", ex3);
					throw;
				}
				if (personalizationLinkManager != null)
				{
					PersonalizationLink[] items = personalizationLinkManager.GetItems(privacyLevel);
					foreach (PersonalizationLink personalizationLink in items)
					{
						TileData val = new TileData();
						val.ID = num + listData.Rows.Count;
						val.Title = personalizationLink.Title;
						val.LinkLocation = personalizationLink.Url;
						TileData val2 = val;
						val2.AddCustomField("IsPersonalizedLink", "true");
						list.Insert(0, val2);
						num++;
					}
				}
			}
			foreach (DataRow row in listData.Rows)
			{
				if (AudienceManager.IsCurrentUserInAudienceOf(row["TargetTo"].ToString(), showUntargetedAudience: true))
				{
					int iD = int.Parse(row["ItemID"].ToString(), CultureInfo.InvariantCulture);
					TileData val3 = new TileData();
					val3.ID = iD;
					val3.Title = row["Title"].ToString();
					val3.BackgroundImageLocation = row["ImageUrl"].ToString();
					val3.LinkLocation = row["Url"].ToString();
					val3.Description = row["Description"].ToString();
					TileData val4 = val3;
					val4.AddCustomField("IsPersonalizedLink", "false");
					list.Insert(0, val4);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].TileOrder = j;
			}
			return list.ToArray();
		}
	}

	private static UserProfileApplicationProxy GetUserProfileApplicationProxy(SPServiceContext context)
	{
		UserProfileApplicationProxy userProfileApplicationProxy = null;
		userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(context);
		if ((SPPersistedObject)(object)userProfileApplicationProxy == (SPPersistedObject)null)
		{
			throw new UserProfileApplicationNotAvailableException(StringResourceManager.GetString((LocStringId)8054));
		}
		return userProfileApplicationProxy;
	}

	private static Guid GetPartitionID(SPServiceContext context)
	{
		Guid subscriptionID = SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId);
		return GetUserProfileApplicationProxy(context).GetRawPartitionID(subscriptionID);
	}
}
