using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPUsageSandboxRequestEntry instead.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageUserCodeRequestsEntry : SPUsageEntry, ISerializableUsageEntry
{
	private int m_UsagePID;

	private Guid m_SiteId;

	private Guid m_SolutionId;

	private string m_SolutionHash;

	private int m_RequestId;

	private string m_Tier;

	private int m_WorkerPid;

	private int m_ProxyPid;

	public override Type ParentType => typeof(SPUsageUserCodeRequests);

	public int UsagePid
	{
		get
		{
			return m_UsagePID;
		}
		set
		{
			m_UsagePID = value;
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

	public Guid SolutionId
	{
		get
		{
			return m_SolutionId;
		}
		set
		{
			m_SolutionId = value;
		}
	}

	public string SolutionHash
	{
		get
		{
			return m_SolutionHash;
		}
		set
		{
			m_SolutionHash = value;
		}
	}

	public int RequestId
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

	public string Tier
	{
		get
		{
			return m_Tier;
		}
		set
		{
			m_Tier = value;
		}
	}

	public int WorkerPid
	{
		get
		{
			return m_WorkerPid;
		}
		set
		{
			m_WorkerPid = value;
		}
	}

	public int ProxyPid
	{
		get
		{
			return m_ProxyPid;
		}
		set
		{
			m_ProxyPid = value;
		}
	}

	internal SPUsageUserCodeRequestsEntry()
	{
	}

	public SPUsageUserCodeRequestsEntry(object[] value)
		: base(value)
	{
		m_UsagePID = (int)value[SPUsageEntry.CommonColumnCount];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_SolutionId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_SolutionHash = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_RequestId = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_Tier = (string)value[SPUsageEntry.CommonColumnCount + 5];
		m_WorkerPid = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_ProxyPid = (int)value[SPUsageEntry.CommonColumnCount + 7];
	}

	internal SPUsageUserCodeRequestsEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<int>("UsagePID", out m_UsagePID);
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<Guid>("SolutionId", out m_SolutionId);
		info.TryGetValue<string>("SolutionHash", out m_SolutionHash);
		info.TryGetValue<int>("RequestId", out m_RequestId);
		info.TryGetValue<string>("Tier", out m_Tier);
		info.TryGetValue<int>("WorkerPID", out m_WorkerPid);
		info.TryGetValue<int>("ProxyPID", out m_ProxyPid);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("UsagePID", m_UsagePID);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("SolutionId", m_SolutionId);
		info.AddValue("SolutionHash", m_SolutionHash);
		info.AddValue("RequestId", m_RequestId);
		info.AddValue("Tier", m_Tier);
		info.AddValue("WorkerPID", m_WorkerPid);
		info.AddValue("ProxyPID", m_ProxyPid);
	}
}
