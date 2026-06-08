using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CrankLiteController
{
	protected CoffinLiteSplitManager mSplitMgr;

	protected CrankLiteExptParams mExptParams;

	protected DateTime mDataLoadStart;

	protected DateTime mDataLoadEnd;

	protected bool mIsLoadingQueries;

	protected DateTime mTrainingStart;

	protected DateTime mTrainingEnd;

	protected bool mIsTraining;

	protected RankerTrainer mInitRankerTrainer;

	protected RankerTrainer mRankerTrainer;

	protected int mTraceLevel;

	internal CoffinLiteSplitManager SplitManager => mSplitMgr;

	internal RankerTrainer CurrentRanker => mRankerTrainer;

	internal bool IsTraining => mIsTraining;

	internal CrankLiteController(CrankLiteExptParams exptParams, CoffinLiteSplitManager splitManager, int traceLevel = 0)
	{
		mIsLoadingQueries = false;
		mIsTraining = false;
		mExptParams = exptParams;
		mSplitMgr = splitManager;
		mTraceLevel = traceLevel;
	}

	internal void RequestStop()
	{
		mRankerTrainer.RequestStop();
	}

	internal void DoExperiment()
	{
		mIsTraining = true;
		mTrainingStart = DateTime.UtcNow;
		InitializeExperiment();
		foreach (RunParameters runParam in mExptParams.RunParams)
		{
			DoRun(runParam);
		}
		mIsTraining = false;
	}

	protected string GetDuration(DateTime t1, DateTime t2)
	{
		TimeSpan timeSpan = t2 - t1;
		return $"{timeSpan.Hours}h:{timeSpan.Minutes}m:{timeSpan.Seconds}s";
	}

	internal double QueriesLoadedPerSecond()
	{
		double result = 0.0;
		if (mSplitMgr != null)
		{
			DateTime dateTime = (mIsLoadingQueries ? DateTime.Now : mDataLoadEnd);
			TimeSpan timeSpan = dateTime - mDataLoadStart;
			result = (double)mSplitMgr.NumQueriesLoaded / timeSpan.TotalSeconds;
		}
		return result;
	}

	internal double TrainingEpochsPerSecond()
	{
		double result = 0.0;
		if (mRankerTrainer != null && !mIsLoadingQueries)
		{
			DateTime dateTime = (mIsTraining ? DateTime.UtcNow : mTrainingEnd);
			TimeSpan timeSpan = dateTime - mTrainingStart;
			result = (double)(mRankerTrainer.EpochNum + 1) / timeSpan.TotalSeconds;
		}
		return result;
	}

	protected virtual void InitializeExperiment()
	{
		mIsLoadingQueries = true;
		mDataLoadStart = DateTime.Now;
		mIsLoadingQueries = false;
		mDataLoadEnd = DateTime.Now;
	}

	protected void DoRun(RunParameters rps)
	{
		_ = rps.ID;
		for (int i = 0; i < mSplitMgr.NumFolds; i++)
		{
			if (mSplitMgr.DoFold(i))
			{
				DoFold(rps, i);
			}
		}
	}

	protected void DoFold(RunParameters rps, int foldID)
	{
		_ = rps.ID;
		List<QueryDataFeatures> queryDataFeatures = mSplitMgr.GetTVTQSets(foldID)[0].QueryDataFeatures;
		SuperSampleExcellents(queryDataFeatures);
		XElement xElement = null;
		if (string.IsNullOrEmpty(rps.CrankRankerTemplateFile))
		{
			xElement = LoadFromProductRanker(rps.RankerModelID, rps.RestrictToLinearModels, rps.ResetUnpinnedFeaturesToZero);
		}
		else if (File.Exists(rps.CrankRankerTemplateFile))
		{
			xElement = XElement.Load(rps.CrankRankerTemplateFile);
		}
		if (xElement != null)
		{
			mRankerTrainer = new RankerTrainer(mSplitMgr.CoffinData, mSplitMgr.RnkMetricSrc, rps.Seed, xElement);
			mInitRankerTrainer = mRankerTrainer;
			RankObjective ro = new LambdaRank();
			mTrainingStart = DateTime.UtcNow;
			if (queryDataFeatures.Count > 0)
			{
				RankerResults rankerResults = mRankerTrainer.EvaluateQueries(queryDataFeatures);
				rankerResults.AggregateMetrics();
				mRankerTrainer.Train(rps, foldID, queryDataFeatures, queryDataFeatures, ro, mTraceLevel);
				rankerResults = mRankerTrainer.EvaluateQueries(queryDataFeatures);
				rankerResults.AggregateMetrics();
			}
			mTrainingEnd = DateTime.UtcNow;
		}
	}

	internal void DoTestOnly(RunParameters rps)
	{
		InitializeExperiment();
		_ = rps.ID;
		XElement xel = LoadFromProductRanker(rps.RankerModelID, rps.RestrictToLinearModels, ResetUnpinned: false);
		Ranker ranker = new Ranker(mSplitMgr.CoffinData, mSplitMgr.RnkMetricSrc, xel, rps.Seed);
		for (int i = 0; i < mSplitMgr.NumFolds; i++)
		{
			if (!mSplitMgr.DoFold(i))
			{
				continue;
			}
			List<QueryDataFeatures> list = new List<QueryDataFeatures>();
			foreach (SplitSet value in mSplitMgr.GetTVTQSets(i).Values)
			{
				list.AddRange(value.QueryDataFeatures);
			}
			RankerResults rankerResults = ranker.EvaluateQueries(list);
			AggregateRankMetrics aggregateRankMetrics = rankerResults.AggregateMetrics();
			Console.WriteLine(aggregateRankMetrics.PrintResultVector());
		}
	}

	internal XElement LoadFromProductRanker(Guid ModelId, bool RestrictToLinearModels, bool ResetUnpinned)
	{
		TunableRankingModel tunableRankingModel = InitialiseFeatures(ModelId, RestrictToLinearModels, ResetUnpinned);
		if (tunableRankingModel == null)
		{
			return null;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		List<RankingModel> list = new List<RankingModel>();
		Ranking ranking;
		RemoteRanking remoteRanking;
		if (!mSplitMgr.RunningAsProxy)
		{
			RankingTuner rankingTuner = new RankingTuner(mSplitMgr.SearchApplication as SearchServiceApplication, mSplitMgr.SearchObjectOwner);
			ranking = new Ranking(mSplitMgr.SearchApplication as SearchServiceApplication, mSplitMgr.SearchObjectOwner);
			remoteRanking = null;
			list = rankingTuner.GetAllRankingModels(includeDrafts: true);
			dictionary = rankingTuner.PidToFriendlyNameMap();
			dictionary2 = rankingTuner.FriendlyNameToPidMap();
		}
		else
		{
			RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(mSplitMgr.SearchApplication as SearchServiceApplicationProxy, mSplitMgr.SearchObjectOwner);
			ranking = null;
			remoteRanking = new RemoteRanking(mSplitMgr.SearchApplication as SearchServiceApplicationProxy, mSplitMgr.SearchObjectOwner, RankingFilter.Query);
			list = remoteRankingTuner.GetAllRankingModels(includeDrafts: true);
			dictionary = remoteRankingTuner.PidToFriendlyNameMap();
			dictionary2 = remoteRankingTuner.FriendlyNameToPidMap();
		}
		RankingModel rankingModel = list.Find((RankingModel x) => x.ID == ModelId);
		if (rankingModel == null)
		{
			return null;
		}
		rankingModel.rankingManager = (mSplitMgr.RunningAsProxy ? ((RankingManager)remoteRanking) : ((RankingManager)ranking));
		RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, dictionary2, RestrictToLinearModels);
		return rankingModelParser.ToCrankRanker(dictionary, tunableRankingModel);
	}

	private TunableRankingModel InitialiseFeatures(Guid ModelId, bool RestrictToLinearModels, bool ResetUnpinned)
	{
		TunableRankingModel tunableRankingModel = null;
		try
		{
			tunableRankingModel = mSplitMgr.SearchApplication.GetTunableModelDetails(mSplitMgr.SearchObjectOwner, ModelId);
		}
		catch
		{
			return null;
		}
		if (tunableRankingModel == null || !tunableRankingModel.IsInitialised)
		{
			return null;
		}
		if (!ResetUnpinned)
		{
			return tunableRankingModel;
		}
		List<StaticFeature> list = mSplitMgr.SearchApplication.TunableStaticFeaturesInModel(mSplitMgr.SearchObjectOwner, ModelId, RestrictToLinearModels);
		List<DynamicFeature> list2 = mSplitMgr.SearchApplication.TunableDynamicFeaturesInModel(mSplitMgr.SearchObjectOwner, ModelId, RestrictToLinearModels);
		RankingModelEditor rankingModelEditor = new RankingModelEditor(mSplitMgr.SearchApplication, mSplitMgr.SearchObjectOwner, mSplitMgr.RunningAsProxy, ModelId, RestrictToLinearModels, commitToDbByDefault: false);
		int num = 0;
		List<double> list3 = new List<double>();
		list3.Add(0.0);
		list3.Add(1.0);
		List<double> list4 = list3;
		for (int i = 0; i < tunableRankingModel.StaticFeaturesToTune.Length; i++)
		{
			foreach (StaticFeature item in list)
			{
				if (item.FeatureType == TunableFeatureTypes.GenericStatic && item.FeatureName == tunableRankingModel.StaticFeaturesToTune[i])
				{
					num = item.FeatureWeights[0].Count;
					for (int j = 0; j < num; j++)
					{
						item.FeatureWeights[0][j] = double.Epsilon;
					}
					if (item.Transform != null)
					{
						item.Transform.Reset();
					}
					if (item.NormalizationParameters != null)
					{
						item.NormalizationParameters = list4;
					}
					rankingModelEditor.UpdateGenericStaticFeature(item);
				}
				else
				{
					if (!StaticFeature.IsCategoricalStaticFeature(item))
					{
						continue;
					}
					for (int k = 0; k < item.PermissibleValues.Count; k++)
					{
						int b = item.PermissibleValues[k];
						if (item.BucketFeatureName(b) == tunableRankingModel.StaticFeaturesToTune[i])
						{
							item.ValuesToTuneIndices.Add(k);
							num = item.FeatureWeights[k].Count;
							for (int l = 0; l < num; l++)
							{
								item.FeatureWeights[k][l] = double.Epsilon;
							}
							rankingModelEditor.UpdateCategoricalFeature(item);
						}
					}
				}
			}
		}
		List<double> list5 = null;
		List<double> list6 = null;
		for (int m = 0; m < tunableRankingModel.DynamicFeaturesToTune.Length; m++)
		{
			foreach (DynamicFeature item2 in list2)
			{
				if (!(item2.FeatureName == tunableRankingModel.DynamicFeaturesToTune[m]))
				{
					continue;
				}
				if (item2.FeatureType == TunableFeatureTypes.BM25FStream)
				{
					item2.FeatureParameters[0] = double.Epsilon;
					item2.FeatureParameters[1] = 0.5;
					rankingModelEditor.UpdateStreamInBM25F(item2);
					list5 = item2.FeatureWeights;
					list6 = item2.NormalizationParameters;
				}
				else if (item2.FeatureType == TunableFeatureTypes.Proximity)
				{
					num = item2.FeatureWeights.Count;
					for (int n = 0; n < num; n++)
					{
						item2.FeatureWeights[n] = double.Epsilon;
					}
					if (item2.Transform != null)
					{
						item2.Transform.Reset();
					}
					if (item2.NormalizationParameters != null)
					{
						item2.NormalizationParameters = list4;
					}
					rankingModelEditor.UpdateProximityFeature(item2);
				}
			}
		}
		if (list5 != null)
		{
			for (int num2 = 0; num2 < list5.Count; num2++)
			{
				list5[num2] = 1.0;
			}
			rankingModelEditor.UpdateBM25FFeature(list5, (list6 != null) ? list4 : null);
		}
		List<double> list7 = new List<double>();
		List<double> list8 = new List<double>();
		for (int num3 = 0; num3 < num; num3++)
		{
			list7.Add(double.Epsilon);
			list8.Add(double.Epsilon);
		}
		rankingModelEditor.UpdateSecondLayerParameters(list7, list8);
		try
		{
			rankingModelEditor.UpdateModelInDb();
			return tunableRankingModel;
		}
		catch
		{
			return null;
		}
	}

	private void SuperSampleExcellents(List<QueryDataFeatures> queryChunks)
	{
		List<QueryDataFeatures> list = new List<QueryDataFeatures>();
		for (int i = 0; i < queryChunks.Count; i++)
		{
			bool flag = false;
			bool flag2 = false;
			Dictionary<int, TuningJudgementLabels> judgementsByDocID = queryChunks[i].JudgementsByDocID;
			using (Dictionary<int, TuningJudgementLabels>.ValueCollection.Enumerator enumerator = judgementsByDocID.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case TuningJudgementLabels.Excellent:
						flag = true;
						break;
					case TuningJudgementLabels.Bad:
						flag2 = true;
						break;
					}
				}
			}
			if (!flag || !flag2)
			{
				continue;
			}
			int qId = ((queryChunks[i].QType.QueryId != 0) ? (queryChunks[i].QType.QueryId * -1) : int.MinValue);
			TuningQuery qType = new TuningQuery(qId, queryChunks[i].QType.UserQuery, queryChunks[i].QType.QuerySetId);
			QueryDataFeatures queryDataFeatures = new QueryDataFeatures(queryChunks[i]);
			queryDataFeatures.QType = qType;
			List<QueryDocData> list2 = new List<QueryDocData>();
			for (int j = 0; j < queryChunks[i].QDocData.Count; j++)
			{
				QueryDocData queryDocData = queryChunks[i].QDocData[j];
				if (queryChunks[i].JudgementsByDocID[queryDocData.DocID] == TuningJudgementLabels.Bad || queryChunks[i].JudgementsByDocID[queryDocData.DocID] == TuningJudgementLabels.Good || queryChunks[i].JudgementsByDocID[queryDocData.DocID] == TuningJudgementLabels.Excellent)
				{
					list2.Add(queryChunks[i].QDocData[j]);
				}
			}
			if (list2.Count > 0)
			{
				queryDataFeatures.QDocData = list2;
				list.Add(queryDataFeatures);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			queryChunks.Add(list[k]);
		}
	}
}
