using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Portal.Project;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(Name = "MySiteRecommendations", ServerTypeId = "{25BF791E-BD66-4ec7-9232-727CB4820E1A}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ProjectDiscoveryInternalService
{
	[ClientCallableMethod]
	public static bool FollowItem(Uri uri, Uri personalSiteUri, ProjectDiscoveryCategory category)
	{
		bool flag = false;
		try
		{
			using ProjectDiscoveryHelper projectDiscoveryHelper = new ProjectDiscoveryHelper(personalSiteUri);
			flag = projectDiscoveryHelper.Follow(uri);
			projectDiscoveryHelper.ClearCachedBlobForCurrentUser(category);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2373381u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
			throw;
		}
	}

	[ClientCallableMethod]
	public static bool StopFollowingItem(Uri uri, Uri personalSiteUri, ProjectDiscoveryCategory category)
	{
		bool flag = false;
		try
		{
			using ProjectDiscoveryHelper projectDiscoveryHelper = new ProjectDiscoveryHelper(personalSiteUri);
			flag = projectDiscoveryHelper.StopFollowing(uri);
			projectDiscoveryHelper.ClearCachedBlobForCurrentUser(category);
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2373382u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
			throw;
		}
	}

	[ClientCallableMethod]
	public static CacheBlob FetchCacheBlob(ProjectDiscoveryCategory category, Uri personalSiteUri, bool forceRefresh)
	{
		try
		{
			using ProjectDiscoveryHelper projectDiscoveryHelper = new ProjectDiscoveryHelper(personalSiteUri);
			return projectDiscoveryHelper.FetchCachedBlobForCurrentUser(category, forceRefresh);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2373383u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
			throw;
		}
	}

	[ClientCallableMethod]
	public static CacheBlob FetchCacheBlobV2(ProjectDiscoveryCategory category, Uri personalSiteUri, bool forceRefresh)
	{
		try
		{
			using ProjectDiscoveryHelper projectDiscoveryHelper = new ProjectDiscoveryHelper(personalSiteUri);
			return projectDiscoveryHelper.FetchCachedBlobForCurrentUserV2(category, forceRefresh);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(16819608u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
			throw;
		}
	}

	[ClientCallableMethod]
	public static CacheBlob FetchCachedBlobForRecentSites(ProjectDiscoveryCategory category, Uri personalSiteUri, bool forceRefresh)
	{
		try
		{
			using ProjectDiscoveryHelper projectDiscoveryHelper = new ProjectDiscoveryHelper(personalSiteUri);
			return projectDiscoveryHelper.FetchCachedBlobForRecentSites(category);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(16819609u, ULSCat.msoulscat_SPS_ProjectDiscovery, ex);
			throw;
		}
	}
}
