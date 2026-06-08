using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.AppManagement;

[Guid("a7ffd4d1-d755-40c9-a8a0-50d729f10596")]
internal sealed class AppManagementServiceDatabase : SPScaleOutDatabase
{
	private const string DatabaseSchemaNameString = "AppMng";

	private const int LargeMoveWeightLimit = 5000;

	private const int SmallMoveChunkWeight = 50;

	private const int LargeMoveChunkWeight = 100;

	private static byte[] maxPartitionKey;

	private static object syncObject = new object();

	[Persisted]
	private bool needsWholeDataRange;

	private static byte[] MaxPartitionKey
	{
		get
		{
			if (maxPartitionKey == null)
			{
				lock (syncObject)
				{
					if (maxPartitionKey == null)
					{
						int num = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize - 17;
						maxPartitionKey = new byte[num];
						for (int i = 0; i < num; i++)
						{
							maxPartitionKey[i] = byte.MaxValue;
						}
					}
				}
			}
			return maxPartitionKey;
		}
	}

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseTypeName");

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppManagementServiceDatabase()
	{
	}

	internal AppManagementServiceDatabase(SPDatabaseParameters databaseParameters)
		: base(databaseParameters)
	{
		NeedsUpgrade = true;
		Status = SPObjectStatus.Offline;
	}

	internal static AppManagementServiceDatabase Create(SPDatabaseParameters databaseParameters)
	{
		return Create(databaseParameters, needsWholeDataRange: false);
	}

