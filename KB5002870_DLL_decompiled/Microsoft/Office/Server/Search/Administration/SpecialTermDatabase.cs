using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SpecialTermDatabase
{
	private SearchServiceApplication searchApp;

	private SqlSession sqlSession;

	internal SpecialTermDatabase(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentException("searchApp is null");
		}
		this.searchApp = searchApp;
		sqlSession = new SqlSession(searchApp.SearchSettingsDatabaseConnectionString);
	}

	internal Keyword GetSpecialTerm(string term, string consumerGpId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSpecialTerm"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = term;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				if (sqlDataReader.Read())
				{
					return CreateSpecialTermFromRow(sqlDataReader);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684878966u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Special Term [{0}] not found in database.", term);
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.SpecialTerm_NotFound));
	}

	internal void AddSpecialTerm(ref Keyword term, string consumerGpId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddSpecialTerm");
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = term.Term;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = term.StartDate;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SpecialTermId ", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlSession.ExecuteNonQuery(sqlCommand);
			term.id = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1684878967u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Special Term added to the the database with ID {0}", term.id);
		}
		catch (SqlException ex)
		{
			bool flag = string.Compare(ex.Message, 0, "SPECIAL TERM ERROR", 0, "SPECIAL TERM ERROR".Length, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
			if (ex.Number == 2627 || flag)
			{
				throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), term.Term));
			}
			throw;
		}
	}

	internal Dictionary<string, Keyword> GetSpecialTermsInfo(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		Dictionary<string, Keyword> dictionary = new Dictionary<string, Keyword>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSpecialTerms"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddFilterParamsToCmd(sqlCommand, consumerGpId, view, filter, value);
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					Keyword keyword = CreateSpecialTermFromRow(sqlDataReader);
					dictionary.Add(keyword.Term, keyword);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684878968u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetched all special terms belonging to consumer gp {0} ", consumerGpId);
		return dictionary;
	}

	internal int GetSpecialTermsCount(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSpecialTermsCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		AddFilterParamsToCmd(sqlCommand, consumerGpId, view, filter, value);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
		ULS.SendTraceTag(1684878969u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Count of special terms belonging to consumer gp {0} is {1}", consumerGpId, num);
		return num;
	}

	internal void DropSpecialTerm(Keyword term)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteSpecialTerm");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = term.id;
		sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1684878970u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Special Term [{0}] deleted from database.", term.Term);
	}

	internal void SetSpecialTermInfo(Keyword term, string consumerGpId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateSpecialTerm");
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = term.id;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = term.Term;
			sqlCommand.Parameters.Add("@Definition", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInDescription).Value = term.Definition;
			sqlCommand.Parameters.Add("@Contact", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTitle).Value = term.Contact;
			sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = term.StartDate;
			sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = term.EndDate;
			sqlCommand.Parameters.Add("@ReviewDate", SqlDbType.DateTime).Value = term.ReviewDate;
			sqlSession.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(1684879152u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Special Term [{0}] updated.", term.Term);
		}
		catch (SqlException ex)
		{
			bool flag = string.Compare(ex.Message, 0, "SPECIAL TERM ERROR", 0, "SPECIAL TERM ERROR".Length, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
			if (ex.Number == 2627 || flag)
			{
				throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), term.Term));
			}
			throw;
		}
	}

	internal Dictionary<string, Keyword> GetSpecialTermsInfoForBestBet(BestBet parentBestBet)
	{
		Dictionary<string, Keyword> dictionary = new Dictionary<string, Keyword>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSpecialTermsForBestBet"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = parentBestBet.id;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					Keyword keyword = CreateSpecialTermFromRow(sqlDataReader);
					dictionary.Add(keyword.Term, keyword);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetched Special Terms for BestBets [{0}].", parentBestBet.id);
		return dictionary;
	}

	internal int GetSpecialTermsCountForBestBet(BestBet parentBestBet)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSpecialTermsCountForBestBet");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = parentBestBet.id;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
		string text = $"Number of special terms belonging to BestBet[{parentBestBet.Url.ToString()}] is {num}";
		ULS.SendTraceTag(1684879154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", text);
		return num;
	}

	internal BestBet GetBestBet(Uri url, string consumerGpId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetBestBet"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar, SpecialTermsCommon.MaxUrlSize).Value = url.ToString();
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				if (sqlDataReader.Read())
				{
					return CreateBestBetFromRow(sqlDataReader);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
			ULS.SendTraceTag(1684879155u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best Bet with url [<name>{0}</name>] not found.", url.ToString());
		}
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
	}

	internal BestBet GetBestBetForSpecialTerm(Uri url, Keyword parentSpecialTerm, string consumerGpId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetBestBetForSpecialTerm"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar, SpecialTermsCommon.MaxUrlSize).Value = url.ToString();
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				if (sqlDataReader.Read())
				{
					return CreateBestBetFromRow(sqlDataReader);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879156u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best Bet with url [<name>{0}</name>] not found.", url.ToString());
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
	}

	internal void AddBestBet(ref BestBet bestBet, Keyword specialTerm, int order, string consumerGpId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddBestBet");
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar, 50).Value = bestBet.title;
			sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = bestBet.url.ToString();
			sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value = bestBet.description;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = specialTerm.id;
			sqlCommand.Parameters.Add("@Order", SqlDbType.Int).Value = order;
			sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlSession.ExecuteNonQuery(sqlCommand);
			bestBet.id = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1684879157u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best bet [{0}] added to the database.", bestBet.id);
		}
		catch (SqlException ex)
		{
			bool flag = string.Compare(ex.Message, 0, "SPECIAL TERM ERROR", 0, "SPECIAL TERM ERROR".Length, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
			if (ex.Number == 2627 || flag)
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError));
			}
			throw;
		}
	}

	public void AddBestBetLink(BestBet bestBet, Keyword specialTerm, int order)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddBestBetLink");
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = specialTerm.id;
			sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = bestBet.id;
			sqlCommand.Parameters.Add("@Order", SqlDbType.Int).Value = order;
			sqlSession.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(1684879158u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best bet [{0}] linked to SpecialTerm[{1}] in the database.", bestBet.id, specialTerm.id);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2627)
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError));
			}
			throw;
		}
	}

	internal void RemoveBestBetLink(Keyword parentSpecialTerm, BestBet bestBet)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteBestBetLink");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
		sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = bestBet.id;
		sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1684879159u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Removed link between Best bet [{0}] and SpecialTerm[{1}] in the database.", bestBet.id, parentSpecialTerm.id);
	}

	internal Dictionary<Uri, BestBet> GetBestBetsInfoForSpecialTerm(Keyword st, ref ArrayList bestBetIDs)
	{
		Dictionary<Uri, BestBet> dictionary = new Dictionary<Uri, BestBet>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetBestBets"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = st.id;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				bestBetIDs.Clear();
				while (sqlDataReader.Read())
				{
					BestBet bestBet = CreateBestBetFromRow(sqlDataReader);
					AddToBestBetDictionary(dictionary, bestBet);
					bestBetIDs.Add(bestBet.id);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879160u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Featched all best bets for SpecialTerm[{0}] in the database.", st.id);
		return dictionary;
	}

	internal int GetBestBetsCountForSpecialTerm(Keyword st)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetBestBetsCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = st.id;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
		ULS.SendTraceTag(1684879161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Count of best bets belonging to SpecialTerm [{0}] are {1}.", st.id, num);
		return num;
	}

	internal ArrayList GetBestBetsOrderInfoForSpecialTerm(Keyword st)
	{
		ArrayList arrayList = new ArrayList();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetBestBetsOrder"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = st.id;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					arrayList.Add((int)sqlDataReader[1]);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetched best bets order for SpecialTerm[{0}] in the database.", st.id);
		return arrayList;
	}

	internal Dictionary<Uri, BestBet> GetBestBetsInfo(BestBetFilter filter, string value, string consumerGpId)
	{
		Dictionary<Uri, BestBet> dictionary = new Dictionary<Uri, BestBet>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetAllBestBets"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddBBFilterParamsToCmd(sqlCommand, filter, value, consumerGpId);
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					BestBet bestBet = CreateBestBetFromRow(sqlDataReader);
					AddToBestBetDictionary(dictionary, bestBet);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetched best bets belonging to ConsmerGroup [{0}].", consumerGpId);
		return dictionary;
	}

	internal int GetBestBetsCount(BestBetFilter filter, string value, string consumerGpId)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetAllBestBetsCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		AddBBFilterParamsToCmd(sqlCommand, filter, value, consumerGpId);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
		ULS.SendTraceTag(1684879203u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Count of best bets belonging to ConsumerGroup [{0}] are {1}.", consumerGpId, num);
		return num;
	}

	internal void SetBestBetInfo(BestBet bestBet, string consumerGpId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateBestBet"))
		{
			try
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = bestBet.id;
				sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar, 50).Value = bestBet.title;
				sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = bestBet.url.ToString();
				sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value = bestBet.description;
				sqlCommand.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				bool flag = string.Equals(ex.Message, "SPECIAL TERM ERROR", StringComparison.Ordinal);
				if (ex.Number == 2627 || flag)
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_DuplicateError));
				}
				throw;
			}
		}
		ULS.SendTraceTag(1684879204u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best Bet [{0}] updated.", bestBet.id);
	}

	internal void UpdateBestBetsOrder(Keyword parentSpecialTerm, ArrayList bestBetIds)
	{
		for (int i = 0; i < bestBetIds.Count; i++)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateBestBetOrder");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@BestBetId", SqlDbType.Int).Value = (int)bestBetIds[i];
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
			sqlCommand.Parameters.Add("@Order", SqlDbType.Int).Value = i + 1;
			sqlSession.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(1684879205u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Best Bet [{0}] order updated.", (int)bestBetIds[i]);
		}
	}

	internal Synonym GetSynonym(string term, Keyword parentSpecialTerm)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSynonym"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = term;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				if (sqlDataReader.Read())
				{
					return new Synonym((string)sqlDataReader[0], parentSpecialTerm);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879206u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Synonym [{0}] not found for special term [{1}].", term, parentSpecialTerm.Term);
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.Synonym_NotFound));
	}

	internal int GetSynonymsCountForSpecialTerm(Keyword parentSpecialTerm)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSynonymsCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
		ULS.SendTraceTag(1684879207u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Count of Synonyms belonging to SpecialTerm [{0}] are {1}.", parentSpecialTerm.id, num);
		return num;
	}

	internal void AddSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddSynonym");
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
			sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = syn.term;
			sqlSession.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(1684879208u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Synonym [{0}] added for SpecialTerm [{1}].", syn.Term, parentSpecialTerm.id);
		}
		catch (SqlException ex)
		{
			bool flag = string.Compare(ex.Message, 0, "SPECIAL TERM ERROR", 0, "SPECIAL TERM ERROR".Length, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
			if (ex.Number == 2627 || flag)
			{
				throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), syn.Term));
			}
			throw;
		}
	}

	internal void DropSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteSynonym");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
		sqlCommand.Parameters.Add("@Term", SqlDbType.NVarChar, SpecialTermsCommon.MaxCharactersInTerm).Value = syn.term;
		sqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1684879209u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Synonym [{0}] deleted for SpecialTerm [{1}].", syn.Term, parentSpecialTerm.id);
	}

	internal Dictionary<string, Synonym> GetSynonymsInfoSpecialTerm(Keyword parentSpecialTerm)
	{
		Dictionary<string, Synonym> dictionary = new Dictionary<string, Synonym>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSynonyms"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SpecialTermId", SqlDbType.Int).Value = parentSpecialTerm.id;
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					Synonym synonym = new Synonym((string)sqlDataReader[0], parentSpecialTerm);
					dictionary.Add(synonym.term, synonym);
					ULS.SendTraceTag(1684879210u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New Synonym [{0}] created", synonym.Term);
				}
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ULS.SendTraceTag(1684879211u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetched synonyms for SpecialTerm [{0}].", parentSpecialTerm.id);
		return dictionary;
	}

	private static void AddToBestBetDictionary(Dictionary<Uri, BestBet> bestBets, BestBet bestBet)
	{
		try
		{
			bestBets.Add(bestBet.Url, bestBet);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1684879212u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Bestbet Database has duplicate URL, that differ only by fragment. Ignoring all but the first one. The duplicate is: <name>{0}</name>", bestBet.Url);
		}
	}

	private void AddFilterParamsToCmd(SqlCommand sqlCmd, string consumerGpId, KeywordView view, KeywordFilter filter, string value)
	{
		if (value != null)
		{
			switch (filter)
			{
			case KeywordFilter.Keyword:
			case KeywordFilter.Synonyms:
				DataVerification.ThrowIfInvalidString(value, "Keyword", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTerm);
				value = '%' + value + '%';
				break;
			case KeywordFilter.BestBetTitle:
				DataVerification.ThrowIfInvalidString(value, "Title", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTitle);
				value = '%' + value + '%';
				break;
			case KeywordFilter.BestBetUrl:
				DataVerification.ThrowIfInvalidString(value, "Url", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxUrlSize);
				value = '%' + HttpUtility.UrlDecode(value) + '%';
				break;
			}
		}
		sqlCmd.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
		SqlParameter sqlParameter = sqlCmd.Parameters.Add("@View", SqlDbType.Int);
		sqlParameter.Value = (int)view;
		SqlParameter sqlParameter2 = sqlCmd.Parameters.Add("@Filter", SqlDbType.Int);
		sqlParameter2.Value = (int)filter;
		SqlParameter sqlParameter3 = sqlCmd.Parameters.Add("@Value", SqlDbType.NVarChar, SpecialTermsCommon.MaxUrlSize);
		sqlParameter3.Value = value;
	}

	private void AddBBFilterParamsToCmd(SqlCommand sqlCmd, BestBetFilter filter, string value, string consumerGpId)
	{
		if (value != null && filter != BestBetFilter.None)
		{
			DataVerification.ThrowIfInvalidString(value, "Url", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxUrlSize);
			value = '%' + value + '%';
		}
		sqlCmd.Parameters.Add("@ConsumerGpId", SqlDbType.NVarChar, SpecialTermsCommon.MaxConsumerGpIdSize).Value = consumerGpId;
		SqlParameter sqlParameter = sqlCmd.Parameters.Add("@Filter", SqlDbType.Int);
		sqlParameter.Value = (int)filter;
		SqlParameter sqlParameter2 = sqlCmd.Parameters.Add("@Value", SqlDbType.NVarChar, SpecialTermsCommon.MaxUrlSize);
		sqlParameter2.Value = value;
	}

	private Keyword CreateSpecialTermFromRow(SqlDataReader reader)
	{
		string term = (string)reader[1];
		Keyword keyword = new Keyword(term, (DateTime)reader[4], null);
		if (!reader.IsDBNull(2))
		{
			keyword.definition = (string)reader[2];
		}
		if (!reader.IsDBNull(3))
		{
			keyword.contact = (string)reader[3];
		}
		if (!reader.IsDBNull(5))
		{
			keyword.EndDate = (DateTime)reader[5];
		}
		if (!reader.IsDBNull(6))
		{
			keyword.ReviewDate = (DateTime)reader[6];
		}
		keyword.id = (int)reader[0];
		ULS.SendTraceTag(1684879213u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New Special Term [{0}] created", keyword.id);
		return keyword;
	}

	private BestBet CreateBestBetFromRow(SqlDataReader reader)
	{
		Uri url = new Uri((string)reader[2]);
		BestBet bestBet = new BestBet(reader.IsDBNull(1) ? null : ((string)reader[1]), reader.IsDBNull(3) ? null : ((string)reader[3]), url, null, null);
		bestBet.id = (int)reader[0];
		ULS.SendTraceTag(1684879214u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New BestBet [{0}] created", bestBet.id);
		return bestBet;
	}
}
