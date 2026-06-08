using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Query usage collection is no longer necessary for the new analytics platform.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPQueryUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_BrowserCulture;

	private string m_BrowserSessionId;

	private string m_ContextualScopeName;

	private string m_ContextualScopeUrl;

	private object m_CustomData;

	private bool? m_DidYouMeanInvoked;

	private int? m_NumBestBets;

	private string m_Origin;

	private Guid m_QueryId;

	private string m_QueryString;

	private string m_QueryStringLanguage;

	private DateTime m_QueryTime;

	private string m_QueryType;

	private byte? m_SampleRate;

	private Guid? m_SearchSvcAppId;

	private Guid? m_SearchSvcFarmId;

	private string m_ScopeName;

	private Guid m_SiteId;

	private int? m_TotalResults;

	private int m_TotalPages;

	private string m_UserDepartment;

	private string m_UserId;

	private string m_UserTitle;

	private Guid m_WebId;

	public override Type ParentType => typeof(SPQueryUsageDefinition);

	public string BrowserCulture
	{
		get
		{
			return m_BrowserCulture;
		}
		set
		{
			m_BrowserCulture = value;
		}
	}

	public string BrowserSessionId
	{
		get
		{
			return m_BrowserSessionId;
		}
		set
		{
			m_BrowserSessionId = value;
		}
	}

	public string ContextualScopeName
	{
		get
		{
			return m_ContextualScopeName;
		}
		set
		{
			m_ContextualScopeName = value;
		}
	}

	public string ContextualScopeUrl
	{
		get
		{
			return m_ContextualScopeUrl;
		}
		set
		{
			m_ContextualScopeUrl = value;
		}
	}

	public object CustomData
	{
		get
		{
			return m_CustomData;
		}
		set
		{
			m_CustomData = value;
		}
	}

	public bool? DidYouMeanInvoked
	{
		get
		{
			return m_DidYouMeanInvoked;
		}
		set
		{
			m_DidYouMeanInvoked = value;
		}
	}

	public int? NumBestBets
	{
		get
		{
			return m_NumBestBets;
		}
		set
		{
			m_NumBestBets = value;
		}
	}

	public string Origin
	{
		get
		{
			return m_Origin;
		}
		set
		{
			m_Origin = value;
		}
	}

	public Guid QueryId
	{
		get
		{
			return m_QueryId;
		}
		set
		{
			m_QueryId = value;
		}
	}

	public string QueryString
	{
		get
		{
			return m_QueryString;
		}
		set
		{
			m_QueryString = value;
		}
	}

	public string QueryStringLanguage
	{
		get
		{
			return m_QueryStringLanguage;
		}
		set
		{
			m_QueryStringLanguage = value;
		}
	}

	public DateTime QueryTime
	{
		get
		{
			return m_QueryTime;
		}
		set
		{
			m_QueryTime = value;
		}
	}

	public string QueryType
	{
		get
		{
			return m_QueryType;
		}
		set
		{
			m_QueryType = value;
		}
	}

	public byte? SampleRate
	{
		get
		{
			return m_SampleRate;
		}
		set
		{
			m_SampleRate = value;
		}
	}

	public Guid? SearchSvcAppId
	{
		get
		{
			return m_SearchSvcAppId;
		}
		set
		{
			m_SearchSvcAppId = value;
		}
	}

	public Guid? SearchSvcFarmId
	{
		get
		{
			return m_SearchSvcFarmId;
		}
		set
		{
			m_SearchSvcFarmId = value;
		}
	}

	public string ScopeName
	{
		get
		{
			return m_ScopeName;
		}
		set
		{
			m_ScopeName = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public int? TotalResults
	{
		get
		{
			return m_TotalResults;
		}
		set
		{
			m_TotalResults = value;
		}
	}

	public int TotalPages
	{
		get
		{
			return m_TotalPages;
		}
		set
		{
			m_TotalPages = value;
		}
	}

	public string UserDepartment
	{
		get
		{
			return m_UserDepartment;
		}
		set
		{
			m_UserDepartment = value;
		}
	}

	public string UserId
	{
		get
		{
			return m_UserId;
		}
		set
		{
			m_UserId = value;
		}
	}

	public string UserTitle
	{
		get
		{
			return m_UserTitle;
		}
		set
		{
			m_UserTitle = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public SPQueryUsageEntry()
	{
	}

	internal SPQueryUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("browserCulture", out m_BrowserCulture);
		info.TryGetValue<string>("browserSessionId", out m_BrowserSessionId);
		info.TryGetValue<string>("contextualScopeName", out m_ContextualScopeName);
		info.TryGetValue<string>("contextualScopeUrl", out m_ContextualScopeUrl);
		info.TryGetValue<object>("customData", out m_CustomData);
		info.TryGetValue<bool?>("didYouMeanInvoked", out m_DidYouMeanInvoked);
		info.TryGetValue<int?>("numBestBets", out m_NumBestBets);
		info.TryGetValue<string>("originUrl", out m_Origin);
		info.TryGetValue<Guid>("queryId", out m_QueryId);
		info.TryGetValue<string>("queryStringLanguage", out m_QueryStringLanguage);
		info.TryGetValue<DateTime>("queryTime", out m_QueryTime);
		info.TryGetValue<string>("queryType", out m_QueryType);
		info.TryGetValue<byte?>("sampleRate", out m_SampleRate);
		info.TryGetValue<Guid?>("searchSvcAppId", out m_SearchSvcAppId);
		info.TryGetValue<Guid?>("searchSvcFarmId", out m_SearchSvcFarmId);
		info.TryGetValue<string>("scopeName", out m_ScopeName);
		info.TryGetValue<Guid>("siteId", out m_SiteId);
		info.TryGetValue<int?>("totalResults", out m_TotalResults);
		info.TryGetValue<int>("totalPages", out m_TotalPages);
		info.TryGetValue<string>("userDepartment", out m_UserDepartment);
		info.TryGetValue<string>("userId", out m_UserId);
		info.TryGetValue<string>("userTitle", out m_UserTitle);
		info.TryGetValue<Guid>("webId", out m_WebId);
	}

	public SPQueryUsageEntry(object[] value)
		: base(value)
	{
		m_BrowserCulture = (string)value[SPUsageEntry.CommonColumnCount];
		m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_ContextualScopeName = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_ContextualScopeUrl = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_CustomData = value[SPUsageEntry.CommonColumnCount + 4];
		m_DidYouMeanInvoked = (bool)value[SPUsageEntry.CommonColumnCount + 5];
		m_NumBestBets = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_Origin = (string)value[SPUsageEntry.CommonColumnCount + 7];
		m_QueryId = (Guid)value[SPUsageEntry.CommonColumnCount + 8];
		m_QueryStringLanguage = (string)value[SPUsageEntry.CommonColumnCount + 9];
		m_QueryTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 10];
		m_QueryType = (string)value[SPUsageEntry.CommonColumnCount + 11];
		m_SampleRate = (byte)value[SPUsageEntry.CommonColumnCount + 12];
		m_SearchSvcAppId = (Guid)value[SPUsageEntry.CommonColumnCount + 13];
		m_SearchSvcFarmId = (Guid)value[SPUsageEntry.CommonColumnCount + 14];
		m_ScopeName = (string)value[SPUsageEntry.CommonColumnCount + 15];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
		m_TotalResults = (int)value[SPUsageEntry.CommonColumnCount + 17];
		m_TotalPages = (int)value[SPUsageEntry.CommonColumnCount + 18];
		m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 19];
		m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 20];
		m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 21];
		m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 22];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("browserCulture", m_BrowserCulture);
		info.AddValue("browserSessionId", m_BrowserSessionId);
		info.AddValue("contextualScopeName", m_ContextualScopeName);
		info.AddValue("contextualScopeUrl", m_ContextualScopeUrl);
		info.AddValue("customData", m_CustomData);
		info.AddValue("didYouMeanInvoked", m_DidYouMeanInvoked);
		info.AddValue("numBestBets", m_NumBestBets);
		info.AddValue("origin", m_Origin);
		info.AddValue("queryId", m_QueryId);
		info.AddValue("queryStringLanguage", m_QueryStringLanguage);
		info.AddValue("queryTime", m_QueryTime);
		info.AddValue("queryType", m_QueryType);
		info.AddValue("sampleRate", m_SampleRate);
		info.AddValue("searchSvcAppId", m_SearchSvcAppId);
		info.AddValue("searchSvcFarmId", m_SearchSvcFarmId);
		info.AddValue("scopeName", m_ScopeName);
		info.AddValue("siteId", m_SiteId);
		info.AddValue("totalResults", m_TotalResults);
		info.AddValue("totalPages", m_TotalPages);
		info.AddValue("userDepartment", m_UserDepartment);
		info.AddValue("userId", m_UserId);
		info.AddValue("userTitle", m_UserTitle);
		info.AddValue("webId", m_WebId);
	}
}
