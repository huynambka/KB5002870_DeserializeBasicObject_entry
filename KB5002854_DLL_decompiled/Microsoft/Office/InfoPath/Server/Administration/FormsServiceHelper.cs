using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class FormsServiceHelper
{
	[Flags]
	internal enum PreferredBrowser
	{
		InternetExplorer = 0,
		Netscape = 1,
		FireFox = 2,
		Safari = 4
	}

	private static readonly FormsServiceHelper _localInstance = new FormsServiceHelper();

	private static SortedList<string, string> _allowedResourceFileExtensions = new SortedList<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ ".png", "image/png" },
		{ ".jpg", "image/jpeg" },
		{ ".gif", "image/gif" }
	};

	internal static SortedList<string, string> AllowedResourceFileExtensions => _allowedResourceFileExtensions;

	internal static int DefaultDataConnectionTimeout
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().DefaultDataConnectionTimeout;
			}
			return GetDefaultDataConnectionTimeout();
		}
	}

	internal static int MaxDataConnectionTimeout
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxDataConnectionTimeout;
			}
			return GetMaxDataConnectionTimeout();
		}
	}

	internal static int MaxDataConnectionResponseSize
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxDataConnectionResponseSize;
			}
			return GetMaxDataConnectionResponseSize();
		}
	}

	internal static long MaxDataConnectionRoundTrip
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxDataConnectionRoundTrip;
			}
			return GetMaxDataConnectionRoundTrip();
		}
	}

	internal static long MaxFormLoadTime
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxFormLoadTime;
			}
			return GetMaxFormLoadTime();
		}
	}

	internal static bool RequireSslForDataConnections
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().RequireSslForDataConnections;
			}
			return GetRequireSslForDataConnections();
		}
	}

	internal static bool AllowEmbeddedSqlForDataConnections
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().AllowEmbeddedSqlForDataConnections;
			}
			return GetAllowEmbeddedSqlForDataConnections();
		}
	}

	internal static bool AllowUdcAuthenticationForDataConnections
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().AllowUdcAuthenticationForDataConnections;
			}
			return GetAllowUdcAuthenticationForDataConnections();
		}
	}

	internal static bool AllowUserFormCrossDomainDataConnections
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().AllowUserFormCrossDomainDataConnections;
			}
			return GetAllowUserFormCrossDomainDataConnections();
		}
	}

	internal static PreferredBrowser CachedBrowserStreams
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().CachedBrowserStreams;
			}
			return GetCachedBrowserStreams();
		}
	}

	internal static int MaxSizeOfUserFormState
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxSizeOfUserFormState;
			}
			return GetMaxSizeOfFormSessionState();
		}
	}

	internal static int MaxPostbacksPerSession
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxPostbacksPerSession;
			}
			return GetMaxPostbacksPerSession();
		}
	}

	internal static int MaxUserActionsPerPostback
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().MaxUserActionsPerPostback;
			}
			return GetMaxUserActionsPerPostback();
		}
	}

	internal static int ActiveSessionsTimeout
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().ActiveSessionsTimeout;
			}
			return GetActiveSessionsTimeout();
		}
	}

	internal static bool AllowViewState
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().AllowViewState;
			}
			return GetAllowViewState();
		}
	}

	internal static int ViewStateThreshold
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().ViewStateThreshold;
			}
			return GetViewStateThreshold();
		}
	}

	internal static Dictionary<string, string> DigitalSignatureActiveXVersions
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				return FormsServiceWrapper.GetLocal().DigitalSignatureActiveXVersions;
			}
			return GetDigitalSignatureActiveXVersions();
		}
	}

	private FormsServiceHelper()
	{
	}

	internal static FormsServiceHelper GetLocal()
	{
		return _localInstance;
	}

	private static int GetDefaultDataConnectionTimeout()
	{
		return FormsService.GetLocal().DefaultDataConnectionTimeout;
	}

	private static int GetMaxDataConnectionTimeout()
	{
		return FormsService.GetLocal().MaxDataConnectionTimeout;
	}

	private static int GetMaxDataConnectionResponseSize()
	{
		return FormsService.GetLocal().MaxDataConnectionResponseSize;
	}

	private static long GetMaxDataConnectionRoundTrip()
	{
		return FormsService.GetLocal().MaxDataConnectionRoundTrip;
	}

	private static long GetMaxFormLoadTime()
	{
		return FormsService.GetLocal().MaxFormLoadTime;
	}

	private static bool GetRequireSslForDataConnections()
	{
		return FormsService.GetLocal().RequireSslForDataConnections;
	}

	private static bool GetAllowEmbeddedSqlForDataConnections()
	{
		return FormsService.GetLocal().AllowEmbeddedSqlForDataConnections;
	}

	private static bool GetAllowUdcAuthenticationForDataConnections()
	{
		return FormsService.GetLocal().AllowUdcAuthenticationForDataConnections;
	}

	private static bool GetAllowUserFormCrossDomainDataConnections()
	{
		return FormsService.GetLocal().AllowUserFormCrossDomainDataConnections;
	}

	private static PreferredBrowser GetCachedBrowserStreams()
	{
		return FormsService.GetLocal().CachedBrowserStreams;
	}

	private static int GetMaxSizeOfFormSessionState()
	{
		return FormsService.GetLocal().MaxSizeOfUserFormState;
	}

	private static int GetMaxPostbacksPerSession()
	{
		return FormsService.GetLocal().MaxPostbacksPerSession;
	}

	private static int GetMaxUserActionsPerPostback()
	{
		return FormsService.GetLocal().MaxUserActionsPerPostback;
	}

	private static int GetActiveSessionsTimeout()
	{
		return FormsService.GetLocal().ActiveSessionsTimeout;
	}

	private static bool GetAllowViewState()
	{
		return FormsService.GetLocal().AllowViewState;
	}

	private static int GetViewStateThreshold()
	{
		return FormsService.GetLocal().ViewStateThreshold;
	}

	private static Dictionary<string, string> GetDigitalSignatureActiveXVersions()
	{
		return FormsService.GetLocal().DigitalSignatureActiveXVersions;
	}
}
