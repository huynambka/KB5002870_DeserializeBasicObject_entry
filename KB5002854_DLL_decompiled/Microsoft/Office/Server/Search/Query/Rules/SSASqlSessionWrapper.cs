using System.Data.SqlClient;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class SSASqlSessionWrapper : ISSADbSession
{
	private readonly SqlSession session;

	public SSASqlSessionWrapper(string connectionString)
	{
		session = new SqlSession(connectionString);
	}

	public int ExecuteNonQuery(SqlCommand command)
	{
		return session.ExecuteNonQuery(command);
	}

	public SqlDataReader ExecuteReader(SqlCommand command)
	{
		return session.ExecuteReader(command);
	}
}
