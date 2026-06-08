using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

internal abstract class SecureStoreDatabaseAction : SPDatabaseAction
{
	private ISqlSession m_session;

	protected SecureStoreServiceDatabase SSDatabase
	{
		get
		{
			SecureStoreDatabaseSequence secureStoreDatabaseSequence = ((SPAction)this).SPSequence as SecureStoreDatabaseSequence;
			return secureStoreDatabaseSequence.SecureStoreDatabase;
		}
	}

	protected override ISqlSession SqlSession
	{
		get
		{
			if (m_session == null)
			{
				m_session = (ISqlSession)(object)TransactionalSqlSession.GetSession(((SPDatabase)SSDatabase).DatabaseConnectionString, allowCommit: true, SPFeatureId.SPDatabase_SecureStore);
			}
			return m_session;
		}
	}
}
