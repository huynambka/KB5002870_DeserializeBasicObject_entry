using System;
using System.Data.SqlClient;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletRemoveScaleOutDatabase : SPCmdlet
{
	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter DeleteData { get; set; }

	protected override void InternalValidate()
	{
		SPServiceApplication val = ServiceApplication.Read();
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseServiceApplicationNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = val as SPScaleOutDatabaseServiceApplicationBase;
			if ((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseServiceApplication")), (ErrorCategory)5, (object)ServiceApplication);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		SPDatabase val2 = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read();
		SPScaleOutDatabase sPScaleOutDatabase = null;
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			sPScaleOutDatabase = val2 as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)Database);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		SPScaleOutDatabaseDataRange sPScaleOutDatabaseDataRange = null;
		try
		{
			sPScaleOutDatabaseDataRange = sPScaleOutDatabase.GetDataRange();
		}
		catch (SqlException)
		{
		}
		catch (InvalidOperationException)
		{
		}
		sPScaleOutDatabaseDataRange?.TrimStaleSubRanges();
		if (sPScaleOutDatabaseDataRange == null || SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDatabaseDataRange.RangeStart, sPScaleOutDatabaseDataRange.RangeEnd) != 0)
		{
			((SPCmdlet)this).ConfirmationMessage = ((SPPersistedObject)sPScaleOutDatabase).Name;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = ServiceApplication.Read() as SPScaleOutDatabaseServiceApplicationBase;
		if (!((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase != (SPPersistedObject)null))
		{
			return;
		}
		SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
		if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
		{
			SwitchParameter deleteData = DeleteData;
			int deleteData3;
			if (((SwitchParameter)(ref deleteData)).IsPresent)
			{
				SwitchParameter deleteData2 = DeleteData;
				deleteData3 = (((SwitchParameter)(ref deleteData2)).ToBool() ? 1 : 0);
			}
			else
			{
				deleteData3 = 0;
			}
			sPScaleOutDatabaseServiceApplicationBase.RemoveDatabase(sPScaleOutDatabase, (byte)deleteData3 != 0);
		}
	}
}
