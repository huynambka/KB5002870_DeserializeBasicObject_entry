using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal interface ISqlSessionWrapper
{
	IDataReader ExecuteReader(SqlCommand command);

	int ExecuteNonQuery(SqlCommand command);
}
