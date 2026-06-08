using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.TranslationServices;

internal abstract class QueueDatabaseAction : SPDatabaseAction
{
	private ISqlSession m_sqlSession;

	protected override ISqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = (ISqlSession)(object)TransactionalSqlSession.GetSession(((QueueDatabaseSequence)(object)((SPDatabaseAction)this).SPDatabaseSequence).ConnectionStringInternal, allowCommit: true);
			}
			return m_sqlSession;
		}
	}
}
