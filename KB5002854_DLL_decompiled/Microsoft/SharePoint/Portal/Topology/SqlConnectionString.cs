using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SqlConnectionString
{
	private const string ApplicationName = "SharePoint Portal Server";

	private const string paramnameApplication = "App";

	private const string paramnameServer = "Server";

	private const string paramnameDatabase = "Database";

	private const string paramnameUserName = "Uid";

	private const string paramnamePassword = "Pwd";

	private const string paramnameIntegratedSecurity = "Trusted_Connection";

	private static readonly string[][] ParameterAliases = new string[4][]
	{
		new string[5] { "Server", "Data Source", "Address", "Addr", "Network Address" },
		new string[2] { "Database", "Initial Catalog" },
		new string[2] { "Uid", "User ID" },
		new string[2] { "Pwd", "Password" }
	};

	private readonly string m_Value;

	public string Server => ParameterValue(m_Value, "Server");

	public string Database => ParameterValue(m_Value, "Database");

	public string UserId => ParameterValue(m_Value, "Uid");

	public string Password => ParameterValue(m_Value, "Pwd");

	public string IntegratedSecurity => ParameterValue(m_Value, "Trusted_Connection");

	internal string MachineName => Server.Split('\\')[0];

	internal string Instance
	{
		get
		{
			string text = null;
			string[] array = Server.Split('\\');
			if (array.Length > 1)
			{
				text = array[1];
				if (text.Length == 0)
				{
					text = null;
				}
			}
			return text;
		}
	}

	public SqlConnectionString(string connectionString)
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
		m_Value = GetSqlConnectionString((string)hashtable["Server"], null, (string)hashtable["Database"], (string)hashtable["Uid"], (string)hashtable["Pwd"]);
	}

	public SqlConnectionString(string server, string database)
		: this(server, null, database, null, null)
	{
	}

	public SqlConnectionString(string server, string instance, string database)
		: this(server, instance, database, null, null)
	{
	}

	public SqlConnectionString(string server, string database, string userName, string password)
		: this(server, null, database, userName, password)
	{
	}

	public SqlConnectionString(string server, string instance, string database, string userName, string password)
	{
		m_Value = GetSqlConnectionString(server, instance, database, userName, password);
	}

	private string GetSqlConnectionString(string server, string instance, string database, string userName, string password)
	{
		if (server == null || server.Length == 0)
		{
			throw new ArgumentNullException("server");
		}
		if (database == null || database.Length == 0)
		{
			throw new ArgumentNullException("database");
		}
		userName = null;
		string normalizedDataSource = GetNormalizedDataSource(server, instance);
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(userName))
		{
			stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};", "Server", normalizedDataSource, "Database", database, "Trusted_Connection", "yes", "App", "SharePoint Portal Server");
		}
		else
		{
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};{8}={9};", "Server", normalizedDataSource, "Database", database, "Uid", userName, "Pwd", password, "App", "SharePoint Portal Server");
		}
		return stringBuilder.ToString();
	}

	public static implicit operator string(SqlConnectionString sqlConnectionString)
	{
		return sqlConnectionString?.m_Value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (obj is SqlConnectionString)
		{
			return ((SqlConnectionString)obj).m_Value == m_Value;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return m_Value.GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return m_Value;
	}

	internal string ToString(string format)
	{
		if ("s" == format)
		{
			return Server + "." + Database;
		}
		return m_Value;
	}

	private static string ParameterValue(string connectionString, string parameterName)
	{
		if (parameterName == null || connectionString == null)
		{
			return null;
		}
		int num = connectionString.ToUpperInvariant().IndexOf(parameterName.ToUpperInvariant() + "=");
		checked
		{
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
	}

	internal static string GetNormalizedDataSource(string server, string instance)
	{
		if (server != null)
		{
			server = server.Trim('\\', '"');
			if (instance != null && instance.Length != 0)
			{
				int num = server.IndexOf('\\');
				if (0 <= num)
				{
					server = server.Substring(0, num);
				}
				num = instance.IndexOf('\\');
				if (0 > num)
				{
					server = server + '\\' + instance;
				}
				else if (num <= instance.Length)
				{
					server += instance.Substring(num);
				}
			}
		}
		return server;
	}
}
