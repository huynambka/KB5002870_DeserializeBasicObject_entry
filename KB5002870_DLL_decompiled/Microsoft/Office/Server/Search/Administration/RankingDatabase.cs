using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class RankingDatabase : IRankingDatabase
{
	private SearchServiceApplication searchApplication;

	private SqlSession sqlSession;

	private SqlSession Sql
	{
		get
		{
			if (sqlSession == null)
			{
				sqlSession = new SqlSession(searchApplication.SearchSettingsDatabaseConnectionString);
			}
			return sqlSession;
		}
	}

	internal RankingDatabase(SearchServiceApplication searchApplication)
	{
		this.searchApplication = searchApplication;
	}

	public List<RankingModel> GetRankingModels(Ranking manager, RankingFilter rankingFilter)
	{
		List<RankingModel> list = new List<RankingModel>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetRankingModelsOM");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPWebId;
		sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPFarmId;
		sqlCommand.Parameters.Add("@RankingModelFilter", SqlDbType.Int).Value = (int)rankingFilter;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		using (sqlDataReader)
		{
			while (sqlDataReader.Read())
			{
				RankingModel item = CreateRankingModelFromRow(manager, sqlDataReader);
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<IRankingModel> GetAllRankingModelsForCeres()
	{
		List<RankingModel> list = new List<RankingModel>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetRankingModels");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		using (sqlDataReader)
		{
			while (sqlDataReader.Read())
			{
				RankingModel item = CreateCeresRankingModelFromRow(sqlDataReader);
				list.Add(item);
			}
		}
		return (IEnumerable<IRankingModel>)list;
	}

	public void AddRankingModel(Ranking manager, RankingModel model, int maxRankingModelsPerTenant)
	{
		if (model.IsDefault)
		{
			throw new Exception("Can't create a default model. Please create a generic model and then make it default");
		}
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddRankingModelOM"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPWebId;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPFarmId;
			sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = model.ResultSourceId;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = model.ID;
			sqlCommand.Parameters.Add("@InternalModelId", SqlDbType.UniqueIdentifier).Value = model.InternalId;
			sqlCommand.Parameters.Add("@ModelXml", SqlDbType.NVarChar).Value = model.InternalModelXml;
			sqlCommand.Parameters.Add("@ModelName", SqlDbType.NVarChar).Value = model.Name;
			sqlCommand.Parameters.Add("@ModelDescription", SqlDbType.NVarChar).Value = model.Description;
			sqlCommand.Parameters.Add("@MaxRankingModelsPerTenant", SqlDbType.Int).Value = maxRankingModelsPerTenant;
			try
			{
				Sql.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				if (2627 == ex.Number)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DuplicateIdException_FormatMessage), new object[2]
					{
						StringResourceManager.GetString(LocStringId.RankingModel_Name),
						model.ID
					}));
				}
				throw;
			}
			int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
			switch (num)
			{
			case -1:
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_NumberOfRankingModelsExceeded_Message), new object[1] { maxRankingModelsPerTenant }));
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchResults_RankingModelCantCreate_Error), new object[1] { num.ToString() }));
			case 0:
				break;
			}
		}
		new Schema(searchApplication).ForceIndexConfigUpdateInternal();
	}

	public void RemoveRankingModel(Ranking manager, RankingModel model)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteRankingModelOM"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPWebId;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPFarmId;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = model.ID;
			sqlCommand.Parameters.Add("@InternalModelId", SqlDbType.UniqueIdentifier).Value = model.InternalId;
			Sql.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
			{
				throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.RankingModel_Name),
					model.ID
				}));
			}
		}
		new Schema(searchApplication).ForceIndexConfigUpdateInternal();
	}

	public void UpdateRankingModel(Ranking manager, RankingModel model)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateRankingModelOM"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPWebId;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPFarmId;
			sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = model.ResultSourceId;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = model.ID;
			sqlCommand.Parameters.Add("@InternalModelId", SqlDbType.UniqueIdentifier).Value = model.InternalId;
			sqlCommand.Parameters.Add("@ModelXml", SqlDbType.NVarChar).Value = model.InternalModelXml;
			sqlCommand.Parameters.Add("@ModelName", SqlDbType.NVarChar).Value = model.Name;
			sqlCommand.Parameters.Add("@ModelDescription", SqlDbType.NVarChar).Value = model.Description;
			Sql.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
			{
				throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.RankingModel_Name),
					model.ID
				}));
			}
		}
		new Schema(searchApplication).ForceIndexConfigUpdateInternal();
	}

	public void SetDefaultRankingModel(Ranking manager, RankingModel model)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetDefaultRankingModelOM"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPWebId;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = manager.Owner.SPFarmId;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = model.ID;
			sqlCommand.Parameters.Add("@InternalModelId", SqlDbType.UniqueIdentifier).Value = model.InternalId;
			Sql.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
			{
				throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.RankingModel_Name),
					model.ID
				}));
			}
		}
		new Schema(searchApplication).ForceIndexConfigUpdateInternal();
	}

	public Dictionary<string, RankingParameter> GetSchemaRankingParameters(RankParamCollection parent)
	{
		Dictionary<string, RankingParameter> dictionary = new Dictionary<string, RankingParameter>(StringComparer.InvariantCultureIgnoreCase);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSchemaRankingParameters");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				RankingParameter rankingParameter = new RankingParameter(parent, (string)sqlDataReader["ParamName"], (float)(double)sqlDataReader["fltValue"]);
				dictionary.Add(rankingParameter.Name, rankingParameter);
			}
			return dictionary;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	public void AddAuthorityPage(string urlNormalized, int crc, int level, Guid SPSiteSubscriptionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddAuthorityPage");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = urlNormalized;
		sqlCommand.Parameters.Add("@Hash", SqlDbType.Int).Value = crc;
		sqlCommand.Parameters.Add("@AuthorityLevel", SqlDbType.Int).Value = level;
		Sql.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 547)
		{
			throw new ArgumentException(Ranking.CreateDuplicateAuthorityPageExceptionMessage(urlNormalized));
		}
	}

	public void UpdateAuthorityPageUrl(string oldUrlNormalized, string newUrlNormalized, int newCrc, Guid SPSiteSubscriptionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateAuthorityPageUrl");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@OldUrl", SqlDbType.NVarChar).Value = oldUrlNormalized;
		sqlCommand.Parameters.Add("@NewUrl", SqlDbType.NVarChar).Value = newUrlNormalized;
		sqlCommand.Parameters.Add("@NewHash", SqlDbType.Int).Value = newCrc;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	public void DeleteDemotedSite(string url, Guid SPSiteSubscriptionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteDemotedSite");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = url;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	public List<string> GetQuerySuggestionCandidates(Guid sourceId, Guid SPSiteSubscriptionId, Guid SPSiteId, Guid SPWebId)
	{
		List<string> list = new List<string>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetQuerySuggestionCandidates");
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = SPWebId;
		sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				list.Add((string)sqlDataReader[0]);
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		return list;
	}

	public void DeleteAuthorityPage(string url, Guid SPSiteSubscriptionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteAuthorityPage");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = url;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	public void UpdateRankingParameter(string strParamName, float fParamValue)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetSchemaParameter");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ParamName", SqlDbType.NVarChar).Value = strParamName;
		sqlCommand.Parameters.Add("@IsString", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@strValue", SqlDbType.NVarChar).Value = string.Empty;
		sqlCommand.Parameters.Add("fltValue", SqlDbType.Float).Value = fParamValue;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	public List<AuthorityPage> GetAuthorityPages(AuthorityPageCollection authorityPages, Guid SPSiteSubscriptionId)
	{
		List<AuthorityPage> list = new List<AuthorityPage>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetAuthorityPages");
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				AuthorityPage item = CreateAuthorityPageFromRow(sqlDataReader, authorityPages);
				list.Add(item);
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		return list;
	}

	public void AddDemotedSite(string urlNormalized, int crc, Guid SPSiteSubscriptionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddDemotedSite");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = urlNormalized;
		sqlCommand.Parameters.Add("@Hash", SqlDbType.Int).Value = crc;
		Sql.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 547)
		{
			throw new ArgumentException(Ranking.CreateDuplicateDemotedSiteExceptionMessage(urlNormalized));
		}
	}

	public List<DemotedSite> GetDemotedSites(DemotedSiteCollection demotedSites, Guid SPSiteSubscriptionId)
	{
		List<DemotedSite> list = new List<DemotedSite>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetDemotedSites");
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = SPSiteSubscriptionId;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				DemotedSite item = CreateDemotedSiteFromRow(sqlDataReader, demotedSites);
				list.Add(item);
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		return list;
	}

	private AuthorityPage CreateAuthorityPageFromRow(SqlDataReader reader, AuthorityPageCollection authorityPages)
	{
		string urlString = (string)reader["DisplayURL"];
		float level = 0.01f * (float)(int)reader["AuthorityLevel"];
		return new AuthorityPage(authorityPages, urlString, level);
	}

	private DemotedSite CreateDemotedSiteFromRow(SqlDataReader reader, DemotedSiteCollection demotedSites)
	{
		string url = (string)reader["DisplayURL"];
		return new DemotedSite(url, demotedSites);
	}

	public void RemoveRelevanceSettingsForTenant(Guid tenantId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_RemoveRelevanceSettingsForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	private static RankingModel CreateRankingModelFromRow(Ranking ranking, SqlDataReader reader)
	{
		bool isInternal = false;
		if (ColumnExists("IsInternal", reader))
		{
			isInternal = (bool)reader["IsInternal"];
		}
		return new RankingModel(ranking, (Guid)reader["ModelId"], (Guid)reader["InternalModelId"], (bool)reader["IsDefault"], (bool)reader["IsBuiltIn"], (string)reader["ModelXml"], (DateTime)reader["LastModified"], (Guid)reader["SourceId"], (string)reader["ModelName"], (string)reader["ModelDescription"], isInternal);
	}

	private static bool ColumnExists(string columnName, IDataReader reader)
	{
		for (int i = 0; i < reader.FieldCount; i++)
		{
			if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static RankingModel CreateCeresRankingModelFromRow(SqlDataReader reader)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		return new RankingModel((Guid)reader["TenantId"], (Guid)reader["ModelId"], "RankingModel", (string)reader["ModelXml"], (bool)reader["IsDefault"]);
	}
}
