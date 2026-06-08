using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinLiteSplitManager
{
	protected ISearchServiceApplication mSearchApplication;

	protected SearchObjectOwner mSearchObjectOwner;

	protected bool mRunningAsProxy;

	protected Guid mModelId;

	protected int mQuerySetId;

	protected bool mRestrictToLinear;

	protected RankMetricSource mRankMetricSrc;

	protected ISearchAppFeatureSource mFeatureSrc;

	protected CoffinLiteData mCoffinData;

	private int mNumQueriesLoaded;

	protected int[] mGains;

	protected int mNumFolds;

	private int mFoldSplitShift;

	protected Dictionary<int, SplitSet> mSplitSets = new Dictionary<int, SplitSet>();

	protected List<SplitParams> mSplitSpecs;

	protected int[] mDoFolds;

	protected int mMaxNumQueries;

	protected double mZeroRateQuery;

	protected double mZeroRateQDoc;

	internal ISearchServiceApplication SearchApplication => mSearchApplication;

	internal SearchObjectOwner SearchObjectOwner => mSearchObjectOwner;

	internal bool RunningAsProxy => mRunningAsProxy;

	internal Guid ModelId => mModelId;

	internal int QuerySetId => mQuerySetId;

	internal bool RestrictToLinear => mRestrictToLinear;

	internal RankMetricSource RnkMetricSrc => mRankMetricSrc;

	internal ISearchAppFeatureSource FeatureSrc => mFeatureSrc;

	internal CoffinLiteData CoffinData => mCoffinData;

	internal int NumQueriesLoaded => mNumQueriesLoaded;

	internal int NumFolds => mNumFolds;

	internal int[] Gains => mGains;

	internal bool DoFold(int foldID)
	{
		int[] array = mDoFolds;
		foreach (int num in array)
		{
			if (foldID == num)
			{
				return true;
			}
		}
		return false;
	}

	public CoffinLiteSplitManager(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid modelID, bool restrictToLinear, int querySetId, int maxNumQueries, int maxNumRandoms, double zeroRateQuery = 0.0, double zeroRateQDoc = 0.0)
	{
		mSearchApplication = searchApp;
		mRunningAsProxy = runningAsProxy;
		Init(searchObjOwner, modelID, restrictToLinear, querySetId, maxNumQueries, maxNumRandoms, zeroRateQuery, zeroRateQDoc);
	}

	protected void Init(SearchObjectOwner searchObjOwner, Guid modelID, bool restrictToLinear, int querySetId, int maxNumQueries, int maxNumRandoms, double zeroRateQuery, double zeroRateQDoc)
	{
		mSearchObjectOwner = searchObjOwner;
		SearchObjectAccessChecker searchObjectAccessChecker = new SearchObjectAccessChecker();
		searchObjectAccessChecker.CheckChildFarmRights(mSearchObjectOwner, SearchObjectRight.Read, throwException: true);
		mModelId = modelID;
		mRestrictToLinear = restrictToLinear;
		mQuerySetId = querySetId;
		mMaxNumQueries = maxNumQueries;
		mZeroRateQuery = zeroRateQuery;
		mZeroRateQDoc = zeroRateQDoc;
		mSplitSpecs = new List<SplitParams>();
		mSplitSpecs.Add(new SplitParams(0, mMaxNumQueries));
		mNumFolds = 1;
		mDoFolds = new int[1];
		mDoFolds[0] = 0;
		mFoldSplitShift = 0;
		mGains = RankerTuningConstants.DefaultGainsVector;
		mSplitSets[0] = new SplitSet("Train", 0, 0, 1, maxNumRandoms);
		mRankMetricSrc = new RankMetricSource(0, RankerTuningConstants.DefaultGainsVector, RankerTuningConstants.DefaultRankCoefficients, 10);
		mFeatureSrc = new TermCountFromExtFtrsFeatureSource();
		mFeatureSrc.Init(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mRestrictToLinear);
		CoffinLiteQuerySet coffinLiteQuerySet = new CoffinLiteQuerySet(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mQuerySetId, mFeatureSrc, mZeroRateQuery, mZeroRateQDoc);
		mCoffinData = mFeatureSrc.GetReducedCoffinData(coffinLiteQuerySet.CoffinData);
	}

	protected List<QueryDataFeatures> LoadSplits(ISearchAppFeatureSource ifs, SplitSet splitSet, int foldID)
	{
		List<QueryDataFeatures> list = new List<QueryDataFeatures>();
		for (int i = 0; i < splitSet.NumSplits; i++)
		{
			int index = (splitSet.StartSplit + i + foldID * mFoldSplitShift) % mSplitSpecs.Count;
			list.AddRange(LoadSplit(ifs, mSplitSpecs[index], splitSet));
		}
		return list;
	}

	protected List<QueryDataFeatures> LoadSplit(ISearchAppFeatureSource ifs, SplitParams sps, SplitSet splitSet)
	{
		List<QueryDataFeatures> list = new List<QueryDataFeatures>();
		int num = 0;
		CoffinLiteQuerySet coffinLiteQuerySet = new CoffinLiteQuerySet(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mQuerySetId, ifs, mZeroRateQuery, mZeroRateQDoc);
		num = 0;
		foreach (QueryData item in coffinLiteQuerySet)
		{
			if (ifs != null && item.OK && mRankMetricSrc.MaxGain(item) != 0)
			{
				list.Add((QueryDataFeatures)item);
				num++;
				mNumQueriesLoaded++;
			}
			if (num >= mMaxNumQueries)
			{
				break;
			}
		}
		if (splitSet.MaxNumRandoms >= 0)
		{
			SubsampleRandoms(list, splitSet.MaxNumRandoms);
		}
		return list;
	}

	internal void SubsampleRandoms(List<QueryDataFeatures> queryChunks, int maxNumRandoms)
	{
		for (int i = 0; i < queryChunks.Count; i++)
		{
			Dictionary<int, TuningJudgementLabels> judgementsByDocID = queryChunks[i].JudgementsByDocID;
			int num = 0;
			List<int> list = new List<int>();
			List<double> list2 = new List<double>();
			Random random = new Random(0);
			foreach (KeyValuePair<int, TuningJudgementLabels> item in judgementsByDocID)
			{
				if (item.Value == TuningJudgementLabels.Unjudged)
				{
					num++;
					list.Add(item.Key);
					list2.Add(random.NextDouble());
				}
			}
			if (num <= maxNumRandoms)
			{
				continue;
			}
			int[] array = list.ToArray();
			double[] keys = list2.ToArray();
			Array.Sort(keys, array);
			List<long> list3 = new List<long>();
			for (int j = 0; j < maxNumRandoms; j++)
			{
				list3.Add(array[j]);
			}
			List<QueryDocData> list4 = new List<QueryDocData>();
			for (int k = 0; k < queryChunks[i].QDocData.Count; k++)
			{
				QueryDocData queryDocData = queryChunks[i].QDocData[k];
				if ((judgementsByDocID[queryDocData.DocID] != TuningJudgementLabels.Unjudged && judgementsByDocID[queryDocData.DocID] != TuningJudgementLabels.BrokenLink) || list3.Contains(queryDocData.DocID))
				{
					list4.Add(queryDocData);
				}
			}
			queryChunks[i].QDocData = list4;
		}
	}

	internal Dictionary<int, SplitSet> GetTVTQSets(int foldID)
	{
		foreach (SplitSet value in mSplitSets.Values)
		{
			value.QueryDataFeatures = LoadSplits(mFeatureSrc, value, foldID);
		}
		return mSplitSets;
	}

	internal ISearchAppFeatureSource CreateFeatureSrcByReflection()
	{
		string typeName = "Microsoft.Office.Server.Search.RankerTuning.TermCountFromExtFtrsFeatureSource,Microsoft.Office.Server.Search";
		Type type = Type.GetType(typeName, throwOnError: true);
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		ISearchAppFeatureSource searchAppFeatureSource = (ISearchAppFeatureSource)constructor.Invoke(null);
		searchAppFeatureSource.Init(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mRestrictToLinear);
		return searchAppFeatureSource;
	}
}
