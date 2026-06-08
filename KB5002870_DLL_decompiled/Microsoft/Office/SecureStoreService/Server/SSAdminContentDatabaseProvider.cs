using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SSAdminContentDatabaseProvider : SSContentDatabaseProvider
{
	private SqlSession session;

	private SPContentDatabase adminDatabase;

	public SSAdminContentDatabaseProvider(SecureStoreServiceApplication sssApplication)
		: base(sssApplication)
	{
		adminDatabase = null;
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(SPFarm.Local);
		if ((SPPersistedObject)(object)instanceLocalToFarm != (SPPersistedObject)null && ((SPBaseCollection)((SPWebApplication)instanceLocalToFarm).ContentDatabases).Count == 1)
		{
			SPContentDatabase val = ((SPWebApplication)instanceLocalToFarm).ContentDatabases[0];
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				session = new SqlSession(((SPDatabase)val).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
				adminDatabase = val;
			}
		}
		if ((SPPersistedObject)(object)adminDatabase == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6603292u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Found {0} admin content databases in farm.", ((SPPersistedObject)(object)instanceLocalToFarm != (SPPersistedObject)null) ? ((SPBaseCollection)((SPWebApplication)instanceLocalToFarm).ContentDatabases).Count : (-1));
			throw new InvalidOperationException("Secure Store found no valid admin content databases for MinDB.");
		}
	}

	public override void GrantAccess(string name)
	{
		GrantAccess(name, adminDatabase);
	}

	public override SqlSession GetSession(Guid? partitionId, bool forceGetContentDbSession)
	{
		return session;
	}

	public override IEnumerable<SqlSession> GetAllSessions()
	{
		yield return session;
	}
}
