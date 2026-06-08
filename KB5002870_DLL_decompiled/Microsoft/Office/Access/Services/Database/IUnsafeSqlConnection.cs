using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services.Database;

internal interface IUnsafeSqlConnection
{
	SqlConnection UnsafeSqlConnection { get; }
}
