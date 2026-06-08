using System;
using System.Collections.Concurrent;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Directory.SharePoint.Utils;

internal static class CommonPointPublishingUtils
{
	internal static ConcurrentDictionary<Guid, string> siteSubscriptionPortalUrl = new ConcurrentDictionary<Guid, string>();

	internal static string GetHubUrl()
	{
		string tenantPortalUrl = GetTenantPortalUrl();
		return GetHubUrlFromPortalUrl(tenantPortalUrl);
	}

	internal static string GetHubUrlFromSiteSubscription(SPSiteSubscription siteSubscription)
	{
		string tenantPortalUrlFromSiteSubscription = GetTenantPortalUrlFromSiteSubscription(siteSubscription);
		return GetHubUrlFromPortalUrl(tenantPortalUrlFromSiteSubscription);
	}

	private static string GetHubUrlFromPortalUrl(string tenantPortalUrl)
	{
		if (string.IsNullOrEmpty(tenantPortalUrl))
		{
			if (SPContext.Current != null && !ServerApplication.IsSPO)
			{
				return SPContext.Current.Web.Url;
			}
			return null;
		}
		return SPUrlUtility.CombineUrl(tenantPortalUrl, SPPointPublishingHelper.HubRelativePathPrefix);
	}

	internal static string GetPersonalSiteUrl(string userAlias)
	{
		if (string.IsNullOrEmpty(userAlias))
		{
			return null;
		}
		if (SPContext.Current == null)
		{
			throw new InvalidOperationException("Current context cannot be null");
		}
		string tenantPortalUrl = GetTenantPortalUrl();
		if (string.IsNullOrEmpty(tenantPortalUrl))
		{
			return null;
		}
		string text = SPUrlUtility.CombineUrl(tenantPortalUrl, SPPointPublishingHelper.PersonalRelativePathPrefix);
		return SPUrlUtility.CombineUrl(text, userAlias);
	}

	internal static string GetTenantPortalUrlFromSiteSubscription(SPSiteSubscription siteSubscription)
	{
		string result = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		settings.TryGetAdminProperty("PortalUrl", ref result);
		return result;
	}

	private static string GetTenantPortalUrl()
	{
		string result = null;
		try
		{
			SPSiteSubscription siteSubscription = ((SPContext.Current == null) ? null : SPContext.Current.SiteSubscription);
			if (siteSubscription == null)
			{
				return null;
			}
			Guid id = siteSubscription.Id.Id;
			result = siteSubscriptionPortalUrl.GetOrAdd(id, (Guid key) => GetTenantPortalUrlFromSiteSubscription(siteSubscription));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6403807u, ULSCat.msoulscat_OSRV_General, ex, "Cannot get tenant information");
		}
		return result;
	}

	internal static void CompletePersonalSiteProvisioning(SPWeb web, SPUser creatorUser)
	{
		SPGroup val = GetGroup(web, "$Resources:cmscore,PointPublishingContributorsGroupName");
		val.AddUser(creatorUser);
		val.Update();
		SPGroup val2 = GetGroup(web, "$Resources:cmscore,PointPublishingViewersGroupName");
		AddAllUsersToGroup(web.Site, val2, isEveryone: false);
		val2.Update();
	}

	private static SPGroup GetGroup(SPWeb web, string groupName)
	{
		string localizedString = SPUtility.GetLocalizedString(groupName, (string)null, web.Language);
		localizedString = NormalizeSharePointGroupName(localizedString, web.Title);
		return web.SiteGroups[localizedString];
	}

	private static void AddAllUsersToGroup(SPSite site, SPGroup group, bool isEveryone)
	{
		//IL_0074: Expected O, but got Unknown
		//IL_00e9: Expected O, but got Unknown
		SPWeb rootWeb = site.RootWeb;
		SPUser val = null;
		if (site.WebApplication.UseClaimsAuthentication)
		{
			try
			{
				if (isEveryone)
				{
					string versionedString = SPResource.GetVersionedString15(site, site.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
					val = EnsureClaimUser(site, includeShareByEmailGuestUsers: true, versionedString);
				}
				else
				{
					string displayName = SPResource.GetString(site.RootWeb.UICulture, "AllUsersExceptExternalClaimValue", new object[0]);
					val = EnsureClaimUser(site, includeShareByEmailGuestUsers: false, displayName);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(6570057u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Unable to add AllAuthenticatedUsersSid as an SPUser. This is normal in a non-Claims-Auth case. Exception: '{0}'", ((object)ex2).ToString());
			}
		}
		else
		{
			try
			{
				string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
				SPResource.GetVersionedString15(site, site.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
				val = rootWeb.EnsureUser(value);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(6570058u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Unable to add Windows-Auth-AllAuthenticatedUsers as an SPUser. This is normal in a non-Windows-Auth case. Exception: '{0}'", ((object)ex4).ToString());
			}
		}
		if (val != null)
		{
			group.AddUser(val);
		}
	}

	private static SPUser EnsureClaimUser(SPSite site, bool includeShareByEmailGuestUsers, string displayName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SPWeb rootWeb = site.RootWeb;
		Uri uri = new Uri(site.Url);
		SPClaimProviderOperationOptions val = (SPClaimProviderOperationOptions)0;
		string[] array = null;
		SPUser result = null;
		SPAllUsersClaimArguments val2 = new SPAllUsersClaimArguments(uri, true, includeShareByEmailGuestUsers);
		SPClaim val3 = SPClaimProviderOperations.CreateClaim(uri, val, array, (SPClaimArguments)(object)val2);
		if (val3 != null)
		{
			ULS.SendTraceTag(6570059u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Found a claim for includeShareByEmailGuestUsers = '{0}'.  Ensuring that the corresponding user has the correct display name.", includeShareByEmailGuestUsers);
			string text = SPClaimProviderManager.Local.EncodeClaim(val3);
			result = rootWeb.EnsureUser(text);
		}
		else
		{
			ULS.SendTraceTag(6570060u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Did not find a claim for includeShareByEmailGuestUsers = '{0}'.  No corresponding user to create or modify.", includeShareByEmailGuestUsers);
		}
		return result;
	}

	internal static string NormalizeSharePointGroupName(string name, string webTitle)
	{
		name = name.Trim();
		checked
		{
			int num = name.Length - 255;
			if (num > 0)
			{
				name = name.Replace(webTitle, webTitle.Substring(0, webTitle.Length - num));
				if (name.Length > 255)
				{
					name = name.Substring(0, 255);
				}
			}
			char[] array = name.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if ("/\\[]:|<>+=;,?*'\"@".IndexOf(array[i]) >= 0)
				{
					array[i] = '_';
				}
			}
			return new string(array);
		}
	}
}
