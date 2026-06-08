using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.OM;

internal class ApplicationHost
{
	private class QueueUserWorkItemState
	{
		public RequestContext RequestContext { get; private set; }

		public WaitCallback Callback { get; private set; }

		public object State { get; private set; }

		public QueueUserWorkItemState(RequestContext requestContext, WaitCallback callback, object state)
		{
			RequestContext = requestContext;
			Callback = callback;
			State = state;
		}
	}

	private static readonly IApplicationHostPeer s_applicationHostPeer = CreateApplicationHostInstance();

	public static IAccessServicesHost SessionHost => HostManager.GetProperty<IAccessServicesHostInstance, IAccessServicesHost>("Host");

	public static IAccessServicesHostInstance SessionHostInstance => HostManager.GetProperty<IAccessServicesHostInstance, IAccessServicesHostInstance>("CurrentHost");

	public static IResources Resources => s_applicationHostPeer.Resources;

	public static bool CatchAccessDeniedException
	{
		get
		{
			return s_applicationHostPeer.CatchAccessDeniedException;
		}
		set
		{
			s_applicationHostPeer.CatchAccessDeniedException = value;
		}
	}

	public static bool Valid => s_applicationHostPeer.Valid;

	private static IApplicationHostPeer CreateApplicationHostInstance()
	{
		return HostManager.GetInstance<IApplicationHostPeer>(null);
	}

	public static ISecureStoreManager GetSecureStoreManager(LoginType loginType)
	{
		return s_applicationHostPeer.GetSecureStoreManager(loginType);
	}

	public static ISecureStoreManager GetSecureStoreManager(LoginType loginType, SPServiceContext context)
	{
		return s_applicationHostPeer.GetSecureStoreManager(loginType, context);
	}

	public static BlobStorage GetBlobStorage(BlobStorageType storageType, NetworkCredential credential, IBlobStorage secondaryStorage)
	{
		return s_applicationHostPeer.GetBlobStorage(storageType, credential, secondaryStorage);
	}

	public static DatabaseStorageHost GetDatabaseStorageHost(DatabaseStorageType storageType, Guid siteId, Guid webId)
	{
		return s_applicationHostPeer.GetDatabaseStorageHost(storageType, siteId, webId);
	}

	public static RequestContext GetRequestContext()
	{
		return s_applicationHostPeer.GetRequestContext();
	}

	public static void ValidateApplicationEntryPoint()
	{
		s_applicationHostPeer.ValidateApplicationEntryPoint();
	}

	public static string BuildDatePickerQueryString()
	{
		return s_applicationHostPeer.BuildDatePickerQueryString();
	}

	public static string GetAppName()
	{
		return s_applicationHostPeer.GetAppName();
	}

	public static string GetUserCulture()
	{
		return s_applicationHostPeer.GetUserCulture();
	}

	public static string MakeFullUrl(string strUrl)
	{
		return s_applicationHostPeer.MakeFullUrl(strUrl);
	}

	public static string GetBrowserCacheSafeLayoutsUrl(string filename)
	{
		return s_applicationHostPeer.GetBrowserCacheSafeLayoutsUrl(filename);
	}

	public static bool ValidateCanary()
	{
		return s_applicationHostPeer.ValidateCanary();
	}

	public static int GetCanaryTimeout()
	{
		return s_applicationHostPeer.GetCanaryTimeout();
	}

	public static void SetAppPrincipalIdentifier(string appPrincipalIdentifier)
	{
		s_applicationHostPeer.SetAppPrincipalIdentifier(appPrincipalIdentifier);
	}

	public static string ThemedImageClusterUrl(string imageFilename, string themeKey)
	{
		return s_applicationHostPeer.ThemedImageClusterUrl(imageFilename, themeKey);
	}

	public static void HandleAccessDenied(Exception ex)
	{
		s_applicationHostPeer.HandleAccessDenied(ex);
	}

	public static bool Redirect(string url)
	{
		return s_applicationHostPeer.Redirect(url);
	}

	public static bool RedirectToPage(string pagePath)
	{
		return s_applicationHostPeer.RedirectToPage(pagePath);
	}

	public static void TransferToErrorPage(string message, string linkText, string linkUrl)
	{
		s_applicationHostPeer.TransferToErrorPage(message, linkText, linkUrl);
	}

	public static int LocalToJulianDay(int year, int month, int day)
	{
		return s_applicationHostPeer.LocalToJulianDay(year, month, day);
	}

	public static void RegisterScriptMenu(Page page, HttpContext context)
	{
		s_applicationHostPeer.RegisterScriptMenu(page, context);
	}

