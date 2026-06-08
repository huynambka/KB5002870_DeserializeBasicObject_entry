using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.UrlMapping;

internal class UrlMappingDatabaseManager
{
	private readonly Guid ssaId;

	private readonly SearchServiceApplication ssa;

	internal UrlMappingDatabaseManager(Guid ssaId)
	{
		this.ssaId = ssaId;
	}

	internal UrlMappingDatabaseManager(SearchServiceApplication ssa)
	{
		this.ssa = ssa;
	}

	internal UrlMapping GetUrlMap(Tuple<Guid, SPUrlZone, string> key)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Guid tenantId = GetTenantId(key.Item1);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetUrlMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForGetSetting(sqlCommand, tenantId, key.Item2, key.Item3);
			using SqlDataReader sqlDataReader = GetSearchServiceApplication().SearchAdminDatabase.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				DateTime dateTime = sqlDataReader.GetDateTime(sqlDataReader.GetOrdinal(UrlMappingConstants.ParameterName_LastUpdated));
				long bytes = sqlDataReader.GetBytes(sqlDataReader.GetOrdinal(UrlMappingConstants.ParameterName_UrlMapping), 0L, null, 0, 0);
				byte[] array = new byte[bytes];
				long bytes2 = sqlDataReader.GetBytes(sqlDataReader.GetOrdinal(UrlMappingConstants.ParameterName_UrlMapping), 0L, array, 0, (int)bytes);
				if (bytes2 != bytes)
				{
					ULS.SendTraceTag(9028544u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "UrlMapping read from database expected to be {0} bytes, but was {1} bytes when actually read.", bytes, bytes2);
					return null;
				}
				UrlMapping urlMapping = new UrlMapping();
				urlMapping.LastUpdated = dateTime;
				urlMapping.UrlMappingBytes = array;
				return urlMapping;
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return null;
	}

	internal void UpdateUrlMap(Tuple<Guid, SPUrlZone, string> key, UrlMapping mapping)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (mapping == null)
		{
			return;
		}
		Guid tenantId = GetTenantId(key.Item1);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_AddUrlMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForUpdateSetting(sqlCommand, tenantId, key.Item2, key.Item3, mapping.UrlMappingBytes);
			GetSearchServiceApplication().SearchAdminDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal void SetCacheUpdateInProgress(Tuple<Guid, SPUrlZone, string> key)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Guid tenantId = GetTenantId(key.Item1);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_SetUrlMappingCacheUpdateInProgress");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForGetSetting(sqlCommand, tenantId, key.Item2, key.Item3);
			GetSearchServiceApplication().SearchAdminDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private SearchServiceApplication GetSearchServiceApplication()
	{
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			return ssa;
		}
		return SearchServiceApplication.GetApplication(ssaId);
	}

	private static void AddParametersForGetSetting(SqlCommand command, Guid tenantId, SPUrlZone zone, string urlHash)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		command.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		command.Parameters.Add("Zone", SqlDbType.Int).Value = (int)zone;
		command.Parameters.Add("SiteCollectionHash", SqlDbType.VarChar).Value = urlHash;
	}

	private static void AddParametersForUpdateSetting(SqlCommand command, Guid tenantId, SPUrlZone zone, string urlHash, byte[] urlMapping)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		command.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		command.Parameters.Add("Zone", SqlDbType.Int).Value = (int)zone;
		command.Parameters.Add("SiteCollectionHash", SqlDbType.VarChar).Value = urlHash;
		command.Parameters.Add(UrlMappingConstants.ParameterName_UrlMapping, SqlDbType.VarBinary).Value = urlMapping;
	}

	private static Guid GetTenantId(Guid tenant)
	{
		Guid result = SearchObjectOwner.DefaultTenantId;
		if (tenant != Guid.Empty)
		{
			result = tenant;
		}
		return result;
	}
}
