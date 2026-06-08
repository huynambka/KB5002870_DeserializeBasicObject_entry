using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBandwidthUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private int m_ComponentId;

	private Guid m_ProductId;

	private string m_RequestUrl;

	private int m_AccessType;

	private int m_RequestContentLen;

	private int m_ResponseContentLen;

	private int m_Result;

	private long? m_Latency;

	public override Type ParentType => typeof(SPBandwidthUsageDefinition);

	public int ComponentId
	{
		get
		{
			return m_ComponentId;
		}
		set
		{
			m_ComponentId = value;
		}
	}

	public Guid ProductId
	{
		get
		{
			return m_ProductId;
		}
		set
		{
			m_ProductId = value;
		}
	}

	public string RequestUrl
	{
		get
		{
			return m_RequestUrl;
		}
		set
		{
			m_RequestUrl = value;
		}
	}

	public int AccessType
	{
		get
		{
			return m_AccessType;
		}
		set
		{
			m_AccessType = value;
		}
	}

	public int RequestContentLen
	{
		get
		{
			return m_RequestContentLen;
		}
		set
		{
			m_RequestContentLen = value;
		}
	}

	public int ResponseContentLen
	{
		get
		{
			return m_ResponseContentLen;
		}
		set
		{
			m_ResponseContentLen = value;
		}
	}

	public int Result
	{
		get
		{
			return m_Result;
		}
		set
		{
			m_Result = value;
		}
	}

	public long? Latency
	{
		get
		{
			return m_Latency;
		}
		set
		{
			m_Latency = value;
		}
	}

	internal SPBandwidthUsageEntry()
	{
	}

	internal SPBandwidthUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<int>("ComponentId", out m_ComponentId);
		info.TryGetValue<Guid>("ProductId", out m_ProductId);
		info.TryGetValue<string>("RequestUrl", out m_RequestUrl);
		info.TryGetValue<int>("AccessType", out m_AccessType);
		info.TryGetValue<int>("RequestContentLen", out m_RequestContentLen);
		info.TryGetValue<int>("ResponseContentLen", out m_ResponseContentLen);
		info.TryGetValue<int>("Result", out m_Result);
		info.TryGetValue<long?>("Latency", out m_Latency);
	}

	public SPBandwidthUsageEntry(object[] value)
		: base(value)
	{
		Initialize((int)value[SPUsageEntry.CommonColumnCount], (Guid)value[SPUsageEntry.CommonColumnCount + 1], (string)value[SPUsageEntry.CommonColumnCount + 2], (int)value[SPUsageEntry.CommonColumnCount + 3], (int)value[SPUsageEntry.CommonColumnCount + 4], (int)value[SPUsageEntry.CommonColumnCount + 5], (int)value[SPUsageEntry.CommonColumnCount + 6], (long?)value[SPUsageEntry.CommonColumnCount + 7]);
	}

	public SPBandwidthUsageEntry(int componentId, Guid productId, string url, int accessType, int requestContentLen, int responseContentLen, int result, long? latency)
	{
		Initialize(componentId, productId, url, accessType, requestContentLen, responseContentLen, result, latency);
	}

	private void Initialize(int componentId, Guid productId, string url, int accessType, int requestContentLen, int responseContentLen, int result, long? latency)
	{
		m_ComponentId = componentId;
		m_ProductId = productId;
		m_RequestUrl = url;
		m_AccessType = accessType;
		m_RequestContentLen = requestContentLen;
		m_ResponseContentLen = responseContentLen;
		m_Result = result;
		m_Latency = latency;
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		GetBaseObjectData(info);
		info.AddValue("ComponentId", m_ComponentId);
		info.AddValue("ProductId", m_ProductId);
		info.AddValue("RequestUrl", m_RequestUrl);
		info.AddValue("AccessType", m_AccessType);
		info.AddValue("RequestContentLen", m_RequestContentLen);
		info.AddValue("ResponseContentLen", m_ResponseContentLen);
		info.AddValue("Result", m_Result);
		info.AddValue("Latency", m_Latency);
	}
}
