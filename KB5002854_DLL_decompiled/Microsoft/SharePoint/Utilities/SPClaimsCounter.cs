using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClaimsCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
{
	private long m_ClaimsAuthenticationTime;

	private SPClaimsAuthenticationTimeCategory m_ClaimsAuthenticationTimeType;

	public string Name => SPResource.GetString(SPGlobal.ServerCulture, "SPClaimsCounterName");

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPClaimsCounterDescription");

	public object Value => 0;

	public string ValueFieldName => "ClaimCount";

	public bool ValueIsExcessive => false;

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>("ClaimsAuthenticationTime", m_ClaimsAuthenticationTime));
			list.Add(new KeyValuePair<string, object>("ClaimsAuthenticationTimeType", m_ClaimsAuthenticationTimeType));
			return list;
		}
	}

	public string Namespace => "Claims";

	public long ClaimsAuthenticationTime
	{
		get
		{
			return m_ClaimsAuthenticationTime;
		}
		set
		{
			m_ClaimsAuthenticationTime = value;
		}
	}

	public SPClaimsAuthenticationTimeCategory ClaimsAuthenticationTimeType
	{
		get
		{
			return m_ClaimsAuthenticationTimeType;
		}
		set
		{
			m_ClaimsAuthenticationTimeType = value;
		}
	}

	public string ClaimsAuthenticationTimeTypeString
	{
		get
		{
			string result = string.Empty;
			switch (m_ClaimsAuthenticationTimeType)
			{
			case SPClaimsAuthenticationTimeCategory.CacheMemoryMiss:
				result = "CacheMissMemroy";
				break;
			case SPClaimsAuthenticationTimeCategory.CacheMemoryHit:
				result = "CacheHitMemory";
				break;
			case SPClaimsAuthenticationTimeCategory.CacheMemoryHitWithTimeOut:
				result = "CacheHitWithTimeOutMemory";
				break;
			case SPClaimsAuthenticationTimeCategory.CacheVelocityMiss:
				result = "CacheMissVelocity";
				break;
			case SPClaimsAuthenticationTimeCategory.CacheVelocityHit:
				result = "CacheHitVelocity";
				break;
			case SPClaimsAuthenticationTimeCategory.CacheVelocityHitWithTimeOut:
				result = "CacheHitWithTimeVelocity";
				break;
			case SPClaimsAuthenticationTimeCategory.ClaimsIdentityNotSet:
				result = "ClaimsIdentityNotSet";
				break;
			default:
				ULS.SendTraceTag(2160789u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Not sign in operation.");
				break;
			}
			return result;
		}
	}

	public string RenderValueForWeb()
	{
		return string.Empty;
	}

	public void Dispose()
	{
	}
}
