using System;
using System.IO;
using System.Management.Automation;
using System.Text;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Import", "SPServerScaleOutDatabaseTenantData", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletScaleOutDatabaseTenantDataImport : SPCmdlet
{
	private SPScaleOutDatabaseServiceApplicationBase scaleOutDatabaseServiceApplication;

	private int tenantIdByteOffsetInPartitionKey;

	private SPScaleOutDatabaseSqlSchema schema;

	[Parameter(Mandatory = true)]
	public string FilePath { get; set; }

	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	public Guid SiteSubscriptionId { get; set; }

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
		tenantIdByteOffsetInPartitionKey = scaleOutDatabaseServiceApplication.GetTenantIdByteOffsetInPartitionKey();
		schema = scaleOutDatabaseServiceApplication.GetSchema();
		if (tenantIdByteOffsetInPartitionKey == -1 || schema == null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseTenantMoveNotSupported")), (ErrorCategory)5, (object)ServiceApplication);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		SiteSubscriptionId = scaleOutDatabaseServiceApplication.TransformTenantId(SiteSubscriptionId);
	}

	protected override void InternalProcessRecord()
	{
		string unresolvedProviderPathFromPSPath = ((PSCmdlet)this).GetUnresolvedProviderPathFromPSPath(FilePath);
		using FileStream stream = new FileStream(unresolvedProviderPathFromPSPath, FileMode.Open, FileAccess.Read);
		using SeekableBinaryReader binaryReader = new SeekableBinaryReader(stream, Encoding.Unicode);
		SPScaleOutDatabasePartitionManager sPScaleOutDatabasePartitionManager = new SPScaleOutDatabasePartitionManager(schema, SPLog.GetInstance("TENANTMOVEIMPORT"));
		string newValueForTarget = GenerateChangeTenantIdInPartitionKeySql(SiteSubscriptionId, tenantIdByteOffsetInPartitionKey, schema.PartitionKeySize);
		foreach (string item in schema.TablesToScaleOut)
		{
			Table table = schema.Tables[item];
			sPScaleOutDatabasePartitionManager.ReplaceSourceColumnValue(table, table.PartitionColumn, newValueForTarget, isFormatted: true);
		}
		sPScaleOutDatabasePartitionManager.AddPartitionKeyChangeOnDeserializationDelegate(ChangePartitionKeyForDestination);
		sPScaleOutDatabasePartitionManager.Deserialize(scaleOutDatabaseServiceApplication.GetMapProvider(), binaryReader);
	}

	private byte[] ChangePartitionKeyForDestination(byte[] partitionKey)
	{
		byte[] array = new byte[partitionKey.Length];
		Buffer.BlockCopy(SiteSubscriptionId.ToByteArray(), 0, array, 0, 16);
		Buffer.BlockCopy(partitionKey, 16, array, 16, checked(partitionKey.Length - 16));
		return array;
	}

	private static string GenerateChangeTenantIdInPartitionKeySql(Guid tenantId, int byteOffset, int partitionKeySize)
	{
		string result = null;
		checked
		{
			if (byteOffset != -1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (byteOffset != 0)
				{
					stringBuilder.Append("SUBSTRING({0}, 1, ");
					stringBuilder.Append(byteOffset);
					stringBuilder.Append(") + ");
				}
				stringBuilder.Append("0x");
				stringBuilder.Append(BitConverter.ToString(tenantId.ToByteArray()).Replace("-", ""));
				stringBuilder.Append(" + SUBSTRING({0}, ");
				stringBuilder.Append(byteOffset + 17);
				stringBuilder.Append(", ");
				stringBuilder.Append(partitionKeySize - byteOffset - 16);
				stringBuilder.Append(")");
				result = stringBuilder.ToString();
			}
			return result;
		}
	}
}
