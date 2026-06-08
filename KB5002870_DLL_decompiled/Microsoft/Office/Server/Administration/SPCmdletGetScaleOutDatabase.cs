using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPServerScaleOutDatabase", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletGetScaleOutDatabase : SPGetCmdletBase<SPDatabase>
{
	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	protected override void InternalValidate()
	{
		SPServiceApplication val = ServiceApplication.Read();
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseServiceApplicationNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = val as SPScaleOutDatabaseServiceApplicationBase;
		if ((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseServiceApplication")), (ErrorCategory)5, (object)ServiceApplication);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SPDatabase> RetrieveDataObjects()
	{
		SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = ServiceApplication.Read() as SPScaleOutDatabaseServiceApplicationBase;
		return new List<SPDatabase>((IEnumerable<SPDatabase>)sPScaleOutDatabaseServiceApplicationBase.GetScaleOutDatabases());
	}
}
