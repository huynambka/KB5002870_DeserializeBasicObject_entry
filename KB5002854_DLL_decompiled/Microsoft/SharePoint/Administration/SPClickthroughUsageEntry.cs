using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Query click through collection is no longer necessary for the new analytics platform.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClickthroughUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_BrowserSessionId;

	private string m_ClickedAssetId;

	private string m_ClickedAssetContentType;

	private Guid? m_ClickedAssetWebId;

	private string m_ClickedTitle;

	private DateTime m_ClickTime;

	private string m_ClickType;

	private object m_CustomData;

	private bool? m_IsBestBetResult;

	private string m_Origin;

	private Guid? m_OriginWebId;

	private Guid? m_QueryId;

	private long? m_ResultPosition;

	private byte? m_SampleRate;

	private Guid m_SiteId;

	private string m_UserDepartment;

	private string m_UserId;

	private string m_UserTitle;

	public override Type ParentType => typeof(SPClickthroughUsageDefinition);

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

	public string ClickedAssetId
	{
		get
		{
			return m_ClickedAssetId;
		}
		set
		{
			m_ClickedAssetId = value;
		}
	}

	public string ClickedAssetContentType
	{
		get
		{
			return m_ClickedAssetContentType;
		}
		set
		{
			m_ClickedAssetContentType = value;
		}
	}

	public Guid? ClickedAssetWebId
	{
		get
		{
			return m_ClickedAssetWebId;
		}
		set
		{
			m_ClickedAssetWebId = value;
		}
	}

	public DateTime ClickTime
	{
		get
		{
			return m_ClickTime;
		}
		set
		{
			m_ClickTime = value;
		}
	}

	public string ClickedTitle
	{
		get
		{
			return m_ClickedTitle;
		}
		set
		{
			m_ClickedTitle = value;
		}
	}

	public string ClickType
	{
		get
		{
			return m_ClickType;
		}
		set
		{
			m_ClickType = value;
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

	public bool? IsBestBetResult
	{
		get
		{
			return m_IsBestBetResult;
		}
		set
		{
			m_IsBestBetResult = value;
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

	public Guid? OriginWebId
	{
		get
		{
			return m_OriginWebId;
		}
		set
		{
			m_OriginWebId = value;
		}
	}

	public Guid? QueryId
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

	public long? ResultPosition
	{
		get
		{
			return m_ResultPosition;
		}
		set
		{
			m_ResultPosition = value;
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

	public SPClickthroughUsageEntry()
	{
	}

	internal SPClickthroughUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("browserSessionId", out m_BrowserSessionId);
		info.TryGetValue<string>("clickedAssetId", out m_ClickedAssetId);
		info.TryGetValue<string>("clickedAssetContentType", out m_ClickedAssetContentType);
		info.TryGetValue<Guid?>("clickedAssetWebId", out m_ClickedAssetWebId);
		info.TryGetValue<DateTime>("clickTime", out m_ClickTime);
		info.TryGetValue<string>("clickedTitle", out m_ClickedTitle);
		info.TryGetValue<string>("clickType", out m_ClickType);
		info.TryGetValue<object>("customData", out m_CustomData);
		info.TryGetValue<bool?>("isBestBetResult", out m_IsBestBetResult);
		info.TryGetValue<string>("origin", out m_Origin);
		info.TryGetValue<Guid?>("originWebId", out m_OriginWebId);
		info.TryGetValue<Guid?>("queryId", out m_QueryId);
		info.TryGetValue<long?>("resultPosition", out m_ResultPosition);
		info.TryGetValue<byte?>("sampleRate", out m_SampleRate);
		info.TryGetValue<Guid>("siteId", out m_SiteId);
		info.TryGetValue<string>("userDepartment", out m_UserDepartment);
		info.TryGetValue<string>("userId", out m_UserId);
		info.TryGetValue<string>("userTitle", out m_UserTitle);
	}

	public SPClickthroughUsageEntry(object[] value)
		: base(value)
	{
		m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount];
		m_ClickedAssetId = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_ClickedAssetContentType = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_ClickedAssetWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 3];
		m_ClickTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		m_ClickedTitle = (string)value[SPUsageEntry.CommonColumnCount + 5];
		m_ClickType = (string)value[SPUsageEntry.CommonColumnCount + 6];
		m_CustomData = value[SPUsageEntry.CommonColumnCount + 7];
		m_IsBestBetResult = (bool?)value[SPUsageEntry.CommonColumnCount + 8];
		m_Origin = (string)value[SPUsageEntry.CommonColumnCount + 9];
		m_OriginWebId = (Guid?)value[SPUsageEntry.CommonColumnCount + 10];
		m_QueryId = (Guid?)value[SPUsageEntry.CommonColumnCount + 11];
		m_ResultPosition = (long?)value[SPUsageEntry.CommonColumnCount + 12];
		m_SampleRate = (byte?)value[SPUsageEntry.CommonColumnCount + 13];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 14];
		m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 15];
		m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 16];
		m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 17];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("browserSessionId", m_BrowserSessionId);
		info.AddValue("clickedAssetId", m_ClickedAssetId);
		info.AddValue("clickedAssetContentType", m_ClickedAssetContentType);
		info.AddValue("clickedAssetWebId", m_ClickedAssetWebId);
		info.AddValue("clickTime", m_ClickTime);
		info.AddValue("clickedTitle", m_ClickedTitle);
		info.AddValue("clickType", m_ClickType);
		info.AddValue("customData", m_CustomData);
		info.AddValue("isBestBetResult", m_IsBestBetResult);
		info.AddValue("origin", m_Origin);
		info.AddValue("originWebId", m_OriginWebId);
		info.AddValue("resultPosition", m_ResultPosition);
		info.AddValue("queryId", m_QueryId);
		info.AddValue("sampleRate", m_SampleRate);
		info.AddValue("siteId", m_SiteId);
		info.AddValue("userDepartment", m_UserDepartment);
		info.AddValue("userId", m_UserId);
		info.AddValue("userTitle", m_UserTitle);
	}
}
