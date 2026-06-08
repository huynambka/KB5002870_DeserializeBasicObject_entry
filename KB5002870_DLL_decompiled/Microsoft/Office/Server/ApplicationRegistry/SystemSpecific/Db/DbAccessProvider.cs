using System;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
public enum DbAccessProvider
{
	SqlServer,
	OleDb,
	Oracle,
	Odbc
}
