using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.ClickPredict;
using Microsoft.Office.Server.Search.ClickPredict.Features;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("EB8FF105-4AD8-4025-88BE-5FA671FF3387")]
internal class ResultBlockRankingModelUpdate
{
	private static readonly int MinHeadQueryTokenFreq = 3;

	private static readonly int MaxHeadQueryTypes = 3000;

	internal ResultBlockRankingModelUpdate()
	{
	}

	internal void Execute(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(1394531u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ResultBlockRankingModelUpdate: SearchApp {0}. Start.", searchApp.ApplicationName);
		BlockPredictor blockPredictor = null;
		try
		{
			blockPredictor = GetTenantModels(searchApp);
			GetHead(searchApp, MinHeadQueryTokenFreq, MaxHeadQueryTypes, blockPredictor);
			blockPredictor.PruneQueryIds();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394560u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResultBlockRanking model: error retrieving model from SQL" + Logs.ExceptionInfo(ex));
			return;
		}
		try
		{
			List<QueryLogPageImpressionBlock> list = ConstructFeatureVectorsFromLog(searchApp, blockPredictor.GetLastObservationTime(), DateTime.UtcNow);
			if (list != null && list.Count >= 0)
			{
				foreach (QueryLogPageImpressionBlock item in list)
				{
					blockPredictor.Update(item);
				}
				blockPredictor.WriteModels(searchApp);
			}
			else if (list == null)
			{
				blockPredictor.SetLastObservationTime(DateTime.UtcNow);
				blockPredictor.WriteModels(searchApp);
			}
			ULS.SendTraceTag(1394561u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ResultBlockRankingModelUpdate: SearchApp {0}. End.", searchApp.ApplicationName);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1394562u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResultBlockRankingModelUpdate: SearchApp {0}. ClickPredict model update failed: {1}.", searchApp.ApplicationName, Logs.ExceptionInfo(ex2));
		}
	}

	protected List<QueryLogPageImpressionBlock> ConstructFeatureVectorsFromLog(SearchServiceApplication searchApp, DateTime start, DateTime end)
	{
		List<QueryLogPageImpressionBlock> list = new List<QueryLogPageImpressionBlock>();
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			SqlSession sqlSession = item.Database.SqlSession;
			List<QueryLogPageImpressionBlock> list2 = ConstructFeatureVectorsFromLog(sqlSession, start, end, PageImpressionConstants.RelevantBlockId);
			if (list2 == null)
			{
				list = null;
				break;
			}
			list.AddRange(list2);
		}
		return list;
	}

