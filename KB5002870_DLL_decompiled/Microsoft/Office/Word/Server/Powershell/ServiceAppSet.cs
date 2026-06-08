using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Word.Server.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class ServiceAppSet : SPSetCmdletBase<WordServiceApplication>, IFormattable
{
	private WordServiceApplicationPipeBind m_identity;

	private string m_databaseName;

	private string m_databaseServer;

	private PSCredential m_databaseCredential;

	private int? m_timerJobFrequency;

	private int? m_jobTimeout;

	private int? m_maxConversionAttempts;

	private int? m_conversionsPerInstance;

	private int? m_maxConversionTime;

	private int? m_maxSyncConversionRequests;

	private int? m_keepAliveTimeout;

	private SwitchParameter? m_disableEmbeddedFonts;

	private SwitchParameter? m_disableBinaryFileScan;

	private int? m_recycleProcessThreshold;

	private int? m_activeProcesses;

	private int? m_maximumMemoryUsage;

	private SPIisWebServiceApplicationPoolPipeBind m_applicationPool;

	private string[] m_addSupportedFormats;

	private string[] m_removeSupportedFormats;

	private SwitchParameter? m_clearSupportedFormats;

	private int? m_maxGroupSize;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public WordServiceApplicationPipeBind Identity
	{
		get
		{
			return m_identity;
		}
		set
		{
			m_identity = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseName
	{
		get
		{
			return m_databaseName;
		}
		set
		{
			m_databaseName = (string.IsNullOrEmpty(value) ? null : value);
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredential
	{
		get
		{
			return m_databaseCredential;
		}
		set
		{
			m_databaseCredential = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseServer
	{
		get
		{
			return m_databaseServer;
		}
		set
		{
			m_databaseServer = (string.IsNullOrEmpty(value) ? null : value);
		}
	}

	[Parameter(Mandatory = false)]
	public int? TimerJobFrequency
	{
		get
		{
			return m_timerJobFrequency;
		}
		set
		{
			m_timerJobFrequency = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? ConversionTimeout
	{
		get
		{
			return m_jobTimeout;
		}
		set
		{
			m_jobTimeout = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? MaximumConversionAttempts
	{
		get
		{
			return m_maxConversionAttempts;
		}
		set
		{
			m_maxConversionAttempts = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? KeepAliveTimeout
	{
		get
		{
			return m_keepAliveTimeout;
		}
		set
		{
			m_keepAliveTimeout = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? MaximumConversionTime
	{
		get
		{
			return m_maxConversionTime;
		}
		set
		{
			m_maxConversionTime = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? MaximumSyncConversionRequests
	{
		get
		{
			return m_maxSyncConversionRequests;
		}
		set
		{
			m_maxSyncConversionRequests = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? ConversionsPerInstance
	{
		get
		{
			return m_conversionsPerInstance;
		}
		set
		{
			m_conversionsPerInstance = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DisableEmbeddedFonts
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return (SwitchParameter)(((_003F?)m_disableEmbeddedFonts) ?? SwitchParameter.op_Implicit(false));
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			m_disableEmbeddedFonts = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DisableBinaryFileScan
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return (SwitchParameter)(((_003F?)m_disableBinaryFileScan) ?? SwitchParameter.op_Implicit(false));
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			m_disableBinaryFileScan = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? RecycleProcessThreshold
	{
		get
		{
			return m_recycleProcessThreshold;
		}
		set
		{
			m_recycleProcessThreshold = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? ActiveProcesses
	{
		get
		{
			return m_activeProcesses;
		}
		set
		{
			m_activeProcesses = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? MaximumMemoryUsage
	{
		get
		{
			return m_maximumMemoryUsage;
		}
		set
		{
			m_maximumMemoryUsage = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return m_applicationPool;
		}
		set
		{
			m_applicationPool = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string[] AddSupportedFormats
	{
		get
		{
			return m_addSupportedFormats;
		}
		set
		{
			m_addSupportedFormats = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string[] RemoveSupportedFormats
	{
		get
		{
			return m_removeSupportedFormats;
		}
		set
		{
			m_removeSupportedFormats = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter ClearSupportedFormats
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return (SwitchParameter)(((_003F?)m_clearSupportedFormats) ?? SwitchParameter.op_Implicit(false));
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			m_clearSupportedFormats = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? MaximumGroupSize
	{
		get
		{
			return m_maxGroupSize;
		}
		set
		{
			m_maxGroupSize = value;
		}
	}

	protected override void InternalValidate()
	{
		Log.TraceTag(1832024120u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Reading the {1}", this, "App");
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<WordServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppIdentityInvalid)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		Exception ex = null;
		Log.TraceTag(1832024121u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Validating properties for {1:T}", this, base.DataObject);
		if (!ValidateOtherProperties(out ex))
		{
			((SPCmdlet)this).WriteError(ex, (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		WordServiceApplication dataObject = base.DataObject;
		Log.TraceTag(1832024161u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating {1:T}", this, dataObject);
		dataObject.DemandAdministrationAccess();
		if (!((Cmdlet)this).ShouldProcess(((SPPersistedObject)dataObject).Name))
		{
			Log.TraceTag(591384u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Skipped updating {1:T} because ShouldProcess returned false.", this, dataObject);
			return;
		}
		if (TimerJobFrequency.HasValue)
		{
			dataObject.UpdateTimerJobFrequency(TimeSpan.FromMinutes(TimerJobFrequency.Value));
		}
		if (ConversionTimeout.HasValue)
		{
			dataObject.ConversionTimeout = TimeSpan.FromMinutes(ConversionTimeout.Value);
		}
		if (KeepAliveTimeout.HasValue)
		{
			dataObject.KeepAliveTimeout = TimeSpan.FromSeconds(KeepAliveTimeout.Value);
		}
		if (MaximumConversionTime.HasValue)
		{
			dataObject.MaximumConversionTime = TimeSpan.FromSeconds(MaximumConversionTime.Value);
		}
		if (MaximumConversionAttempts.HasValue)
		{
			dataObject.MaximumConversionAttempts = MaximumConversionAttempts.Value;
		}
		if (ConversionsPerInstance.HasValue)
		{
			dataObject.ConversionsPerInstance = ConversionsPerInstance.Value;
		}
		if (m_disableEmbeddedFonts.HasValue)
		{
			dataObject.DisableEmbeddedFonts = SwitchParameter.op_Implicit(m_disableEmbeddedFonts.Value);
		}
		if (m_disableBinaryFileScan.HasValue)
		{
			dataObject.DisableBinaryFileScan = SwitchParameter.op_Implicit(m_disableBinaryFileScan.Value);
		}
		if (RecycleProcessThreshold.HasValue)
		{
			dataObject.RecycleProcessThreshold = RecycleProcessThreshold.Value;
		}
		if (ActiveProcesses.HasValue)
		{
			dataObject.TotalActiveProcesses = ActiveProcesses.Value;
		}
		if (MaximumMemoryUsage.HasValue)
		{
			dataObject.MaximumMemoryUsage = MaximumMemoryUsage.Value;
		}
		if (MaximumSyncConversionRequests.HasValue)
		{
			dataObject.MaximumSyncConversionRequests = MaximumSyncConversionRequests.Value;
		}
		if (ApplicationPool != null)
		{
			((SPIisWebServiceApplication)dataObject).ApplicationPool = ApplicationPool.Read();
		}
		if (DatabaseName != null || DatabaseServer != null)
		{
			string databaseName = DatabaseName;
			string databaseServer = DatabaseServer;
			string databaseUsername = null;
			string databasePassword = null;
			if (DatabaseCredential != null)
			{
				databaseUsername = (DatabaseCredential.UserName.Contains("@") ? DatabaseCredential.UserName : DatabaseCredential.GetNetworkCredential().UserName);
				databasePassword = SPSecureString.ToString(DatabaseCredential.Password);
			}
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(((SPPersistedObject)dataObject).Name, databaseName, databaseServer, databaseUsername, databasePassword);
			Log.TraceTag(1832024162u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating database for {1:T}", this, dataObject);
			dataObject.UpdateDatabase(dbParams);
		}
		else if (DatabaseCredential != null)
		{
			if (DatabaseCredential.UserName != null)
			{
				((SPDatabase)dataObject.Database).Username = (DatabaseCredential.UserName.Contains("@") ? DatabaseCredential.UserName : DatabaseCredential.GetNetworkCredential().UserName);
			}
			if (DatabaseCredential.Password != null)
			{
				((SPDatabase)dataObject.Database).Password = SPSecureString.ToString(DatabaseCredential.Password);
			}
			((SPPersistedObject)dataObject.Database).Update();
		}
		if (m_addSupportedFormats != null)
		{
			dataObject.WordServiceFormats.EnableFromExtensions(m_addSupportedFormats);
		}
		if (m_removeSupportedFormats != null)
		{
			dataObject.WordServiceFormats.DisableFromExtensions(m_removeSupportedFormats);
		}
		if (m_clearSupportedFormats.HasValue)
		{
			dataObject.WordServiceFormats.DisableAll();
		}
		Log.TraceTag(1832024163u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating config db for {1:T}", this, dataObject);
		((SPPersistedObject)dataObject).Update();
		Log.TraceTag(1832024164u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished changing {1:T}", this, dataObject);
		WordServiceApplicationProxy wordServiceApplicationProxy = dataObject.FindProxy(throwIfNotFound: true);
		Log.TraceTag(1832024165u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating {1:T}", this, wordServiceApplicationProxy);
		if (m_maxGroupSize.HasValue)
		{
			wordServiceApplicationProxy.MaximumGroupSize = m_maxGroupSize.Value;
		}
		Log.TraceTag(1832024166u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating config db for {1:T}", this, wordServiceApplicationProxy);
		((SPPersistedObject)wordServiceApplicationProxy).Update();
		Log.TraceTag(1832024167u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished changing {1:T}", this, wordServiceApplicationProxy);
	}

	private bool ValidateOtherProperties(out Exception ex)
	{
		if (TimerJobFrequency.HasValue && !TimeSpan.FromMinutes(TimerJobFrequency.Value).TotalMinutes.IsPropertyInRange(Constants.TimerJobFrequencyMin.TotalMinutes, Constants.TimerJobFrequencyMax.TotalMinutes, LocStringId.CmdletInvalidJobStartFrequency, out ex))
		{
			return false;
		}
		if (ConversionTimeout.HasValue && !TimeSpan.FromMinutes(ConversionTimeout.Value).TotalMinutes.IsPropertyInRange(Constants.JobTimeoutMin.TotalMinutes, Constants.JobTimeoutMax.TotalMinutes, LocStringId.CmdletInvalidJobTimeout, out ex))
		{
			return false;
		}
		if (!MaximumConversionAttempts.IsOptionalPropertyInRange(1, 10, LocStringId.CmdletInvalidMaximumRestartCount, out ex))
		{
			return false;
		}
		if (MaximumConversionTime.HasValue && !TimeSpan.FromSeconds(MaximumConversionTime.Value).TotalSeconds.IsPropertyInRange(Constants.MaxConversionTimeMin.TotalSeconds, Constants.MaxConversionTimeMax.TotalSeconds, LocStringId.CmdletInvalidMaxConversionTime, out ex))
		{
			return false;
		}
		if (KeepAliveTimeout.HasValue && !TimeSpan.FromSeconds(KeepAliveTimeout.Value).TotalSeconds.IsPropertyInRange(Constants.KeepAliveTimeoutMin.TotalSeconds, Constants.KeepAliveTimeoutMax.TotalSeconds, LocStringId.CmdletInvalidKeepAliveTimeout, out ex))
		{
			return false;
		}
		if (!ConversionsPerInstance.IsOptionalPropertyInRange(1, 1000, LocStringId.CmdletInvalidConversionsPerInstance, out ex))
		{
			return false;
		}
		if (!RecycleProcessThreshold.IsOptionalPropertyInRange(1, 1000, LocStringId.CmdletInvalidRecycleThreshold, out ex))
		{
			return false;
		}
		if (!ActiveProcesses.IsOptionalPropertyInRange(1, 1000, LocStringId.CmdletActiveProcesses, out ex))
		{
			return false;
		}
		if (!MaximumMemoryUsage.IsOptionalPropertyInRange(10, 100, LocStringId.CmdletInvalidMaximumMemoryUsage, out ex))
		{
			return false;
		}
		if (!MaximumGroupSize.IsOptionalPropertyInRange(131072, 10485760, LocStringId.CmdletInvalidMaxGroupSize, out ex))
		{
			return false;
		}
		ex = null;
		return true;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Set Cmdlet", formatProvider);
	}
}
