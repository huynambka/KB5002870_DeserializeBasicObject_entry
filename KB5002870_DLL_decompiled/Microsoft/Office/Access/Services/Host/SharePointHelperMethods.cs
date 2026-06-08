using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.Host;

internal static class SharePointHelperMethods
{
	internal delegate void AppOperation(SafeSPWeb web, RequestApplication requestApplication);

	internal delegate void WebOperation(SafeSPWeb web);

	internal delegate void ErrorHandler(Exception exception, string errorObject);

	internal static bool ValidateDomainCompatibility(Guid compareSiteId, SafeSPSite compareToSite, SPUserToken userToken)
	{
		if (object.Equals(compareSiteId, compareToSite.ID))
		{
			return true;
		}
		SafeSPSite safeSPSite = null;
		try
		{
			safeSPSite = ((userToken == null) ? new SafeSPSite(compareSiteId) : new SafeSPSite(compareSiteId, userToken));
			if (safeSPSite != null && SafeSPSite.ValidateDomainCompatibility(safeSPSite, compareToSite))
			{
				return true;
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SPException)
		{
			throw;
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			throw;
		}
		finally
		{
			if (safeSPSite != null)
			{
				safeSPSite.Dispose();
				safeSPSite = null;
			}
		}
		return false;
	}

	internal static SafeSPSite GetSite(string fileLocation, IClaimsIdentity claimsIdentity)
	{
		try
		{
			SafeSPSite safeSPSite;
			if (claimsIdentity == null)
			{
				safeSPSite = new SafeSPSite(fileLocation);
			}
			else
			{
				SPUserToken userTokenFromClaimsIdentity = GetUserTokenFromClaimsIdentity(claimsIdentity, fileLocation);
				safeSPSite = new SafeSPSite(fileLocation, userTokenFromClaimsIdentity);
			}
			AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessLinkedTablePerfAB);
			if (!accessFeature.IsFeatureFlighted())
			{
				safeSPSite.AllowUnsafeUpdates = true;
			}
			return safeSPSite;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2185410u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SharePointHelperMethods.GetSite: Unable to open the SPSite '{0}' with exception  {{{1}}}", fileLocation, ex);
			throw new ApplicationDesignException(AccessServerMessageId.ExternalData_InvalidSite);
		}
	}

	internal static bool IsEqualSPUser(SPUser user1, SPUser user2)
	{
		if (!string.Equals(((SPPrincipal)user1).LoginName, ((SPPrincipal)user2).LoginName, StringComparison.Ordinal))
		{
			return false;
		}
		return true;
	}