	protected void GetHead(SearchServiceApplication searchApp, int minHeadQueryTokenFreq, int maxHeadQueryTypes, BlockPredictor bpm)
	{
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		new HashSet<int>();
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetHeadQueries");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@minHeadQueryTokenFreq", SqlDbType.Int).Value = minHeadQueryTokenFreq;
		sqlCommand.Parameters.Add("@maxHeadQueryTypes", SqlDbType.Int).Value = maxHeadQueryTypes;
		using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			int qHash = (int)sqlDataReader["QueryStringHash"];
			Guid tenantId = (Guid)sqlDataReader["TenantId"];
			try
			{
				bpm.AddQueryHashToHead(tenantId, qHash);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1394563u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Problem getting query head for model update in ResultBlockRankingModel: " + Logs.ExceptionInfo(ex));
				break;
			}
		}
	}

	protected List<QueryLogPageImpressionBlock> ConstructFeatureVectorsFromLog(SqlSession session, DateTime start, DateTime end, Guid blockId)
	{
		List<QueryLogPageImpressionBlock> list = new List<QueryLogPageImpressionBlock>();
		try
		{
			SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetBlockRankingFeatures");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@startTime", SqlDbType.DateTime).Value = start;
			sqlCommand.Parameters.Add("@endTime", SqlDbType.DateTime).Value = end;
			sqlCommand.Parameters.Add("@substrateBlockId", SqlDbType.UniqueIdentifier).Value = blockId;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				try
				{
					QueryLogPageImpressionBlock queryLogPageImpressionBlock = new QueryLogPageImpressionBlock();
					queryLogPageImpressionBlock.TimeStamp = (DateTime)sqlDataReader["searchTime"];
					queryLogPageImpressionBlock.Clicked = (bool)sqlDataReader["userAction"];
					queryLogPageImpressionBlock.TenantId = (Guid)sqlDataReader["tenantId"];
					queryLogPageImpressionBlock.BlockType = 0;
					queryLogPageImpressionBlock.BlockId = (Guid)sqlDataReader["blockId"];
					queryLogPageImpressionBlock.BlockPosition = (int)sqlDataReader["blockPosition"];
					queryLogPageImpressionBlock.TotalResultsCount = (long)sqlDataReader["totalResultsCount"];
					queryLogPageImpressionBlock.QueryConditionRuleType = (short)sqlDataReader["queryConditionRuleType"];
					queryLogPageImpressionBlock.ExternalNovelOrDupe = (QueryLogPageImpressionBlock.ExtNovelDupe)(byte)sqlDataReader["externalNovelOrDupe"];
					queryLogPageImpressionBlock.QueryHash = (int)sqlDataReader["queryHash"];
					list.Add(queryLogPageImpressionBlock);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1394564u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResultBlockRankingModel: failed to parse block features from proc_MSS_GetBlockRankingFeatures: " + Logs.ExceptionInfo(ex));
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1062340u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Problem getting click logs for model update in ResultBlockRankingModel: " + Logs.ExceptionInfo(ex2));
			list = null;
		}
		return list;
	}

	internal BlockPredictor ReadUpdatedTenantModels(SearchServiceApplication searchApp, BlockPredictor oldModels)
	{
		BlockPredictor result = oldModels;
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetBlockRankingModelTimeStamps");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using (SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				Guid tenantId = (Guid)sqlDataReader["TenantId"];
				DateTime latestModelTimeStampFromSql = (DateTime)sqlDataReader["UpdateTime"];
				if (oldModels == null || oldModels.InMemoryModelIsStale(tenantId, latestModelTimeStampFromSql))
				{
					result = GetTenantModels(searchApp);
					break;
				}
			}
		}
		return result;
	}

	internal BlockPredictor GetTenantModels(SearchServiceApplication searchApp)
	{
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		BlockPredictor blockPredictor = new BlockPredictor();
		SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetBlockRankingModels");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			Guid guid = (Guid)sqlDataReader["TenantId"];
			DateTime lastObservationTime = (DateTime)sqlDataReader["UpdateTime"];
			SqlBytes sqlBytes = sqlDataReader.GetSqlBytes(1);
			if (sqlBytes != null)
			{
				BlockClickPredictModel blockClickPredictModel = ReadClickPredictModelFromBinaryStream(sqlBytes);
				if (blockClickPredictModel != null)
				{
					blockClickPredictModel.LastObservationTime = lastObservationTime;
					blockPredictor.Add(guid, blockClickPredictModel);
				}
			}
			else
			{
				ULS.SendTraceTag(1394565u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Resetting block ranking model for tenant {0} in aplication '{1}' because model format was invalid", guid, ((SPPersistedObject)searchApp).Name);
				blockPredictor.Prior.WriteModel(searchApp, guid);
			}
		}
		return blockPredictor;
	}

	protected BlockClickPredictModel ReadClickPredictModelFromBinaryStream(SqlBytes modelBytes)
	{
		BlockClickPredictModel blockClickPredictModel = new BlockClickPredictModel();
		ProbitModel<QueryLogPageImpressionBlock> model = blockClickPredictModel.Model;
		BinaryReader binaryReader = new BinaryReader(modelBytes.Stream);
		int num = binaryReader.ReadInt32();
		if (num != model.Features.Length)
		{
			return null;
		}
		for (int i = 0; i < num; i++)
		{
			int featureID = binaryReader.ReadInt32();
			string text = binaryReader.ReadString();
			try
			{
				int num2 = QueryLogPageImpressionBlockFeatures.FeatureIDFromName(text);
				IFeature<QueryLogPageImpressionBlock> val = model.Features.Where((IFeature<QueryLogPageImpressionBlock> ftr) => ((IReadOnlyFeature)ftr).Id == featureID).FirstOrDefault();
				if (num2 != featureID || val == null)
				{
					throw new Exception("ClickPredict model reset due to unknown model feature in SQL: " + text);
				}
				((IReadOnlyFeature)val).ReadFromBinary(binaryReader);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1394566u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, Logs.ExceptionInfo(ex));
				return null;
			}
		}
		return blockClickPredictModel;
	}
}
