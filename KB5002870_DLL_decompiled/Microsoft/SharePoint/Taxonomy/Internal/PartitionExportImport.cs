using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class PartitionExportImport
{
	private const string FileSuffixFormat = "format.fmt";

	private const string FormatGroupIdMap = "GroupIdMap.fmt";

	private const string FormatTermSetIdMap = "TermSetIdMap.fmt";

	private const string FormatTermIdMap = "TermIdMap.fmt";

	private static char[] trimHeadChars = new char[2] { '\n', '\r' };

	internal static void Export(TaxonomyDatabaseAdapter databaseAdapter, Guid partitionId, string path, bool noCompression)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("Taxonomy Partition Export", TaggingUtilities.ReserveTag(7865178u), TaggingUtilities.ReserveTag(7865179u), TaggingUtilities.ReserveTag(7865180u), (SPLogType)0, new Dictionary<string, object>
		{
			{ "PartitionId", partitionId },
			{ "ContentDatabaseId", databaseAdapter.ContentDatabaseId },
			{ "NoCompression", noCompression }
		});
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					string text = null;
					SqlConnection sqlConnection = null;
					try
					{
						if (noCompression)
						{
							ValidatePath(path);
							text = path;
						}
						else
						{
							text = CreateTemporaryFolder(path);
						}
						sqlConnection = databaseAdapter.CreateRawSqlConnection(TaxonomyDatabaseConnectionType.ReadCommitted);
						sqlConnection.Open();
						List<string> allTableNames = GetAllTableNames();
						foreach (string item in allTableNames)
						{
							ExportTable(databaseAdapter, sqlConnection, item, partitionId, text);
							ExportFormatFile(sqlConnection, item, text, item + "format.fmt");
						}
						if (!noCompression)
						{
							ULS.SendTraceTag(2388386u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Done exporting. Compressing...");
							CabinetInfo cabinetInfo = new CabinetInfo(path);
							cabinetInfo.CompressDirectory(text);
						}
						monitor.Success();
					}
					finally
					{
						sqlConnection?.Close();
						if (!noCompression)
						{
							DeleteTemporaryFolder(text);
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static void ExportTable(TaxonomyDatabaseAdapter databaseAdapter, SqlConnection connection, string tableName, Guid partitionId, string folder)
	{
		string path = Path.Combine(folder, tableName + ".dat");
		checked
		{
			using StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.Unicode);
			string scopedProcedureName = databaseAdapter.GetScopedProcedureName("proc_ECM_SelectPartitionData");
			using (SqlCommand sqlCommand = new SqlCommand(scopedProcedureName, connection))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters["@PartitionId"].Value = partitionId;
				sqlCommand.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 200));
				sqlCommand.Parameters["@TableName"].Value = tableName;
				sqlCommand.CommandTimeout = 0;
				bool flag = true;
				using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				while (sqlDataReader.Read())
				{
					int fieldCount = sqlDataReader.FieldCount;
					for (int i = 0; i < fieldCount; i++)
					{
						if (!sqlDataReader.IsDBNull(i))
						{
							Type fieldType = sqlDataReader.GetFieldType(i);
							string text = null;
							if (fieldType == typeof(Guid))
							{
								text = sqlDataReader.GetGuid(i).ToString("D").ToUpperInvariant();
							}
							else if (fieldType == typeof(byte[]))
							{
								byte[] array = new byte[sqlDataReader.GetInt32(i - 1)];
								sqlDataReader.GetBytes(i, 0L, array, 0, array.Length);
								string text2 = BitConverter.ToString(array);
								text2 = text2.Replace("-", "");
								text = text2;
							}
							else if (fieldType == typeof(bool))
							{
								text = (sqlDataReader.GetBoolean(i) ? "1" : "0");
							}
							else if (fieldType == typeof(DateTime))
							{
								text = sqlDataReader.GetDateTime(i).ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
							}
							else
							{
								object value = sqlDataReader.GetValue(i);
								text = value.ToString();
								if (!string.IsNullOrEmpty(text))
								{
									text = text.TrimStart(trimHeadChars);
								}
							}
							if (flag)
							{
								flag = false;
							}
							else
							{
								streamWriter.Write('\t');
							}
							if (text != null && text.Length == 0)
							{
								text = " ";
							}
							streamWriter.Write(text);
						}
						else
						{
							streamWriter.Write('\t');
						}
					}
					flag = true;
					streamWriter.WriteLine();
				}
			}
			streamWriter.Flush();
		}
	}

	private static void ExportFormatFile(SqlConnection connection, string tableName, string folder, string formatFileName)
	{
		string fileName = Path.Combine(folder, formatFileName);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		using (SqlCommand sqlCommand = new SqlCommand("SELECT COLUMN_NAME, COLLATION_NAME \r\nFROM INFORMATION_SCHEMA.COLUMNS \r\nWHERE TABLE_NAME = '" + tableName + "'\r\nORDER BY ORDINAL_POSITION", connection))
		{
			sqlCommand.CommandTimeout = 0;
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				string key = sqlDataReader.GetString(0);
				string value = string.Empty;
				if (!sqlDataReader.IsDBNull(1))
				{
					value = sqlDataReader.GetString(1);
				}
				dictionary[key] = value;
			}
		}
		FileInfo fileInfo = new FileInfo(fileName);
		using StreamWriter streamWriter = fileInfo.CreateText();
		streamWriter.WriteLine("9.0");
		streamWriter.WriteLine(dictionary.Count);
		int num = 1;
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			streamWriter.Write(num);
			streamWriter.Write('\t');
			streamWriter.Write("SQLNCHAR");
			streamWriter.Write('\t');
			streamWriter.Write(0);
			streamWriter.Write('\t');
			streamWriter.Write(8001);
			streamWriter.Write('\t');
			if (num == dictionary.Count)
			{
				streamWriter.Write("\"\\r\\0\\n\\0\"");
			}
			else
			{
				streamWriter.Write("\"\\t\\0\"");
			}
			streamWriter.Write('\t');
			streamWriter.Write(num);
			streamWriter.Write('\t');
			streamWriter.Write(item.Key);
			streamWriter.Write('\t');
			if (!string.IsNullOrEmpty(item.Value))
			{
				streamWriter.Write(item.Value);
			}
			else
			{
				streamWriter.Write("\"\"");
			}
			streamWriter.WriteLine();
			num = checked(num + 1);
		}
		streamWriter.Flush();
	}

	private static List<string> GetAllTableNames()
	{
		List<string> list = new List<string>();
		list.Add("ECMServiceSettings");
		list.Add("ECMLanguage");
		list.Add("ECMGroup");
		list.Add("ECMTermSet");
		list.Add("ECMTerm");
		list.Add("ECMTermSetMembership");
		list.Add("ECMTermLabel");
		list.Add("ECMTermDescription");
		list.Add("ECMTermProperty");
		list.Add("ECMPermission");
		list.Add("ECMMergedTerm");
		list.Add("ECMUsedTerms");
		list.Add("ECMPackage");
		return list;
	}

	private static string CreateTemporaryFolder(string filePath)
	{
		FileInfo fileInfo = new FileInfo(filePath);
		string text = Path.Combine(fileInfo.DirectoryName, Guid.NewGuid().ToString("N"));
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (directoryInfo.Exists)
		{
			directoryInfo.Delete(recursive: true);
		}
		else
		{
			directoryInfo.Create();
		}
		return text;
	}

	private static void DeleteTemporaryFolder(string folder)
	{
		if (!string.IsNullOrEmpty(folder))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(folder);
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
		}
	}

	internal static void Import(TaxonomyDatabaseAdapter databaseAdapter, Guid partitionId, string path, bool overwriteExisting, bool noCompression)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("Taxonomy Partition Import", TaggingUtilities.ReserveTag(7865181u), TaggingUtilities.ReserveTag(7865182u), TaggingUtilities.ReserveTag(7865183u), (SPLogType)0, new Dictionary<string, object>
		{
			{ "PartitionId", partitionId },
			{ "ContentDatabaseId", databaseAdapter.ContentDatabaseId },
			{ "OverwriteExisting", overwriteExisting },
			{ "NoCompression", noCompression }
		});
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					string text = null;
					try
					{
						if (noCompression)
						{
							ValidatePath(path);
							text = path;
						}
						else
						{
							text = CreateTemporaryFolder(path);
							CabinetInfo cabinetInfo = new CabinetInfo(path);
							cabinetInfo.ExtractAll(text);
						}
						SqlConnection sqlConnection = null;
						SqlTransaction sqlTransaction = null;
						try
						{
							sqlConnection = databaseAdapter.CreateRawSqlConnection(TaxonomyDatabaseConnectionType.ReadCommitted);
							sqlConnection.Open();
							sqlTransaction = sqlConnection.BeginTransaction();
							PreImportCheck(databaseAdapter, sqlConnection, sqlTransaction, partitionId, overwriteExisting);
							ImportFiles(databaseAdapter, sqlConnection, sqlTransaction, text, partitionId);
							sqlTransaction.Commit();
							sqlTransaction = null;
							monitor.Success();
						}
						finally
						{
							sqlTransaction?.Rollback();
							sqlConnection?.Close();
						}
					}
					finally
					{
						if (!noCompression)
						{
							DeleteTemporaryFolder(text);
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static void PreImportCheck(TaxonomyDatabaseAdapter databaseAdapter, SqlConnection conn, SqlTransaction transaction, Guid partitionId, bool overwriteExisting)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = conn;
		sqlCommand.Transaction = transaction;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = databaseAdapter.GetScopedProcedureName("proc_ECM_DoesPartitionDataExist");
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.CommandTimeout = 0;
		object obj = sqlCommand.ExecuteScalar();
		int num = (int)obj;
		if (num > 0)
		{
			if (!overwriteExisting)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorExistingPartition"));
			}
			ClearPartitionData(databaseAdapter, conn, transaction, partitionId);
		}
	}

	private static void ImportFiles(TaxonomyDatabaseAdapter databaseAdapter, SqlConnection connection, SqlTransaction trans, string folder, Guid partitionId)
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.Connection = connection;
			sqlCommand.Transaction = trans;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandText = databaseAdapter.GetScopedProcedureName("proc_ECM_ImportPartitionData");
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			sqlCommand.Parameters.Add(new SqlParameter("@FolderPath", SqlDbType.NVarChar, 1000));
			sqlCommand.Parameters["@FolderPath"].Value = folder;
			sqlCommand.ExecuteNonQuery();
		}
		ImportPackageTable(databaseAdapter, connection, trans, folder, partitionId);
	}

	private static void ImportPackageTable(TaxonomyDatabaseAdapter databaseAdapter, SqlConnection connection, SqlTransaction trans, string folder, Guid partitionId)
	{
		string text = "ECMPackage";
		string path = Path.Combine(folder, text + ".dat");
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = connection;
		sqlCommand.Transaction = trans;
		sqlCommand.CommandText = databaseAdapter.GetScopedProcedureName("proc_ECM_ImportPackage");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = 0;
		SqlParameter sqlParameter = new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = partitionId;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.VarChar, 512);
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Type", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@IsPublished", SqlDbType.Bit);
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@LastModifiedTime", SqlDbType.DateTime);
		sqlCommand.Parameters.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@ContentSize", SqlDbType.Int);
		sqlCommand.Parameters.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@Content", SqlDbType.VarBinary);
		sqlCommand.Parameters.Add(sqlParameter7);
		using StreamReader streamReader = new StreamReader(path, Encoding.Unicode);
		while (!streamReader.EndOfStream)
		{
			string text2 = streamReader.ReadLine();
			char[] separator = new char[1] { '\t' };
			string[] array = text2.Split(separator, StringSplitOptions.None);
			string value = array[1];
			Guid guid = new Guid(array[2]);
			bool flag = array[3].Equals("1", StringComparison.Ordinal);
			DateTime dateTime = DateTime.Parse(array[4], CultureInfo.InvariantCulture);
			int num = int.Parse(array[5], CultureInfo.InvariantCulture);
			byte[] value2 = null;
			if (array.Length > 6 && !string.IsNullOrEmpty(array[6]))
			{
				value2 = ToByteArray(array[6]);
			}
			sqlParameter2.Value = value;
			sqlParameter3.Value = guid;
			sqlParameter4.Value = flag;
			sqlParameter5.Value = dateTime;
			sqlParameter6.Value = num;
			sqlParameter7.Value = value2;
			sqlCommand.ExecuteNonQuery();
		}
	}

	public static byte[] ToByteArray(string hexString)
	{
		int length = hexString.Length;
		byte[] array = new byte[length / 2];
		for (int i = 0; i < length; i = checked(i + 2))
		{
			array[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
		}
		return array;
	}

	internal static void Clear(TaxonomyDatabaseAdapter databaseAdapter, Guid partitionId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			using SqlConnection sqlConnection = databaseAdapter.CreateRawSqlConnection(TaxonomyDatabaseConnectionType.ReadCommitted);
			SqlTransaction sqlTransaction = null;
			try
			{
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				ClearPartitionData(databaseAdapter, sqlConnection, sqlTransaction, partitionId);
				sqlTransaction.Commit();
				sqlTransaction = null;
			}
			finally
			{
				if (sqlTransaction != null)
				{
					sqlTransaction.Rollback();
					sqlTransaction = null;
				}
			}
		});
	}

	private static void ClearPartitionData(TaxonomyDatabaseAdapter databaseAdapter, SqlConnection connection, SqlTransaction transaction, Guid partitionId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = connection;
		sqlCommand.Transaction = transaction;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = databaseAdapter.GetScopedProcedureName("proc_ECM_ClearPartitionData");
		sqlCommand.CommandTimeout = 0;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.ExecuteNonQuery();
	}

	private static void ValidatePath(string path)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			throw new ArgumentException(Resources.GetFormattedString("PathDoesNotExist", path));
		}
	}
}
