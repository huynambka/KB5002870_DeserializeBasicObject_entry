using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class RequestCache : MandatoryUsingObject
{
	private class RequestItems : MandatoryUsingObject
	{
		private Dictionary<string, LoginConfiguration> m_applicationLogins;

		private Dictionary<string, LoginConfiguration> m_localDBApplicationLogins;

		private Dictionary<string, LoginConfiguration> m_serverLogins;

		private Dictionary<string, ApplicationCommandScope> m_applicationCommandScopes;

		private RequestMetrics m_requestMetrics;

		public Dictionary<string, LoginConfiguration> ApplicationLogins => m_applicationLogins;

		public Dictionary<string, LoginConfiguration> LocalDBApplicationLogins => m_localDBApplicationLogins;

		public Dictionary<string, LoginConfiguration> ServerLogins => m_serverLogins;

		public Dictionary<string, ApplicationCommandScope> ApplicationCommandScopes => m_applicationCommandScopes;

		public RequestMetrics RequestMetrics => m_requestMetrics;

		public RequestItems()
		{
			m_applicationLogins = new Dictionary<string, LoginConfiguration>();
			m_localDBApplicationLogins = new Dictionary<string, LoginConfiguration>();
			m_serverLogins = new Dictionary<string, LoginConfiguration>();
			m_applicationCommandScopes = new Dictionary<string, ApplicationCommandScope>();
			m_requestMetrics = new RequestMetrics();
		}

		public override void Dispose()
		{
			base.Dispose();
			foreach (ApplicationCommandScope value in m_applicationCommandScopes.Values)
			{
				value.Dispose();
			}
			if (m_requestMetrics != null)
			{
				ULS.SendTraceTag(2138448u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "RequestCache.RequestMetrics - Requests took {0} ms. Sql requests count {1}, duration {2} ms", m_requestMetrics.TotalTimeSpentInRequest, m_requestMetrics.SqlRequestsCount, m_requestMetrics.TotalTimeSpentInSqlRequests);
				m_requestMetrics = null;
			}
			m_applicationLogins = null;
			m_localDBApplicationLogins = null;
			m_serverLogins = null;
			m_applicationCommandScopes = null;
		}
	}

	[ThreadStatic]
	private static RequestItems s_requestCacheItems;

	[ThreadStatic]
	private static int s_referenceCount = 0;

	private static RequestItems RequestCacheItems
	{
		get
		{
			if (s_requestCacheItems == null)
			{
				throw new InvalidOperationException("RequestCache not yet initialized.");
			}
			return s_requestCacheItems;
		}
	}

	public static Dictionary<string, ApplicationCommandScope> CachedApplicationCommandScopes => RequestCacheItems.ApplicationCommandScopes;

	public static RequestMetrics CachedRequestMetrics
	{
		get
		{
			if (s_requestCacheItems == null)
			{
				return null;
			}
			return RequestCacheItems.RequestMetrics;
		}
	}

	public RequestCache()
	{
		ULS.SendTraceTag(4257541u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Verbose, "RequestCache.RequestCache: Reference count: {0}", s_referenceCount);
		if (s_referenceCount == 0)
		{
			s_requestCacheItems = new RequestItems();
		}
		s_referenceCount++;
	}

	public override void Dispose()
	{
		s_referenceCount--;
		ULS.SendTraceTag(4257542u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Verbose, "RequestCache.Dispose: Reference count: {0}", s_referenceCount);
		if (s_referenceCount == 0)
		{
			base.Dispose();
			s_requestCacheItems.Dispose();
			s_requestCacheItems = null;
		}
	}

	public static LoginConfiguration GetSecureStoreLogin(string loginTargetApplicationId, LoginType loginType)
	{
		Dictionary<string, LoginConfiguration> dictionary = null;
		dictionary = loginType switch
		{
			LoginType.ServerLogin => RequestCacheItems.ServerLogins, 
			LoginType.LocalDBApplicationLogin => RequestCacheItems.LocalDBApplicationLogins, 
			_ => RequestCacheItems.ApplicationLogins, 
		};
		if (dictionary != null && dictionary.TryGetValue(loginTargetApplicationId, out var value))
		{
			ULS.SendTraceTag(1855886u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Cache hit for target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
		}
		else
		{
			ULS.SendTraceTag(1855887u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Cache miss for target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
			value = ApplicationHost.GetSecureStoreManager(loginType).GetLogin(loginTargetApplicationId);
			if (dictionary != null)
			{
				ULS.SendTraceTag(4325632u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Caching target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
				dictionary[loginTargetApplicationId] = value;
			}
		}
		return value;
	}

	public static bool SecureStoreLoginExists(string loginTargetApplicationId, LoginType loginType)
	{
		bool flag = false;
		Dictionary<string, LoginConfiguration> dictionary = null;
		dictionary = loginType switch
		{
			LoginType.ServerLogin => RequestCacheItems.ServerLogins, 
			LoginType.LocalDBApplicationLogin => RequestCacheItems.LocalDBApplicationLogins, 
			_ => RequestCacheItems.ApplicationLogins, 
		};
		if (dictionary != null && dictionary.TryGetValue(loginTargetApplicationId, out var value))
		{
			ULS.SendTraceTag(4826758u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Cache hit for target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(4826759u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Cache miss for target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
			flag = ApplicationHost.GetSecureStoreManager(loginType).TryGetLogin(loginTargetApplicationId, out value);
			if (dictionary != null && flag)
			{
				ULS.SendTraceTag(4826760u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "RequestCache.GetSecureStoreLogin: Caching target application='{0}'; LoginType='{1}'.", loginTargetApplicationId, loginType.ToString());
				dictionary[loginTargetApplicationId] = value;
			}
		}
		return flag;
	}

	public static void ResetCachedCommandScopeConnections()
	{
		foreach (ApplicationCommandScope value in CachedApplicationCommandScopes.Values)
		{
			try
			{
				value.ResetConnection();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(7143563u, ULSCat.msoulscat_ACCSRV_Database, ex, "RequestCache.ResetCachedCommandScopeConnections: Exception ocurred while resetting cached command scope connections.");
			}
		}
	}
}
