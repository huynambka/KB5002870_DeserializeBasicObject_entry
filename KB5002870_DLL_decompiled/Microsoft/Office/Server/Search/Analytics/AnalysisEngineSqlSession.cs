using System;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class AnalysisEngineSqlSession : IDisposable
{
	private bool disposed;

	internal TransactionalSqlSession SqlSession { get; set; }

	internal AnalysisEngineSqlSession(TransactionalSqlSession sqlSession)
	{
		SqlSession = sqlSession;
	}

	public void Dispose()
	{
		if (!disposed)
		{
			SqlSession.Dispose();
			disposed = true;
		}
	}

	public void CommitTransaction()
	{
		SqlSession.Commit();
	}

	public void RollbackTransaction()
	{
		SqlSession.Rollback();
	}
}
