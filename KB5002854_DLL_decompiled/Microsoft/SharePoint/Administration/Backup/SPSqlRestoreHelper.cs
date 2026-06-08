using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPSqlRestoreHelper : SPSqlBackupRestoreHelper
{
	private const int SysDatabaseStatusColumns = 40928;

	private string m_PreviousLocation;

	private string m_PreviousPosition;

	public SPSqlRestoreHelper(SPBackupRestoreInformation info)
		: base(info)
	{
		RetrieveParameters(info.Parameters);
	}

	private string GetNewLogLocation(SPBackupRestoreInformation info)
	{
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPInternalLogLocation");
		if (parameterObject != null)
		{
			if (parameterObject.HasInputValue)
			{
				return parameterObject.InputValue;
			}
			if (!string.IsNullOrEmpty(parameterObject.Value))
			{
				return parameterObject.Value;
			}
		}
		if (!string.IsNullOrEmpty(base.NewLocation))
		{
			return base.NewLocation;
		}
		return base.Location;
	}

	private string GetInternalLogName(SPBackupRestoreInformation info)
	{
		string text = info.GetParameter("SPInternalLogicalLogName");
		if (string.IsNullOrEmpty(text))
		{
			text = base.Name + "_log";
		}
		return text;
	}

	private string GetInternalName(SPBackupRestoreInformation info)
	{
		string text = info.GetParameter("SPInternalLogicalDatabaseName");
		if (string.IsNullOrEmpty(text))
		{
			text = base.Name;
		}
		return text;
	}

	protected override void RetrieveParameters(SPBackupRestoreParameterCollection parameters)
	{
		base.RetrieveParameters(parameters);
		if (parameters.Contains("SPSqlFullLocation"))
		{
			m_PreviousLocation = parameters["SPSqlFullLocation"].Value;
		}
		if (parameters.Contains("SPSqlPreviousPosition"))
		{
			m_PreviousPosition = parameters["SPSqlPreviousPosition"].Value;
		}
	}

	public sealed override bool Run(SPBackupRestoreInformation args)
	{
		bool flag = true;
		try
		{
			return base.Run(args);
		}
		finally
		{
			CloseConnection();
		}
	}

	protected override List<SqlCommand> BuildCommand(SPBackupRestoreInformation arguments, string filename, bool restart)
	{
		List<SqlCommand> list = new List<SqlCommand>();
		SPRestoreInformation sPRestoreInformation = (SPRestoreInformation)arguments;
		if (sPRestoreInformation.ParentRestore != null)
		{
			list.Add(BuildCommandCore(sPRestoreInformation.ParentRestoreInformation, restart, full: true));
		}
		else if (sPRestoreInformation.WasDifferentialBackupRequested)
		{
			list.Add(BuildCommandCore(sPRestoreInformation, restart, full: true));
		}
		list.Add(BuildCommandCore(sPRestoreInformation, restart, full: false));
		return list;
	}

	private SqlCommand BuildCommandCore(SPRestoreInformation args, bool restart, bool full)
	{
		string databaseName;
		if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
		{
			databaseName = base.Name;
		}
		else
		{
			if (!base.HasNewName)
			{
				throw new SPException(SPResource.GetString("RestoreNewNameLocationNeeded"));
			}
			databaseName = base.NewName;
		}
		return BuildRestoreCommand(args, databaseName, restart, full);
	}

	internal static SqlCommand BuildCommandBasic(string location, string databaseName, string renameString, string postRestoreAction)
	{
		SqlCommand sqlCommand = new SqlCommand();
		string text = "@db_location";
		sqlCommand.Parameters.AddWithValue(text, location);
		sqlCommand.Parameters.AddWithValue("@db_name", databaseName);
		sqlCommand.CommandText = BuildRestoreCommandText(location, databaseName, renameString, text, postRestoreAction);
		return sqlCommand;
	}

	private SqlCommand BuildRestoreCommand(SPRestoreInformation args, string databaseName, bool restart, bool isParent)
	{
		SqlCommand sqlCommand = new SqlCommand();
		string name = SPSqlBackupRestoreHelper.FileMappingName(args.Parameters["SPServer"].Value, args.Parameters["SPName"].Value);
		name = args.ReverseFileMapping(name);
		SPRestore sPRestore = (SPRestore)args.BackupRestore;
		SPBackupDevice backupDevice = args.BackupDevice;
		int result = 1;
		string text = Path.Combine(backupDevice.Location, name);
		if (isParent)
		{
			if (!string.IsNullOrEmpty(m_PreviousLocation) && !m_PreviousLocation.Equals(text))
			{
				text = m_PreviousLocation;
			}
			if (text.StartsWith(sPRestore.PreviousBackupDirectory, StringComparison.OrdinalIgnoreCase))
			{
				text = text.Replace(sPRestore.PreviousBackupDirectory, sPRestore.CurrentRestoreDirectory);
			}
			if (!File.Exists(text))
			{
				throw new SPException(SPResource.GetString("BackupFileNotFound", text));
			}
			if (!string.IsNullOrEmpty(m_PreviousPosition) && !int.TryParse(m_PreviousPosition, NumberStyles.None, CultureInfo.InvariantCulture, out result))
			{
				result = 1;
			}
		}
		else if (args.WasDifferentialBackupRequested)
		{
			result = 2;
		}
		string text2 = (isParent ? "@db_parent_location" : "@db_location");
		sqlCommand.Parameters.AddWithValue(text2, text);
		string renameString;
		if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
		{
			renameString = null;
		}
		else
		{
			string text3 = Path.Combine(GetNewLogLocation(args), base.NewName);
			string text4 = (string.IsNullOrEmpty(base.NewLocation) ? Path.Combine(base.Location, base.NewName) : Path.Combine(base.NewLocation, base.NewName));
			string internalName = GetInternalName(args);
			string value = text4 + ".mdf";
			string internalLogName = GetInternalLogName(args);
			string value2 = text3 + "_log.ldf";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(", MOVE @db_OldName TO @db_NewFile");
			stringBuilder.Append(", MOVE @db_OldLogName TO @db_NewLogFile");
			AddNewFileGroups(args, stringBuilder, sqlCommand);
			AddNewFilestreamFilegroup(args, stringBuilder, sqlCommand);
			sqlCommand.Parameters.AddWithValue("@db_OldName", internalName);
			sqlCommand.Parameters.AddWithValue("@db_NewFile", value);
			sqlCommand.Parameters.AddWithValue("@db_OldLogName", internalLogName);
			sqlCommand.Parameters.AddWithValue("@db_NewLogFile", value2);
			renameString = stringBuilder.ToString();
		}
		bool recovery = !args.HasMoreRestore && (!isParent || !args.WasDifferentialBackupRequested);
		sqlCommand.CommandText = BuildRestoreCommandText(text, databaseName, renameString, text2, null, restart, recovery, result, args.UpdateProgress);
		sqlCommand.Parameters.AddWithValue("@db_name", databaseName);
		return sqlCommand;
	}

	private static string BuildRestoreCommandText(string location, string databaseName, string renameString = null, string diskParamName = "@db_location", string postRestoreAction = null, bool restart = false, bool recovery = true, int position = 1, int updateProgress = 5)
	{
		if (!File.Exists(location))
		{
			throw new SPException(SPResource.GetString("BackupFileNotFound", location));
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = renameString == null;
		stringBuilder.Append("\r\nIF EXISTS ( SELECT * FROM master..sysdatabases WHERE has_dbaccess(name)=1 AND name=@db_name )\r\nBEGIN\r\n");
		if (flag)
		{
			SPSqlHelper.SetSingleUserMode(stringBuilder, databaseName);
			SPSqlHelper.AddCode(stringBuilder, "END");
		}
		else
		{
			stringBuilder.Append("    SELECT 1 as ErrorCode\r\nEND\r\nELSE\r\nBEGIN");
		}
		stringBuilder.AppendFormat(" RESTORE DATABASE {0} ", SqlSession.QuoteIdentifier(databaseName));
		stringBuilder.Append("FROM DISK=");
		stringBuilder.Append(diskParamName);
		stringBuilder.AppendFormat(" WITH STATS={0}", updateProgress);
		stringBuilder.AppendFormat(", FILE={0}", position);
		if (flag)
		{
			stringBuilder.Append(", REPLACE");
		}
		else
		{
			stringBuilder.Append(renameString);
		}
		stringBuilder.Append(", NOREWIND, NOUNLOAD");
		SPSqlHelper.AppendTo(stringBuilder, "RESTART", restart);
		SPSqlHelper.AppendNoTo(stringBuilder, "RECOVERY", recovery);
		if (!string.IsNullOrEmpty(postRestoreAction))
		{
			stringBuilder.Append("\n" + postRestoreAction);
		}
		if (!flag)
		{
			SPSqlHelper.AddCode(stringBuilder, "END");
		}
		return stringBuilder.ToString();
	}

	private void AddNewFileGroups(SPRestoreInformation info, StringBuilder build, SqlCommand cmd)
	{
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SqlFilegroups");
		if (parameterObject == null)
		{
			return;
		}
		int num = int.Parse(parameterObject.Value, CultureInfo.InvariantCulture);
		if (num < 0 || num > 20)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[1] { i }));
			if (parameterObject != null)
			{
				string value = parameterObject.Value;
				if (parameterObject.HasInputValue)
				{
					value = parameterObject.InputValue;
				}
				parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlLogicalName{0}", new object[1] { i }));
				if (parameterObject != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "@fg_old{0}", new object[1] { i });
					string text2 = string.Format(CultureInfo.InvariantCulture, "@fg_new{0}", new object[1] { i });
					build.AppendFormat(", MOVE {0} TO {1}", text, text2);
					cmd.Parameters.AddWithValue(text, parameterObject.Value);
					cmd.Parameters.AddWithValue(text2, value);
				}
			}
		}
	}

	private void AddNewFilestreamFilegroup(SPRestoreInformation info, StringBuilder build, SqlCommand cmd)
	{
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SqlFileStreams");
		if (parameterObject == null)
		{
			return;
		}
		int num = int.Parse(parameterObject.Value, CultureInfo.InvariantCulture);
		if (num < 0 || num > 20)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[1] { i }));
			if (parameterObject != null)
			{
				string value = parameterObject.Value;
				if (parameterObject.HasInputValue)
				{
					value = parameterObject.InputValue;
				}
				parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamLogicalName{0}", new object[1] { i }));
				if (parameterObject != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "@fsfg_old{0}", new object[1] { i });
					string text2 = string.Format(CultureInfo.InvariantCulture, "@fsfg_new{0}", new object[1] { i });
					build.AppendFormat(", MOVE {0} TO {1}", text, text2);
					cmd.Parameters.AddWithValue(text, parameterObject.Value);
					cmd.Parameters.AddWithValue(text2, value);
				}
			}
		}
	}

	internal bool IsRestoreComplete()
	{
		string server = (base.HasNewServer ? base.NewServer : base.Server);
		string dbName = (base.HasNewName ? base.NewName : base.Name);
		string username = (base.HasNewUsername ? base.NewUsername : base.Username);
		string password = (base.HasNewPassword ? base.NewPassword : base.Password);
		return IsRestoreComplete(server, dbName, username, password);
	}

	private bool IsRestoreComplete(string server, string dbName, string username, string password)
	{
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = null;
		bool result = false;
		bool flag = false;
		try
		{
			sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, "master", username, password);
			sPSqlBackupRestoreConnection.Connect();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "USE [master]\r\n                        SELECT status FROM master..sysdatabases WHERE name=@db_name";
				sqlCommand.Parameters.AddWithValue("@db_name", dbName);
				if (base.Information != null)
				{
					base.Information.Log(sqlCommand);
				}
				sqlCommand.Connection = sPSqlBackupRestoreConnection.Connection;
				using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					int @int = sqlDataReader.GetInt32(0);
					if ((@int & 0x9FE0) == 0)
					{
						flag = true;
					}
					if (base.Information != null)
					{
						base.Information.Log(DeploymentLogSeverity.Debug, SPResource.GetString("DatabaseStatus", @int));
					}
				}
			}
			if (flag)
			{
				using SqlCommand sqlCommand2 = new SqlCommand();
				sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM {0}..sysobjects", new object[1] { SqlSession.QuoteIdentifier(dbName) });
				if (base.Information != null)
				{
					base.Information.Log(sqlCommand2);
				}
				sqlCommand2.Connection = sPSqlBackupRestoreConnection.Connection;
				using SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					result = true;
				}
			}
		}
		catch (SqlException ex)
		{
			if (base.Information != null)
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
				base.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			}
		}
		catch (InvalidCastException)
		{
		}
		finally
		{
			sPSqlBackupRestoreConnection?.Close();
		}
		return result;
	}

	internal bool RemoveSingleUserMode()
	{
		string server = (base.HasNewServer ? base.NewServer : base.Server);
		string dbName = (base.HasNewName ? base.NewName : base.Name);
		string username = (base.HasNewUsername ? base.NewUsername : base.Username);
		string password = (base.HasNewPassword ? base.NewPassword : base.Password);
		return RemoveSingleUserMode(server, dbName, username, password);
	}

	private bool RemoveSingleUserMode(string server, string dbName, string username, string password)
	{
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = null;
		bool flag = false;
		try
		{
			sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, "master", username, password);
			sPSqlBackupRestoreConnection.Connect();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "USE [master]\r\nDECLARE @status int\r\nSELECT @status = status FROM master..sysdatabases WHERE name=@db_name\r\nif @status & 4096 = 4096 alter database {0} set single_user", new object[1] { SqlSession.QuoteIdentifier(dbName) });
			base.Information.Log(sqlCommand);
			sqlCommand.Connection = sPSqlBackupRestoreConnection.Connection;
			sqlCommand.ExecuteNonQuery();
			return true;
		}
		finally
		{
			sPSqlBackupRestoreConnection?.Close();
		}
	}
}
