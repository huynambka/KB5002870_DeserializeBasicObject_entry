using System.ComponentModel;

namespace Microsoft.Office.Visio.Server;

internal enum DataProviderType
{
	[Description("Unknown")]
	Unknown,
	[Description("System.Data.OleDb")]
	OleDb,
	[Description("System.Data.SqlClient")]
	Sql,
	[Description("System.Data.Odbc")]
	Odbc,
	[Description("System.Data.Odbc")]
	OdbcDsn,
	Wss,
	Addon
}
