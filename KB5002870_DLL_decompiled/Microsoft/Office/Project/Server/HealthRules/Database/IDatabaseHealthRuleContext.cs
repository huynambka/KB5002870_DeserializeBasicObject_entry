using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal interface IDatabaseHealthRuleContext
{
	bool IsDatabaseUpgraded { get; }

	IProjectServerSqlSession Session { get; }

	string DatabaseName { get; }

	string DatabaseServer { get; }

	IProjectServerDataReader ExecuteSelectAndReturnReader(string commandText, params SqlParameter[] parameters);
}
