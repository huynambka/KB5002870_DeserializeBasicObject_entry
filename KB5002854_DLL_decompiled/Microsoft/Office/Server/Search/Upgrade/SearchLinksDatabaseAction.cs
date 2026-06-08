using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class SearchLinksDatabaseAction : SPDatabaseAction
{
	private const string strErrCantAccessDB = "FAILURE: can't move data into database '{1}'. can't access SearchLinksDatabaseSequence.";

	private const string strErrCantMoveData = "{2}: moving {0} data into database '{1}' failed.";

	private ISqlSession sqlSession;

	protected SearchLinksDatabaseSequence DatabaseSequence => ((SPAction)this).SPSequence as SearchLinksDatabaseSequence;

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
