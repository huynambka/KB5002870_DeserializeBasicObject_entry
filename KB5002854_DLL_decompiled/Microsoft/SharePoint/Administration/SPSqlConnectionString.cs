using System;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("8E20386A-6A63-4c38-A749-259880CF7D58")]
internal sealed class SPSqlConnectionString
{
	private const string paramnameApplication = "App";

	private const string paramnameServer = "Server";

	private const string paramnameDatabase = "Database";

	private const string paramnameUserName = "Uid";

	private const string paramnamePassword = "Pwd";

	private const string paramnameIntegratedSecurity = "Trusted_Connection";

	private const string paramnameConnectionTimeout = "Timeout";

	private const string paramnameEnlist = "Enlist";

	private const string paramvalEnlist = "False";

	private const string paramnameFailoverServer = "FailoverPartner";

	private static readonly string[][] ParameterAliases = new string[6][]
	{
		new string[5] { "Server", "Data Source", "Address", "Addr", "Network Address" },
		new string[2] { "Database", "Initial Catalog" },
		new string[2] { "Uid", "User ID" },
		new string[2] { "Pwd", "Password" },
		new string[2] { "Timeout", "Connect Timeout" },
		new string[2] { "FailoverPartner", "Failover Partner" }
	};

	private readonly string m_Value;

	public string Server => ParameterValue(m_Value, "Server");

	public string Database => ParameterValue(m_Value, "Database");

	public string UserId => ParameterValue(m_Value, "Uid");

	public string Password => ParameterValue(m_Value, "Pwd");

	public string IntegratedSecurity => ParameterValue(m_Value, "Trusted_Connection");

	public string FailoverPartner => ParameterValue(m_Value, "FailoverPartner");

	public int ConnectTimeout
	{
		get
		{
			string s = ParameterValue(m_Value, "Timeout");
			if (!int.TryParse(s, out var result))
			{
				return 15;
			}
			return result;
		}
	}

	public SPSqlConnectionString CorrespondingMaster
	{
		get
		{
			SPSqlConnectionString sPSqlConnectionString = new SPSqlConnectionString(Server, Instance, "master", UserId, Password);
			return new SPSqlConnectionString(sPSqlConnectionString.ToString() + "Pooling=false;");
		}
	}

	internal string MachineName => Server.Split('\\')[0];

	internal string Instance => GetInstanceFromServerName(Server);

	public SPSqlConnectionString(string connectionString)
	{
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		Hashtable hashtable = new Hashtable();
		string[][] parameterAliases = ParameterAliases;
		foreach (string[] array in parameterAliases)
		{
			string[] array2 = array;
			foreach (string parameterName in array2)
			{
				string text = ParameterValue(connectionString, parameterName);
				if (text != null && text.Length != 0)
				{
					hashtable[array[0]] = text;
					break;
				}
			}
		}
		m_Value = GetSqlConnectionString((string)hashtable["Server"], (string)hashtable["FailoverPartner"], null, (string)hashtable["Database"], (string)hashtable["Uid"], (string)hashtable["Pwd"], (string)hashtable["Timeout"]);
	}

	public SPSqlConnectionString(string server, string database)
		: this(server, null, database, null, null)
	{
	}

	public SPSqlConnectionString(string server, string instance, string database)
		: this(server, instance, database, null, null)
	{
	}

	public SPSqlConnectionString(string server, string database, string userName, string password)
		: this(server, null, database, userName, password)
	{
	}

	public SPSqlConnectionString(string server, string instance, string database, string userName, string password)
	{
		m_Value = GetSqlConnectionString(server, null, instance, database, userName, password, "15");
	}

	public SPSqlConnectionString(string server, string failoverServer, string instance, string database, string userName, string password)
	{
		m_Value = GetSqlConnectionString(server, failoverServer, instance, database, userName, password, "15");
	}

