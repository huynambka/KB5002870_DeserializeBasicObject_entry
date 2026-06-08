using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.ObjectCache;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterUtil
{
	internal delegate void CodeToRunWithoutHttpContext();

	internal delegate void CodeToRunUnderImpersonation(bool differentIdentity);

	internal class DataAdapterCacheRemovalHandler : CacheManager.ICacheRemovalHandler
	{
		public string EntryPrefix => "dataAdapter_";

		public void OnItemRemoved(string key, DeletionReason reason)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				string text = CacheManager.CacheItemRemovedReasons[reason];
				ULS.SendTraceTag(1831952753u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Cached UDC file '{0}' is removed from cache. Reason: {1}", key, text);
			}
		}
	}

	private const string _dataAdapterCachePrefix = "dataAdapter_";

	private const int _cacheExpiration = 5;

	private static object _lockObject = new object();

	internal static bool AllowIWCrossDomain => FormsServiceHelper.AllowUserFormCrossDomainDataConnections;

	private DataAdapterUtil()
	{
	}

	internal static string GetDomainSafeUrl(DataAdapter adapter, Document document, string url, bool isDcl)
	{
		string url2 = url;
		if (document != null)
		{
			url2 = UrlUtils.GetAbsoluteUrl(document.HostInformation.AbsoluteSolutionLocation, url);
		}
		string alternateUrl = UrlUtils.GetAlternateUrl(url2);
		CheckDomainSafeUri(adapter, document, alternateUrl, isDcl);
		return alternateUrl;
	}

	internal static Uri GetDomainSafeUri(DataAdapter adapter, Document document, Uri uri, bool isDcl)
	{
		Uri uri2 = uri;
		if (document != null)
		{
			uri2 = UrlUtils.GetAbsoluteUri(new Uri(document.HostInformation.AbsoluteSolutionLocation), uri);
		}
		Uri alternateUri = UrlUtils.GetAlternateUri(uri2);
		CheckDomainSafeUri(adapter, document, alternateUri.AbsoluteUri, isDcl);
		return alternateUri;
	}

	private static void CheckDomainSafeUri(DataAdapter adapter, Document document, string stringUri, bool isDcl)
	{
		bool flag = true;
		Solution solution = adapter.Solution;
		if (isDcl && (IsSolutionAdminDeployed(solution) || AllowIWCrossDomain))
		{
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = false;
		flag2 = ((!PartialTrustExecutorHelper.IsPartialTrustAppDomain) ? solution.SecurityManager.IsDomainSafeUrl(stringUri, document) : SolutionSecurityManager.IsPTCDomainSafeUrl(stringUri));
		if (!flag2 && (document.DataAdapters[adapter.Name].UrlModifiedByRule || document.DataAdapters[adapter.Name].SetThroughOM))
		{
			flag2 = IsChangedUriSafe(adapter, document, stringUri);
		}
		if (!flag2)
		{
			ULSEvent uLSEvent = null;
			string empty = string.Empty;
			if (adapter.Kind == DataAdapterKind.Query)
			{
				uLSEvent = ULSEvent.eventIpfsDataAdapterSecurityErrorQuery;
				empty = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionIllegalXDomainQuery);
			}
			else
			{
				uLSEvent = ULSEvent.eventIpfsDataAdapterSecurityErrorSubmit;
				empty = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionIllegalXDomainSubmit);
			}
			DataAdapterException ex = new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterBrowserCrossDomainAccessError, uLSEvent);
			if (adapter.Kind == DataAdapterKind.Query)
			{
				ex.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterSecurityErrorQuery);
			}
			else
			{
				ex.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterSecurityErrorSubmit);
			}
			ex.StringUri = stringUri;
			ex.SafeUserMessage = empty;
			throw ex;
		}
	}

	private static bool IsChangedUriSafe(DataAdapter adapter, Document document, string stringUri)
	{
		bool result = false;
		if (document.DataAdapters[adapter.Name] is Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterXmlFile dataAdapterXmlFile && !string.IsNullOrEmpty(dataAdapterXmlFile.FileUrlFromUdc) && !string.IsNullOrEmpty(stringUri) && Uri.TryCreate(dataAdapterXmlFile.FileUrlFromUdc, UriKind.Absolute, out var result2) && Uri.TryCreate(stringUri, UriKind.Absolute, out var result3))
		{
			result = Uri.Compare(result2, result3, UriComponents.SchemeAndServer, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return result;
	}

	internal static bool IsSolutionAdminDeployed(Solution solution)
	{
		return solution.Information.SolutionId.Model == SolutionDeploymentModel.Admin;
	}

	internal static void RunWithoutHttpContext(CodeToRunWithoutHttpContext codeToRun)
	{
		HttpContext current = HttpContext.Current;
		try
		{
			HttpContext.Current = null;
			codeToRun();
		}
		finally
		{
			HttpContext.Current = current;
		}
	}

	internal static void Impersonate(DataAdapterInformation adapterInfo, string userName, string password, CodeToRunUnderImpersonation codeToRun)
	{
		string userDomain = string.Empty;
		if (!string.IsNullOrEmpty(userName))
		{
			string[] array = userName.Split('\\', '@');
			if (array.Length > 2)
			{
				throw CreateDataAdapterExceptionForFailingLoging(null, adapterInfo, userName);
			}
			if (array.Length == 1)
			{
				userDomain = Environment.UserDomainName;
			}
			else
			{
				userDomain = array[0];
				userName = array[1];
			}
		}
		Impersonate(adapterInfo, userName, userDomain, password, codeToRun);
	}

	private static void Impersonate(DataAdapterInformation adapterInfo, string userName, string userDomain, string password, CodeToRunUnderImpersonation codeToRun)
	{
		if (!string.IsNullOrEmpty(userName))
		{
			SafeFileHandle safeFileHandle = null;
			bool success = false;
			IntPtr phToken = IntPtr.Zero;
			bool flag = false;
			try
			{
				flag = NativeMethods.LogonUser(userName, userDomain, password, LogonType.LOGON32_LOGON_NETWORK_CLEARTEXT, LogonProvider.LOGON32_PROVIDER_DEFAULT, out phToken);
				if (!flag)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					throw CreateDataAdapterExceptionForFailingLoging(new Win32Exception(lastWin32Error), adapterInfo, userName);
				}
			}
			finally
			{
				password = "";
				if (!flag && phToken != IntPtr.Zero)
				{
					NativeMethods.CloseHandle(phToken);
				}
			}
			using (safeFileHandle = new SafeFileHandle(phToken, ownsHandle: true))
			{
				if (safeFileHandle.IsInvalid)
				{
					throw CreateDataAdapterExceptionForFailingLoging(null, adapterInfo, userName);
				}
				try
				{
					safeFileHandle.DangerousAddRef(ref success);
					using (SecurityContext.Impersonate(safeFileHandle.DangerousGetHandle()))
					{
						codeToRun(differentIdentity: true);
						return;
					}
				}
				catch
				{
					throw;
				}
				finally
				{
					if (success)
					{
						safeFileHandle.DangerousRelease();
					}
				}
			}
		}
		codeToRun(differentIdentity: false);
	}

	private static DataAdapterException CreateDataAdapterExceptionForFailingLoging(Exception exception, DataAdapterInformation adapterInfo, string userName)
	{
		return new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, exception, InfoPathResourceManager.Ids.LogonFailed, userName);
	}

	internal static int GetAdminOMMaxResponseSize()
	{
		return FormsServiceHelper.MaxDataConnectionResponseSize;
	}

	internal static DataAdapterException CreateResponseSizeExceptionAndSendEvent(DataAdapter adapter, int maxResponseSize)
	{
		return CreateResponseSizeExceptionAndSendEvent(adapter.Name, maxResponseSize, adapter.Kind == DataAdapterKind.Query);
	}

	internal static DataAdapterException CreateResponseSizeExceptionAndSendEvent(string adapterName, int maxResponseSize, bool isQuery)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Monitorable))
		{
			if (isQuery)
			{
				ULS.SendTraceTag(1831952751u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Monitorable, "The " + adapterName + " is executing a query");
			}
			else
			{
				ULS.SendTraceTag(1831952752u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Monitorable, "The " + adapterName + " is executing a submit");
			}
		}
		DataAdapterResponseSizeException ex = new DataAdapterResponseSizeException(adapterName, maxResponseSize.ToString(CultureInfo.InvariantCulture));
		ex.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataConnectionResponseSize);
		ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ResponseExceedsDataConnectionResponseSizeError);
		return ex;
	}

	internal static void SetCachedObject<T>(string cacheId, T objectToCache) where T : class
	{
		lock (_lockObject)
		{
			CacheManager.Add("dataAdapter_" + cacheId, objectToCache, new TimeSpan(0, 5, 0));
		}
	}

	internal static T GetCachedObject<T>(string cacheId) where T : class
	{
		T val = null;
		return CacheManager.GetItem("dataAdapter_" + cacheId) as T;
	}
}
