using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchSchemaDatabase : ISearchSchemaDatabase
{
	private readonly IDbSession sqlSession;

	internal SearchSchemaDatabase(IDbSession sqlSession)
	{
		this.sqlSession = sqlSession;
	}

	private bool TableExists()
	{
		return sqlSession.HasTable("MSSSchemaConfiguration");
	}

	public void SetSchema(byte[] compressedSchema, DateTime lastModifiedTime, int maxVersionsToKeep)
	{
		InsertNewVersion(Guid.Empty, lastModifiedTime, compressedSchema);
		DeleteOldVersions(Guid.Empty, maxVersionsToKeep);
	}

	public DateTime GetLastModifiedTime()
	{
		using SqlCommand command = new SqlCommand("SELECT MAX(LastModified) AS LastModified FROM MSSSchemaConfiguration");
		using (IDataReader dataReader = sqlSession.ExecuteReader(command))
		{
			if (dataReader.Read() && !dataReader.IsDBNull(0))
			{
				return dataReader.GetDateTime(0);
			}
		}
		return DateTime.MinValue;
	}

	private void InsertNewVersion(Guid schemaId, DateTime lastModifiedTime, byte[] compressedSchema)
	{
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO MSSSchemaConfiguration (SchemaId, FormatVersion, CompressedSchema, LastModified)\r\n                                          VALUES (@SchemaId, @FormatVersion, @CompressedSchema, @LastModified)");
		sqlCommand.Parameters.AddWithValue("@SchemaId", schemaId);
		sqlCommand.Parameters.AddWithValue("@FormatVersion", 1);
		sqlCommand.Parameters.AddWithValue("@CompressedSchema", compressedSchema);
		sqlCommand.Parameters.AddWithValue("@LastModified", lastModifiedTime);
		int num = sqlSession.ExecuteNonQuery(sqlCommand);
		if (num != 1)
		{
			ULS.SendTraceTag(5298014u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Inserted {0} rows (expected 1) to the schema configuration for schema {1}", num, schemaId);
		}
	}

	private void DeleteOldVersions(Guid schemaId, int maxVersionsToKeep)
	{
		string cmdText = "DELETE FROM MSSSchemaConfiguration WHERE SchemaId = @SchemaId AND [Version] NOT IN (SELECT TOP " + maxVersionsToKeep + " [Version] FROM MSSSchemaConfiguration WHERE SchemaId = @SchemaId ORDER BY Version DESC)";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.AddWithValue("@SchemaId", schemaId);
		int num = sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(5298015u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleted old {0} rows from the schema configuration for schema {1}", num, schemaId);
	}
}
