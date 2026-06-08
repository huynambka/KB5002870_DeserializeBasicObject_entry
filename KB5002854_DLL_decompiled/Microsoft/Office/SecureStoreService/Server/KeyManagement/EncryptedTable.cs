using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal class EncryptedTable
{
	private const int ReencryptPageSize = 10000;

	private string name;

	private string schemaName;

	private string secondaryName;

	private Dictionary<string, string> encryptedColumnDictionary = new Dictionary<string, string>(2);

	private SqlSession sqlSession;

	private string getPagedDataProcedureName = "proc_GetCredentialsPage";

	private SecureStoreServiceApplication secureStoreApplication;

	public string Name => name;

	public string SchemaName
	{
		get
		{
			return schemaName;
		}
		set
		{
			schemaName = value;
		}
	}

	public string SecondaryName => schemaName + "." + secondaryName;

	public SecureStoreServiceApplication Application
	{
		get
		{
			return secureStoreApplication;
		}
		set
		{
			secureStoreApplication = value;
		}
	}

	public SqlSession SqlSession
	{
		get
		{
			return sqlSession;
		}
		set
		{
			sqlSession = value;
		}
	}

	public string GetPagedDataProcedureName
	{
		get
		{
			return schemaName + "." + getPagedDataProcedureName;
		}
		set
		{
			getPagedDataProcedureName = value;
		}
	}

	public EncryptedTable(string name)
	{
		ArgumentValidator.Validate(name, "name");
		this.name = name;
		StringBuilder stringBuilder = new StringBuilder(name);
		stringBuilder.Append("_Secondary");
		secondaryName = stringBuilder.ToString();
	}

	public void AddEncryptedColumn(string encryptedColumn)
	{
		ArgumentValidator.Validate(encryptedColumn, "encryptedColumn");
		encryptedColumnDictionary.Add(encryptedColumn, encryptedColumn);
	}

	public virtual byte[] ReEncryptBlock(byte[] block, byte[] oldKey, byte[] newKey)
	{
		return block;
	}

	public void Reencryt(byte[] newSecureKey, byte[] oldSecureKey)
	{
		ArgumentValidator.Validate(newSecureKey, "newKey");
		ArgumentValidator.Validate(oldSecureKey, "oldKey");
		ULS.SendTraceTag(1701604912u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Reencryption started for table : {0}", Name);
		for (int i = 1; Reencrypt(i, 10000, newSecureKey, oldSecureKey); i += 10000)
		{
		}
		ULS.SendTraceTag(1701604913u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Reencryption done for table : {0}", Name);
	}

	private bool IsColumnEncrypted(string columnName)
	{
		return encryptedColumnDictionary.ContainsKey(columnName);
	}

	private bool Reencrypt(int startIndex, int pageSize, byte[] newSecureKey, byte[] oldSecureKey)
	{
		ULS.SendTraceTag(1701604914u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Reencrypting table : {0}, starting index : {1}, page size: {2}", Name, startIndex, pageSize);
		int num = 0;
		bool result = false;
		DataSet dataSet = new DataSet("EncryptedTable");
		StringBuilder stringBuilder = new StringBuilder("SELECT TOP 0 * FROM ");
		stringBuilder.Append(SecondaryName);
		if (SecondaryName.Contains("'"))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Invalid EncryptedTable name '{0}'", new object[1] { SecondaryName }));
		}
		DataTable dataTable = null;
		using (SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString()))
		{
			sqlCommand.CommandType = CommandType.Text;
			SqlSession.Fill(dataSet, SecondaryName, sqlCommand);
			dataTable = dataSet.Tables[SecondaryName];
			sqlCommand.CommandText = GetPagedDataProcedureName;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int);
			sqlCommand.Parameters.Add("@PageSize", SqlDbType.Int);
			sqlCommand.Parameters["@StartIndex"].Value = startIndex;
			sqlCommand.Parameters["@PageSize"].Value = pageSize;
			SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			try
			{
				while (sqlDataReader.Read())
				{
					DataRow dataRow = dataTable.NewRow();
					for (int i = 0; i < sqlDataReader.FieldCount; i++)
					{
						if (IsColumnEncrypted(dataTable.Columns[i].ColumnName))
						{
							try
							{
								dataRow[i] = ReEncryptBlock((byte[])sqlDataReader[i], oldSecureKey, newSecureKey);
							}
							catch (InvalidMasterKeyException)
							{
								dataRow[i] = sqlDataReader[i];
							}
						}
						else
						{
							dataRow[i] = sqlDataReader[i];
						}
					}
					dataTable.Rows.Add(dataRow);
					num++;
				}
			}
			finally
			{
				if (sqlDataReader != null && !sqlDataReader.IsClosed)
				{
					sqlDataReader.Close();
				}
			}
		}
		dataTable.AcceptChanges();
		SqlSession.ExecuteBulkCopy(dataTable, SecondaryName, null, setIdentityInsertOn: true);
		dataTable.Rows.Clear();
		dataTable.AcceptChanges();
		if (num == pageSize)
		{
			result = true;
		}
		ULS.SendTraceTag(1701604916u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Reencrypted table : {0}, starting index : {1}, page size: {2}", Name, startIndex, pageSize);
		return result;
	}
}
