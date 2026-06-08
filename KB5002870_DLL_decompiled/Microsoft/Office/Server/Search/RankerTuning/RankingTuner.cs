using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal sealed class RankingTuner
{
	private SearchServiceApplication parent;

	private SearchObjectOwner owner;

	private SqlSession sqlSession;

	private static int cacheSize = 100;

	private static long cacheLifetime = 7200000L;

	private static Cache<string, Dictionary<string, ManagedPropertyInfo>> managedPropertyCache = new Cache<string, Dictionary<string, ManagedPropertyInfo>>(cacheSize, cacheLifetime);

	private static Cache<string, Dictionary<string, int>> friendlyNameToPidMapCache = new Cache<string, Dictionary<string, int>>(cacheSize, cacheLifetime);

	private static Cache<string, Dictionary<int, string>> pidToFriendlyNameMapCache = new Cache<string, Dictionary<int, string>>(cacheSize, cacheLifetime);

	private string AllManagedPropertiesKey => string.Concat(owner.SPSiteSubscriptionId, "@", owner.SPSiteId);

	internal SqlSession SettingsDBSqlSession
	{
		get
		{
			if (sqlSession == null)
			{
				sqlSession = new SqlSession(parent.SearchSettingsDatabaseConnectionString);
			}
			return sqlSession;
		}
	}

	private void Initialize(SearchServiceApplication searchApplication, SearchObjectOwner searchObjectOwner)
	{
		ULS.SendTraceTag(9265345u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "Initialize");
		SearchObjectAccessChecker.CheckParentFarmRights(searchApplication, searchObjectOwner.Level, SearchObjectRight.Manage, throwException: true);
		parent = searchApplication;
		owner = searchObjectOwner;
		ULS.SendTraceTag(9265346u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "Initialize");
	}

	private RankingModel GetRankingModel(Guid ModelId)
	{
		ULS.SendTraceTag(9265347u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetRankingModel");
		List<RankingModel> allRankingModels = GetAllRankingModels(includeDrafts: true);
		RankingModel rankingModel = allRankingModels.Find((RankingModel x) => x.ID == ModelId);
		if (rankingModel == null)
		{
			ULS.SendTraceTag(9265348u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends. No ranking model found for [Guid={1}, key={2}]", "GetRankingModel", ModelId, string.Concat(((SPPersistedObject)parent).Id, "@", owner.SPSiteSubscriptionId, "@", owner.SPSiteId));
			return null;
		}
		rankingModel.rankingManager = new Ranking(parent, owner);
		ULS.SendTraceTag(9265349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetRankingModel");
		return rankingModel;
	}

	private void CopyTRMProperties(Guid sourceModel, Guid targetModel, Guid lastSavedModelId, string targetModelName)
	{
		ULS.SendTraceTag(9265350u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "CopyTRMProperties");
		TunableRankingModel tunableModelDetails = GetTunableModelDetails(sourceModel);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < tunableModelDetails.StaticFeaturesToTune.Length; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder.Append(tunableModelDetails.StaticFeaturesToTune[i]);
		}
		for (int j = 0; j < tunableModelDetails.DynamicFeaturesToTune.Length; j++)
		{
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder2.Append(tunableModelDetails.DynamicFeaturesToTune[j]);
		}
		SetTunableModelDetails(new TunableRankingModel(targetModel, targetModelName, IsBuiltIn: false, tunableModelDetails.IsBuiltIn ? sourceModel : tunableModelDetails.BaseModelId, DateTime.UtcNow, lastSavedModelId, tunableModelDetails.SourceId, stringBuilder.ToString(), stringBuilder2.ToString(), -1));
		ULS.SendTraceTag(9265351u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "CopyTRMProperties");
	}

	private string GetDescriptionForTRM(string currentDesciption)
	{
		if (!string.IsNullOrEmpty(currentDesciption))
		{
			return "Created through the tuning tool";
		}
		return $"Created through the tuning tool: Original desciption={currentDesciption}";
	}

	private Dictionary<string, ManagedPropertyInfo> GetAllManagedProperties()
	{
		ULS.SendTraceTag(9265352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetAllManagedProperties");
		CacheEntry<string, Dictionary<string, ManagedPropertyInfo>> cacheEntry = managedPropertyCache.Get(AllManagedPropertiesKey, DateTime.Now.Ticks / 10000);
		if (cacheEntry != null)
		{
			ULS.SendTraceTag(9265353u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit cached entry.", "GetAllManagedProperties");
			return cacheEntry.Value;
		}
		ULS.SendTraceTag(9265354u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} no entry cached", "GetAllManagedProperties");
		SchemaManager schemaManager = new SchemaManager(parent, new SearchObjectAccessChecker(), owner);
		Dictionary<string, ManagedPropertyInfo> dictionary = new Dictionary<string, ManagedPropertyInfo>();
		foreach (ManagedPropertyInfo item in schemaManager.GetManagedPropertiesInternal())
		{
			dictionary.Add(item.Name, item);
		}
		ULS.SendTraceTag(9265355u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} retrieved all ManagedProperty and will cache in the entry. Count={1}", "GetAllManagedProperties", dictionary.Count);
		managedPropertyCache.Update(AllManagedPropertiesKey, dictionary, DateTime.Now.Ticks / 10000);
		ULS.SendTraceTag(9265356u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetAllManagedProperties");
		return dictionary;
	}

	private SqlCommand SProcCommandWithOwnerParameters(string sprocName)
	{
		SqlCommand sqlCommand = new SqlCommand(sprocName);
		ULS.SendTraceTag(9265357u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "SProcCommandWithOwnerParameters");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = owner.SPWebId;
		sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = owner.SPFarmId;
		ULS.SendTraceTag(9265358u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends, sprocName={1}, sqlCommand={2}", "SProcCommandWithOwnerParameters", sprocName, sqlCommand.CommandText);
		return sqlCommand;
	}

	private List<ManagedPropertyInfo> ApplyContextBasedShortlisting(List<ManagedPropertyInfo> allTextManagedProperties)
	{
		ULS.SendTraceTag(9265359u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "ApplyContextBasedShortlisting");
		int count = allTextManagedProperties.Count;
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		Dictionary<string, List<int>> dictionary2 = new Dictionary<string, List<int>>();
		int num = 0;
		foreach (ManagedPropertyInfo allTextManagedProperty in allTextManagedProperties)
		{
			if (allTextManagedProperty.Pid != 0 && allTextManagedProperty.Context != 0)
			{
				string key = (string.IsNullOrEmpty(allTextManagedProperty.FullTextIndex) ? "DefaultIdx" : allTextManagedProperty.FullTextIndex);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, new List<int>());
					dictionary2.Add(key, new List<int>());
				}
				dictionary[key].Add(allTextManagedProperty.Context);
				dictionary2[key].Add(allTextManagedProperty.Pid);
				num++;
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<string, List<int>> item in dictionary)
		{
			HashSet<int> hashSet2 = new HashSet<int>();
			count = item.Value.Count;
			int[] array = item.Value.ToArray();
			int[] array2 = dictionary2[item.Key].ToArray();
			Array.Sort(array2, array);
			for (num = 0; num < count; num++)
			{
				if (!hashSet2.Contains(array[num]))
				{
					hashSet2.Add(array[num]);
					hashSet.Add(array2[num]);
				}
			}
		}
		List<ManagedPropertyInfo> list = new List<ManagedPropertyInfo>();
		foreach (ManagedPropertyInfo allTextManagedProperty2 in allTextManagedProperties)
		{
			if (allTextManagedProperty2.Pid != 0 && hashSet.Contains(allTextManagedProperty2.Pid))
			{
				list.Add(allTextManagedProperty2);
			}
		}
		ULS.SendTraceTag(9265360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "ApplyContextBasedShortlisting");
		return list;
	}

	internal RankingTuner(SearchServiceApplication searchApplication, SearchObjectOwner searchObjectOwner)
	{
		ULS.SendTraceTag(9265361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit constructor.", "RankingTuner");
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		if (searchObjectOwner == null)
		{
			throw new ArgumentNullException("searchObjectOwner");
		}
		Initialize(searchApplication, searchObjectOwner);
	}

	internal List<RankingModel> GetAllRankingModels(bool includeDrafts)
	{
		ULS.SendTraceTag(9265362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetAllRankingModels");
		List<RankingModel> list = new List<RankingModel>();
		Ranking ranking = new Ranking(parent, RankingFilter.Administration, owner);
		if (!includeDrafts)
		{
			ULS.SendTraceTag(9265363u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends, includeDrafts={1}", "GetAllRankingModels", includeDrafts);
			return ranking.GetRankingModels();
		}
		using (SqlCommand command = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetAllRankingModelsForOwner"))
		{
			SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(command);
			try
			{
				while (sqlDataReader.Read())
				{
					RankingModel rankingModel = new RankingModel(ranking, (Guid)sqlDataReader["ModelId"], (Guid)sqlDataReader["InternalModelId"], (bool)sqlDataReader["IsDefault"], (bool)sqlDataReader["IsBuiltIn"], (string)sqlDataReader["ModelXml"], (DateTime)sqlDataReader["LastModified"], (Guid)sqlDataReader["SourceId"], (string)sqlDataReader["ModelName"], (string)sqlDataReader["ModelDescription"]);
					rankingModel.rankingManager = ranking;
					list.Add(rankingModel);
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		ULS.SendTraceTag(9265364u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetAllRankingModels");
		return list;
	}

	internal TunableRankingModel GetTunableModelDetails(Guid modelId)
	{
		ULS.SendTraceTag(9265365u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetTunableModelDetails");
		TunableRankingModel result = null;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetTuningModelDetails"))
		{
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
			try
			{
				while (sqlDataReader.Read())
				{
					Guid baseModelId = Guid.Empty;
					if (sqlDataReader["BaseModelId"].GetType() != Type.GetType("System.DBNull"))
					{
						baseModelId = (Guid)sqlDataReader["BaseModelId"];
					}
					string name = (string)sqlDataReader["ModelName"];
					bool isBuiltIn = (bool)sqlDataReader["IsBuiltIn"];
					DateTime lastModified = (DateTime)sqlDataReader["LastModified"];
					Guid lastSavedModelId = Guid.Empty;
					if (sqlDataReader["LastSavedModelId"].GetType() != Type.GetType("System.DBNull"))
					{
						lastSavedModelId = (Guid)sqlDataReader["LastSavedModelId"];
					}
					Guid sourceId = (Guid)sqlDataReader["SourceId"];
					string selectedStaticFeatures = (string)sqlDataReader["StaticFeaturesToTune"];
					string selectedStreams = (string)sqlDataReader["DynamicFeaturesToTune"];
					int sessionId = -1;
					if (sqlDataReader["SessionId"].GetType() != Type.GetType("System.DBNull"))
					{
						sessionId = (int)sqlDataReader["SessionId"];
					}
					result = new TunableRankingModel(modelId, name, isBuiltIn, baseModelId, lastModified, lastSavedModelId, sourceId, selectedStaticFeatures, selectedStreams, sessionId);
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		ULS.SendTraceTag(9265366u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetTunableModelDetails");
		return result;
	}

	internal int SetTunableModelDetails(TunableRankingModel trm)
	{
		ULS.SendTraceTag(9265367u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "SetTunableModelDetails");
		Guid id = trm.Id;
		string name = trm.Name;
		Guid baseModelId = trm.BaseModelId;
		Guid lastSavedModelId = trm.LastSavedModelId;
		Guid sourceId = trm.SourceId;
		string[] staticFeaturesToTune = trm.StaticFeaturesToTune;
		string[] dynamicFeaturesToTune = trm.DynamicFeaturesToTune;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < staticFeaturesToTune.Length; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder.Append(staticFeaturesToTune[i]);
		}
		for (int j = 0; j < dynamicFeaturesToTune.Length; j++)
		{
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder2.Append(dynamicFeaturesToTune[j]);
		}
		int result = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SetTuningModelDetails"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = id;
			sqlCommand.Parameters.Add("@ModelName", SqlDbType.NVarChar).Value = name;
			sqlCommand.Parameters.Add("@BaseModelId", SqlDbType.UniqueIdentifier).Value = baseModelId;
			sqlCommand.Parameters.Add("@LastSavedModelId", SqlDbType.UniqueIdentifier).Value = lastSavedModelId;
			sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
			sqlCommand.Parameters.Add("@StaticFeaturesToTune", SqlDbType.NVarChar).Value = stringBuilder.ToString();
			sqlCommand.Parameters.Add("@DynamicFeaturesToTune", SqlDbType.NVarChar).Value = stringBuilder2.ToString();
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265368u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "SetTunableModelDetails");
		return result;
	}

	internal bool IsManuallyTunableModel(Guid rankingModelId)
	{
		ULS.SendTraceTag(9265369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "IsManuallyTunableModel");
		Ranking ranking = new Ranking(parent, owner);
		RankingModelParser rankingModelParser = new RankingModelParser(ranking.RankingModels[rankingModelId].RankingModelXML, FriendlyNameToPidMap(), restrictToLinear: true);
		if (rankingModelParser == null)
		{
			return false;
		}
		ULS.SendTraceTag(9265370u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "IsManuallyTunableModel");
		return rankingModelParser.HasManuallyTunableModel;
	}

	internal int CopyModelForTuning(Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		ULS.SendTraceTag(9265371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "CopyModelForTuning");
		Ranking ranking = new Ranking(parent, RankingFilter.Query, owner);
		RankingModel rankingModel = ranking.GetRankingModels().Find((RankingModel x) => x.ID == baseModelId);
		if (rankingModel == null)
		{
			throw new InvalidOperationException();
		}
		string descriptionForTRM = GetDescriptionForTRM(rankingModel.Description);
		foreach (RankingModel allRankingModel in GetAllRankingModels(includeDrafts: true))
		{
			if (string.Compare(allRankingModel.Name, newModelName, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return -2;
			}
		}
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, FriendlyNameToPidMap(), restrictToLinear);
		if (restrictToLinear && !rankingModelParser.HasManuallyTunableModel)
		{
			return -3;
		}
		string internalModelXML = rankingModelParser.NewTunableModelFromRanker(newModelId);
		string rankingModelXml = RankingModelParser.UpdateRankingModelNameAndDescription(internalModelXML, newModelName, descriptionForTRM);
		Ranking ranking2 = new Ranking(parent, owner);
		ranking2.RankingModels.CreateFromXML(rankingModelXml);
		if (!rankingModel.IsBuiltIn)
		{
			CopyTRMProperties(rankingModel.ID, newModelId, Guid.Empty, newModelName);
		}
		int num = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SetTuningModelCopy"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = rankingModel.ID;
			sqlCommand.Parameters.Add("@NewModelId", SqlDbType.UniqueIdentifier).Value = newModelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			num = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		if (num == 0)
		{
			CreateDraftModelForTuning(newModelId, newDraftModelId, restrictToLinear);
		}
		ULS.SendTraceTag(9265372u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "CopyModelForTuning");
		return num;
	}

	internal int SaveTuningModel(Guid modelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		ULS.SendTraceTag(9265373u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "SaveTuningModel");
		RankingModel rankingModel = GetRankingModel(draftModelId);
		RankingModel rankingModel2 = GetRankingModel(modelId);
		if (rankingModel == null || rankingModel2 == null)
		{
			ULS.SendTraceTag(9265374u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends, prototypeDraftRankingModel={1}, prototypeRankingModel={2}", "SaveTuningModel", rankingModel, rankingModel2);
			return -1;
		}
		int num = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SaveTuningModel"))
		{
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			sqlCommand.Parameters.Add("@DraftModelId", SqlDbType.UniqueIdentifier).Value = draftModelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		}
		if (num != 0)
		{
			return -1;
		}
		new Ranking(parent, owner);
		string descriptionForTRM = GetDescriptionForTRM(rankingModel2.Description);
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, FriendlyNameToPidMap(), restrictToLinear);
		string internalModelXML = rankingModelParser.NewTunableModelFromRanker(modelId);
		rankingModel2.RankingModelXML = RankingModelParser.UpdateRankingModelNameAndDescription(internalModelXML, modelName, descriptionForTRM);
		rankingModel2.Name = modelName;
		rankingModel2.Description = descriptionForTRM;
		rankingModel2.Update();
		CopyTRMProperties(draftModelId, modelId, modelId, modelName);
		ULS.SendTraceTag(9265375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "SaveTuningModel");
		return DeleteDraftTuningModel(draftModelId);
	}

	internal int CreateDraftModelForTuning(Guid modelId, Guid newDraftModelId, bool restrictToLinear)
	{
		ULS.SendTraceTag(9265376u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "CreateDraftModelForTuning");
		RankingModel rankingModel = GetRankingModel(modelId);
		if (rankingModel == null)
		{
			return -1;
		}
		string name = rankingModel.Name;
		string descriptionForTRM = GetDescriptionForTRM(rankingModel.Description);
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, FriendlyNameToPidMap(), restrictToLinear);
		if (restrictToLinear && !rankingModelParser.HasManuallyTunableModel)
		{
			return -3;
		}
		string internalModelXML = rankingModelParser.NewTunableModelFromRanker(newDraftModelId);
		string rankingModelXml = RankingModelParser.UpdateRankingModelNameAndDescription(internalModelXML, name, descriptionForTRM);
		Ranking ranking = new Ranking(parent, owner);
		ranking.RankingModels.CreateFromXML(rankingModelXml);
		CopyTRMProperties(modelId, newDraftModelId, modelId, name);
		int result = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SetDraftTuningModel"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			sqlCommand.Parameters.Add("@DraftModelId", SqlDbType.UniqueIdentifier).Value = newDraftModelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265377u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "CreateDraftModelForTuning");
		return result;
	}

	internal int BeginTuningSession(Guid draftModelId)
	{
		ULS.SendTraceTag(9265378u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "BeginTuningSession");
		int result = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_BeginTuningSession"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@DraftModelId", SqlDbType.UniqueIdentifier).Value = draftModelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265379u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "BeginTuningSession");
		return result;
	}

	internal bool VerifyTuningSession(Guid draftModelId, int sessionId)
	{
		ULS.SendTraceTag(9265408u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "VerifyTuningSession");
		bool result = false;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_VerifyTuningSession"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@DraftModelId", SqlDbType.UniqueIdentifier).Value = draftModelId;
			sqlCommand.Parameters.Add("@SessionId", SqlDbType.Int).Value = sessionId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value == 0;
		}
		ULS.SendTraceTag(9265409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "VerifyTuningSession");
		return result;
	}

	internal int DeleteDraftTuningModel(Guid draftModelId)
	{
		ULS.SendTraceTag(9265410u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "DeleteDraftTuningModel");
		int result = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_CleanupDraftTuningModelInfo"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = draftModelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "DeleteDraftTuningModel");
		return result;
	}

	internal int DeleteTuningModel(Guid modelId)
	{
		ULS.SendTraceTag(9265412u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "DeleteTuningModel");
		RankingModel rankingModel = GetRankingModel(modelId);
		if (rankingModel == null)
		{
			return -1;
		}
		TunableRankingModel tunableModelDetails = GetTunableModelDetails(modelId);
		if (tunableModelDetails.IsBuiltIn)
		{
			return -1;
		}
		List<RankingModel> list = new List<RankingModel>();
		list.Add(rankingModel);
		List<RankingModel> list2 = list;
		Ranking ranking = new Ranking(parent, owner);
		foreach (RankingModel rankingModel2 in ranking.RankingModels)
		{
			if (!rankingModel2.IsBuiltIn && !(rankingModel2.ID == modelId))
			{
				TunableRankingModel tunableModelDetails2 = GetTunableModelDetails(rankingModel2.ID);
				if (tunableModelDetails2 != null && tunableModelDetails2.LastSavedModelId == modelId)
				{
					list2.Add(rankingModel2);
				}
			}
		}
		int num = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_DeleteTuningModel"))
		{
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			num = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		if (num == 0)
		{
			foreach (RankingModel item in list2)
			{
				ranking.Database.RemoveRankingModel(ranking, item);
			}
		}
		ULS.SendTraceTag(9265413u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "DeleteTuningModel");
		return num;
	}

	internal List<QuerySet> GetAllQuerySets(Guid rankingModelId)
	{
		ULS.SendTraceTag(9265414u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetAllQuerySets");
		List<QuerySet> list = new List<QuerySet>();
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetAllTuningQuerySets");
		sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = rankingModelId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				int querySetId = (int)sqlDataReader["Id"];
				string sqlText = (string)sqlDataReader["Name"];
				list.Add(new QuerySet(querySetId, RankerTuningUtils.UnEscapeStringFromSql(sqlText), rankingModelId));
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265415u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetAllQuerySets");
		return list;
	}

	internal int CreateOrUpdateQuerySet(int Id, string Name, Guid ModelId)
	{
		ULS.SendTraceTag(9265416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "CreateOrUpdateQuerySet");
		int result = -1;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SetTuningQuerySet"))
		{
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = Id;
			sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(Name);
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = ModelId;
			try
			{
				SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				if (ex.Number != 2601)
				{
					throw;
				}
				result = -2601;
			}
			result = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		}
		ULS.SendTraceTag(9265417u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "CreateOrUpdateQuerySet");
		return result;
	}

	internal int DeleteQuerySet(int Id)
	{
		ULS.SendTraceTag(9265418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "DeleteQuerySet");
		int result = 0;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_DeleteTuningQuerySet"))
		{
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = Id;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		}
		ULS.SendTraceTag(9265419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "DeleteQuerySet");
		return result;
	}

	internal List<TuningQuery> SampleQueriesForTuning(QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		ULS.SendTraceTag(9265420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "SampleQueriesForTuning");
		if (parent.LinksStores.Count == 0 || numQueries == 0)
		{
			return new List<TuningQuery>();
		}
		string cmdText = string.Empty;
		switch (samplingMethod)
		{
		case QuerySetConstructionMethods.FREQUENCY:
			cmdText = "dbo.proc_MSS_SampleQueriesFrequencyBased";
			break;
		case QuerySetConstructionMethods.RANDOM:
			cmdText = "dbo.proc_MSS_SampleQueriesRandom";
			break;
		}
		int num = numQueries * 2 / parent.LinksStores.Count;
		List<TuningQuery> list = new List<TuningQuery>();
		List<string> list2 = new List<string>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		foreach (LinksStore item in (IEnumerable<LinksStore>)parent.LinksStores)
		{
			SqlSession sqlSession = item.Database.SqlSession;
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@NumberOfQueries", SqlDbType.Int).Value = num;
			sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteSubscriptionId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteId;
			sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = owner.SPWebId;
			SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			try
			{
				while (sqlDataReader.Read())
				{
					string text = (string)sqlDataReader["UserQuery"];
					if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrEmpty(text) && !list2.Contains(text))
					{
						list2.Add(text);
						list4.Add(list3.Count);
						list3.Add(text.GetHashCode());
						TuningQuery tuningQuery = new TuningQuery(-1, text, -1);
						if (sqlDataReader["LcidContext"].GetType() != Type.GetType("System.DBNull"))
						{
							int num2 = (int)sqlDataReader["LcidContext"];
							tuningQuery.ContextValues.Add(new TuningQueryContext(RankerTuningConstants.LanguageIdQueryContextKey, num2.ToString()));
						}
						if (sqlDataReader["UserContext"].GetType() != Type.GetType("System.DBNull"))
						{
							string val = (string)sqlDataReader["UserContext"];
							tuningQuery.ContextValues.Add(new TuningQueryContext(RankerTuningConstants.UserIdQueryContextKey, val));
						}
						list.Add(tuningQuery);
					}
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		int count = list.Count;
		if (count > numQueries)
		{
			int[] keys = list3.ToArray();
			int[] array = list4.ToArray();
			Array.Sort(keys, array);
			List<TuningQuery> list5 = new List<TuningQuery>();
			for (int i = 0; i < numQueries; i++)
			{
				list5.Add(list[array[i]]);
			}
			ULS.SendTraceTag(9265421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "SampleQueriesForTuning");
			return list5;
		}
		ULS.SendTraceTag(9265422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "SampleQueriesForTuning");
		return list;
	}

	internal List<TuningQuery> GetQueriesInQuerySet(int QuerySetId)
	{
		List<TuningQuery> list = new List<TuningQuery>();
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetQueriesInTuningQuerySet");
		sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = QuerySetId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				int qId = (int)sqlDataReader["QueryId"];
				string sqlText = (string)sqlDataReader["UserQuery"];
				list.Add(new TuningQuery(qId, RankerTuningUtils.UnEscapeStringFromSql(sqlText), QuerySetId));
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal int AddQueryToQuerySet(int QuerySetId, string userQuery)
	{
		int num = -1;
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningQuery");
		sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = QuerySetId;
		sqlCommand.Parameters.Add("@UserQuery", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(userQuery);
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value;
	}

	internal int DeleteQueryFromSet(int QuerySetId, string userQuery)
	{
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_DeleteTuningQuery"))
		{
			sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = QuerySetId;
			sqlCommand.Parameters.Add("@UserQuery", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(userQuery);
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		}
		return 0;
	}

	internal int AddTuningDocument(string Url)
	{
		int num = -1;
		string text;
		try
		{
			text = (JudgedDocument.NormalizeUrl ? UrlNormalizationUtils.NormalizeUrl(Url) : Url);
		}
		catch (UriFormatException)
		{
			text = Url;
		}
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningDocument");
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = text;
		sqlCommand.Parameters.Add("@UrlHash", SqlDbType.Int).Value = text.GetHashCode();
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value;
	}

	internal int AddSingleJudgementForQuery(string UserQuery, string Url, short LabelId)
	{
		string text;
		try
		{
			text = (JudgedDocument.NormalizeUrl ? UrlNormalizationUtils.NormalizeUrl(Url) : Url);
		}
		catch (UriFormatException)
		{
			text = Url;
		}
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddJudgement");
		sqlCommand.Parameters.Add("@Query", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(UserQuery);
		sqlCommand.Parameters.Add("@Url", SqlDbType.NVarChar).Value = text;
		sqlCommand.Parameters.Add("@UrlHash", SqlDbType.Int).Value = text.GetHashCode();
		sqlCommand.Parameters.Add("@LabelId", SqlDbType.SmallInt).Value = LabelId;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value;
	}

	internal int AddSingleJudgementForQuery(int QueryId, int DocId, short LabelId)
	{
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningJudgement");
		sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocId;
		sqlCommand.Parameters.Add("@LabelId", SqlDbType.SmallInt).Value = LabelId;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value;
	}

	internal int AddJudgementsForQuery(TuningQuery queryWithJudgements)
	{
		int num = 0;
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningJudgement");
		sqlCommand.Parameters.Add(new SqlParameter("@QueryId", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@LabelId", SqlDbType.SmallInt));
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		int queryId = queryWithJudgements.QueryId;
		foreach (JudgedDocument document in queryWithJudgements.Documents)
		{
			sqlCommand.Parameters["@QueryId"].Value = queryId;
			sqlCommand.Parameters["@DocId"].Value = document.DocId;
			sqlCommand.Parameters["@LabelId"].Value = (short)document.LabelId;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@RetVal"].Value == 0)
			{
				num++;
			}
		}
		return num;
	}

	internal List<JudgedDocument> GetJudgementsForTuningQuery(int QueryId)
	{
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetJudgementsForTuningQuery");
		sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		List<JudgedDocument> list = new List<JudgedDocument>();
		try
		{
			while (sqlDataReader.Read())
			{
				int dId = (int)sqlDataReader["DocId"];
				string url = (string)sqlDataReader["Url"];
				short lId = (short)sqlDataReader["LabelId"];
				list.Add(new JudgedDocument(dId, url, (TuningJudgementLabels)lId, QueryId));
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal List<JudgedDocument> GetJudgementsForQuery(string userQuery)
	{
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetJudgementsForQuery");
		sqlCommand.Parameters.Add("@Query", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(userQuery);
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		List<JudgedDocument> list = new List<JudgedDocument>();
		try
		{
			while (sqlDataReader.Read())
			{
				int qId = (int)sqlDataReader["QueryId"];
				int dId = (int)sqlDataReader["DocId"];
				string url = (string)sqlDataReader["Url"];
				short lId = (short)sqlDataReader["LabelId"];
				list.Add(new JudgedDocument(dId, url, (TuningJudgementLabels)lId, qId));
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal int GetIdForContextKey(string ContextName)
	{
		int num = -1;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetTuningQueryContextId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ContextName", SqlDbType.NVarChar).Value = ContextName;
		sqlCommand.Parameters.Add("@ContextId", SqlDbType.Int);
		sqlCommand.Parameters["@ContextId"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@ContextId"].Value;
	}

	internal int AddContextValueForTuningQuery(int QueryId, int ContextId, string ContextVal)
	{
		using SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_WriteTuningQueryContextValue");
		sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
		sqlCommand.Parameters.Add("@ContextId", SqlDbType.Int).Value = ContextId;
		sqlCommand.Parameters.Add("@ContextValue", SqlDbType.NVarChar).Value = ContextVal;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value;
	}

	internal int AddContextValueFromKeyForTuningQuery(int QueryId, string ContextKey, string ContextVal)
	{
		int idForContextKey = GetIdForContextKey(ContextKey);
		if (idForContextKey == -1)
		{
			return idForContextKey;
		}
		return AddContextValueForTuningQuery(QueryId, idForContextKey, ContextVal);
	}

	internal List<TuningQueryContext> GetContextValuesForTuningQuery(int QueryId)
	{
		ULS.SendTraceTag(9265423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetContextValuesForTuningQuery");
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetContextValuesForTuningQuery");
		sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		List<TuningQueryContext> list = new List<TuningQueryContext>();
		try
		{
			while (sqlDataReader.Read())
			{
				string name = (string)sqlDataReader["ContextName"];
				string val = (string)sqlDataReader["ContextValue"];
				list.Add(new TuningQueryContext(name, val));
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetContextValuesForTuningQuery");
		return list;
	}

	internal List<TuningQueryContext> PickContextValuesForQuery(string UserQuery)
	{
		ULS.SendTraceTag(9265425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "PickContextValuesForQuery");
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_PickContextForQuery");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@UserQuery", SqlDbType.NVarChar).Value = RankerTuningUtils.EscapeStringForSql(UserQuery);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ChosenLcid", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ChosenUser", SqlDbType.NVarChar);
		sqlParameter2.Direction = ParameterDirection.Output;
		List<TuningQueryContext> list = new List<TuningQueryContext>();
		int num = -1;
		int num2 = -1;
		Random random = new Random();
		foreach (LinksStore item in (IEnumerable<LinksStore>)parent.LinksStores)
		{
			SqlSession sqlSession = item.Database.SqlSession;
			SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			try
			{
				sqlDataReader.Read();
				if (!sqlDataReader.HasRows)
				{
					continue;
				}
				if (sqlParameter.Value != null)
				{
					int num3 = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
					TuningQueryContext tuningQueryContext = new TuningQueryContext(RankerTuningConstants.LanguageIdQueryContextKey, num3.ToString());
					if (num == -1)
					{
						list.Add(tuningQueryContext);
						num = list.Count - 1;
					}
					else if (random.NextDouble() > 0.5)
					{
						list[num] = tuningQueryContext;
					}
				}
				if (sqlParameter2.Value != null)
				{
					string val = Convert.ToString(sqlParameter2.Value, CultureInfo.InvariantCulture);
					TuningQueryContext tuningQueryContext2 = new TuningQueryContext(RankerTuningConstants.UserIdQueryContextKey, val);
					if (num2 == -1)
					{
						list.Add(tuningQueryContext2);
						num2 = list.Count - 1;
					}
					else if (random.NextDouble() > 0.5)
					{
						list[num2] = tuningQueryContext2;
					}
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		ULS.SendTraceTag(9265426u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "PickContextValuesForQuery");
		return list;
	}

	internal List<StaticFeature> TunableStaticFeaturesInDB(bool includeExotic)
	{
		ULS.SendTraceTag(9265427u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "TunableStaticFeaturesInDB");
		List<StaticFeature> list = new List<StaticFeature>();
		foreach (KeyValuePair<string, ManagedPropertyInfo> allManagedProperty in GetAllManagedProperties())
		{
			if (allManagedProperty.Value.Pid != 0 && allManagedProperty.Value.Sortable && (allManagedProperty.Value.ManagedType == ManagedDataType.Integer || allManagedProperty.Value.ManagedType == ManagedDataType.Double || (includeExotic && allManagedProperty.Value.ManagedType == ManagedDataType.DateTime)))
			{
				int pid = allManagedProperty.Value.Pid;
				string name = allManagedProperty.Value.Name;
				list.Add(new StaticFeature(pid, name, 0.0));
			}
		}
		ULS.SendTraceTag(9265428u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "TunableStaticFeaturesInDB");
		return list;
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInDB(bool includeExotic)
	{
		ULS.SendTraceTag(9265429u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "TunableDynamicFeaturesInDB");
		List<ManagedPropertyInfo> list = new List<ManagedPropertyInfo>();
		foreach (KeyValuePair<string, ManagedPropertyInfo> allManagedProperty in GetAllManagedProperties())
		{
			if (allManagedProperty.Value.Pid != 0 && allManagedProperty.Value.ManagedType == ManagedDataType.Text)
			{
				list.Add(allManagedProperty.Value);
			}
		}
		List<DynamicFeature> list2 = new List<DynamicFeature>();
		foreach (ManagedPropertyInfo item in ApplyContextBasedShortlisting(list))
		{
			int pid = item.Pid;
			string name = item.Name;
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, double.Epsilon, 0.5));
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 0.0, 0.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 }));
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 1.0, 0.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 }));
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 0.0, 1.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 }));
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 1.0, 1.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 }));
			list2.Add(new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0 }, TunableFeatureTypes.GenericDynamic, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 }));
			if (includeExotic)
			{
				DynamicFeature dynamicFeature = new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 0.0, 0.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 0.0 });
				dynamicFeature.OptionalAttributes.Add("Proximity", "complete");
				list2.Add(dynamicFeature);
				DynamicFeature dynamicFeature2 = new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 0.0, 0.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 0.0 });
				dynamicFeature2.OptionalAttributes.Add("Proximity", "perfect");
				list2.Add(dynamicFeature2);
				DynamicFeature dynamicFeature3 = new DynamicFeature(pid, name, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 0.0, 0.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 0.0 });
				dynamicFeature3.OptionalAttributes.Add("Proximity", "firstocc");
				list2.Add(dynamicFeature3);
			}
		}
		ULS.SendTraceTag(9265430u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "TunableDynamicFeaturesInDB");
		return list2;
	}

	internal Dictionary<int, string> PidToFriendlyNameMap()
	{
		ULS.SendTraceTag(9265431u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "PidToFriendlyNameMap");
		CacheEntry<string, Dictionary<int, string>> cacheEntry = pidToFriendlyNameMapCache.Get(AllManagedPropertiesKey, DateTime.Now.Ticks / 10000);
		if (cacheEntry != null)
		{
			ULS.SendTraceTag(9265432u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit cached entry.", "PidToFriendlyNameMap");
			return cacheEntry.Value;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<string, ManagedPropertyInfo> allManagedProperty in GetAllManagedProperties())
		{
			if (allManagedProperty.Value.Pid != 0)
			{
				int pid = allManagedProperty.Value.Pid;
				string name = allManagedProperty.Value.Name;
				if (!dictionary.ContainsKey(pid))
				{
					dictionary.Add(pid, name);
				}
			}
		}
		ULS.SendTraceTag(9265433u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} retrieved all info for PidToFriendlyNameMap and will cache in the entry.", "PidToFriendlyNameMap");
		pidToFriendlyNameMapCache.Update(AllManagedPropertiesKey, dictionary, DateTime.Now.Ticks / 10000);
		ULS.SendTraceTag(9265434u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "PidToFriendlyNameMap");
		return dictionary;
	}

	internal Dictionary<string, int> FriendlyNameToPidMap()
	{
		ULS.SendTraceTag(9265435u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "FriendlyNameToPidMap");
		CacheEntry<string, Dictionary<string, int>> cacheEntry = friendlyNameToPidMapCache.Get(AllManagedPropertiesKey, DateTime.Now.Ticks / 10000);
		if (cacheEntry != null)
		{
			ULS.SendTraceTag(9265436u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} hit cached entry.", "FriendlyNameToPidMap");
			return cacheEntry.Value;
		}
		new Ranking(parent, owner);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, ManagedPropertyInfo> allManagedProperty in GetAllManagedProperties())
		{
			if (allManagedProperty.Value.Pid != 0)
			{
				int pid = allManagedProperty.Value.Pid;
				string name = allManagedProperty.Value.Name;
				if (!dictionary.ContainsKey(name))
				{
					dictionary.Add(name, pid);
				}
			}
		}
		ULS.SendTraceTag(9265437u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} retrieved all info for FriendlyNameToPidMap and will cache in the entry.", "FriendlyNameToPidMap");
		friendlyNameToPidMapCache.Update(AllManagedPropertiesKey, dictionary, DateTime.Now.Ticks / 10000);
		ULS.SendTraceTag(9265438u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "FriendlyNameToPidMap");
		return dictionary;
	}

	internal List<StaticFeature> TunableStaticFeaturesInModel(Guid modelId, bool restrictToLinear)
	{
		ULS.SendTraceTag(9265439u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "TunableStaticFeaturesInModel");
		new Ranking(parent, owner);
		RankingModel rankingModel = GetRankingModel(modelId);
		if (rankingModel == null)
		{
			ULS.SendTraceTag(9265440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends, thisRankingModel==null", "TunableStaticFeaturesInModel");
			return new List<StaticFeature>();
		}
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, FriendlyNameToPidMap(), restrictToLinear);
		Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
		ULS.SendTraceTag(9265441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "TunableStaticFeaturesInModel");
		return rankingModelParser.TunableStaticFeaturesInModel(allManagedProperties);
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInModel(Guid modelId, bool restrictToLinear)
	{
		ULS.SendTraceTag(9265442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "TunableDynamicFeaturesInModel");
		new Ranking(parent, owner);
		RankingModel rankingModel = GetRankingModel(modelId);
		if (rankingModel == null)
		{
			ULS.SendTraceTag(9265443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends, thisRankingModel==null", "TunableDynamicFeaturesInModel");
			return new List<DynamicFeature>();
		}
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, FriendlyNameToPidMap(), restrictToLinear);
		Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
		ULS.SendTraceTag(9265472u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "TunableDynamicFeaturesInModel");
		return rankingModelParser.TunableDynamicFeaturesInModel(allManagedProperties);
	}

	public int LogFeatureVectorForQDoc(int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		ULS.SendTraceTag(9265473u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "LogFeatureVectorForQDoc");
		if (rankLogXML == null || rankLogXML.Length == 0)
		{
			return -1;
		}
		RankLogParser rankLogParser = new RankLogParser(rankLogXML);
		if (rankLogParser.ScoreDetails[0] == null && rankLogParser.ScoreDetails[1] == null)
		{
			return -1;
		}
		Features tuningFeatures = GetTuningFeatures();
		CoffinHelper coffinHelper = new CoffinHelper(parent, owner);
		Dictionary<int, double> StaticFeatures = new Dictionary<int, double>();
		Dictionary<int, double> DynamicFeatures = new Dictionary<int, double>();
		if (rankLogParser.ScoreDetails[1] != null)
		{
			coffinHelper.DecodeFeatureVectorForQDoc(rankLogParser.ScoreDetails[1].RankingFeatures, tuningFeatures, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted, ref StaticFeatures, ref DynamicFeatures);
		}
		else
		{
			coffinHelper.DecodeFeatureVectorForQDoc(rankLogParser.ScoreDetails[0].RankingFeatures, tuningFeatures, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted, ref StaticFeatures, ref DynamicFeatures);
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("FeatureId", Type.GetType("System.Int32"));
		dataTable.Columns.Add("Value", Type.GetType("System.Double"));
		foreach (KeyValuePair<int, double> item in StaticFeatures)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["FeatureId"] = item.Key;
			dataRow["Value"] = item.Value;
			dataTable.Rows.Add(dataRow);
		}
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("FeatureId", Type.GetType("System.Int32"));
		dataTable2.Columns.Add("Value", Type.GetType("System.Double"));
		foreach (KeyValuePair<int, double> item2 in DynamicFeatures)
		{
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["FeatureId"] = item2.Key;
			dataRow2["Value"] = item2.Value;
			dataTable2.Rows.Add(dataRow2);
		}
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddFeatureVectorForQDoc"))
		{
			sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
			sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocId;
			sqlCommand.Parameters.AddWithValue("@StaticFtrs", dataTable);
			sqlCommand.Parameters.AddWithValue("@DynamicFtrs", dataTable2);
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265474u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "LogFeatureVectorForQDoc");
		return result;
	}

	internal int LogEvaluation(Guid modelId, int QueryId, DisplayMetrics MetricType, double Value)
	{
		ULS.SendTraceTag(9265475u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "LogEvaluation");
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningEvaluation"))
		{
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
			sqlCommand.Parameters.Add("@MetricId", SqlDbType.Int).Value = (int)MetricType;
			sqlCommand.Parameters.Add("@Value", SqlDbType.Float).Value = Value;
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265476u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "LogEvaluation");
		return result;
	}

	internal int LogEvaluationRun(Guid modelId, int QuerySetId, DisplayMetrics MetricType, double Value)
	{
		ULS.SendTraceTag(9265477u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "LogEvaluationRun");
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddTuningEvaluationRun"))
		{
			sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = modelId;
			sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = QuerySetId;
			sqlCommand.Parameters.Add("@MetricId", SqlDbType.Int).Value = (int)MetricType;
			sqlCommand.Parameters.Add("@Value", SqlDbType.Float).Value = Value;
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265478u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "LogEvaluationRun");
		return result;
	}

	internal Dictionary<int, double> GetAggregateMetricsForModel(Guid rankingModelId, DisplayMetrics MetricType)
	{
		ULS.SendTraceTag(9265479u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetAggregateMetricsForModel");
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetTuningEvaluationRuns");
		sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = rankingModelId;
		sqlCommand.Parameters.Add("@MetricId", SqlDbType.Int).Value = (int)MetricType;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		try
		{
			while (sqlDataReader.Read())
			{
				int key = (int)sqlDataReader["QuerySetId"];
				double value = (double)sqlDataReader["Value"];
				dictionary.Add(key, value);
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265480u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetAggregateMetricsForModel");
		return dictionary;
	}

	internal Dictionary<int, double> GetQueryLevelMetricsForModel(Guid rankingModelId, int QuerySetId, DisplayMetrics MetricType)
	{
		ULS.SendTraceTag(9265481u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetQueryLevelMetricsForModel");
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetTuningEvaluations");
		sqlCommand.Parameters.Add("@ModelId", SqlDbType.UniqueIdentifier).Value = rankingModelId;
		sqlCommand.Parameters.Add("@QuerySetId", SqlDbType.Int).Value = QuerySetId;
		sqlCommand.Parameters.Add("@MetricId", SqlDbType.Int).Value = (int)MetricType;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		try
		{
			while (sqlDataReader.Read())
			{
				int key = (int)sqlDataReader["QueryId"];
				double value = (double)sqlDataReader["Value"];
				dictionary.Add(key, value);
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265482u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetQueryLevelMetricsForModel");
		return dictionary;
	}

	internal TuningQuery GetTuningQuery(int QueryId)
	{
		ULS.SendTraceTag(9265483u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetTuningQuery");
		string uQuery = null;
		int qSId = int.MinValue;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetTuningQuery"))
		{
			sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
			SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
			try
			{
				sqlDataReader.Read();
				if (sqlDataReader.HasRows)
				{
					qSId = (int)sqlDataReader["QuerySetId"];
					uQuery = (string)sqlDataReader["UserQuery"];
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		ULS.SendTraceTag(9265484u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetTuningQuery");
		return new TuningQuery(QueryId, uQuery, qSId);
	}

	internal JudgedDocument GetTuningDocument(int DocId)
	{
		ULS.SendTraceTag(9265485u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetTuningDocument");
		string url = null;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetTuningDocument"))
		{
			sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocId;
			SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
			try
			{
				sqlDataReader.Read();
				if (sqlDataReader.HasRows)
				{
					url = (string)sqlDataReader["Url"];
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
		}
		ULS.SendTraceTag(9265486u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetTuningDocument");
		return new JudgedDocument(DocId, url, TuningJudgementLabels.Unjudged, -1);
	}

	internal int SetTuningFeatureID(string featureName, bool isStatic, int PID, double defaultValue)
	{
		ULS.SendTraceTag(9265487u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "SetTuningFeatureID");
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_SetTuningFeature"))
		{
			sqlCommand.Parameters.Add("@FeatureName", SqlDbType.NVarChar).Value = featureName;
			sqlCommand.Parameters.Add("@IsStatic", SqlDbType.Bit).Value = isStatic;
			sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = PID;
			sqlCommand.Parameters.Add("@DefaultValue", SqlDbType.Float).Value = defaultValue;
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265488u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "SetTuningFeatureID");
		return result;
	}

	internal Features GetTuningFeatures()
	{
		ULS.SendTraceTag(9265489u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetTuningFeatures");
		Features features = new Features();
		SqlCommand command = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetAllTuningFeatures");
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(command);
		try
		{
			while (sqlDataReader.Read())
			{
				int id = (int)sqlDataReader["FeatureId"];
				string name = (string)sqlDataReader["Name"];
				bool isStatic = (bool)sqlDataReader["IsStatic"];
				int pID = (int)sqlDataReader["PID"];
				double defaulVal = (double)sqlDataReader["Default"];
				features.Add(new Feature(name, id, isStatic, defaulVal, pID));
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265490u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetTuningFeatures");
		return features;
	}

	internal Dictionary<int, double> GetStaticFeaturesForDoc(int DocId)
	{
		ULS.SendTraceTag(9265491u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetStaticFeaturesForDoc");
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetStaticFeaturesForTuningDoc");
		sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		try
		{
			while (sqlDataReader.Read())
			{
				int key = (int)sqlDataReader["FeatureId"];
				double num = (double)sqlDataReader["Value"];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, num);
				}
				else
				{
					dictionary[key] = Math.Max(num, dictionary[key]);
				}
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265492u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetStaticFeaturesForDoc");
		return dictionary;
	}

	internal Dictionary<int, double> GetDynamicFeaturesForQDoc(int QueryId, int DocId)
	{
		ULS.SendTraceTag(9265493u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "GetDynamicFeaturesForQDoc");
		SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_GetDynamicFeaturesForTuningQDoc");
		sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryId;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		try
		{
			while (sqlDataReader.Read())
			{
				int key = (int)sqlDataReader["FeatureId"];
				double num = (double)sqlDataReader["Value"];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, num);
				}
				else
				{
					dictionary[key] = Math.Max(num, dictionary[key]);
				}
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		ULS.SendTraceTag(9265494u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "GetDynamicFeaturesForQDoc");
		return dictionary;
	}

	internal int WriteStaticFeatureForDoc(int DocID, int FeatureID, double Value)
	{
		ULS.SendTraceTag(9265495u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "WriteStaticFeatureForDoc");
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddStaticFeatureForTuningDocument"))
		{
			sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocID;
			sqlCommand.Parameters.Add("@FeatureId", SqlDbType.Int).Value = FeatureID;
			sqlCommand.Parameters.Add("@Value", SqlDbType.Float).Value = Value;
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265496u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "WriteStaticFeatureForDoc");
		return result;
	}

	internal int WriteDynamicFeatureForQDoc(int QueryID, int DocID, int FeatureID, double Value)
	{
		ULS.SendTraceTag(9265497u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "WriteDynamicFeatureForQDoc");
		int result;
		using (SqlCommand sqlCommand = SProcCommandWithOwnerParameters("dbo.proc_MSS_AddDynamicFeatureForTuningQDoc"))
		{
			sqlCommand.Parameters.Add("@QueryId", SqlDbType.Int).Value = QueryID;
			sqlCommand.Parameters.Add("@DocId", SqlDbType.Int).Value = DocID;
			sqlCommand.Parameters.Add("@FeatureId", SqlDbType.Int).Value = FeatureID;
			sqlCommand.Parameters.Add("@Value", SqlDbType.Float).Value = Value;
			sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
			sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
			SettingsDBSqlSession.ExecuteNonQuery(sqlCommand);
			result = (int)sqlCommand.Parameters["@RetVal"].Value;
		}
		ULS.SendTraceTag(9265498u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "WriteDynamicFeatureForQDoc");
		return result;
	}

	internal QuerySet AddSetForClicksOnHeadQueries(Guid rankingModelId, Guid sourceId)
	{
		ULS.SendTraceTag(9265499u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "AddSetForClicksOnHeadQueries");
		string clicksOnHeadQueriesSetName = RankerTuningConstants.ClicksOnHeadQueriesSetName;
		int num = CreateOrUpdateQuerySet(-1, clicksOnHeadQueriesSetName, rankingModelId);
		QuerySet querySet = new QuerySet(num, clicksOnHeadQueriesSetName, rankingModelId);
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetClickedUrlsForHeadQueries");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = owner.SPWebId;
		sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
		SqlDataReader sqlDataReader = SettingsDBSqlSession.ExecuteReader(sqlCommand);
		Dictionary<string, Dictionary<string, int>> dictionary = new Dictionary<string, Dictionary<string, int>>();
		try
		{
			while (sqlDataReader.Read())
			{
				string key = (string)sqlDataReader["UserQuery"];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, new Dictionary<string, int>());
				}
				string key2 = (string)sqlDataReader["Url"];
				int num2 = (int)sqlDataReader["ClickCount"];
				if (!dictionary[key].ContainsKey(key2))
				{
					dictionary[key].Add(key2, num2);
				}
				else
				{
					dictionary[key][key2] += num2;
				}
			}
		}
		finally
		{
			sqlDataReader.Close();
		}
		foreach (KeyValuePair<string, Dictionary<string, int>> item in dictionary)
		{
			if (item.Value.Count == 0)
			{
				continue;
			}
			string key3 = item.Key;
			int qId = AddQueryToQuerySet(num, key3);
			TuningQuery tuningQuery = new TuningQuery(qId, key3, num);
			foreach (KeyValuePair<string, int> item2 in item.Value)
			{
				string key4 = item2.Key;
				int dId = AddTuningDocument(key4);
				TuningJudgementLabels lId = ((item2.Value >= RankerTuningConstants.ClickCountThresholdForGood) ? TuningJudgementLabels.Good : TuningJudgementLabels.Bad);
				tuningQuery.AddJudgedDocument(new JudgedDocument(dId, key4, lId, qId));
			}
			AddJudgementsForQuery(tuningQuery);
			querySet.AddQuery(tuningQuery);
		}
		ULS.SendTraceTag(9265500u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "AddSetForClicksOnHeadQueries");
		return querySet;
	}

	internal int CreateModel(Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		ULS.SendTraceTag(9265501u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} starts.", "CreateModel");
		string text = RankingModelParser.CreateModelFromFeatures(rankingModelId, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight);
		Ranking ranking = new Ranking(parent, owner);
		List<RankingModel> allRankingModels = GetAllRankingModels(includeDrafts: true);
		RankingModel rankingModel = allRankingModels.Find((RankingModel x) => x.ID == rankingModelId);
		if (rankingModel != null)
		{
			rankingModel.rankingManager = ranking;
			rankingModel.RankingModelXML = text;
			rankingModel.Update();
		}
		else
		{
			ranking.RankingModels.CreateFromXML(text);
		}
		ULS.SendTraceTag(9265502u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FunctionTrace : {0} ends.", "CreateModel");
		return 0;
	}
}
