using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPUsageSolutionSandboxResourceMeasureEntry instead.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageUserCodeRequestsMonitoredDataEntry : SPUsageEntry, ISerializableUsageEntry
{
	internal enum ResourceMeasure
	{
		PercentProcessorTime,
		ProcessVirtualBytes,
		ProcessHandleCount,
		ProcessThreadCount,
		ProcessIOBytes,
		CpuExecutionTime,
		ProcessCPUCycles,
		AbnormalTerminationCount,
		CriticalExceptionsCount,
		UnhandledExceptionsCount,
		UnresponsiveProcessCount
	}

	private int m_UsagePID;

	private Guid m_SiteId;

	private Guid m_SolutionId;

	private string m_SolutionHash;

	private int m_RequestId;

	private int m_WorkerPid;

	private int m_ProxyPid;

	private double m_PercentProcessorTime;

	private double m_ProcessVirtualBytes;

	private double m_ProcessHandleCount;

	private double m_ProcessThreadCount;

	private double m_ProcessIOBytes;

	private double m_CPUExecutionTime;

	private double m_ProcessCPUCycles;

	private double m_AbnormalTerminationCount;

	private double m_CriticalExceptionsCount;

	private double m_UnhandledExceptionsCount;

	private double m_UnresponsiveProcessCount;

	public override Type ParentType => typeof(SPUsageUserCodeRequestsMonitoredData);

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

	public double PercentProcessorTime
	{
		get
		{
			return m_PercentProcessorTime;
		}
		set
		{
			m_PercentProcessorTime = value;
		}
	}

	public double ProcessVirtualBytes
	{
		get
		{
			return m_ProcessVirtualBytes;
		}
		set
		{
			m_ProcessVirtualBytes = value;
		}
	}

	public double ProcessHandleCount
	{
		get
		{
			return m_ProcessHandleCount;
		}
		set
		{
			m_ProcessHandleCount = value;
		}
	}

	public double ProcessThreadCount
	{
		get
		{
			return m_ProcessThreadCount;
		}
		set
		{
			m_ProcessThreadCount = value;
		}
	}

	public double ProcessIOBytes
	{
		get
		{
			return m_ProcessIOBytes;
		}
		set
		{
			m_ProcessIOBytes = value;
		}
	}

	public double CPUExecutionTime
	{
		get
		{
			return m_CPUExecutionTime;
		}
		set
		{
			m_CPUExecutionTime = value;
		}
	}

	public double ProcessCPUCycles
	{
		get
		{
			return m_ProcessCPUCycles;
		}
		set
		{
			m_ProcessCPUCycles = value;
		}
	}

	public double AbnormalTerminationCount
	{
		get
		{
			return m_AbnormalTerminationCount;
		}
		set
		{
			m_AbnormalTerminationCount = value;
		}
	}

	public double CriticalExceptionsCount
	{
		get
		{
			return m_CriticalExceptionsCount;
		}
		set
		{
			m_CriticalExceptionsCount = value;
		}
	}

	public double UnhandledExceptionsCount
	{
		get
		{
			return m_UnhandledExceptionsCount;
		}
		set
		{
			m_UnhandledExceptionsCount = value;
		}
	}

	public double UnresponsiveProcessCount
	{
		get
		{
			return m_UnresponsiveProcessCount;
		}
		set
		{
			m_UnresponsiveProcessCount = value;
		}
	}

	public SPUsageUserCodeRequestsMonitoredDataEntry(object[] value)
		: base(value)
	{
		m_UsagePID = (int)value[SPUsageEntry.CommonColumnCount];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
		m_SolutionId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_SolutionHash = (string)value[SPUsageEntry.CommonColumnCount + 3];
		m_RequestId = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_WorkerPid = (int)value[SPUsageEntry.CommonColumnCount + 5];
		m_ProxyPid = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_PercentProcessorTime = (double)value[SPUsageEntry.CommonColumnCount + 7];
		m_ProcessVirtualBytes = (double)value[SPUsageEntry.CommonColumnCount + 8];
		m_ProcessHandleCount = (double)value[SPUsageEntry.CommonColumnCount + 9];
		m_ProcessThreadCount = (double)value[SPUsageEntry.CommonColumnCount + 10];
		m_ProcessIOBytes = (double)value[SPUsageEntry.CommonColumnCount + 11];
		m_CPUExecutionTime = (double)value[SPUsageEntry.CommonColumnCount + 12];
		m_ProcessCPUCycles = (double)value[SPUsageEntry.CommonColumnCount + 13];
		m_AbnormalTerminationCount = (double)value[SPUsageEntry.CommonColumnCount + 14];
		m_CriticalExceptionsCount = (double)value[SPUsageEntry.CommonColumnCount + 15];
		m_UnhandledExceptionsCount = (double)value[SPUsageEntry.CommonColumnCount + 16];
		m_UnresponsiveProcessCount = (double)value[SPUsageEntry.CommonColumnCount + 17];
	}

	internal SPUsageUserCodeRequestsMonitoredDataEntry()
	{
	}

	internal SPUsageUserCodeRequestsMonitoredDataEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<int>("UsagePID", out m_UsagePID);
		info.TryGetValue<Guid>("SiteId", out m_SiteId);
		info.TryGetValue<Guid>("SolutionId", out m_SolutionId);
		info.TryGetValue<string>("SolutionHash", out m_SolutionHash);
		info.TryGetValue<int>("RequestId", out m_RequestId);
		info.TryGetValue<int>("WorkerPID", out m_WorkerPid);
		info.TryGetValue<int>("ProxyPID", out m_ProxyPid);
		info.TryGetValue<double>("PercentProcessorTime", out m_PercentProcessorTime);
		info.TryGetValue<double>("ProcessVirtualBytes", out m_ProcessVirtualBytes);
		info.TryGetValue<double>("ProcessHandleCount", out m_ProcessHandleCount);
		info.TryGetValue<double>("ProcessThreadCount", out m_ProcessThreadCount);
		info.TryGetValue<double>("ProcessIOBytes", out m_ProcessIOBytes);
		info.TryGetValue<double>("CPUExecutionTime", out m_CPUExecutionTime);
		info.TryGetValue<double>("ProcessCPUCycles", out m_ProcessCPUCycles);
		info.TryGetValue<double>("AbnormalProcessTerminationCount", out m_AbnormalTerminationCount);
		info.TryGetValue<double>("CriticalExceptionCount", out m_CriticalExceptionsCount);
		info.TryGetValue<double>("UnhandledExceptionCount", out m_UnhandledExceptionsCount);
		info.TryGetValue<double>("UnresponsiveprocessCount", out m_UnresponsiveProcessCount);
	}

	internal void SetResourceMeasure(ResourceMeasure resourceMeasureId, double value)
	{
		switch (resourceMeasureId)
		{
		case ResourceMeasure.PercentProcessorTime:
			PercentProcessorTime = value;
			break;
		case ResourceMeasure.ProcessVirtualBytes:
			ProcessVirtualBytes = value;
			break;
		case ResourceMeasure.ProcessHandleCount:
			ProcessHandleCount = value;
			break;
		case ResourceMeasure.ProcessThreadCount:
			ProcessThreadCount = value;
			break;
		case ResourceMeasure.ProcessIOBytes:
			ProcessIOBytes = value;
			break;
		case ResourceMeasure.CpuExecutionTime:
			CPUExecutionTime = value;
			break;
		case ResourceMeasure.ProcessCPUCycles:
			ProcessCPUCycles = value;
			break;
		case ResourceMeasure.AbnormalTerminationCount:
			AbnormalTerminationCount = value;
			break;
		case ResourceMeasure.CriticalExceptionsCount:
			CriticalExceptionsCount = value;
			break;
		case ResourceMeasure.UnhandledExceptionsCount:
			UnhandledExceptionsCount = value;
			break;
		case ResourceMeasure.UnresponsiveProcessCount:
			UnresponsiveProcessCount = value;
			break;
		default:
			SPUtility.ThrowArgumentExceptionWithTraceTag(1115549u, ULSCat.msoulscat_WSS_Usage, "resourceMeasureId", typeof(ArgumentException));
			break;
		}
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("UsagePID", m_UsagePID);
		info.AddValue("SiteId", m_SiteId);
		info.AddValue("SolutionId", m_SolutionId);
		info.AddValue("SolutionHash", m_SolutionHash);
		info.AddValue("RequestId", m_RequestId);
		info.AddValue("WorkerPID", m_WorkerPid);
		info.AddValue("ProxyPID", m_ProxyPid);
		info.AddValue("PercentProcessorTime", m_PercentProcessorTime);
		info.AddValue("ProcessVirtualBytes", m_ProcessVirtualBytes);
		info.AddValue("ProcessHandleCount", m_ProcessHandleCount);
		info.AddValue("ProcessThreadCount", m_ProcessThreadCount);
		info.AddValue("ProcessIOBytes", m_ProcessIOBytes);
		info.AddValue("CPUExecutionTime", m_CPUExecutionTime);
		info.AddValue("ProcessCPUCycles", m_ProcessCPUCycles);
		info.AddValue("AbnormalProcessTerminationCount", m_AbnormalTerminationCount);
		info.AddValue("CriticalExceptionCount", m_CriticalExceptionsCount);
		info.AddValue("UnhandledExceptionCount", m_UnhandledExceptionsCount);
		info.AddValue("UnresponsiveprocessCount", m_UnresponsiveProcessCount);
	}
}
