using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class Database
{
	private readonly ISqlSessionWrapper sqlSession;

	internal Database(ISqlSessionWrapper sqlSession)
	{
		this.sqlSession = sqlSession;
	}

	public IEnumerable<string> GetThumbprintsMissingCertificate()
	{
		List<string> list = new List<string>();
		using SqlCommand command = new SqlCommand("SELECT Thumbprint FROM MSSContentPushCertificates WHERE EncryptedCertificate IS NULL AND Thumbprint IS NOT NULL");
		using IDataReader dataReader = sqlSession.ExecuteReader(command);
		while (dataReader.Read())
		{
			list.Add(dataReader.GetString(0));
		}
		dataReader.Close();
		return list;
	}

	public void InsertCertificate(Guid tenantId, string thumbprint)
	{
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO MSSContentPushCertificates (TenantId, Thumbprint, PKPasswordId, EncryptionKeyId) VALUES (@TenantId, @Thumbprint, '', '')");
		sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
		sqlCommand.Parameters.AddWithValue("@Thumbprint", thumbprint);
		int num = sqlSession.ExecuteNonQuery(sqlCommand);
		if (num < 1)
		{
			throw new ArgumentException($"Could not insert thumbprint {thumbprint}, changed {num} rows", "thumbprint");
		}
	}

	public void UpdateCertificate(string thumbprint, byte[] cert, string passwordId, string encryptionKeyId)
	{
		using SqlCommand sqlCommand = new SqlCommand("UPDATE MSSContentPushCertificates SET EncryptedCertificate = @Certificate, PKPasswordId = @PasswordId, EncryptionKeyId = @EncryptionKeyId WHERE Thumbprint = @Thumbprint");
		sqlCommand.Parameters.AddWithValue("@Thumbprint", thumbprint);
		sqlCommand.Parameters.AddWithValue("@Certificate", cert);
		sqlCommand.Parameters.AddWithValue("@PasswordId", passwordId);
		sqlCommand.Parameters.AddWithValue("@EncryptionKeyId", encryptionKeyId);
		int num = sqlSession.ExecuteNonQuery(sqlCommand);
		if (num < 1)
		{
			throw new ArgumentException($"Did not find one (and only one) certificate for thumbprint {thumbprint}, found {num}", "thumbprint");
		}
	}

	public bool HasThumbprint(string thumbprint)
	{
		bool result = false;
		using SqlCommand sqlCommand = new SqlCommand("SELECT CAST(1 AS bit) FROM MSSContentPushCertificates WHERE Thumbprint = @Thumbprint");
		sqlCommand.Parameters.AddWithValue("@Thumbprint", thumbprint);
		using IDataReader dataReader = sqlSession.ExecuteReader(sqlCommand);
		while (dataReader.Read())
		{
			if (dataReader.GetBoolean(0))
			{
				result = true;
			}
		}
		dataReader.Close();
		return result;
	}

	public IEnumerable<DatabaseCertificate> GetCertificates()
	{
		List<DatabaseCertificate> list = new List<DatabaseCertificate>();
		using SqlCommand command = new SqlCommand("SELECT Thumbprint, EncryptedCertificate FROM MSSContentPushCertificates WHERE EncryptedCertificate IS NOT NULL AND Thumbprint IS NOT NULL");
		using IDataReader dataReader = sqlSession.ExecuteReader(command);
		while (dataReader.Read())
		{
			string thumbprint = dataReader.GetString(0);
			byte[] certificate = (byte[])dataReader[1];
			list.Add(new DatabaseCertificate(thumbprint, certificate));
		}
		dataReader.Close();
		return list;
	}

	public void CheckCertificateCreationLockForTenant(Guid tenant, DateTime oldestLegalTime)
	{
		using SqlCommand sqlCommand = new SqlCommand("SELECT TOP(1) Version, EncryptedCertificate, LastModified FROM MSSContentPushCertificates WHERE TenantId = @Tenant ORDER BY Version DESC");
		sqlCommand.Parameters.AddWithValue("@Tenant", tenant);
		using IDataReader dataReader = sqlSession.ExecuteReader(sqlCommand);
		byte[] array = null;
		DateTime dateTime = DateTime.MinValue;
		long num = 0L;
		if (dataReader.Read())
		{
			num = dataReader.GetInt64(0);
			if (!dataReader.IsDBNull(1))
			{
				array = (byte[])dataReader[1];
			}
			dateTime = dataReader.GetDateTime(2);
		}
		dataReader.Close();
		if (array == null && dateTime > oldestLegalTime)
		{
			throw new UnsynchedCertificateException($"Version {num} of certificate for tenant {tenant} is not synced yet and not timed out (changed {dateTime})");
		}
	}
}
