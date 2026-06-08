using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Word.Server.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class JobHistoryRemove : SPSetCmdletBase<WordServiceApplication>, IFormattable
{
	private Guid? m_partitionId;

	private Guid? m_jobId;

	private SwitchParameter? m_includeActiveJobs;

	private DateTime? m_createTimeThreshold;

	private WordServiceApplicationPipeBind m_identity;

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
	public SwitchParameter IncludeActiveJobs
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return (SwitchParameter)(((_003F?)m_includeActiveJobs) ?? SwitchParameter.op_Implicit(false));
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			m_includeActiveJobs = value;
		}
	}

	[Parameter(Mandatory = false)]
	public DateTime? BeforeDate
	{
		get
		{
			return m_createTimeThreshold;
		}
		set
		{
			m_createTimeThreshold = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid? JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid? SubscriptionId
	{
		get
		{
			return m_partitionId;
		}
		set
		{
			m_partitionId = value;
		}
	}

	protected override void InternalValidate()
	{
		Log.TraceTag(1832023920u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Reading the {1}", this, "App");
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<WordServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppIdentityInvalid)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		WordServiceApplication dataObject = base.DataObject;
		dataObject.DemandAdministrationAccess();
		if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)dataObject).Name))
		{
			Log.TraceTag(1832023921u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Deleting the conversion items from the database", this);
			bool includeActiveJobs = m_includeActiveJobs.HasValue && SwitchParameter.op_Implicit(m_includeActiveJobs.Value);
			Ucid? ucid = null;
			if (m_jobId.HasValue)
			{
				ucid = (Ucid)m_jobId.Value;
				Log.TraceTag(1832023922u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Only deleting job {1} ({2})", this, ucid, ucid.Value.JobId);
			}
			dataObject.Database.ExpireConversionItems(ucid, SubscriptionId, allPartitions: false, BeforeDate, includeActiveJobs);
			Log.TraceTag(1832023923u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished deleting the conversion items from the database", this);
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "History Cmdlet", formatProvider);
	}
}
