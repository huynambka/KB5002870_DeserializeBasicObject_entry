using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientCallableSettings : SPAutoSerializingObject
{
	internal const int DefaultMaxNumberOfSPRequest = 16;

	internal const int DefaultMaxObjectPaths = 256;

	internal const int DefaultRequestXmlMaxDepth = 32;

	internal const bool DefaultEnableXsdValidation = true;

	internal const int DefaultRequestExectuionTimeUsageThreshold = 0;

	internal const bool DefaultEnableRequestUsage = true;

	internal const bool DefaultLogActionsIfHasRequestException = true;

	internal const bool DefaultEnableStackTrace = false;

	private const string O14SharePointServerStubName = "Microsoft.SharePoint.Proxy";

	internal static TimeSpan DefaultExecutionTimeout = TimeSpan.FromSeconds(90.0);

	[Persisted]
	private Collection<SPClientCallableProxyLibrary> m_ProxyLibraries;

	[Persisted]
	private int m_MaxNumberOfSPRequest = 16;

	[Persisted]
	private int m_MaxObjectPaths = 256;

	[Persisted]
	private bool m_EnableStackTrace;

	[Persisted]
	private List<string> m_EnableStackTraceUsers;

	private HashSet<string> m_EnableStackTraceUserLoginSet;

	[Persisted]
	private int m_RequestXmlMaxDepth = 32;

	[Persisted]
	private bool m_enableXsdValidation = true;

	[Persisted]
	private SPObjectModelTypeCollection m_anonymousRestrictedTypes;

	[Persisted]
	private TimeSpan m_executionTimeout = DefaultExecutionTimeout;

	[Persisted]
	private int m_RequestUsageExecutionTimeThreshold;

	[Persisted]
	private bool m_EnableRequestUsage = true;

	[Persisted]
	private bool m_LogActionsIfHasRequestException = true;

	public Collection<SPClientCallableProxyLibrary> ProxyLibraries
	{
		get
		{
			Collection<SPClientCallableProxyLibrary> collection = m_ProxyLibraries;
			if (collection == null)
			{
				collection = (m_ProxyLibraries = new Collection<SPClientCallableProxyLibrary>());
			}
			return collection;
		}
	}

	public int MaxResourcesPerRequest
	{
		get
		{
			return m_MaxNumberOfSPRequest;
		}
		set
		{
			m_MaxNumberOfSPRequest = value;
		}
	}

	public int MaxObjectPaths
	{
		get
		{
			return m_MaxObjectPaths;
		}
		set
		{
			m_MaxObjectPaths = value;
		}
	}

	public TimeSpan ExecutionTimeout
	{
		get
		{
			return m_executionTimeout;
		}
		set
		{
			m_executionTimeout = value;
		}
	}

	public int RequestXmlMaxDepth
	{
		get
		{
			return m_RequestXmlMaxDepth;
		}
		set
		{
			m_RequestXmlMaxDepth = value;
		}
	}

	public bool EnableXsdValidation
	{
		get
		{
			return m_enableXsdValidation;
		}
		set
		{
			m_enableXsdValidation = value;
		}
	}

	public bool EnableStackTrace
	{
		get
		{
			return m_EnableStackTrace;
		}
		set
		{
			m_EnableStackTrace = value;
		}
	}

	public IList<string> StackTraceEnabledUsers
	{
		get
		{
			List<string> list = m_EnableStackTraceUsers;
			if (list == null)
			{
				list = (m_EnableStackTraceUsers = new List<string>());
			}
			return list;
		}
	}

	internal ISet<string> StackTraceEnabledUserLoginSet
	{
		get
		{
			HashSet<string> hashSet = m_EnableStackTraceUserLoginSet;
			if (hashSet == null)
			{
				hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string stackTraceEnabledUser in StackTraceEnabledUsers)
				{
					hashSet.Add(stackTraceEnabledUser);
				}
				m_EnableStackTraceUserLoginSet = hashSet;
			}
			return hashSet;
		}
	}

	public int RequestUsageExecutionTimeThreshold
	{
		get
		{
			return m_RequestUsageExecutionTimeThreshold;
		}
		set
		{
			m_RequestUsageExecutionTimeThreshold = ((value >= 0) ? value : 0);
		}
	}

	public bool EnableRequestUsage
	{
		get
		{
			return m_EnableRequestUsage;
		}
		set
		{
			m_EnableRequestUsage = value;
		}
	}

	public bool LogActionsIfHasRequestException
	{
		get
		{
			return m_LogActionsIfHasRequestException;
		}
		set
		{
			m_LogActionsIfHasRequestException = value;
		}
	}

	public SPObjectModelTypeCollection AnonymousRestrictedTypes
	{
		get
		{
			SPObjectModelTypeCollection sPObjectModelTypeCollection = m_anonymousRestrictedTypes;
			if (sPObjectModelTypeCollection == null)
			{
				sPObjectModelTypeCollection = new SPObjectModelTypeCollection();
				AddDefaultAnonymousBlockedApis(sPObjectModelTypeCollection);
				m_anonymousRestrictedTypes = sPObjectModelTypeCollection;
			}
			return sPObjectModelTypeCollection;
		}
	}

	internal bool RemoveO14DefaultServerStubLibraries()
	{
		bool result = false;
		foreach (SPClientCallableProxyLibrary proxyLibrary in ProxyLibraries)
		{
			if (!string.IsNullOrEmpty(proxyLibrary.AssemblyName) && string.Compare(proxyLibrary.AssemblyName, "Microsoft.SharePoint.Proxy", StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				ProxyLibraries.Remove(proxyLibrary);
				break;
			}
		}
		return result;
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		m_EnableStackTraceUserLoginSet = null;
	}

	private static void AddDefaultAnonymousBlockedApis(SPObjectModelTypeCollection types)
	{
		types.Add(typeof(SPList), "GetItems");
		types.Add(typeof(SPList), "GetChanges");
		types.Add(typeof(SPWeb), "GetChanges");
		types.Add(typeof(SPSite), "GetChanges");
		types.Add(typeof(SPWeb), "GetSubwebsForCurrentUser");
	}
}