	internal static string GetUserDisplayName(SafeSPWeb web, string loginName)
	{
		SPUser val = web.SiteUsers[loginName];
		string result;
		if (val == null)
		{
			result = string.Empty;
			ULS.SendTraceTag(405727u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserDisplayName: User, {0}, not found in SPWeb.SiteUsers collection.", loginName);
		}
		else
		{
			result = ((SPPrincipal)val).Name;
		}
		return result;
	}

	internal static IEnumerable<SafeSPSite> GetAllSafeSites(SPWebApplication webApplication)
	{
		foreach (SPSite item in (SPBaseCollection)webApplication.Sites)
		{
			SPSite site = item;
			yield return new SafeSPSite(site.ID);
		}
	}

	internal static IEnumerable<SafeSPWeb> GetAllSafeWebs(SafeSPSite site)
	{
		foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
		{
			SPWeb web = item;
			yield return new SafeSPWeb(site, web.ID);
		}
	}

	internal static void ExecuteForAllApps(AppOperation operation, ErrorHandler errorHandler)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPWebServiceCollection val = new SPWebServiceCollection(SPFarm.Local);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				ExecuteForAllApps(operation, item2, errorHandler);
			}
		}
	}

	internal static void ExecuteForAllApps(AppOperation operation, SPWebApplication webApplication, ErrorHandler errorHandler)
	{
		if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(3539998u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteForAllApps: The web application object is null. Skipping...");
			return;
		}
		try
		{
			ULS.SendTraceTag(3539999u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteForAllApps: Executing app operations on web application '{0}'", ((SPPersistedObject)webApplication).Name);
			if (!((SPPersistedObject)(object)GetAccessServicesWebServiceApplication(webApplication) != (SPPersistedObject)null))
			{
				return;
			}
			foreach (SafeSPSite allSafeSite in GetAllSafeSites(webApplication))
			{
				using (allSafeSite)
				{
					ExecuteForAllApps(operation, allSafeSite, errorHandler);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3540000u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SharepointHelperMethods.ExecuteForAllApps: Exception occurred executing app operations on web application '{0}'. Exception: {{{1}}}", ((SPPersistedObject)webApplication).Name, ex);
			errorHandler?.Invoke(ex, ((SPPersistedObject)webApplication).Name);
		}
	}

	internal static void ExecuteForAllApps(AppOperation operation, SafeSPSite site, ErrorHandler errorHandler)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (site == null)
		{
			ULS.SendTraceTag(3540001u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteForAllApps: The site object is null. Skipping...");
			return;
		}
		try
		{
			ULS.SendTraceTag(3540002u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteForAllApps: Executing app operations on site '{0}'", site.Url);
			SPServiceContextScope val = new SPServiceContextScope(site.GetContext());
			try
			{
				foreach (SafeSPWeb allSafeWeb in GetAllSafeWebs(site))
				{
					using (allSafeWeb)
					{
						ExecuteAppOperation(operation, allSafeWeb, errorHandler);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3540003u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SharepointHelperMethods.ExecuteForAllApps: Exception occurred executing app operations on site '{0}'. Exception: {{{1}}}", site.Url, ex);
			errorHandler?.Invoke(ex, site.Url);
		}
	}

	internal static void ExecuteAppOperation(AppOperation operation, SafeSPWeb web, ErrorHandler errorHandler)
	{
		if (web == null)
		{
			ULS.SendTraceTag(3540032u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteForAllApps: The web object is null. Skipping...");
			return;
		}
		try
		{
			ULS.SendTraceTag(3540033u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteAppOperation: Executing app operation on web '{0}'", web.Url);
			if (web.IsAppWeb)
			{
				using (new RequestCache())
				{
					RequestApplication requestApplication = MossApplicationHost.GetRequestApplication(web);
					operation(web, requestApplication);
					return;
				}
			}
			ULS.SendTraceTag(3540034u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.ExecuteAppOperation: '{0}' is not an app web. Skipping execution...", web.Url);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3540035u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SharepointHelperMethods.ExecuteAppOperation: Exception occurred executing operation on web '{0}'. Exception: {{{1}}}", web.Url, ex);
			errorHandler?.Invoke(ex, web.Url);
		}
	}

	internal static void ExecuteWebOperation(Guid siteId, Guid webId, WebOperation operation)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		using SafeSPSite safeSPSite = new SafeSPSite(siteId);
		using SafeSPWeb web = safeSPSite.OpenWeb(webId);
		SPServiceContextScope val = new SPServiceContextScope(safeSPSite.GetContext());
		try
		{
			using (new RequestCache())
			{
				operation(web);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool IsSearchCrawlerRequest()
	{
		if (HttpContext.Current != null)
		{
			return SPUtility.IsSearchRequest(HttpContext.Current.Request);
		}
		return false;
	}

	internal static bool TryGetSite(Guid siteId, out SafeSPSite site)
	{
		site = null;
		try
		{
			site = new SafeSPSite(siteId);
			return site != null;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(5023315u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SharepointHelperMethods.TryGetSite: Failed to get site '{0}'. Exception: {{{1}}}", siteId, ex);
		}
		return false;
	}

	internal static bool IsTestAppUrl(string url)
	{
		ULS.SendTraceTag(5895324u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.IsTestAppUrl: Url='{0}'. Start", url);
		bool flag = !string.IsNullOrEmpty(url) && Regex.IsMatch(url, "https?://spoam[0-9a-f\\-]+\\.[a-z]+\\.com/", RegexOptions.IgnoreCase);
		ULS.SendTraceTag(5895325u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.IsTestAppUrl: Url='{0}'; Success='{1}'. End", url, flag);
		return flag;
	}

	internal static SPServiceContext GetNonUserServiceContext()
	{
		return SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
	}

	internal static SPServiceContext GetValidServiceContext()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		ULS.SendTraceTag(6923722u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.TryGetValidSubscription. Start");
		SPWebServiceCollection val = new SPWebServiceCollection(SPFarm.Local);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				if ((SPPersistedObject)(object)GetAccessServicesWebServiceApplication(item2) != (SPPersistedObject)null)
				{
					SPSite val2 = ((IEnumerable<SPSite>)item2.Sites).FirstOrDefault((SPSite s) => s.SiteSubscription != null && s.SiteSubscription.Id != SPSiteSubscriptionIdentifier.Default);
					if (val2 != null)
					{
						SPServiceContext context = SPServiceContext.GetContext(val2);
						ULS.SendTraceTag(6923723u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SharepointHelperMethods.TryGetValidSubscription. Found valid service context with Subscription ID '{0}'", context.SiteSubscriptionId);
						return context;
					}
				}
			}
		}
		throw new InvalidOperationException("Could not find a valid service context within the Access Services Web Service Application in the local farm");
	}

	internal static AccessServicesWebServiceApplication GetAccessServicesWebServiceApplication(SPWebApplication webApplication)
	{
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = webApplication.ServiceApplicationProxyGroup.DefaultProxies.SingleOrDefault((SPServiceApplicationProxy p) => p is AccessServicesWebServiceApplicationProxy) as AccessServicesWebServiceApplicationProxy;
		if (!((SPPersistedObject)(object)accessServicesWebServiceApplicationProxy != (SPPersistedObject)null))
		{
			return null;
		}
		return accessServicesWebServiceApplicationProxy.Application;
	}

	internal static bool CheckIfHeartbeatTenantUrl(string url)
	{
		string text = (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? url.Substring("https://".Length) : url);
		if (text.StartsWith("a830edad9050849", StringComparison.OrdinalIgnoreCase) || text.StartsWith("spoam", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(36726338u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "SharePointHelperMethods.CheckIfHeartbeatTenantUrl: Url: {0} is for Heartbeat site.", url);
			return true;
		}
		return false;
	}

	private static SPUserToken GetUserTokenFromClaimsIdentity(IClaimsIdentity claimsIdentity, string contextLocation)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		ULS.SendTraceTag(405728u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: About to construct an SPUserToken. claimsIdentity.Name: {0}, contextLocation: {1}", ((IIdentity)claimsIdentity).Name, contextLocation);
		if (!Uri.TryCreate(contextLocation, UriKind.Absolute, out var result))
		{
			throw new InvalidOperationException("contextLocationUri");
		}
		try
		{
			return new SPUserToken((IIdentity)claimsIdentity, result);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(405730u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an ArgumentException. exception: {0}", ex);
			throw new FileNotFoundException("cannot construct SPUserToken associated with contextLocationUri location", ex);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(405731u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an InvalidOperationException. exception: {0}", ex2);
			throw new UnauthorizedAccessException("cannot construct SPUserToken associated with contextLocationUri location", ex2);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(405760u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an unexpected exception. exception: {0}", ex4);
			throw;
		}
	}
}
