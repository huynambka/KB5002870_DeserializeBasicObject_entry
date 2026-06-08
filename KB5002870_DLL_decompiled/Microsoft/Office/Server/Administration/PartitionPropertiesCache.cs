using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Administration;

internal sealed class PartitionPropertiesCache : IDisposable
{
	internal Guid ApplicationID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.Administration.PartitionPropertiesCache GetPartitionPropertiesCache(Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Administration.PartitionPropertiesCache GetPartitionPropertiesCache(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SqlSession GetSqlSession(string conn, bool isUpaSchema, out string schemaName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.Administration.PartitionProperties GetPartitionProperties(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool DoesTenantExistInUpaOrSiteMap(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool TryGetPartitionPropertiesForSynchOU(string synchronizationOU, out Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void ClearPartitionProperties(Guid partitionID)
	{
	}

	public Guid[] GetPartitionIds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetProfileDatabaseConnectionString(Guid partitionId, out string schemaName, out bool isDefaultSchema, out bool isUpaSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SqlSession GetProfileDatabaseSqlSession(Guid partitionId, out string schemaName, out bool isDefaultSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SqlSession GetProfileDatabaseSqlSessionForNewTenant(Guid partitionId, out string schemaName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerable<Microsoft.Office.Server.UserProfiles.SqlSessionSchemaPair> GetProfileDatabaseSqlSessions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Microsoft.Office.Server.UserProfiles.ProfilePropertyData GetProfilePropertyData()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetLangPacksApplied(string connectionString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetLangPacksApplied(string connectionString, string langPacksApplied)
	{
	}

	public List<Microsoft.Office.Server.Administration.MySiteHostRecord> EnumMySiteHostBucket(int bucketNumber, int bucketSize)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetMySiteHostUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetPortalUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetRootSiteUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Guid GetLocalTenantInstanceId(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool HasMultipleTenantInstances(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsLocal(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId, Guid tenantInstanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Guid GetTenantInstanceIdByDataLocation(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId, string dataLocation)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Guid GetDefaultTenantInstanceId(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<Guid> GetTenantInstanceIds(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	void IDisposable.Dispose()
	{
	}
}
