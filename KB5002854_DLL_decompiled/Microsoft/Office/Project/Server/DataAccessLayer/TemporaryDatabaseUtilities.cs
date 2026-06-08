using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TemporaryDatabaseUtilities
{
	private static readonly string[] AllowedSqlCommandSnippets = new string[3] { " TABLE #", " FROM #", "INSERT INTO #" };

	public static bool IsTempTable(string sqlCommandText)
	{
		return sqlCommandText.StartsWith("#");
	}

	public static bool IsTempdbCommand(SqlCommand command)
	{
		return IsTempdbCommand(command.CommandText, command.CommandType);
	}

	public static bool IsTempdbCommand(string commandText, CommandType commandType)
	{
		return commandType switch
		{
			CommandType.Text => IsTempdbCommand(commandText), 
			_ => false, 
		};
	}

	public static bool IsTempdbCommand(string sqlQueryText)
	{
		return IsSqlCommandTargetedToTempTable(sqlQueryText);
	}

	private static bool IsSqlCommandTargetedToTempTable(string sqlCommand)
	{
		string upperCaseSqlCommand = sqlCommand.ToUpperInvariant();
		return AllowedSqlCommandSnippets.Where((string sqlSnippet) => upperCaseSqlCommand.Contains(sqlSnippet)).Any();
	}
}
