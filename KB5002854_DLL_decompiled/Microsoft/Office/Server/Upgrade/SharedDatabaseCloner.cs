using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;

namespace Microsoft.Office.Server.Upgrade;

internal class SharedDatabaseCloner
{
	private const string BackupFileSuffix = "_backup";

	private string m_RestoreFileList;

	private int m_File;

	private string m_PhysicalPath;

	private string m_Name;

	private string m_DatabaseConnectionString;

	private string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	private string DatabaseConnectionString
	{
		get
		{
			return m_DatabaseConnectionString;
		}
		set
		{
			m_DatabaseConnectionString = value;
		}
	}

	public SharedDatabaseCloner(string name, string connectionString)
	{
		Name = name;
		DatabaseConnectionString = connectionString;
	}

	internal void Clone(string newDatabaseName)
	{
		ULS.SendTraceTag(942762548u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Backing up old database: {0}", Name);
		CreateBackupAndGetBackupFileList();
		ULS.SendTraceTag(942762549u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Restoring to new database: {0}", newDatabaseName);
		RestoreFromBackupFileList(newDatabaseName);
	}

	private void CreateBackupAndGetBackupFileList()
	{
		checked
		{
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("  \r\n            DECLARE @query nvarchar(2000)\r\n\r\n            IF @Database IS NOT NULL\r\n            BEGIN\r\n                SET @query = N'BACKUP DATABASE ' + @Database + ' TO DISK = ' + QUOTENAME(@BackupFile, '''') + 'WITH INIT'\r\n                EXEC (@query)\r\n            END\r\n            RESTORE HEADERONLY FROM DISK = @BackupFile\r\n\r\n            SET @query = N'RESTORE FILELISTONLY FROM DISK = ' + QUOTENAME(@BackupFile , '''')\r\n            EXEC (@query)\r\n            ");
				sqlCommand.CommandTimeout = 3600;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Database", SqlDbType.NVarChar, 200);
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@BackupFile", SqlDbType.NVarChar, 2000);
				sqlParameter.Value = "[" + Name + "]";
				sqlParameter2.Value = Name + "_backup.dat";
				SqlSession session = SqlSession.GetSession(DatabaseConnectionString, SPFeatureId.SPDatabase_Shared);
				using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader.Read())
				{
					m_File++;
				}
				if (m_File <= 0)
				{
					throw new ApplicationException("Backup failed for database " + Name);
				}
				m_RestoreFileList = GenerateRestoreFileList(sqlDataReader);
			}
			catch (SqlException)
			{
				throw;
			}
		}
	}

	private void RestoreFromBackupFileList(string newName)
	{
		try
		{
			string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\n            DECLARE @query nvarchar(2000)\r\n        \r\n            IF EXISTS(SELECT * FROM [master].[dbo].sysdatabases WHERE name = @NewDatabase)\r\n            BEGIN\r\n                SET @query = N'DROP DATABASE ' + @NewDatabase\r\n                EXEC (@query)\r\n            END\r\n\r\n            SET @query = N'RESTORE DATABASE ' + @NewDatabase + ' FROM DISK = ' + QUOTENAME(@BackupFile, '''') + N'{0}' + ' FILE = ' + CONVERT(nvarchar, @File)\r\n            EXEC (@query)\r\n            ", new object[1] { m_RestoreFileList });
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandTimeout = 3600;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@NewDatabase", SqlDbType.NVarChar, 200);
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@BackupFile", SqlDbType.NVarChar, 2000);
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@File", SqlDbType.Int);
			sqlParameter.Value = "[" + newName + "]";
			sqlParameter2.Value = Name + "_backup.dat";
			sqlParameter3.Value = m_File;
			SqlSession session = SqlSession.GetSession(DatabaseConnectionString, SPFeatureId.SPDatabase_StateDatabase);
			int num = session.ExecuteNonQuery(sqlCommand);
			if (0 <= num)
			{
				throw new ApplicationException(Convert.ToString(num, CultureInfo.CurrentCulture));
			}
		}
		catch (SqlException)
		{
			throw;
		}
	}

	private string GenerateRestoreFileList(SqlDataReader reader)
	{
		ArrayList arrayList = null;
		if (reader.NextResult())
		{
			arrayList = RetrieveFileList(reader);
		}
		if (arrayList == null)
		{
			throw new ApplicationException("No files retrieved from the restore onlyfilelist command");
		}
		StringBuilder stringBuilder = new StringBuilder(" WITH ");
		foreach (string item in arrayList)
		{
			stringBuilder.Append(item);
		}
		return stringBuilder.ToString();
	}

	private ArrayList RetrieveFileList(SqlDataReader reader)
	{
		ArrayList arrayList = new ArrayList();
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		checked
		{
			while (reader.Read())
			{
				string text = reader.GetString(0);
				if (m_PhysicalPath == null)
				{
					m_PhysicalPath = reader.GetString(1);
					m_PhysicalPath = m_PhysicalPath.Substring(0, m_PhysicalPath.LastIndexOf("\\", StringComparison.Ordinal) + 1);
				}
				string text2 = reader.GetString(reader.GetOrdinal("Type"));
				string empty = string.Empty;
				if (text2.Equals("D"))
				{
					empty = ".mdf";
					num3 = ++num;
				}
				else
				{
					if (!text2.Equals("L"))
					{
						throw new ApplicationException("Unknown FileType returned by RESTORE ONLYFILELIST: " + text2);
					}
					empty = ".ldf";
					num3 = ++num2;
				}
				if (text != null)
				{
					string empty2 = string.Empty;
					empty2 = ((num3 != 0) ? Path.Combine(m_PhysicalPath, Name + "_backup_" + num3 + empty) : Path.Combine(m_PhysicalPath, Name + "_backup" + empty));
					string value = string.Format(CultureInfo.InvariantCulture, "MOVE ''{0}'' TO ''{1}'' , ", new object[2] { text, empty2 });
					arrayList.Add(value);
				}
			}
			return arrayList;
		}
	}
}
