using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessServicesResourceConsumptionEntry : SPUsageEntry, ISerializableUsageEntry
{
	private const string SessionIDCol = "SessionID";

	private const string AppIDCol = "AppID";

	private const string CurrentUserCol = "CurrentUser";

	private const string SessionDurationCol = "SessionDuration";

	private const string CpuTimeCol = "UserProcessorTime";

	private const string CurrMemoryCol = "CurrMemoryUsage";

	private const string CurrCpuUseCol = "CurrCpuUsage";

	private string m_sessionId;

	private string m_appId;

	private string m_currentUser;

	private double m_sessionDuration;

	private double m_cpuTime;

	private long m_currMemory;

	private int m_currCpuUse;

	public static string SessionIDColName => "SessionID";

	public static string AppIDColName => "AppID";

	public static string CurrentUserColName => "CurrentUser";

	public static string SessionDurationColName => "SessionDuration";

	public static string CpuTimeColName => "UserProcessorTime";

	public static string CurrMemoryColName => "CurrMemoryUsage";

	public static string CurrCpuUseColName => "CurrCpuUsage";

	public string SessionId
	{
		get
		{
			return m_sessionId;
		}
		set
		{
			m_sessionId = value;
		}
	}

	public string AppId
	{
		get
		{
			return m_appId;
		}
		set
		{
			m_appId = value;
		}
	}

	public string CurrentUser
	{
		get
		{
			return m_currentUser;
		}
		set
		{
			m_currentUser = value;
		}
	}

	public double SessionDuration
	{
		get
		{
			return m_sessionDuration;
		}
		set
		{
			m_sessionDuration = value;
		}
	}

	public double CpuTime
	{
		get
		{
			return m_cpuTime;
		}
		set
		{
			m_cpuTime = value;
		}
	}

	public long CurrMemory
	{
		get
		{
			return m_currMemory;
		}
		set
		{
			m_currMemory = value;
		}
	}

	public int CurrCpuUse
	{
		get
		{
			return m_currCpuUse;
		}
		set
		{
			m_currCpuUse = value;
		}
	}

	public override Type ParentType => typeof(AccessServicesResourceConsumptionProvider);

	public AccessServicesResourceConsumptionEntry()
	{
	}

	public AccessServicesResourceConsumptionEntry(string sessionId, string appId, string currentUser, double sessionDuration, double cpuTime, long currMemory, int currCpuUse)
	{
		Initialize(sessionId, appId, currentUser, sessionDuration, cpuTime, currMemory, currCpuUse);
	}

	public AccessServicesResourceConsumptionEntry(object[] value)
		: base(value)
	{
		m_sessionId = (string)value[SPUsageEntry.CommonColumnCount];
		m_appId = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_currentUser = (string)value[SPUsageEntry.CommonColumnCount + 2];
		m_sessionDuration = (double)value[SPUsageEntry.CommonColumnCount + 3];
		m_cpuTime = (double)value[SPUsageEntry.CommonColumnCount + 4];
		m_currMemory = (long)value[SPUsageEntry.CommonColumnCount + 5];
		m_currCpuUse = (int)value[SPUsageEntry.CommonColumnCount + 6];
	}

	private void Initialize(string sessionId, string appId, string currentUser, double sessionDuration, double cpuTime, long currMemory, int currCpuUse)
	{
		m_sessionId = sessionId;
		m_appId = appId;
		m_currentUser = currentUser;
		m_sessionDuration = sessionDuration;
		m_cpuTime = cpuTime;
		m_currMemory = currMemory;
		m_currCpuUse = currCpuUse;
	}

	[CLSCompliant(false)]
	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SessionID", (object)SessionId);
		info.AddValue("AppID", (object)AppId);
		info.AddValue("CurrentUser", (object)CurrentUser);
		info.AddValue("SessionDuration", (object)SessionDuration);
		info.AddValue("UserProcessorTime", (object)CpuTime);
		info.AddValue("CurrMemoryUsage", (object)CurrMemory);
		info.AddValue("CurrCpuUsage", (object)CurrCpuUse);
	}
}
