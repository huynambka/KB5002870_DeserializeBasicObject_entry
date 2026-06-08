using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankingModelEditor
{
	private RemoteRanking mRemoteRanking;

	private RemoteRankingTuner mRemoteRankingTuner;

	private Ranking mRanking;

	private RankingTuner mRankingTuner;

	private bool mRunningAsProxy;

	protected Guid mModelId;

	protected string mModelXml;

	protected bool mRestrictToLinear;

	protected bool mCommitToDbByDefault;

	protected Dictionary<string, int> mFriendlyNameToPid;

	internal RankingModelEditor(ISearchServiceApplication searchApplication, SearchObjectOwner searchObjectOwner, bool runningAsProxy, Guid ModelId, bool restrictToLinear, bool commitToDbByDefault)
	{
		if (searchApplication == null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		if (searchObjectOwner == null)
		{
			throw new ArgumentNullException("searchObjectOwner");
		}
		mModelId = ModelId;
		mRunningAsProxy = runningAsProxy;
		TunableRankingModel tunableRankingModel = null;
		List<RankingModel> allRankingModels;
		if (runningAsProxy)
		{
			mRanking = null;
			mRemoteRanking = new RemoteRanking(searchApplication as SearchServiceApplicationProxy, searchObjectOwner, RankingFilter.Administration);
			mRankingTuner = null;
			mRemoteRankingTuner = new RemoteRankingTuner(searchApplication as SearchServiceApplicationProxy, searchObjectOwner);
			allRankingModels = mRemoteRankingTuner.GetAllRankingModels(includeDrafts: true);
			tunableRankingModel = mRemoteRankingTuner.GetTunableModelDetails(ModelId);
			mFriendlyNameToPid = mRemoteRankingTuner.FriendlyNameToPidMap();
		}
		else
		{
			mRemoteRanking = null;
			mRanking = new Ranking(searchApplication as SearchServiceApplication, searchObjectOwner);
			mRemoteRankingTuner = null;
			mRankingTuner = new RankingTuner(searchApplication as SearchServiceApplication, searchObjectOwner);
			allRankingModels = mRankingTuner.GetAllRankingModels(includeDrafts: true);
			tunableRankingModel = mRankingTuner.GetTunableModelDetails(ModelId);
			mFriendlyNameToPid = mRankingTuner.FriendlyNameToPidMap();
		}
		RankingModel rankingModel = allRankingModels.Find((RankingModel x) => x.ID == mModelId);
		if (rankingModel == null)
		{
			throw new InvalidOperationException();
		}
		rankingModel.rankingManager = (runningAsProxy ? ((RankingManager)mRemoteRanking) : ((RankingManager)mRanking));
		mModelXml = rankingModel.RankingModelXML;
		if (tunableRankingModel == null || tunableRankingModel.BaseModelId == Guid.Empty)
		{
			throw new ModelNotTunableException(ModelId);
		}
		mRestrictToLinear = restrictToLinear;
		mCommitToDbByDefault = commitToDbByDefault;
		try
		{
			new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		}
		catch (NoLinearStageException)
		{
			throw;
		}
	}

	private TunableRankingModel GetTRM()
	{
		if (mRunningAsProxy)
		{
			return mRemoteRankingTuner.GetTunableModelDetails(mModelId);
		}
		return mRankingTuner.GetTunableModelDetails(mModelId);
	}

	private Dictionary<int, string> PidToFriendlyNameMap()
	{
		if (mRunningAsProxy)
		{
			return mRemoteRankingTuner.PidToFriendlyNameMap();
		}
		return mRankingTuner.PidToFriendlyNameMap();
	}

	internal int AddStaticFeatureToModel(StaticFeature thisStaticFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = ((!StaticFeature.IsCategoricalStaticFeature(thisStaticFeature)) ? rankingModelParser.AddGenericStaticFeatureToModel(thisStaticFeature) : rankingModelParser.AddCategoricalFeatureToModel(thisStaticFeature));
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int AddStreamToBM25F(DynamicFeature thisBm25fStream)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.AddStreamToBM25F(thisBm25fStream);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int AddProximityFeatureToModel(DynamicFeature thisProximityFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.AddProximityForStream(thisProximityFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int AddGenericDynamicFeatureToModel(DynamicFeature thisDynamicFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.AddGenericDynamicFeatureToModel(thisDynamicFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateGenericStaticFeature(thisStaticFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateCategoricalFeature(StaticFeature thisStaticFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateCategoricalFeature(thisStaticFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateStreamInBM25F(DynamicFeature thisBm25fStream)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateStreamInBM25F(thisBm25fStream);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateProximityFeature(DynamicFeature thisProximityFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateProximityFeature(thisProximityFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateGenericDynamicFeature(thisDynamicFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateBM25FFeature(List<double> newWeights, List<double> newTransformParameters)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateBM25FFeature(newWeights, newTransformParameters);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateSecondLayerParameters(List<double> Weights, List<double> Thresholds)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.UpdateSecondLayerParameters(Weights, Thresholds);
		return UpdateTuningModelXML(rankingModelXML);
	}

	private List<RankingModel> GetAllModelsFromElevatedRanking()
	{
		List<RankingModel> list = new List<RankingModel>();
		if (mRunningAsProxy)
		{
			RemoteRanking remoteRanking = new RemoteRanking(mRemoteRanking.Ssa as SearchServiceApplicationProxy, mRemoteRanking.Owner, RankingFilter.Query);
			return remoteRanking.GetRankingModels();
		}
		Ranking ranking = new Ranking(mRanking.Ssa as SearchServiceApplication, RankingFilter.Query, mRemoteRanking.Owner);
		return ranking.GetRankingModels();
	}

	internal int ResetStaticFeatureFromBaseModel(StaticFeature thisStaticFeature)
	{
		TunableRankingModel tRM = GetTRM();
		if (tRM == null)
		{
			throw new InvalidOperationException();
		}
		if (!tRM.IsInitialised)
		{
			throw new InvalidOperationException();
		}
		if (tRM != null && tRM.BaseModelId != Guid.Empty)
		{
			Guid baseModelId = tRM.BaseModelId;
			List<RankingModel> allModelsFromElevatedRanking = GetAllModelsFromElevatedRanking();
			RankingModel rankingModel = allModelsFromElevatedRanking.Find((RankingModel x) => x.ID == baseModelId);
			if (rankingModel == null)
			{
				throw new InvalidOperationException();
			}
			rankingModel.rankingManager = (mRunningAsProxy ? ((RankingManager)mRemoteRanking) : ((RankingManager)mRanking));
			RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, mFriendlyNameToPid, mRestrictToLinear);
			Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
			foreach (StaticFeature item in rankingModelParser.TunableStaticFeaturesInModel(allManagedProperties))
			{
				if (item.PID == thisStaticFeature.PID && item.FeatureType == thisStaticFeature.FeatureType)
				{
					return UpdateGenericStaticFeature(item);
				}
			}
			RankingModelParser rankingModelParser2 = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
			string rankingModelXML = (StaticFeature.IsCategoricalStaticFeature(thisStaticFeature) ? rankingModelParser2.DeleteCategoricalFeature(thisStaticFeature) : rankingModelParser2.DeleteGenericStaticFeature(thisStaticFeature));
			return UpdateTuningModelXML(rankingModelXML);
		}
		throw new InvalidOperationException("Features cannot be reset in non-base models.");
	}

	internal int ResetBM25FStreamFromBaseModel(DynamicFeature thisBm25fStream)
	{
		TunableRankingModel tRM = GetTRM();
		if (tRM != null && tRM.BaseModelId != Guid.Empty)
		{
			Guid baseModelId = tRM.BaseModelId;
			List<RankingModel> allModelsFromElevatedRanking = GetAllModelsFromElevatedRanking();
			RankingModel rankingModel = allModelsFromElevatedRanking.Find((RankingModel x) => x.ID == baseModelId);
			if (rankingModel == null)
			{
				throw new InvalidOperationException();
			}
			rankingModel.rankingManager = (mRunningAsProxy ? ((RankingManager)mRemoteRanking) : ((RankingManager)mRanking));
			RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, mFriendlyNameToPid, mRestrictToLinear);
			Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
			bool flag = false;
			double value = 0.0;
			double value2 = 0.0;
			foreach (DynamicFeature item in rankingModelParser.TunableDynamicFeaturesInModel(allManagedProperties))
			{
				if (item.FeatureType == TunableFeatureTypes.BM25FStream && item.PID == thisBm25fStream.PID)
				{
					value = item.FeatureParameters[0];
					value2 = item.FeatureParameters[1];
					flag = true;
					break;
				}
			}
			if (flag)
			{
				thisBm25fStream.FeatureParameters[0] = value;
				thisBm25fStream.FeatureParameters[1] = value2;
				return UpdateStreamInBM25F(thisBm25fStream);
			}
			RankingModelParser rankingModelParser2 = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
			string rankingModelXML = rankingModelParser2.DeleteBM25FStream(thisBm25fStream);
			return UpdateTuningModelXML(rankingModelXML);
		}
		throw new InvalidOperationException("Features cannot be reset in non-base models.");
	}

	internal int ResetProximityFeatureFromBaseModel(DynamicFeature thisProximityFeature)
	{
		TunableRankingModel tRM = GetTRM();
		if (tRM != null && tRM.BaseModelId != Guid.Empty)
		{
			Guid baseModelId = tRM.BaseModelId;
			List<RankingModel> allModelsFromElevatedRanking = GetAllModelsFromElevatedRanking();
			RankingModel rankingModel = allModelsFromElevatedRanking.Find((RankingModel x) => x.ID == baseModelId);
			if (rankingModel == null)
			{
				throw new InvalidOperationException();
			}
			rankingModel.rankingManager = (mRunningAsProxy ? ((RankingManager)mRemoteRanking) : ((RankingManager)mRanking));
			RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, mFriendlyNameToPid, mRestrictToLinear);
			Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
			foreach (DynamicFeature item in rankingModelParser.TunableDynamicFeaturesInModel(allManagedProperties))
			{
				if (item.FeatureType == TunableFeatureTypes.Proximity && item.PID == thisProximityFeature.PID)
				{
					return UpdateProximityFeature(item);
				}
			}
			RankingModelParser rankingModelParser2 = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
			string rankingModelXML = rankingModelParser2.DeleteProximityFeature(thisProximityFeature);
			return UpdateTuningModelXML(rankingModelXML);
		}
		throw new InvalidOperationException("Features cannot be reset in non-base models.");
	}

	internal int ResetGenericDynamicFeatureFromBaseModel(DynamicFeature thisDynamicFeature)
	{
		TunableRankingModel tRM = GetTRM();
		if (tRM != null && tRM.BaseModelId != Guid.Empty)
		{
			Guid baseModelId = tRM.BaseModelId;
			List<RankingModel> allModelsFromElevatedRanking = GetAllModelsFromElevatedRanking();
			RankingModel rankingModel = allModelsFromElevatedRanking.Find((RankingModel x) => x.ID == baseModelId);
			if (rankingModel == null)
			{
				throw new InvalidOperationException();
			}
			RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, mFriendlyNameToPid, mRestrictToLinear);
			Dictionary<int, string> allManagedProperties = PidToFriendlyNameMap();
			foreach (DynamicFeature item in rankingModelParser.TunableDynamicFeaturesInModel(allManagedProperties))
			{
				if (item.FeatureType == TunableFeatureTypes.GenericDynamic && item.PID == thisDynamicFeature.PID)
				{
					return UpdateGenericDynamicFeature(item);
				}
			}
			RankingModelParser rankingModelParser2 = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
			string rankingModelXML = rankingModelParser2.UpdateGenericDynamicFeature(thisDynamicFeature);
			return UpdateTuningModelXML(rankingModelXML);
		}
		throw new InvalidOperationException("Features cannot be reset in non-base models.");
	}

	internal int DeleteGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.DeleteGenericStaticFeature(thisStaticFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int DeleteCategoricalFeature(StaticFeature thisStaticFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.DeleteCategoricalFeature(thisStaticFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int DeleteBM25FStream(DynamicFeature thisStream)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.DeleteBM25FStream(thisStream);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int DeleteProximityFeature(DynamicFeature thisProximityFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.DeleteProximityFeature(thisProximityFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int DeleteGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		RankingModelParser rankingModelParser = new RankingModelParser(mModelXml, mFriendlyNameToPid, mRestrictToLinear);
		string rankingModelXML = rankingModelParser.DeleteGenericDynamicFeature(thisDynamicFeature);
		return UpdateTuningModelXML(rankingModelXML);
	}

	internal int UpdateModelInDb()
	{
		return WriteToDb(mModelXml);
	}

	private int UpdateTuningModelXML(string rankingModelXML)
	{
		if (string.IsNullOrEmpty(rankingModelXML))
		{
			return -1;
		}
		int num = 0;
		if (mCommitToDbByDefault)
		{
			num = WriteToDb(rankingModelXML);
		}
		if (num == 0)
		{
			mModelXml = rankingModelXML;
			return 0;
		}
		return -1;
	}

	private int WriteToDb(string rankingModelXML)
	{
		if (string.IsNullOrEmpty(rankingModelXML))
		{
			return -1;
		}
		try
		{
			List<RankingModel> list = new List<RankingModel>();
			list = ((!mRunningAsProxy) ? mRankingTuner.GetAllRankingModels(includeDrafts: true) : mRemoteRankingTuner.GetAllRankingModels(includeDrafts: true));
			RankingModel rankingModel = list.Find((RankingModel x) => x.ID == mModelId);
			if (rankingModel == null)
			{
				return -1;
			}
			if (mRunningAsProxy)
			{
				rankingModel.rankingManager = mRemoteRanking;
				rankingModel.RankingModelXML = rankingModelXML;
				mRemoteRanking.UpdateRankingModel(rankingModel);
			}
			else
			{
				rankingModel.rankingManager = mRanking;
				rankingModel.RankingModelXML = rankingModelXML;
				mRanking.UpdateRankingModel(rankingModel);
			}
			return 0;
		}
		catch
		{
			return -1;
		}
	}
}
