using System;
using System.Management.Automation;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.Office.Web.Common;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.PowerPoint.PowerShell;

[Cmdlet("Set", "SPPowerPointConversionServiceApplication", SupportsShouldProcess = false)]
internal sealed class SetSPPowerPointConversionServiceApplication : SPSetCmdletBase<PowerPointConversionServiceApplication>
{
	private PowerPointConversionServiceApplication m_application;

	private uint? m_CacheExpirationPeriodInSeconds;

	private uint? m_WorkerProcessCount;

	private uint? m_WorkerKeepAliveTimeoutInSeconds;

	private uint? m_WorkerTimeoutInSeconds;

	private uint? m_MaximumConversionsPerWorker;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	[ValidateNotNull]
	public SPPowerPointConversionServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public uint CacheExpirationPeriodInSeconds
	{
		get
		{
			return m_CacheExpirationPeriodInSeconds.Value;
		}
		set
		{
			m_CacheExpirationPeriodInSeconds = value;
		}
	}

	[Parameter(Mandatory = false)]
	public uint WorkerProcessCount
	{
		get
		{
			return m_WorkerProcessCount.Value;
		}
		set
		{
			m_WorkerProcessCount = value;
		}
	}

	[Parameter(Mandatory = false)]
	public uint WorkerKeepAliveTimeoutInSeconds
	{
		get
		{
			return m_WorkerKeepAliveTimeoutInSeconds.Value;
		}
		set
		{
			m_WorkerKeepAliveTimeoutInSeconds = value;
		}
	}

	[Parameter(Mandatory = false)]
	public uint WorkerTimeoutInSeconds
	{
		get
		{
			return m_WorkerTimeoutInSeconds.Value;
		}
		set
		{
			m_WorkerTimeoutInSeconds = value;
		}
	}

	[Parameter(Mandatory = false)]
	public uint MaximumConversionsPerWorker
	{
		get
		{
			return m_MaximumConversionsPerWorker.Value;
		}
		set
		{
			m_MaximumConversionsPerWorker = value;
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		m_application = ((SPCmdletPipeBind<PowerPointConversionServiceApplication>)Identity).Read();
		if ((SPPersistedObject)(object)m_application == (SPPersistedObject)null)
		{
			Log.TraceTag(598945u, (LogCategory)722, Log.Level.Error, "PowerPointConversionServiceApplication not found for specified Identity");
			((SPCmdlet)this).WriteError((Exception)new ArgumentException("PowerPointConversionServiceApplication not found"), (ErrorCategory)5, (object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		bool flag = false;
		if (m_CacheExpirationPeriodInSeconds.HasValue)
		{
			m_application.CacheExpirationPeriodInSeconds = CacheExpirationPeriodInSeconds;
			flag = true;
		}
		if (m_WorkerProcessCount.HasValue)
		{
			m_application.WorkerProcessCount = WorkerProcessCount;
			flag = true;
		}
		if (m_WorkerKeepAliveTimeoutInSeconds.HasValue)
		{
			m_application.WorkerKeepAliveTimeoutInSeconds = WorkerKeepAliveTimeoutInSeconds;
			flag = true;
		}
		if (m_WorkerTimeoutInSeconds.HasValue)
		{
			m_application.WorkerTimeoutInSeconds = WorkerTimeoutInSeconds;
			flag = true;
		}
		if (m_MaximumConversionsPerWorker.HasValue)
		{
			m_application.MaximumConversionsPerWorker = MaximumConversionsPerWorker;
			flag = true;
		}
		if (flag)
		{
			((SPPersistedObject)m_application).Update();
		}
	}
}
