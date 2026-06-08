using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.ApplicationRegistry.SharedService;

[Guid("65A4E4FB-9204-4a6d-B896-5D532EEE47F0")]
internal sealed class ApplicationRegistryServiceDatabase : SPDatabase
{
	private SqlSession sqlSession;

	private object syncRoot = new object();

	[Persisted]
	private string accountToGrantAccess;

	internal SqlSession SqlSession
	{
		get
		{
			if (sqlSession == null)
			{
				lock (syncRoot)
				{
					if (sqlSession == null)
					{
						sqlSession = new SqlSession(((SPDatabase)this).DatabaseConnectionString, SPFeatureId.SPDatabase_Apps);
					}
				}
			}
			return sqlSession;
		}
	}

	public ApplicationRegistryServiceDatabase()
	{
	}

	public ApplicationRegistryServiceDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
	}

	public override void Provision()
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
		dictionary.Add((DatabaseOptions)2, value: false);
		SPDatabase.Provision(((SPDatabase)this).DatabaseConnectionString, SPUtility.GetCurrentGenericSetupPath("Template\\sql\\sps\\application_registry.sql"), dictionary);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		if (accountToGrantAccess != null)
		{
			GrantAccess(new SecurityIdentifier(accountToGrantAccess), "db_owner");
			accountToGrantAccess = null;
		}
		((SPPersistedObject)this).Update();
		SqlSession.ExecuteNonQuery(new SqlCommand("UPDATE [AR_MetadataObjectSecurity] SET [IdentityName] = SUSER_NAME(), [RawSid] = SUSER_SID()"));
	}

	internal void GrantAccess(SecurityIdentifier sid, string role)
	{
		((SPDatabase)this).GrantAccess(sid, role);
	}

	internal void SetGrantAccess(SecurityIdentifier sid)
	{
		if (accountToGrantAccess == null)
		{
			accountToGrantAccess = sid.Value;
			((SPPersistedObject)this).Update();
			return;
		}
		throw new InvalidOperationException();
	}

	public override void Delete()
	{
		if (SqlSession != null)
		{
			SqlSession.ClearPool();
		}
		((SPPersistedObject)this).Delete();
	}
}