	private string GetSqlConnectionString(string server, string failoverServer, string instance, string database, string userName, string password, string connectTimeout)
	{
		if (string.IsNullOrEmpty(server))
		{
			throw new ArgumentNullException("server");
		}
		if (string.IsNullOrEmpty(database))
		{
			throw new ArgumentNullException("database");
		}
		string normalizedDataSource = GetNormalizedDataSource(server, instance);
		if (!int.TryParse(connectTimeout, out var result))
		{
			result = 15;
		}
		database = database.Trim('"');
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(userName))
		{
			stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};{8}={9}", "Server", normalizedDataSource, "Database", database, "Trusted_Connection", "yes", "App", "Microsoft SharePoint Foundation", "Timeout", result);
		}
		else
		{
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};{8}={9};{10}={11}", "Server", normalizedDataSource, "Database", database, "Uid", userName, "Pwd", password, "App", "Microsoft SharePoint Foundation", "Timeout", result);
		}
		if (!string.IsNullOrEmpty(failoverServer))
		{
			stringBuilder.AppendFormat(";{0}={1}", "FailoverPartner", failoverServer);
		}
		return stringBuilder.ToString();
	}

	public static implicit operator string(SPSqlConnectionString sqlConnectionString)
	{
		return sqlConnectionString?.m_Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is SPSqlConnectionString)
		{
			return ((SPSqlConnectionString)obj).m_Value == m_Value;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_Value.GetHashCode();
	}

	public override string ToString()
	{
		return m_Value;
	}

	internal string ToString(string format)
	{
		if (string.CompareOrdinal("s", format) == 0)
		{
			return Server + "." + Database;
		}
		return m_Value;
	}

	internal static void SplitServerAndInstance(string serverAndInstance, out string server, out string instance)
	{
		string[] array = serverAndInstance.Split('\\');
		server = array[0];
		if (array.Length > 1)
		{
			instance = array[1];
			if (instance.Length == 0)
			{
				instance = string.Empty;
			}
		}
		else
		{
			instance = string.Empty;
		}
	}

	internal static string GetInstanceFromServerName(string server)
	{
		string text = string.Empty;
		string[] array = server.Split('\\');
		if (array.Length > 1)
		{
			text = array[1];
			if (text.Length == 0)
			{
				text = string.Empty;
			}
		}
		return text;
	}

	private static string ParameterValue(string connectionString, string parameterName)
	{
		if (parameterName == null || connectionString == null)
		{
			return null;
		}
		int num = connectionString.ToLower(CultureInfo.InvariantCulture).IndexOf(parameterName.ToLower(CultureInfo.InvariantCulture) + "=");
		if (num >= 0)
		{
			num += parameterName.Length + 1;
			int num2 = connectionString.IndexOf(';', num);
			if (num2 < num)
			{
				num2 = connectionString.Length;
			}
			return connectionString.Substring(num, num2 - num);
		}
		return null;
	}

	internal static string GetNormalizedDataSource(string server, string instance)
	{
		return SPUtilityInternal.GetNormalizedDataSource(server, instance);
	}

	internal SqlConnectionStringBuilder ToBuilder()
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = Server;
		sqlConnectionStringBuilder.InitialCatalog = Database;
		sqlConnectionStringBuilder.IntegratedSecurity = string.IsNullOrEmpty(UserId);
		sqlConnectionStringBuilder.ApplicationName = "Microsoft SharePoint Foundation";
		if (!string.IsNullOrEmpty(FailoverPartner))
		{
			sqlConnectionStringBuilder.FailoverPartner = FailoverPartner;
		}
		sqlConnectionStringBuilder.ConnectTimeout = ConnectTimeout;
		if (!sqlConnectionStringBuilder.IntegratedSecurity)
		{
			sqlConnectionStringBuilder.UserID = UserId;
			sqlConnectionStringBuilder.Password = (string.IsNullOrEmpty(Password) ? string.Empty : Password);
		}
		return sqlConnectionStringBuilder;
	}
}
