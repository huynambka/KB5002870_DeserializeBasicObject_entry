using System;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.UserProfiles;

internal class TenantManager
{
	internal enum ResourceOperationType
	{
		Attach = 2,
		Delete = 0,
		Detach = 3,
		Notify = 4,
		Provision = 1
	}

	public Guid Identifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsLocalApplication
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string LogIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public TenantManager(Microsoft.Office.Server.Administration.UserProfileApplication profileApplication)
	{
	}

	public TenantManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy profileApplicationProxy)
	{
	}

	internal void AddTenant(Guid partitionId)
	{
	}

	internal void Remove(Guid partitionId)
	{
	}

	internal void Remove(Guid partitionId, SqlSession profileDbSqlSession, string profileDbSchemaName)
	{
	}
}
