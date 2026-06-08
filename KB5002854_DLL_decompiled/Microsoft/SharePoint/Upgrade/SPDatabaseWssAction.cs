using System.IO;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPDatabaseWssAction : SPDatabaseAction, ISchemaUpgradeAction
{
	private SPDatabaseWssSequence m_sequence;

	protected ISqlSession m_sqlSession;

	protected string ConnectionString => DatabaseWssSequence.ConnectionString;

	protected internal override ISqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				TransactionalSqlSession transactionalSqlSession = DatabaseWssSequence.CreateTransactionalSession();
				transactionalSqlSession.ConnectionTimeout = 60;
				m_sqlSession = transactionalSqlSession;
			}
			return m_sqlSession;
		}
	}

	protected SPDatabaseWssSequence DatabaseWssSequence
	{
		get
		{
			if (m_sequence == null)
			{
				m_sequence = base.SPSequence as SPDatabaseWssSequence;
			}
			return m_sequence;
		}
	}

	internal void ExecuteDataDefinitionMethod(SqlSession sqlSession, string sqlscript)
	{
		SPDatabaseSequence.ExecuteDataDefinitionMethodCore(sqlSession, null, sqlscript, DatabaseWssSequence.Log);
	}

	internal void ExecuteDataDefinitionMethod(ISqlSession isqlSession, string sqlscript)
	{
		SPDatabaseSequence.ExecuteDataDefinitionMethodCore(null, isqlSession, sqlscript, DatabaseWssSequence.Log);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		SchemaUpgradeActionDelegate?.UpdateSchema(schema, tw);
	}
}
