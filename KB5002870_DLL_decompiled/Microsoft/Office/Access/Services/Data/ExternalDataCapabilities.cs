using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class ExternalDataCapabilities
{
	private enum CompatLevel
	{
		Sql2012_RTM,
		Sql2016_PCU1
	}

	private const int s_maxOutputRows = 15000;

	private const int s_maxPercentageInLikeCondition = 5;

	private static readonly Version s_sqlVerPrePCU1 = new Version("11.0.2200.0");

	private static readonly bool s_suppressRemoteJoinHint = RegUtil.GetProductRegKeyFlag(RegUtil.KeyName.SuppressRemoteJoinHint);

	private int m_maxInputRows = 10000;

	private CompatLevel m_compatLevel;

	public int MaxExternalQueryInputRows => m_maxInputRows;

	public static int MaxExternalQueryOutputRows => 15000;

	public static int MaxPercentageInLikeCondition => 5;

	public int ProviderProgIdVersion
	{
		get
		{
			if (m_compatLevel < CompatLevel.Sql2016_PCU1)
			{
				return 1;
			}
			return 2;
		}
	}

	public string InitialTraceStatement
	{
		get
		{
			if (m_compatLevel < CompatLevel.Sql2016_PCU1)
			{
				return null;
			}
			return "dbcc traceon(9444)";
		}
	}

	public bool UseRemoteHints
	{
		get
		{
			bool flag = s_suppressRemoteJoinHint;
			if (m_compatLevel < CompatLevel.Sql2016_PCU1)
			{
				return false;
			}
			if (flag)
			{
				return false;
			}
			return true;
		}
	}

	public ExternalDataCapabilities(string connectionString)
		: this(GetSqlEngineVersion(connectionString))
	{
	}

	private ExternalDataCapabilities(Version sqlEngineVersion)
	{
		if (sqlEngineVersion < s_sqlVerPrePCU1)
		{
			m_compatLevel = CompatLevel.Sql2012_RTM;
		}
		else
		{
			m_compatLevel = CompatLevel.Sql2016_PCU1;
		}
	}

	private ExternalDataCapabilities()
		: this(s_sqlVerPrePCU1)
	{
	}

	private static Version GetSqlEngineVersion(string connectionString)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = connectionString;
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		using (SecurityContext.RevertToSelf())
		{
			using SecureSqlConnection secureSqlConnection = new SecureSqlConnection(sqlConnectionStringBuilder.ToString());
			secureSqlConnection.Open();
			SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Constant("SELECT SERVERPROPERTY('productversion') as 'ProductVersion'");
			secureSqlCommand.CommandType = CommandType.Text;
			string version = (string)secureSqlCommand.ExecuteScalarLogged();
			return new Version(version);
		}
	}
}
