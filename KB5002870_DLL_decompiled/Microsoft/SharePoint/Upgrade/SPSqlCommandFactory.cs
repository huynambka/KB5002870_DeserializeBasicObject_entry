using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

internal static class SPSqlCommandFactory
{
	internal static SPLog Log => SPLog.GetInstance(typeof(SPSqlCommandFactory));

	internal static SqlCommand Make(string sqlstrCmd)
	{
		SqlCommand sqlCommand = new SqlCommand(sqlstrCmd);
		SetTimeout(sqlCommand, 0);
		return sqlCommand;
	}

	private static void SetTimeout(SqlCommand sqlCommand, int nTimeout)
	{
		Log.VerboseTag(2459159u, string.Format(CultureInfo.InvariantCulture, "SqlCommand.CommandTimeout = {0}", new object[1] { nTimeout }));
		sqlCommand.CommandTimeout = nTimeout;
	}
}
