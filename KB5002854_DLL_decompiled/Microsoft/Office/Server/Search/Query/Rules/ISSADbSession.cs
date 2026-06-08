using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal interface ISSADbSession
{
	int ExecuteNonQuery(SqlCommand command);

	SqlDataReader ExecuteReader(SqlCommand command);
}
