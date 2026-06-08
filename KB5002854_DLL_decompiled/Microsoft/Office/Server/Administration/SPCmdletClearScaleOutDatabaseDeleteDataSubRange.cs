using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Clear", "SPServerScaleOutDatabaseDeletedDataSubRange", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletClearScaleOutDatabaseDeleteDataSubRange : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPScaleOutDataRange Range { get; set; }

	[Parameter(Mandatory = true)]
	public bool IsUpperSubRange { get; set; }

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
		if (Range == null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseRangeMissing")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
		if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
		{
			DateTime uTCDateTime = sPScaleOutDatabase.GetUTCDateTime();
			byte[] initialDeletedSubRangePoint = (IsUpperSubRange ? Range.UpperSubRangePoint : Range.LowerSubRangePoint);
			sPScaleOutDatabase.ClearDeletedSubRange(IsUpperSubRange, initialDeletedSubRangePoint, Range.RangeStart, Range.RangeEnd, SPScaleOutDatabaseMajorAction.Recovery, Guid.NewGuid(), 0, uTCDateTime, null);
		}
	}
}
