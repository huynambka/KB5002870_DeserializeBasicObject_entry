using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class FailoverSqlSession : IDbSession
{
	internal delegate IDbSession SessionFactory(string connectionString);

	private IDbSession session;

	private readonly SessionFactory sessionFactory;

	public string ConnectionString => session.ConnectionString;

	public FailoverSqlSession(string connectionString)
		: this(new SqlSessionWrapper(connectionString), (string cs) => new SqlSessionWrapper(cs))
	{
	}

	public FailoverSqlSession(SqlSession session)
		: this(new SqlSessionWrapper(session), (string cs) => new SqlSessionWrapper(cs))
	{
	}

	internal FailoverSqlSession(IDbSession session, SessionFactory sessionFactory)
	{
		this.session = session;
		this.sessionFactory = sessionFactory;
	}

	public int ExecuteNonQuery(SqlCommand command)
	{
		return ExecuteWithFailover((IDbSession s) => s.ExecuteNonQuery(command));
	}

	public IDataReader ExecuteReader(SqlCommand command)
	{
		return ExecuteWithFailover((IDbSession s) => s.ExecuteReader(command));
	}

	public IDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior)
	{
		return ExecuteWithFailover((IDbSession s) => s.ExecuteReader(command, behavior));
	}

	public void ExecuteScript(string path)
	{
		ExecuteWithFailover(delegate(IDbSession s)
		{
			s.ExecuteScript(path);
		});
	}

	public void ExecuteScript(string path, int commandTimeout)
	{
		ExecuteWithFailover(delegate(IDbSession s)
		{
			s.ExecuteScript(path, commandTimeout);
		});
	}

	public void ExecuteScript(TextReader textReader, int commandTimeout)
	{
		ExecuteWithFailover(delegate(IDbSession s)
		{
			s.ExecuteScript(textReader, commandTimeout);
		});
	}

	public Guid GetNewGuid()
	{
		return ExecuteWithFailover((IDbSession s) => s.GetNewGuid());
	}

	public bool HasTable(string tableName)
	{
		return ExecuteWithFailover((IDbSession s) => s.HasTable(tableName));
	}

	public bool HasStoredProcedure(string procedureName)
	{
		return ExecuteWithFailover((IDbSession s) => s.HasStoredProcedure(procedureName));
	}

	private void ExecuteWithFailover(Action<IDbSession> action)
	{
		ExecuteWithFailover(delegate(IDbSession sqlSession)
		{
			action(sqlSession);
			return 0;
		});
	}

	private T ExecuteWithFailover<T>(Func<IDbSession, T> func)
	{
		Exception ex2;
		try
		{
			return func(session);
		}
		catch (DbException ex)
		{
			ex2 = ex;
		}
		catch (InvalidOperationException ex3)
		{
			ex2 = ex3;
		}
		string connectionString = session.ConnectionString;
		string text = RewriteToFailoverPartner(connectionString);
		if (text != null)
		{
			ULS.SendTraceTag(6387027u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to connect to database, switching principal and failover partner and retrying. Error message: <name>{0}</name>. Updated connection string: {1}", ex2.Message, SqlSession.GetConnectionStringForLogging(text));
			session = sessionFactory(text);
			return func(session);
		}
		ULS.SendTraceTag(6387028u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to connect to database, but no failover partner specified. Error message: <name>{0}</name>. Connection string: {1}", ex2.Message, SqlSession.GetConnectionStringForLogging(connectionString));
		throw Extensions.PreserveStackTrace(ex2);
	}

	internal static string RewriteToFailoverPartner(string connectionString)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		if (string.IsNullOrEmpty(sqlConnectionStringBuilder.FailoverPartner))
		{
			return null;
		}
		string dataSource = sqlConnectionStringBuilder.DataSource;
		sqlConnectionStringBuilder.DataSource = sqlConnectionStringBuilder.FailoverPartner;
		sqlConnectionStringBuilder.FailoverPartner = dataSource;
		return sqlConnectionStringBuilder.ConnectionString;
	}
}
