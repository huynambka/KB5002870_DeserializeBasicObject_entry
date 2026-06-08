using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal abstract class SPSqlBackupRestoreHelper : SPBackupRestoreHelper
{
	internal const string SP_TIMEOUT = "SPTimeout";

	internal const int g_Timeout = 3600;

	internal const int g_Retries = 3;

	internal const int g_RetryTimeout = 15000;

	private int m_Timeout;

	private SPSqlBackupRestoreConnection m_Connection;

	private FileSystemWatcher m_DatabaseWatcher;

	private string m_Password;

	private string m_NewPassword;

	private long m_ChangedSize;

	private static readonly string BYTE = "B";

	private static readonly string[] SIZE = new string[4] { "K", "M", "G", "T" };

	internal SPSqlBackupRestoreConnection Connection => m_Connection;

	internal string Username
	{
		get
		{
			return base.Information.GetParameter("SPUserName");
		}
		set
		{
			string value2 = Trim(value);
			if (!string.IsNullOrEmpty(value2))
			{
				base.Information.SetParameter("SPUserName", value2);
			}
		}
	}

	internal string NewUsername => GetNewValue("SPUserName");

	internal string Password => m_Password;

	internal string NewPassword => m_NewPassword;

	internal bool HasNewUsername => !string.IsNullOrEmpty(NewUsername);

	internal bool HasNewPassword => !string.IsNullOrEmpty(NewPassword);

	internal SPSqlBackupRestoreHelper(SPBackupRestoreInformation info, SPDatabase db, SqlConnectionStringBuilder sqlString)
		: base(info, sqlString.DataSource, string.Empty, sqlString.InitialCatalog)
	{
		Username = db.Username;
		m_Password = db.Password;
	}

	protected SPSqlBackupRestoreHelper(SPBackupRestoreInformation info, string server, string name, string username, string password)
		: base(info, server, string.Empty, name)
	{
		m_Timeout = 3600;
		Username = username;
		m_Password = password;
	}

	protected SPSqlBackupRestoreHelper(SPBackupRestoreInformation info)
		: base(info)
	{
		m_Timeout = 3600;
	}

	internal void CalculateTimeout(int dbSize)
	{
		if (dbSize > m_Timeout)
		{
			m_Timeout = dbSize;
		}
	}

	internal string FormatTimeoutInHours()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:N2}", new object[1] { (double)m_Timeout / 3600.0 });
	}

	protected abstract List<SqlCommand> BuildCommand(SPBackupRestoreInformation i, string filename, bool restart);

	protected virtual void RetrieveParameters(SPBackupRestoreParameterCollection parameters)
	{
		if (parameters.Contains("SPTimeout"))
		{
			if (int.TryParse(parameters["SPTimeout"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				m_Timeout = result;
			}
			else
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("TimeoutNotAnInteger"));
			}
		}
		if (parameters.Contains("SPNewPassword"))
		{
			m_NewPassword = parameters["SPNewPassword"].Value;
		}
	}

	protected virtual void UpdateParameters(SPBackupRestoreParameterCollection parameters)
	{
		parameters.SetParameter("SPTimeout", m_Timeout.ToString(CultureInfo.InvariantCulture));
	}

	public bool Abort()
	{
		if (m_Connection != null)
		{
			m_Connection.Close();
		}
		return true;
	}

	public virtual bool Run(SPBackupRestoreInformation args)
	{
		string text = null;
		if (args is SPRestoreInformation)
		{
			RetrieveParameters(args.Parameters);
		}
		else
		{
			UpdateParameters(base.Information.Parameters);
		}
		m_Connection = null;
		int num = 0;
		SPDatabase sPDatabase = base.Information.Self.IBackupRestore as SPDatabase;
		if (base.Information.IsBackup)
		{
			text = sPDatabase.Password;
			m_Connection = new SPSqlBackupRestoreConnection(sPDatabase.ConnectionString);
			m_Connection.LogConnectionString(base.Information);
			m_Connection.ConnectDatabase();
		}
		else
		{
			string text2 = (base.HasNewServer ? base.NewServer : base.Server);
			string database = (base.HasNewName ? base.NewName : base.Name);
			string text3;
			if (string.IsNullOrEmpty(NewUsername))
			{
				text3 = null;
				text = null;
			}
			else
			{
				text3 = NewUsername;
				text = NewPassword;
				if (string.IsNullOrEmpty(m_NewPassword))
				{
					throw new SPException(SPResource.GetString("SQLAuthNeedsUserNamePassword"));
				}
			}
			sPDatabase.EnsureServerandServiceInstance(text2, text3, text, bSetDB: true);
			m_Connection = new SPSqlBackupRestoreConnection(text2, database, text3, text);
			m_Connection.LogConnectionString(base.Information);
			m_Connection.Connect();
		}
		m_Connection.AddHandler(ConnectionHandler);
		string name = FileMappingName(base.Server, base.Name);
		if (args is SPBackupInformation { IsDifferentialBackupRequested: false })
		{
			name = args.GenerateFileMapping(name);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					string text4 = null;
					text4 = Path.Combine(args.Location, name);
					File.Delete(text4);
					m_DatabaseWatcher = new FileSystemWatcher();
					m_DatabaseWatcher.Path = args.Location;
					m_DatabaseWatcher.Filter = name;
					m_DatabaseWatcher.NotifyFilter = NotifyFilters.LastWrite;
					m_DatabaseWatcher.Changed += OnChanged;
					m_DatabaseWatcher.EnableRaisingEvents = true;
				}
			}
			catch
			{
				throw;
			}
		}
		else
		{
			name = args.ReverseFileMapping(name);
		}
		List<SqlCommand> list = BuildCommand(args, name, restart: false);
		List<SqlCommand> list2 = BuildCommand(args, name, restart: true);
		for (int i = 0; i < list.Count; i++)
		{
			bool restart = false;
			do
			{
				SqlCommand sqlCommand = (restart ? list2[i] : list[i]);
				if ((m_Connection.Connection.State & ConnectionState.Broken) != ConnectionState.Closed)
				{
					base.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlConnectionIsBroken"));
					m_Connection.Close();
				}
				if (m_Connection.Connection.State == ConnectionState.Closed)
				{
					base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlRetryToConnect"));
					m_Connection.Connect();
				}
				base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommandStartedAtTime", DateTime.Now));
				if (RunCommand(sqlCommand, args, num == 3, ref restart, m_Connection))
				{
					break;
				}
				if (restart)
				{
					base.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlCommandRestarted"));
					num++;
					Thread.Sleep(15000 * num * num);
				}
				if (num > 3)
				{
					throw new System.ServiceProcess.TimeoutException();
				}
			}
			while (restart);
			base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommandCompletedAtTime", DateTime.Now));
		}
		return true;
	}

	public static string FileMappingName(string server, string dbName)
	{
		return server + ":" + dbName + ".dat";
	}

	public void CloseConnection()
	{
		if (m_Connection != null)
		{
			m_Connection.Close();
			m_Connection = null;
		}
	}

	private bool RunCommand(SqlCommand sqlCommand, SPBackupRestoreInformation args, bool throwOnRestart, ref bool restart, SPSqlBackupRestoreConnection connection)
	{
		SqlDataReader sqlDataReader = null;
		int num = -1;
		try
		{
			sqlCommand.Connection = connection.Connection;
			sqlCommand.CommandTimeout = m_Timeout;
			args.Log(sqlCommand);
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlTimeoutSetTo", FormatTimeoutInHours()));
			sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			if (sqlDataReader.HasRows && sqlDataReader.Read())
			{
				num = sqlDataReader.GetInt32(0);
				if (num == 1)
				{
					throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite"));
				}
			}
		}
		catch (Exception ex)
		{
			bool result = false;
			if (ex.Message.StartsWith("Timeout", StringComparison.OrdinalIgnoreCase))
			{
				int num2 = (int)Math.Ceiling(100.0 / (double)(base.Information.CurrentProgress + 1)) + 1;
				m_Timeout *= num2;
				if (m_Timeout < 0)
				{
					m_Timeout = int.MaxValue;
				}
				base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
				restart = true;
			}
			else if (ex.Message.IndexOf("ALTER DATABASE", StringComparison.OrdinalIgnoreCase) > 0)
			{
				if (ex.Message.IndexOf("RESTORE DATABASE successfully", StringComparison.OrdinalIgnoreCase) <= 0)
				{
					throw;
				}
				base.Information.CurrentProgress = 100;
				result = true;
			}
			else
			{
				if (throwOnRestart || num == 1)
				{
					throw;
				}
				base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
				base.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				restart = true;
			}
			return result;
		}
		finally
		{
			sqlDataReader?.Close();
			if (m_DatabaseWatcher != null)
			{
				m_DatabaseWatcher.EnableRaisingEvents = false;
			}
		}
		return true;
	}

	private void ConnectionHandler(object sender, SqlInfoMessageEventArgs e)
	{
		string message = e.Message;
		int num = message.IndexOf(" ", StringComparison.OrdinalIgnoreCase);
		if (num > 0 && num < 4)
		{
			string s = message.Substring(0, num);
			if (int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				base.Information.CurrentProgress = result;
			}
		}
		else
		{
			base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlMessage", message));
		}
	}

	private void OnChanged(object source, FileSystemEventArgs e)
	{
		if (base.Information == null)
		{
			return;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				FileInfo fileInfo = new FileInfo(e.FullPath);
				long length = fileInfo.Length;
				if (length > m_ChangedSize)
				{
					base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupFileSizeChanged", ConvertBytesToString(length)));
					m_ChangedSize = length;
				}
			}
		}
		catch
		{
		}
	}

	private static string ConvertBytesToString(long value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (value < 1024)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(" ");
		}
		else
		{
			double num = value;
			int num2 = 0;
			for (num2 = 0; num2 < SIZE.Length; num2++)
			{
				num /= 1024.0;
				if (num < 1024.0)
				{
					break;
				}
			}
			stringBuilder.Append(num.ToString("F2", CultureInfo.InvariantCulture));
			stringBuilder.Append(" ");
			stringBuilder.Append(SIZE[num2]);
		}
		stringBuilder.Append(BYTE);
		return stringBuilder.ToString();
	}
}
