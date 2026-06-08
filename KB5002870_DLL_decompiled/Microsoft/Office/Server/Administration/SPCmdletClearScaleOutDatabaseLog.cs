using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Clear", "SPServerScaleOutDatabaseLog", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletClearScaleOutDatabaseLog : SPCmdlet
{
	private const int DefaultLogEntryTimeout = 30;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = false)]
	public int LogEntryTimeout { get; set; }

	public SPCmdletClearScaleOutDatabaseLog()
	{
		LogEntryTimeout = 30;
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
		if (LogEntryTimeout < 0)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutLogEntryTimeOutNegative")), (ErrorCategory)5, (object)LogEntryTimeout);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
		if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
		{
			sPScaleOutDatabase.ClearScaleOutLog(LogEntryTimeout);
		}
	}
}
