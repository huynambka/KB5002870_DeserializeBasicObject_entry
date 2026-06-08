using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class StateDatabaseAction : SPDatabaseAction
{
	private ISqlSession sqlSession;

	protected StateDatabase UpgradingStateDatabase => ((StateDatabaseSequence)(object)((SPDatabaseAction)this).SPDatabaseSequence).UpgradingStateDatabase;

	protected override ISqlSession SqlSession
	{
		get
		{
			StateDatabase upgradingStateDatabase = UpgradingStateDatabase;
			if (sqlSession == null && (SPPersistedObject)(object)upgradingStateDatabase != (SPPersistedObject)null)
			{
				sqlSession = (ISqlSession)(object)TransactionalSqlSession.GetSession(((SPDatabase)upgradingStateDatabase).DatabaseConnectionString, allowCommit: true, SPFeatureId.SPDatabase_StateDatabase);
			}
			return sqlSession;
		}
	}
}
