using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("8D66AA67-AD68-41ec-BC38-75FEF353BD34")]
internal sealed class PjSqlConnectionString
{
	private const string ApplicationName = "Microsoft Project Server";

	private readonly SqlConnectionStringBuilder _sqlConnectionStringBuilder;

	public string Server => _sqlConnectionStringBuilder.DataSource;

	public string Database => _sqlConnectionStringBuilder.InitialCatalog;

	public string UserId => _sqlConnectionStringBuilder.UserID;

	public string Password => _sqlConnectionStringBuilder.Password;

	public string IntegratedSecurity => _sqlConnectionStringBuilder.IntegratedSecurity.ToString(CultureInfo.InvariantCulture);

	public string FailoverServerInstance => _sqlConnectionStringBuilder.FailoverPartner;

	public PjSqlConnectionString CorrespondingMaster
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(_sqlConnectionStringBuilder.ConnectionString);
			sqlConnectionStringBuilder.InitialCatalog = "master";
			sqlConnectionStringBuilder.Pooling = false;
			return new PjSqlConnectionString(sqlConnectionStringBuilder.ConnectionString);
		}
	}

	public bool IsIntegratedAuthentication => string.IsNullOrEmpty(_sqlConnectionStringBuilder.UserID);

	public PjSqlConnectionString(string connectionString)
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			throw new ArgumentNullException("connectionString");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString)
		{
			ApplicationName = "Microsoft Project Server"
		};
		if (string.IsNullOrEmpty(sqlConnectionStringBuilder.UserID))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		_sqlConnectionStringBuilder = sqlConnectionStringBuilder;
	}

	public PjSqlConnectionString(string server, string database)
		: this(server, database, null, null, null, isSqlAzure: false)
	{
	}

	public PjSqlConnectionString(string server, string database, string failoverPartner, string username, string password, bool isSqlAzure)
	{
		if ((username == null && password != null) || (username != null && password == null))
		{
			throw new ArgumentException("username and password must both be specified or must both be null");
		}
		if (isSqlAzure && username == null)
		{
			throw new ArgumentException("username and password must be specified isSqlAzure is true");
		}
		_sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		_sqlConnectionStringBuilder.DataSource = GetNormalizedDataSource(server, null);
		_sqlConnectionStringBuilder.InitialCatalog = database;
		_sqlConnectionStringBuilder.Pooling = true;
		if (!string.IsNullOrEmpty(failoverPartner))
		{
			_sqlConnectionStringBuilder.FailoverPartner = failoverPartner;
		}
		if (username == null)
		{
			_sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			_sqlConnectionStringBuilder.UserID = username.Trim('\\');
			_sqlConnectionStringBuilder.Password = password;
			_sqlConnectionStringBuilder.IntegratedSecurity = false;
		}
		if (isSqlAzure)
		{
			_sqlConnectionStringBuilder.Enlist = false;
			_sqlConnectionStringBuilder.NetworkLibrary = "dbmssocn";
		}
	}

	public static implicit operator string(PjSqlConnectionString sqlConnectionString)
	{
		return sqlConnectionString?._sqlConnectionStringBuilder.ConnectionString;
	}

	public override bool Equals(object obj)
	{
		if (obj is PjSqlConnectionString pjSqlConnectionString)
		{
			return pjSqlConnectionString._sqlConnectionStringBuilder.ConnectionString == _sqlConnectionStringBuilder.ConnectionString;
		}
		if (obj is SqlConnectionStringBuilder sqlConnectionStringBuilder)
		{
			return sqlConnectionStringBuilder.ConnectionString == _sqlConnectionStringBuilder.ConnectionString;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _sqlConnectionStringBuilder.GetHashCode();
	}

	public override string ToString()
	{
		return _sqlConnectionStringBuilder.ConnectionString;
	}

	internal string ToString(string format)
	{
		if (string.CompareOrdinal("s", format) == 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { Server, Database });
		}
		return ToString();
	}

	internal static string GetNormalizedDataSource(string server, string instance)
	{
		if (server != null && instance != null && instance.Length != 0)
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
		return server;
	}
}
