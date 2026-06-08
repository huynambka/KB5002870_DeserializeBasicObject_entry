using System;
using System.Management.Automation;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Clear", "SPServerScaleOutDatabaseTenantData", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletScaleOutDatabaseTenantDataClear : SPCmdlet
{
	private SPScaleOutDatabaseServiceApplicationBase scaleOutDatabaseServiceApplication;

	private SqlPartitionKey sqlPartitionKey;

	private SPScaleOutDatabaseSqlSchema schema;

	private int chunkSize = -1;

	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	public Guid SiteSubscriptionId { get; set; }

	private void PrepareData()
	{
		SiteSubscriptionId = scaleOutDatabaseServiceApplication.TransformTenantId(SiteSubscriptionId);
		sqlPartitionKey = scaleOutDatabaseServiceApplication.GetTenantRangeSqlPartitionKey(SiteSubscriptionId);
		schema = scaleOutDatabaseServiceApplication.GetSchema();
		chunkSize = scaleOutDatabaseServiceApplication.GetTenantPartitionDeleteChunkSize();
	}

	private bool NotValidForOperation()
	{
		if (sqlPartitionKey != null && schema != null)
		{
			return chunkSize == -1;
		}
		return true;
	}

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
			scaleOutDatabaseServiceApplication = val as SPScaleOutDatabaseServiceApplicationBase;
			if ((SPPersistedObject)(object)scaleOutDatabaseServiceApplication == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseServiceApplication")), (ErrorCategory)5, (object)ServiceApplication);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		PrepareData();
		if (NotValidForOperation())
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseTenantMoveNotSupported")), (ErrorCategory)5, (object)ServiceApplication);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		SPScaleOutDatabasePartitionManager sPScaleOutDatabasePartitionManager = new SPScaleOutDatabasePartitionManager(schema, SPLog.GetInstance("TENANTCLEAR"));
		sPScaleOutDatabasePartitionManager.ClearData(scaleOutDatabaseServiceApplication.GetMapProvider(), sqlPartitionKey, chunkSize);
	}
}
