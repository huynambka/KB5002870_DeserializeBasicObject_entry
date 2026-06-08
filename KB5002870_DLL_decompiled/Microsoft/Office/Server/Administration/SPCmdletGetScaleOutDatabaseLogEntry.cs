using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPServerScaleOutDatabaseLogEntry", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletGetScaleOutDatabaseLogEntry : SPGetCmdletBase<SPScaleOutDatabaseLogEntry>
{
	private bool rangeLimitPointSet;

	private byte[] rangeLimitPoint;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = true)]
	public int Count { get; set; }

	[Parameter(Mandatory = false)]
	public SPScaleOutDatabaseMajorAction? MajorAction { get; set; }

	[Parameter(Mandatory = false)]
	public Guid? CorrelationId { get; set; }

	[Parameter(Mandatory = false)]
	public byte[] RangeLimitPoint
	{
		get
		{
			return rangeLimitPoint;
		}
		set
		{
			rangeLimitPoint = value;
			rangeLimitPointSet = true;
		}
	}

	protected override void InternalValidate()
	{
		SPDatabase val = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read();
		SPScaleOutDatabase sPScaleOutDatabase = null;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			sPScaleOutDatabase = val as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)Database);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		if (!MajorAction.HasValue && (CorrelationId.HasValue || RangeLimitPoint != null))
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutLogQueryMajorActionMissing")), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (!CorrelationId.HasValue && RangeLimitPoint != null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutLogQueryCorrelationIdMissing")), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SPScaleOutDatabaseLogEntry> RetrieveDataObjects()
	{
		SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
		IEnumerable<SPScaleOutDatabaseLogEntry> result = null;
		if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
		{
			result = (rangeLimitPointSet ? sPScaleOutDatabase.GetScaleOutLogEntries(Count, MajorAction.Value, CorrelationId.Value, RangeLimitPoint) : (CorrelationId.HasValue ? sPScaleOutDatabase.GetScaleOutLogEntries(Count, MajorAction.Value, CorrelationId.Value) : ((!MajorAction.HasValue) ? sPScaleOutDatabase.GetScaleOutLogEntries(Count) : sPScaleOutDatabase.GetScaleOutLogEntries(Count, MajorAction.Value))));
		}
		return result;
	}
}
