using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class SqlSessionWrapper : ISqlSessionWrapper
{
	private readonly SqlSession sqlSession;

	public SqlSessionWrapper(SqlSession sqlSession)
	{
		this.sqlSession = sqlSession;
	}

	public IDataReader ExecuteReader(SqlCommand command)
	{
		return sqlSession.ExecuteReader(command);
	}

	public int ExecuteNonQuery(SqlCommand command)
	{
		return sqlSession.ExecuteNonQuery(command);
	}
}
