using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientServiceRequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_ClientTag;

	private string m_UserAgent;

	private Guid m_RequestId;

	private string m_AppId;

	private bool m_IsRestRequest;

	private DateTime m_StartTime;

	private long m_Duration;

	private long m_ActionCount;

	private string m_ExceptionDetails;

	private string m_RequestUrl;

	private int m_ErrorCode;

	private string m_AppTitle;

	private Guid m_ProductId;

	private string m_AssetId;

	private string m_ContentMarket;

	private byte m_AppSource;

	private string m_ApplicationName;

	private string m_IfMatchHeader;

	private string m_ContentTypeHeader;

	private string m_AcceptHeader;

	private string m_HttpMethod;

	public override Type ParentType => typeof(SPClientServiceRequestUsageDefinition);

	public string ClientTag
	{
		get
		{
			return m_ClientTag;
		}
		set
		{
			m_ClientTag = value;
		}
	}

	public string UserAgent
	{
		get
		{
			return m_UserAgent;
		}
		set
		{
			m_UserAgent = value;
		}
	}

	public Guid RequestId
	{
		get
		{
			return m_RequestId;
		}
		set
		{
			m_RequestId = value;
		}
	}

	public string AppId
	{
		get
		{
			return m_AppId;
		}
		set
		{
			m_AppId = value;
		}
	}

	public string AppTitle
	{
		get
		{
			return m_AppTitle;
		}
		set
		{
			m_AppTitle = value;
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

	public string AssetId
	{
		get
		{
			return m_AssetId;
		}
		set
		{
			m_AssetId = value;
		}
	}

	public string ContentMarket
	{
		get
		{
			return m_ContentMarket;
		}
		set
		{
			m_ContentMarket = value;
		}
	}

	public byte AppSource
	{
		get
		{
			return m_AppSource;
		}
		set
		{
			m_AppSource = value;
		}
	}

	public string ApplicationName
	{
		get
		{
			return m_ApplicationName;
		}
		set
		{
			m_ApplicationName = value;
		}
	}

	public bool IsRestRequest
	{
		get
		{
			return m_IsRestRequest;
		}
		set
		{
			m_IsRestRequest = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return m_StartTime;
		}
		set
		{
			m_StartTime = value.ToUniversalTime();
		}
	}

	public long Duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			m_Duration = value;
		}
	}

	public long ActionCount
	{
		get
		{
			return m_ActionCount;
		}
		set
		{
			m_ActionCount = value;
		}
	}

	public string ExceptionDetails
	{
		get
		{
			return m_ExceptionDetails;
		}
		set
		{
			m_ExceptionDetails = value;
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

	public int ErrorCode
	{
		get
		{
			return m_ErrorCode;
		}
		set
		{
			m_ErrorCode = value;
		}
	}

	public string IfMatchHeader
	{
		get
		{
			return m_IfMatchHeader;
		}
		set
		{
			m_IfMatchHeader = value;
		}
	}

	public string ContentTypeHeader
	{
		get
		{
			return m_ContentTypeHeader;
		}
		set
		{
			m_ContentTypeHeader = value;
		}
	}

	public string AcceptHeader
	{
		get
		{
			return m_AcceptHeader;
		}
		set
		{
			m_AcceptHeader = value;
		}
	}

	public string HttpMethod
	{
		get
		{
			return m_HttpMethod;
		}
		set
		{
			m_HttpMethod = value;
		}
	}

	internal SPClientServiceRequestUsageEntry()
	{
		m_StartTime = DateTime.UtcNow;
	}

	internal SPClientServiceRequestUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("ClientTag", out m_ClientTag);
		info.TryGetValue<string>("UserAgent", out m_UserAgent);
		info.TryGetValue<Guid>("RequestId", out m_RequestId);
		info.TryGetValue<string>("AppId", out m_AppId);
		info.TryGetValue<bool>("IsRestRequest", out m_IsRestRequest);
		info.TryGetValue<DateTime>("StartTime", out m_StartTime);
		info.TryGetValue<long>("Duration", out m_Duration);
		info.TryGetValue<long>("ActionCount", out m_ActionCount);
		info.TryGetValue<string>("ExceptionDetails", out m_ExceptionDetails);
		info.TryGetValue<string>("RequestUrl", out m_RequestUrl);
		info.TryGetValue<int>("ErrorCode", out m_ErrorCode);
		info.TryGetValue<string>("AppTitle", out m_AppTitle);
		info.TryGetValue<Guid>("ProductId", out m_ProductId);
		info.TryGetValue<string>("AssetId", out m_AssetId);
		info.TryGetValue<string>("ContentMarket", out m_ContentMarket);
		info.TryGetValue<byte>("AppSource", out m_AppSource);
		info.TryGetValue<string>("ApplicationName", out m_ApplicationName);
		info.TryGetValue<string>("IfMatchHeader", out m_IfMatchHeader);
		info.TryGetValue<string>("ContentTypeHeader", out m_ContentTypeHeader);
		info.TryGetValue<string>("AcceptHeader", out m_AcceptHeader);
		info.TryGetValue<string>("HttpMethod", out m_HttpMethod);
	}

	internal static SPClientServiceRequestUsageEntry FromDataRecord(IDataRecord dataRecord)
	{
		return new SPClientServiceRequestUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
	}

	public SPClientServiceRequestUsageEntry(object[] value)
		: base(value)
	{
		m_ClientTag = (string)value[SPUsageEntry.CommonColumnCount];
		m_UserAgent = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_RequestId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_AppId = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_IsRestRequest = (bool)value[SPUsageEntry.CommonColumnCount + 4];
		m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
		m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 6];
		m_ActionCount = (long)value[SPUsageEntry.CommonColumnCount + 7];
		m_ExceptionDetails = (string)value[SPUsageEntry.CommonColumnCount + 8];
		m_RequestUrl = (string)value[SPUsageEntry.CommonColumnCount + 9];
		m_ErrorCode = (int)value[SPUsageEntry.CommonColumnCount + 10];
		m_AppTitle = (string)value[SPUsageEntry.CommonColumnCount + 11];
		m_ProductId = (Guid)value[SPUsageEntry.CommonColumnCount + 12];
		m_AssetId = (string)value[SPUsageEntry.CommonColumnCount + 13];
		m_ContentMarket = (string)value[SPUsageEntry.CommonColumnCount + 14];
		m_AppSource = (byte)value[SPUsageEntry.CommonColumnCount + 15];
		m_ApplicationName = (string)value[SPUsageEntry.CommonColumnCount + 16];
		m_IfMatchHeader = (string)value[SPUsageEntry.CommonColumnCount + 17];
		m_ContentTypeHeader = (string)value[SPUsageEntry.CommonColumnCount + 18];
		m_AcceptHeader = (string)value[SPUsageEntry.CommonColumnCount + 19];
		m_HttpMethod = (string)value[SPUsageEntry.CommonColumnCount + 20];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("ClientTag", m_ClientTag);
		info.AddValue("UserAgent", m_UserAgent);
		info.AddValue("RequestId", m_RequestId);
		info.AddValue("AppId", m_AppId);
		info.AddValue("IsRestRequest", m_IsRestRequest);
		info.AddValue("StartTime", m_StartTime);
		info.AddValue("Duration", m_Duration);
		info.AddValue("ActionCount", m_ActionCount);
		info.AddValue("ExceptionDetails", m_ExceptionDetails);
		info.AddValue("RequestUrl", m_RequestUrl);
		info.AddValue("ErrorCode", m_ErrorCode);
		info.AddValue("AppTitle", m_AppTitle);
		info.AddValue("ProductId", m_ProductId);
		info.AddValue("AssetId", m_AssetId);
		info.AddValue("ContentMarket", m_ContentMarket);
		info.AddValue("AppSource", m_AppSource);
		info.AddValue("ApplicationName", m_ApplicationName);
		info.AddValue("IfMatchHeader", m_IfMatchHeader);
		info.AddValue("ContentTypeHeader", m_ContentTypeHeader);
		info.AddValue("AcceptHeader", m_AcceptHeader);
		info.AddValue("HttpMethod", m_HttpMethod);
	}
}
