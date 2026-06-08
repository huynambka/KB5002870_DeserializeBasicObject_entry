using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class SearchSettingsDatabaseAction : SPDatabaseAction
{
	private const string strErrCantAccessDB = "FAILURE: can't move data into database '{1}'. can't access SearchTenantSettingsDatabaseSequence.";

	private const string strErrCantMoveData = "{2}: moving {0} data into database '{1}' failed.";

	private ISqlSession sqlSession;

	protected SearchSettingsDatabaseSequence DatabaseSequence => ((SPAction)this).SPSequence as SearchSettingsDatabaseSequence;

	protected override ISqlSession SqlSession
	{
		get
		{
			if (sqlSession == null)
			{
				sqlSession = (ISqlSession)(object)TransactionalSqlSession.GetSession(((SPDatabase)DatabaseSequence.SearchDatabase).DatabaseConnectionString);
			}
			return sqlSession;
		}
	}
}
