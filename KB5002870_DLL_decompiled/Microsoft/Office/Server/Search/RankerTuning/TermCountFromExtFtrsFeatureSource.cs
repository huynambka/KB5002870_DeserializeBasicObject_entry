using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class TermCountFromExtFtrsFeatureSource : ISearchAppFeatureSource
{
	protected Features mFeaturesOfInterest;

	protected Fields mFieldsOfInterest;

	protected bool mRunningAsProxy;

	protected bool mVerbose;

	public bool Verbose
	{
		set
		{
			mVerbose = value;
		}
	}

	public virtual void Init(ISearchServiceApplication searchApplication, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear)
	{
		mFeaturesOfInterest = new Features();
		mFieldsOfInterest = new Fields();
		if (searchApplication == null || ModelID == Guid.Empty)
		{
			return;
		}
		SearchObjectAccessChecker searchObjectAccessChecker = new SearchObjectAccessChecker();
		searchObjectAccessChecker.CheckChildFarmRights(searchObjOwner, SearchObjectRight.Read, throwException: true);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		List<RankingModel> list = new List<RankingModel>();
		Ranking rankingManager;
		RemoteRanking rankingManager2;
		if (!runningAsProxy)
		{
			RankingTuner rankingTuner = new RankingTuner(searchApplication as SearchServiceApplication, searchObjOwner);
			rankingManager = new Ranking(searchApplication as SearchServiceApplication, RankingFilter.Query, searchObjOwner);
			rankingManager2 = null;
			list = rankingTuner.GetAllRankingModels(includeDrafts: true);
			dictionary = rankingTuner.PidToFriendlyNameMap();
			dictionary2 = rankingTuner.FriendlyNameToPidMap();
		}
		else
		{
			RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(searchApplication as SearchServiceApplicationProxy, searchObjOwner);
			rankingManager2 = new RemoteRanking(searchApplication as SearchServiceApplicationProxy, searchObjOwner, RankingFilter.Query);
			rankingManager = null;
			list = remoteRankingTuner.GetAllRankingModels(includeDrafts: true);
			dictionary = remoteRankingTuner.PidToFriendlyNameMap();
			dictionary2 = remoteRankingTuner.FriendlyNameToPidMap();
		}
		RankingModel rankingModel = list.Find((RankingModel x) => x.ID == ModelID);
		if (rankingModel != null)
		{
			if (!runningAsProxy)
			{
				rankingModel.rankingManager = rankingManager;
			}
			else
			{
				rankingModel.rankingManager = rankingManager2;
			}
			string rankingModelXML = rankingModel.RankingModelXML;
			if (rankingModelXML != null)
			{
				RankingModelParser rankingModelParser = new RankingModelParser(rankingModelXML, dictionary2, restrictToLinear);
				List<StaticFeature> staticFeatures = rankingModelParser.TunableStaticFeaturesInModel(dictionary);
				List<DynamicFeature> dynamicFeatures = rankingModelParser.TunableDynamicFeaturesInModel(dictionary);
				mFeaturesOfInterest = searchApplication.SetupRequiredTuningFeatures(searchObjOwner, staticFeatures, dynamicFeatures);
				mFieldsOfInterest = searchApplication.SetupRequiredTuningFields(searchObjOwner, dynamicFeatures);
			}
		}
	}

	internal TermCountFromExtFtrsFeatureSource()
	{
	}

	public virtual QueryDataFeatures ComputeFeatures(QueryDataRaw q)
	{
		QueryDataFeatures queryDataFeatures = new QueryDataFeatures(q);
		foreach (KeyValuePair<int, QueryDocData> qDocDatum in q.QDocData)
		{
			QueryDocData value = qDocDatum.Value;
			queryDataFeatures.QDocData.Add(ComputeTermCountFeatures(q, value));
		}
		return queryDataFeatures;
	}

	public virtual void Reset(QueryDataRaw qdr)
	{
	}

	internal virtual QueryDocDataWithCounts ComputeTermCountFeatures(QueryDataRaw q, QueryDocData d)
	{
		QueryDocDataWithCounts queryDocDataWithCounts = new QueryDocDataWithCounts(q, d);
		queryDocDataWithCounts.DocCounts = new Dictionary<int, CorpusTerm>();
		queryDocDataWithCounts.Counts = new Dictionary<int, Dictionary<int, double>>();
		Fields fields = q.CoffinData.Fields;
		string numQTermsFeatureName = RankerTuningUtils.GetNumQTermsFeatureName();
		int num = q.CoffinData.ExtFeatures.OffsetByName(numQTermsFeatureName);
		int num2 = (int)d.ExtFeatureVector[num];
		List<long> list = new List<long>();
		for (int i = 0; i < num2; i++)
		{
			list.Add(0L);
			queryDocDataWithCounts.Counts.Add(i, new Dictionary<int, double>());
		}
		queryDocDataWithCounts.FieldLengths = new Dictionary<int, int>();
		foreach (Field item in fields)
		{
			List<string> documentCountsFeatureNames = RankerTuningUtils.GetDocumentCountsFeatureNames(item.Name, RankerTuningConstants.MaxNumQueryTerms);
			List<string> numOccsFeatureNames = RankerTuningUtils.GetNumOccsFeatureNames(item.Name, RankerTuningConstants.MaxNumQueryTerms);
			for (int j = 0; j < num2; j++)
			{
				Feature feature = q.CoffinData.ExtFeatures.ByName(documentCountsFeatureNames[j]);
				long num3 = 0L;
				if (feature != null)
				{
					num = q.CoffinData.ExtFeatures.OffsetByID(feature.ID);
					num3 = (long)d.ExtFeatureVector[num];
					if (num3 > list[j])
					{
						list[j] = num3;
					}
				}
				Feature feature2 = q.CoffinData.ExtFeatures.ByName(numOccsFeatureNames[j]);
				int num4 = 0;
				if (feature2 != null)
				{
					num = q.CoffinData.ExtFeatures.OffsetByID(feature2.ID);
					num4 = (int)d.ExtFeatureVector[num];
					queryDocDataWithCounts.Counts[j].Add(item.ID, num4);
				}
			}
			string streamLengthFeatureName = RankerTuningUtils.GetStreamLengthFeatureName(item.Name);
			if (q.CoffinData.ExtFeatures.Contains(streamLengthFeatureName))
			{
				Feature feature3 = q.CoffinData.ExtFeatures.ByName(streamLengthFeatureName);
				int num5 = 0;
				if (feature3 != null)
				{
					num = q.CoffinData.ExtFeatures.OffsetByID(feature3.ID);
					num5 = (int)d.ExtFeatureVector[num];
					queryDocDataWithCounts.FieldLengths.Add(item.ID, num5);
				}
			}
		}
		for (int k = 0; k < num2; k++)
		{
			if (list[k] == 0)
			{
				list[k] = 1L;
			}
			queryDocDataWithCounts.DocCounts.Add(k, new CorpusTerm(k.ToString(), 0, list[k]));
		}
		try
		{
			queryDocDataWithCounts.CheckFields(q, verbose: true);
		}
		catch (FieldLengthTooShortException)
		{
		}
		return queryDocDataWithCounts;
	}

	public virtual CoffinLiteData GetReducedCoffinData(CoffinLiteData completeCoffinData)
	{
		Features features = new Features();
		Fields fields = new Fields();
		foreach (Feature extFeature in completeCoffinData.ExtFeatures)
		{
			if (mFeaturesOfInterest.Contains(extFeature.Name))
			{
				features.Add(extFeature);
			}
		}
		foreach (Field field in completeCoffinData.Fields)
		{
			if (mFieldsOfInterest.Contains(field.Name))
			{
				fields.Add(field);
			}
		}
		return new CoffinLiteData(features, fields, completeCoffinData.Corpus);
	}
}
