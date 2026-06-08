using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsUsageEvent : IAnalyticsUsageEvent
{
	private const int DefaultEntryWeight = 1;

	private const int DefaultEventTypeId = 1;

	internal const char ColumnSeparator = '\t';

	internal const char EntrySeparator = '\n';

	internal const string AnonymousUserId = "anonymous";

	private int m_EventTypeId;

	private int m_Weight;

	private Guid m_siteId;

	private Guid m_tenantId;

	private Guid m_webApplicationId;

	private Guid m_ScopeId;

	private DateTime m_TimeStamp;

	private string m_ItemId;

	private string m_UserId;

	private string m_UserIdRaw;

	private string m_CustomData;

	private string m_SessionId;

	[DataMember]
	public DateTime TimeStamp
	{
		get
		{
			return m_TimeStamp;
		}
		set
		{
			m_TimeStamp = value;
		}
	}

	[DataMember]
	public int EventTypeId
	{
		get
		{
			return m_EventTypeId;
		}
		set
		{
			if (!AnalyticsEventTypeDefinition.IsValidEventTypeId(value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_EventTypeId = value;
		}
	}

	[DataMember]
	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	[DataMember]
	public Guid TenantId
	{
		get
		{
			return m_tenantId;
		}
		set
		{
			m_tenantId = value;
		}
	}

	[DataMember]
	public Guid ScopeId
	{
		get
		{
			return m_ScopeId;
		}
		set
		{
			m_ScopeId = value;
		}
	}

	[DataMember]
	public string ItemId
	{
		get
		{
			return m_ItemId;
		}
		set
		{
			m_ItemId = value;
		}
	}

	[DataMember]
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

	[DataMember]
	public string UserIdRaw
	{
		get
		{
			return m_UserIdRaw;
		}
		set
		{
			m_UserIdRaw = value;
		}
	}

	[DataMember]
	public string SessionId
	{
		get
		{
			return m_SessionId;
		}
		set
		{
			m_SessionId = value;
		}
	}

	[DataMember]
	public int Weight
	{
		get
		{
			return m_Weight;
		}
		set
		{
			if (m_Weight < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (m_Weight == 0)
			{
				m_Weight = 1;
			}
			m_Weight = value;
		}
	}

	[DataMember]
	public string CustomData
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

	public Guid WebApplicationId
	{
		get
		{
			return m_webApplicationId;
		}
		set
		{
			m_webApplicationId = value;
		}
	}

	public AnalyticsUsageEvent()
	{
		m_EventTypeId = 1;
		m_Weight = 1;
		m_TimeStamp = DateTime.UtcNow;
	}

	public AnalyticsUsageEvent(SPRequestUsageEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		m_EventTypeId = 1;
		m_Weight = 1;
		m_siteId = entry.SiteId;
		m_tenantId = ((SPUsageEntry)entry).SiteSubscriptionId;
		m_webApplicationId = entry.WebApplicationId;
		m_TimeStamp = ((SPUsageEntry)entry).Timestamp.ToUniversalTime();
		m_UserId = ((SPUsageEntry)entry).User;
		m_UserIdRaw = ((SPUsageEntry)entry).User;
		m_ItemId = AnalyticsUtils.GetRequestEntryUrl(entry);
		m_SessionId = string.Empty;
		m_CustomData = string.Empty;
		m_ScopeId = entry.WebId;
	}

	public AnalyticsUsageEvent(SPAnalyticsUsageEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		m_EventTypeId = entry.EventTypeId;
		m_Weight = entry.Weight;
		m_siteId = entry.SiteId;
		m_tenantId = ((SPUsageEntry)entry).SiteSubscriptionId;
		m_webApplicationId = entry.WebApplicationId;
		m_TimeStamp = ((SPUsageEntry)entry).Timestamp.ToUniversalTime();
		m_UserId = ((SPUsageEntry)entry).User;
		m_UserIdRaw = ((SPUsageEntry)entry).User;
		m_ItemId = entry.ItemId;
		m_SessionId = entry.SessionId;
		m_CustomData = entry.CustomData;
		m_ScopeId = entry.ScopeId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string entryString = string.Empty;
		string data = GetData(out entryString);
		if (!string.IsNullOrEmpty(data))
		{
			ULS.SendTraceTag(631055u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "RawEventStore: The entry doesn't have all the required information. Missing field: {0}", data);
		}
		return entryString;
	}

	internal string GetData(out string entryString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		entryString = string.Empty;
		stringBuilder.Append(m_EventTypeId.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append('\t');
		if (string.IsNullOrEmpty(m_ItemId))
		{
			return "itemID";
		}
		stringBuilder.Append(AnalyticsUtils.RewriteItemId(m_ItemId));
		stringBuilder.Append('\t');
		if (string.IsNullOrEmpty(m_UserId))
		{
			m_UserId = "anonymous";
		}
		stringBuilder.Append(m_UserId);
		stringBuilder.Append('\t');
		if (string.IsNullOrEmpty(m_SessionId))
		{
			m_SessionId = string.Empty;
		}
		stringBuilder.Append(m_SessionId);
		stringBuilder.Append('\t');
		stringBuilder.Append(m_TimeStamp);
		stringBuilder.Append('\t');
		stringBuilder.Append(m_tenantId.ToString());
		stringBuilder.Append('\t');
		if (m_siteId == Guid.Empty)
		{
			return "siteID";
		}
		stringBuilder.Append(m_siteId.ToString());
		stringBuilder.Append('\t');
		stringBuilder.Append(m_ScopeId.ToString());
		stringBuilder.Append('\t');
		stringBuilder.Append(m_Weight);
		stringBuilder.Append('\t');
		stringBuilder.Append(m_CustomData);
		stringBuilder.Append('\n');
		entryString = stringBuilder.ToString();
		return string.Empty;
	}
}
