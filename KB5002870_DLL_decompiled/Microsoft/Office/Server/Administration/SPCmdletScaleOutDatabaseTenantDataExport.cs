using System;
using System.IO;
using System.Management.Automation;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Export", "SPServerScaleOutDatabaseTenantData", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletScaleOutDatabaseTenantDataExport : SPCmdlet
{
	private string absoluteFilePath;

	private SPScaleOutDatabaseServiceApplicationBase scaleOutDatabaseServiceApplication;

	private SqlPartitionKey sqlPartitionKey;

	private SPScaleOutDatabaseSqlSchema schema;

	[Parameter(Mandatory = true)]
	public string FilePath { get; set; }

	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	public Guid SiteSubscriptionId { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter Force { get; set; }

	protected override void InternalValidate()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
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
		absoluteFilePath = ((PSCmdlet)this).GetUnresolvedProviderPathFromPSPath(FilePath);
		if (File.Exists(absoluteFilePath))
		{
			SwitchParameter force = Force;
			if (((SwitchParameter)(ref force)).IsPresent)
			{
				SwitchParameter force2 = Force;
				if (((SwitchParameter)(ref force2)).ToBool())
				{
					goto IL_00d1;
				}
			}
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ExportFileAlreadyExist")), (ErrorCategory)5, (object)FilePath);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		goto IL_00d1;
		IL_00d1:
		SiteSubscriptionId = scaleOutDatabaseServiceApplication.TransformTenantId(SiteSubscriptionId);
		sqlPartitionKey = scaleOutDatabaseServiceApplication.GetTenantRangeSqlPartitionKey(SiteSubscriptionId);
		schema = scaleOutDatabaseServiceApplication.GetSchema();
		if (sqlPartitionKey == null || schema == null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseTenantMoveNotSupported")), (ErrorCategory)5, (object)ServiceApplication);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		using FileStream output = new FileStream(absoluteFilePath, FileMode.Create, FileAccess.Write);
		using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.Unicode);
		SPScaleOutDatabasePartitionManager sPScaleOutDatabasePartitionManager = new SPScaleOutDatabasePartitionManager(schema, SPLog.GetInstance("TENANTMOVEEXPORT"));
		sPScaleOutDatabasePartitionManager.Serialize(scaleOutDatabaseServiceApplication.GetMapProvider(), sqlPartitionKey, binaryWriter);
	}
}
