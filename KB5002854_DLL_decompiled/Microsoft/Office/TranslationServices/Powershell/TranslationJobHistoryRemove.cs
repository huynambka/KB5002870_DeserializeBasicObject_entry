using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationJobHistoryRemove : SPSetCmdletBase<TranslationServiceApplication>, IFormattable
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public TranslationServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter IncludeActiveJobs { get; set; }

	[Parameter(Mandatory = false)]
	public DateTime? BeforeDate { get; set; }

	[Parameter(Mandatory = false)]
	public Guid? JobId { get; set; }

	[Parameter(Mandatory = false)]
	public Guid? PartitionId { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter AllPartitions { get; set; }

	protected override void InternalValidate()
	{
		Log.TraceTag(1832481906u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Reading the {1}", this, "App");
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<TranslationServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppIdentityInvalid)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private void Remove(ConversionServiceApplication instance)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		instance.DemandAdministrationAccess();
		if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)instance).Name))
		{
			Log.TraceTag(1832481907u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Deleting the translation items from the database", this);
			Ucid? ucid = null;
			if (JobId.HasValue)
			{
				ucid = (Ucid)JobId.Value;
				Log.TraceTag(1832481908u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Only deleting job {1} ({2})", this, ucid, ucid.Value.JobId);
			}
			instance.Database.ExpireConversionItems(ucid, PartitionId, SwitchParameter.op_Implicit(AllPartitions), BeforeDate, SwitchParameter.op_Implicit(IncludeActiveJobs));
			Log.TraceTag(1832481909u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished deleting the translation items from the database", this);
		}
	}

	protected override void UpdateDataObject()
	{
		TranslationServiceApplication dataObject = base.DataObject;
		Remove(dataObject);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "History Cmdlet", formatProvider);
	}
}
