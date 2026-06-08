using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Word.Server.Service.Upgrade;

internal abstract class QueueDatabaseAction : SPDatabaseAction
{
	private ISqlSession m_sqlSession;

	protected QueueDatabaseSequence DatabaseSequence => (QueueDatabaseSequence)(object)((SPDatabaseAction)this).SPDatabaseSequence;

	protected override ISqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = (ISqlSession)(object)TransactionalSqlSession.GetSession(DatabaseSequence.ConnectionString, allowCommit: true);
			}
			return m_sqlSession;
		}
	}
}