	public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer)
	{
		s_applicationHostPeer.RegisterScriptAfterUI(page, name, localizable, defer);
	}

	public static void RegisterScript(Page page, string name, bool localizable, bool defer)
	{
		s_applicationHostPeer.RegisterScript(page, name, localizable, defer);
	}

	public static IMonitoredScopePeer CreateMonitoredScopePeer(string trace, uint? executionThreshold)
	{
		return s_applicationHostPeer.CreateMonitoredScopePeer(trace, executionThreshold);
	}

	public static string GetApplicationPoolAccountName()
	{
		return s_applicationHostPeer.GetApplicationPoolAccountName();
	}

	public static int GetMaxDatabasesPerLogicalServer()
	{
		return s_applicationHostPeer.GetMaxDatabasesPerLogicalServer();
	}

	public static bool IsHosted()
	{
		return s_applicationHostPeer.IsHosted();
	}

	public static Uri GetRequestUrl()
	{
		return s_applicationHostPeer.GetRequestUrl();
	}

	public static string GetWebUrl()
	{
		return s_applicationHostPeer.GetWebUrl();
	}

	public static bool CheckUserHasAccessServicesLicense()
	{
		return s_applicationHostPeer.CheckUserHasAccessServicesLicense();
	}

	public static bool IsAccessServicesEnabled(string siteUrl)
	{
		return s_applicationHostPeer.IsAccessServicesEnabled(siteUrl);
	}

	public static bool IsAccessServicesEnabled(Guid siteId)
	{
		return s_applicationHostPeer.IsAccessServicesEnabled(siteId);
	}

	public static bool IsAccessServicesNewAppEnabled(string siteUrl)
	{
		return s_applicationHostPeer.IsAccessServicesNewAppEnabled(siteUrl);
	}

	public static bool IsAccessServicesNewAppEnabled(Guid siteId)
	{
		return s_applicationHostPeer.IsAccessServicesNewAppEnabled(siteId);
	}

	public static string GetLocalizedString(string source, string resource, uint lcid)
	{
		return s_applicationHostPeer.GetLocalizedString(source, resource, lcid);
	}

	public static bool QueueUserWorkItem(WaitCallback callback, object state)
	{
		QueueUserWorkItemState state2 = new QueueUserWorkItemState((ContextScope.Current != null) ? ContextScope.Current.RequestContext : null, callback, state);
		return SessionHostInstance.QueueUserWorkItem(QueueUserWorkItemThreadProc, state2);
	}

	public static string GetMarketPlaceServiceUrl()
	{
		return s_applicationHostPeer.GetMarketPlaceServiceUrl();
	}

	public static void SendEmail(Guid siteId, string fromName, string to, string cc, string bcc, string subject, string body)
	{
		s_applicationHostPeer.SendEmail(siteId, fromName, to, cc, bcc, subject, body);
	}

	public static void RegisterAlchemyAppToAAD(List<Uri> redirectUrls)
	{
		s_applicationHostPeer.RegisterAlchemyAppToAAD(redirectUrls);
	}

	public static void RegisterAlchemyAppToAAD(List<Uri> redirectUrls, Dictionary<Guid, List<Guid>> permissionList)
	{
		s_applicationHostPeer.RegisterAlchemyAppToAAD(redirectUrls, permissionList);
	}

	public static void DeregisterAlchemyAppFromAAD()
	{
		s_applicationHostPeer.DeregisterAlchemyAppFromAAD();
	}

	public static void SetAppRequireResourceAccessScope(Dictionary<Guid, List<Guid>> permissionList)
	{
		s_applicationHostPeer.SetAppRequireResourceAccessScope(permissionList);
	}

	public static string DisplayNameOfPrincipal(string input)
	{
		return s_applicationHostPeer.DisplayNameOfPrincipal(input);
	}

	private static void QueueUserWorkItemThreadProc(object state)
	{
		QueueUserWorkItemState queueUserWorkItemState = (QueueUserWorkItemState)state;
		try
		{
			using (new RequestCache())
			{
				using AttachableDisposeObject attachableDisposeObject = new AttachableDisposeObject();
				if (queueUserWorkItemState.RequestContext != null)
				{
					attachableDisposeObject.Attach(new ContextScope(queueUserWorkItemState.RequestContext));
				}
				queueUserWorkItemState.Callback(queueUserWorkItemState.State);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6559298u, ULSCat.msoulscat_ACCSRV_Host, ex, "ApplicationHost.QueueUserWorkItemThreadProc: Exception thrown from WorkItemThreadProc.");
		}
	}
}
