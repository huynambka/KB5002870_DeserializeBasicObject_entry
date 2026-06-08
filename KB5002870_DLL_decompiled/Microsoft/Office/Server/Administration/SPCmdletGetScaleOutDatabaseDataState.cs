using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPServerScaleOutDatabaseDataState", SupportsShouldProcess = true, DefaultParameterSetName = "AttachedDatabase")]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletGetScaleOutDatabaseDataState : SPGetCmdletBase<SPScaleOutDatabaseDataState>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "AttachedDatabase")]
	[ValidateNotNull]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "UnattachedDatabase")]
	[ValidateNotNullOrEmpty]
	public string ConnectionString { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "UnattachedDatabase")]
	public SwitchParameter IsAzureDatabase { get; set; }

	protected override void InternalValidate()
	{
		if (!(((PSCmdlet)this).ParameterSetName == "AttachedDatabase"))
		{
			return;
		}
		SPDatabase val = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read();
		SPScaleOutDatabase sPScaleOutDatabase = null;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		sPScaleOutDatabase = val as SPScaleOutDatabase;
		if ((SPPersistedObject)(object)sPScaleOutDatabase == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)Database);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SPScaleOutDatabaseDataState> RetrieveDataObjects()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		SPScaleOutDatabaseDataState[] result = null;
		SPScaleOutDatabaseDataState sPScaleOutDatabaseDataState = null;
		long totalWeight = -1L;
		int num = -1;
		if (((PSCmdlet)this).ParameterSetName == "AttachedDatabase")
		{
			SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
			{
				SPScaleOutDatabaseDataRange dataRange = sPScaleOutDatabase.GetDataRange();
				num = sPScaleOutDatabase.GetPartitionsCountAndWeight(out totalWeight);
				sPScaleOutDatabaseDataState = new SPScaleOutDatabaseDataState(num, totalWeight, dataRange, (SPDatabase)(object)sPScaleOutDatabase);
			}
		}
		else if (((PSCmdlet)this).ParameterSetName == "UnattachedDatabase")
		{
			SwitchParameter isAzureDatabase = IsAzureDatabase;
			int num2;
			if (((SwitchParameter)(ref isAzureDatabase)).IsPresent)
			{
				SwitchParameter isAzureDatabase2 = IsAzureDatabase;
				num2 = (((SwitchParameter)(ref isAzureDatabase2)).ToBool() ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			bool isAzure = (byte)num2 != 0;
			SPScaleOutDatabaseDataRange dataRange2 = SPScaleOutDatabase.GetDataRange(ConnectionString, isAzure);
			num = SPScaleOutDatabase.GetPartitionsCountAndWeight(ConnectionString, isAzure, out totalWeight);
			sPScaleOutDatabaseDataState = new SPScaleOutDatabaseDataState(num, totalWeight, dataRange2, null);
		}
		if (sPScaleOutDatabaseDataState != null)
		{
			result = new SPScaleOutDatabaseDataState[1] { sPScaleOutDatabaseDataState };
		}
		return result;
	}
}
