using System.Linq;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Database;

internal class SterlingServer : SqlAzureServer
{
	internal class SterlingDatabaseCollection : SqlAzureDatabaseCollection
	{
		internal SterlingDatabaseCollection(SterlingServer server)
			: base(server)
		{
		}

		public override IDatabase Get(IDatabaseConfiguration databaseConfiguration)
		{
			return new SterlingDatabase(Server as SterlingServer, databaseConfiguration);
		}

		internal override SqlString GetCreateDatabaseQuery(IDatabaseConfiguration configuration)
		{
			SqlString sqlString = ((!string.IsNullOrEmpty(configuration.Collation)) ? SqlString.Format(" COLLATE {0}", SqlString.SafeVariableName(configuration.Collation)) : SqlString.Empty);
			SqlString sqlString2 = SqlString.ValueAsConstant(ApplicationHost.SessionHostInstance.GetServiceConfiguration().SterlingMaxDBSize);
			string sterlingEdition = ApplicationHost.SessionHostInstance.GetServiceConfiguration().SterlingEdition;
			string sterlingSLO = ApplicationHost.SessionHostInstance.GetServiceConfiguration().SterlingSLO;
			string text = "SET NOCOUNT ON;\r\nGO\r\nCREATE DATABASE {0}{1} (MAXSIZE = {2} GB, EDITION = '{3}', SERVICE_OBJECTIVE = ELASTIC_POOL ( name = [{4}]))\r\nGO";
			if (IsReservedSLO(sterlingSLO))
			{
				text = "SET NOCOUNT ON;\r\nGO\r\nCREATE DATABASE {0}{1} (MAXSIZE = {2} GB, EDITION = '{3}', SERVICE_OBJECTIVE = '{4}')\r\nGO";
			}
			text += "\r\nALTER DATABASE {0} SET ENCRYPTION ON;\r\nGO";
			return SqlString.Format(text, SqlString.SafeVariableName(configuration.DatabaseName), sqlString, sqlString2, SqlString.SafeVariableName(sterlingEdition), SqlString.SafeVariableName(sterlingSLO));
		}

		internal static bool IsReservedSLO(string slo)
		{
			string[] source = new string[7] { "basic", "S0", "S1", "S2", "P1", "P2", "P3" };
			if (source.Any((string rsl) => rsl.ToLower() == slo.ToLower()))
			{
				return true;
			}
			return false;
		}
	}

	public override ServerType Type => ServerType.Sterling;

	public override IDatabaseCollection Databases => new SterlingDatabaseCollection(this);

	internal SterlingServer(IDatabaseServerConfiguration configuration, SecureSqlConnection connection = null)
		: base(configuration, connection)
	{
	}
}
