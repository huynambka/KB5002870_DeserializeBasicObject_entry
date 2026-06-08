using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

internal class QueryLanguageResourcesSettings : QuerySearchSettings, IQueryLanguageResources, IDisposable
{
	private const string _LogContext = "SS QueryLanguageResourcesSettings";

	public QueryLanguageResourcesSettings(ISearchServiceApplicationAccessor searchAccessor, Microsoft.Office.Server.Search.SearchSettings.DatabaseSession.IDbSession dbSession)
	{
		if (dbSession == null)
		{
			throw new ArgumentNullException("dbSession");
		}
		base.Initialize(dbSession, "SS QueryLanguageResourcesSettings");
	}

	public List<LanguageResourcePhrase> GetLanguagePhrases(RankingManager ranking, LanguageResourceType type, CultureInfo culture, RankingFilter rankingFilter)
	{
		SqlCommand sqlCommand = new SqlCommand((rankingFilter != RankingFilter.Administration) ? "dbo.proc_MSS_GetAllLanguagePhrases" : "dbo.proc_MSS_GetLanguagePhrases");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (rankingFilter == RankingFilter.Administration)
		{
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ranking.Owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ranking.Owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = ranking.Owner.SPWebId;
		}
		sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = type;
		sqlCommand.Parameters.Add("@Locale", SqlDbType.Int).Value = culture.LCID;
		IDataReader dataReader = base.DbSession.ExecuteReader(sqlCommand);
		List<LanguageResourcePhrase> list = new List<LanguageResourcePhrase>();
		using (dataReader)
		{
			while (dataReader.Read())
			{
				LanguageResourcePhrase languageResourcePhrase = CreateLanguageResourcePhraseFromRow(ranking, dataReader);
				if (languageResourcePhrase != null)
				{
					list.Add(languageResourcePhrase);
				}
			}
			return list;
		}
	}

	public List<int> GetLanguageResources(RankingManager ranking)
	{
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLanguageResources");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		IDataReader dataReader = base.DbSession.ExecuteReader(sqlCommand);
		List<int> list = new List<int>();
		using (dataReader)
		{
			while (dataReader.Read())
			{
				list.Add((int)dataReader["Locale"]);
			}
			return list;
		}
	}

	public void AddLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddLanguageResource");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Locale", SqlDbType.Int).Value = languageResourcePhrase.Culture.LCID;
		sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = languageResourcePhrase.Type;
		sqlCommand.Parameters.Add("@Phrase", SqlDbType.NVarChar).Value = languageResourcePhrase.Phrase;
		sqlCommand.Parameters.Add("@Mapping", SqlDbType.NVarChar).Value = languageResourcePhrase.Mapping;
		sqlCommand.Parameters.Add("@Author", SqlDbType.NVarChar).Value = languageResourcePhrase.Author;
		sqlCommand.Parameters.Add("@Created", SqlDbType.DateTime).Value = languageResourcePhrase.Created;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.TenantId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.SiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.WebId;
		sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.SourceId;
		try
		{
			base.DbSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			if (2627 == ex.Number)
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.LanguageResources_DuplicateError));
			}
			throw;
		}
	}

	public void RemoveLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteLanguageResource");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Locale", SqlDbType.Int).Value = languageResourcePhrase.Culture.LCID;
		sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = languageResourcePhrase.Type;
		sqlCommand.Parameters.Add("@Phrase", SqlDbType.NVarChar).Value = languageResourcePhrase.Phrase;
		sqlCommand.Parameters.Add("@Mapping", SqlDbType.NVarChar).Value = languageResourcePhrase.Mapping;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.TenantId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.SiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.WebId;
		sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = languageResourcePhrase.Key.SourceId;
		base.DbSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			throw new DeletedConcurrencyException(StringResourceManager.GetString(LocStringId.LanguageResources_NotFoundError));
		}
	}

	private static LanguageResourcePhrase CreateLanguageResourcePhraseFromRow(RankingManager ranking, IDataReader reader)
	{
		LanguageResourceType type = (LanguageResourceType)(short)reader["Type"];
		string mapping = null;
		if (reader["Mapping"] != DBNull.Value)
		{
			mapping = (string)reader["Mapping"];
		}
		return new LanguageResourcePhrase(ranking, type, (int)reader["Locale"], (string)reader["Phrase"], (Guid)reader["TenantId"], (Guid)reader["SiteId"], (Guid)reader["WebId"], (Guid)reader["sourceId"], mapping, (string)reader["Author"], (DateTime)reader["Created"]);
	}
}