	internal static AppManagementServiceDatabase Create(SPDatabaseParameters databaseParameters, bool needsWholeDataRange)
	{
		ULS.SendTraceTag(295429u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Ensuring parent db service exists");
		databaseParameters.EnsureServiceInstance();
		ULS.SendTraceTag(295430u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Register new AppManagement service database");
		AppManagementServiceDatabase appManagementServiceDatabase = new AppManagementServiceDatabase(databaseParameters);
		appManagementServiceDatabase.needsWholeDataRange = needsWholeDataRange;
		appManagementServiceDatabase.Update();
		return appManagementServiceDatabase;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(295431u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "Provisioning AppManagementServiceDatabase {0}", SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString));
		Status = SPObjectStatus.Provisioning;
		bool exists = base.Exists;
		bool flag = false;
		if (exists)
		{
			flag = IsEmpty();
		}
		if (exists && !flag)
		{
			if (!TableExists("AM_LicensedAppInfo"))
			{
				throw new SPUncleanDatabaseException(Name, base.Server.Address);
			}
			if (NeedsUpgrade && !base.ShouldDeferUpgradeActions)
			{
				try
				{
					ULS.SendTraceTag(295432u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagement Database contains valid schema, invalidating.");
					Invalidate();
					ULS.SendTraceTag(295433u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Upgrading the AppManagement database to present schema.");
					NeedsUpgrade = true;
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, bRecursive: true);
					ULS.SendTraceTag(295434u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagement Database upgraded to present schema.");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(295435u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Upgrade of AppManagement '{0}' failed during DB attach.", Name);
					throw;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(295436u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database does not exist or exist but is empty, provisioning the database.");
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>();
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmng.sql"), dictionary);
			NeedsUpgrade = false;
			ULS.SendTraceTag(295437u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database was provisioned.");
		}
		if (needsWholeDataRange)
		{
			if (GetDataRange() == null)
			{
				CreateDataRange(GenerateCompositeKey(Guid.Empty, (byte)0, Guid.Empty), null);
			}
			needsWholeDataRange = false;
		}
		SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out isMachineAccount);
		GrantAccess(machineRelativeSecurityIdentifier, "db_owner");
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(295438u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Exiting AppManagementServiceDatabase::Provision()");
	}

	internal void GrantServiceAndApplicationPoolAccess(AppManagementServiceApplication serviceApp)
	{
		if (serviceApp == null)
		{
			throw new ArgumentNullException("serviceApp");
		}
		SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out isMachineAccount);
		GrantAccess(machineRelativeSecurityIdentifier, "db_owner");
		foreach (SecurityIdentifier dependentProcessAccount in serviceApp.GetDependentProcessAccounts())
		{
			GrantAccess(dependentProcessAccount, "SPDataAccess");
		}
	}

	public bool IsMatch(SPDatabaseParameters parameters)
	{
		if (parameters.Database == Name)
		{
			return parameters.Server == base.NormalizedDataSource;
		}
		return false;
	}

	internal void EnsureApplicationPoolAccess(SecurityIdentifier sid)
	{
		GrantAccess(sid, "SPDataAccess");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(295439u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unprovisioning the AppManagement database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Unprovision();
		ULS.SendTraceTag(295440u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database unprovisioned.");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(295441u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Deleting AppManagment database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Delete();
		ULS.SendTraceTag(295442u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database deleted.");
	}

	internal override int GetMoveChunkWeight(long partitionWeightToMove)
	{
		int result = 50;
		if (partitionWeightToMove >= 5000)
		{
			result = 100;
		}
		return result;
	}

	private static Guid? ReadGuid(SqlDataReader reader, int index)
	{
		Guid? result = null;
		if (!reader.IsDBNull(index))
		{
			result = reader.GetGuid(index);
		}
		return result;
	}

	internal static void CopyGuidBytes(Guid guidValue, byte[] compositeKey, ref int targetIndex)
	{
		byte[] src = guidValue.ToByteArray();
		Buffer.BlockCopy(src, 0, compositeKey, targetIndex, 16);
		targetIndex += 16;
	}

	private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType)
	{
		byte[] array = new byte[17];
		int targetIndex = 0;
		CopyGuidBytes(tenantId, array, ref targetIndex);
		array[targetIndex] = dataSetType;
		return array;
	}

	private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, Guid partitionKey)
	{
		byte[] array = new byte[33];
		int targetIndex = 0;
		CopyGuidBytes(tenantId, array, ref targetIndex);
		array[targetIndex++] = dataSetType;
		CopyGuidBytes(partitionKey, array, ref targetIndex);
		return array;
	}

	private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, byte[] partitionKey)
	{
		byte[] array = new byte[partitionKey.Length + 17];
		int targetIndex = 0;
		CopyGuidBytes(tenantId, array, ref targetIndex);
		array[targetIndex++] = dataSetType;
		Buffer.BlockCopy(partitionKey, 0, array, 17, partitionKey.Length);
		return array;
	}

	public static byte[] GenerateMaxCompositeKeyForTenant(Guid tenantId)
	{
		return GenerateCompositeKey(tenantId, byte.MaxValue, MaxPartitionKey);
	}

	public static byte[] GenerateMaxCompositeKeyForTenant(Guid tenantId, AppManagementDataSetType dataSetType)
	{
		return GenerateCompositeKey(tenantId, (byte)dataSetType, MaxPartitionKey);
	}

	public static byte[] GenerateMinCompositeKeyForTenant(Guid tenantId)
	{
		return GenerateCompositeKey(tenantId, (byte)0);
	}

	public static byte[] GenerateMinCompositeKeyForTenant(Guid tenantId, AppManagementDataSetType dataSetType)
	{
		return GenerateCompositeKey(tenantId, (byte)dataSetType);
	}

	public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType, Guid partitionKey)
	{
		return GenerateCompositeKey(tenantId, (byte)dataSetType, partitionKey);
	}

	private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, string partitionKey)
	{
		if (string.IsNullOrEmpty(partitionKey))
		{
			throw new ArgumentNullException("partitionKey");
		}
		byte[] bytes = Encoding.Unicode.GetBytes(partitionKey.ToUpperInvariant());
		if (bytes.Length > 512)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("partitionKey");
		}
		byte[] array = new byte[17 + bytes.Length];
		int targetIndex = 0;
		CopyGuidBytes(tenantId, array, ref targetIndex);
		array[targetIndex++] = dataSetType;
		Buffer.BlockCopy(bytes, 0, array, targetIndex, bytes.Length);
		return array;
	}

	public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType, string partitionKey)
	{
		return GenerateCompositeKey(tenantId, (byte)dataSetType, partitionKey);
	}

	public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType)
	{
		return GenerateCompositeKey(tenantId, (byte)dataSetType);
	}
}
