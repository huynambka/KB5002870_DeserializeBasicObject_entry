using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinLiteQuerySet : IEnumerable, IEnumerator, IDisposable
{
	protected ISearchServiceApplication mSearchApplication;

	protected bool mRunningAsProxy;

	protected RemoteRankingTuner mRemoteRankingTuner;

	protected RankingTuner mRankingTuner;

	protected Guid mModelId;

	protected Guid mTenantId;

	protected SearchObjectOwner mSearchObjectOwner;

	protected int mQuerySetId;

	protected List<int> mTuningQueryIds;

	protected CoffinLiteData mCompleteCoffinData;

	protected CoffinLiteData mSparseCoffinData;

	protected long mBigN;

	internal ISearchAppFeatureSource mFeatureSrc;

	protected int mQueryOffset;

	protected QueryData mCurrent;

	private double mZeroRateQDoc;

	private double mZeroRateQuery;

	private Random mZeroRand;

	private Dictionary<int, double> mFeaturesToFix;

	protected int mFirstSuccessfullyLoadedQueryOffset;

	internal Guid ModelId => mModelId;

	internal Guid TenantId => mTenantId;

	internal int QuerySetId => mQuerySetId;

	internal CoffinLiteData CoffinData => mSparseCoffinData;

	public object Current => mCurrent;

	internal bool IsFirst => mQueryOffset == mFirstSuccessfullyLoadedQueryOffset;

	internal CoffinLiteQuerySet(ISearchServiceApplication searchApplication, SearchObjectOwner searchObjectOwner, bool runningAsProxy, Guid rankingModelId, int querySetId, ISearchAppFeatureSource fs, double zeroRateQuery = 0.0, double zeroRateQDoc = 0.0)
	{
		mFeatureSrc = fs;
		mSearchApplication = searchApplication;
		mRunningAsProxy = runningAsProxy;
		Init(searchObjectOwner, rankingModelId, querySetId, fs, zeroRateQuery, zeroRateQDoc);
	}

	protected void Init(SearchObjectOwner searchObjectOwner, Guid rankingModelId, int querySetId, ISearchAppFeatureSource fs, double zeroRateQuery = 0.0, double zeroRateQDoc = 0.0)
	{
		mQuerySetId = querySetId;
		mFeatureSrc = fs;
		mSearchObjectOwner = searchObjectOwner;
		mModelId = rankingModelId;
		mSearchObjectOwner = searchObjectOwner;
		Reset();
		List<TuningQuery> queriesInQuerySet;
		if (mRunningAsProxy)
		{
			mRankingTuner = null;
			mRemoteRankingTuner = new RemoteRankingTuner(mSearchApplication as SearchServiceApplicationProxy, mSearchObjectOwner);
			queriesInQuerySet = mRemoteRankingTuner.GetQueriesInQuerySet(querySetId);
		}
		else
		{
			mRemoteRankingTuner = null;
			mRankingTuner = new RankingTuner(mSearchApplication as SearchServiceApplication, mSearchObjectOwner);
			queriesInQuerySet = mRankingTuner.GetQueriesInQuerySet(querySetId);
		}
		mTuningQueryIds = new List<int>();
		foreach (TuningQuery item in queriesInQuerySet)
		{
			mTuningQueryIds.Add(item.QueryId);
		}
		LoadCoffinData();
		mFeaturesToFix = new Dictionary<int, double>();
		string[] array = new string[14]
		{
			"QLogClicks", "QLogSkips", "QLogLastClicks", "EventRate", "NumberOfOccurrences_QLogClickedText_0", "NumberOfOccurrences_QLogClickedText_1", "NumberOfOccurrences_QLogClickedText_2", "NumberOfOccurrences_QLogClickedText_3", "NumberOfOccurrences_QLogClickedText_4", "NumberOfOccurrences_QLogClickedText_5",
			"NumberOfOccurrences_QLogClickedText_6", "NumberOfOccurrences_QLogClickedText_7", "NumberOfOccurrences_QLogClickedText_8", "NumberOfOccurrences_QLogClickedText_9"
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			double value = ((text == "EventRate") ? 0.0005 : 0.0);
			if (CoffinData.ExtFeatures.Contains(text))
			{
				mFeaturesToFix.Add(CoffinData.ExtFeatures.OffsetByName(text), value);
			}
		}
		mZeroRateQuery = zeroRateQuery;
		mZeroRateQDoc = zeroRateQDoc;
		mZeroRand = new Random(0);
	}

	public void Dispose()
	{
	}

	internal QueryData LoadQuery(int qid)
	{
		TuningQuery tuningQuery = FillTuningQuery(qid);
		QueryData queryData = null;
		QueryDataRaw queryDataRaw = FillQueryData(tuningQuery);
		FillQueryDocData(tuningQuery, queryDataRaw);
		if (mFeatureSrc != null)
		{
			mFeatureSrc.Reset(queryDataRaw);
			return mFeatureSrc.ComputeFeatures(queryDataRaw);
		}
		return queryDataRaw;
	}

	internal QueryDataRaw LoadNextQuery(bool isFirst)
	{
		if (mQueryOffset >= mTuningQueryIds.Count)
		{
			return null;
		}
		TuningQuery tuningQuery = FillTuningQuery(mTuningQueryIds[mQueryOffset]);
		QueryDataRaw queryDataRaw = FillQueryData(tuningQuery);
		double zeroRateQDoc = ((mZeroRand.NextDouble() < mZeroRateQuery) ? mZeroRateQDoc : (-1.0));
		FillQueryDocData(tuningQuery, queryDataRaw, zeroRateQDoc);
		ExamineCoffinData(queryDataRaw, isFirst);
		return queryDataRaw;
	}

	protected void LoadCoffinData()
	{
		Features featuresFromDB;
		Fields fieldsFromDB;
		if (mRunningAsProxy)
		{
			featuresFromDB = mRemoteRankingTuner.GetFeaturesFromDB();
			fieldsFromDB = mRemoteRankingTuner.GetFieldsFromDB();
		}
		else
		{
			CoffinHelper coffinHelper = new CoffinHelper(mSearchApplication as SearchServiceApplication, mSearchObjectOwner);
			featuresFromDB = coffinHelper.GetFeaturesFromDB();
			fieldsFromDB = coffinHelper.GetFieldsFromDB();
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (Feature item in featuresFromDB)
		{
			dictionary.Add(item.ID, item.Name);
		}
		mCompleteCoffinData = new CoffinLiteData(featuresFromDB, fieldsFromDB);
		mSparseCoffinData = mFeatureSrc.GetReducedCoffinData(mCompleteCoffinData);
	}

	protected void ExamineCoffinData(QueryDataRaw qd, bool isFirst)
	{
		Features extFeatures = mSparseCoffinData.ExtFeatures;
		Fields fields = mSparseCoffinData.Fields;
		string numDocsFeatureName = RankerTuningUtils.GetNumDocsFeatureName();
		int num = extFeatures.OffsetByName(numDocsFeatureName);
		long num2 = 0L;
		bool flag = true;
		foreach (QueryDocData value in qd.QDocData.Values)
		{
			if (flag)
			{
				num2 = (long)value.ExtFeatureVector[num];
				if (isFirst)
				{
					foreach (Field item in fields)
					{
						string aVDLFeatureName = RankerTuningUtils.GetAVDLFeatureName(item.Name);
						int num3 = extFeatures.OffsetByName(aVDLFeatureName);
						item.AvgLength = value.ExtFeatureVector[num3];
					}
				}
				flag = false;
				continue;
			}
			foreach (Field item2 in fields)
			{
				string aVDLFeatureName2 = RankerTuningUtils.GetAVDLFeatureName(item2.Name);
				int num4 = extFeatures.OffsetByName(aVDLFeatureName2);
				item2.AvgLength = Math.Max(item2.AvgLength, value.ExtFeatureVector[num4]);
			}
		}
		if (isFirst)
		{
			mBigN = num2;
			Guid searchServiceApplicationId = mSearchApplication.GetSearchServiceApplicationInfo().SearchServiceApplicationId;
			Corpus corpus = new Corpus(searchServiceApplicationId.ToString(), searchServiceApplicationId, mBigN);
			mCompleteCoffinData.Corpus = corpus;
			mSparseCoffinData.Corpus = corpus;
		}
		else if (mBigN < num2)
		{
			mBigN = num2;
			mCompleteCoffinData.Corpus.NumDocs = num2;
			mSparseCoffinData.Corpus.NumDocs = num2;
		}
		qd.CoffinData = mSparseCoffinData;
	}

	protected TuningQuery FillTuningQuery(int tuningQueryId)
	{
		if (mRunningAsProxy)
		{
			TuningQuery tuningQuery = mRemoteRankingTuner.GetTuningQuery(tuningQueryId);
			tuningQuery.Documents = mRemoteRankingTuner.GetJudgementsForTuningQuery(tuningQueryId);
			return tuningQuery;
		}
		TuningQuery tuningQuery2 = mRankingTuner.GetTuningQuery(tuningQueryId);
		tuningQuery2.Documents = mRankingTuner.GetJudgementsForTuningQuery(tuningQueryId);
		return tuningQuery2;
	}

	protected QueryDataRaw FillQueryData(TuningQuery tuningQuery)
	{
		return new QueryDataRaw(mSparseCoffinData, tuningQuery);
	}

	protected void FillQueryDocData(TuningQuery tuningQuery, QueryDataRaw qd, double zeroRateQDoc = -1.0)
	{
		foreach (JudgedDocument document in tuningQuery.Documents)
		{
			if (!qd.QDocData.ContainsKey(document.DocId))
			{
				qd.QDocData.Add(document.DocId, new QueryDocData(document));
			}
			qd.QDocData[document.DocId].ExtFeatureVector = new double[qd.CoffinData.ExtFeatures.Count];
		}
		Features extFeatures = mSparseCoffinData.ExtFeatures;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (QueryDocData value in qd.QDocData.Values)
		{
			if (!FillExtFeatureVector(tuningQuery.QueryId, value, extFeatures))
			{
				hashSet.Add(value.DocID);
			}
		}
		foreach (int item in hashSet)
		{
			qd.QDocData.Remove(item);
			qd.JudgementsByDocID.Remove(item);
		}
		foreach (QueryDocData value2 in qd.QDocData.Values)
		{
			if (!(mZeroRand.NextDouble() < zeroRateQDoc))
			{
				continue;
			}
			foreach (KeyValuePair<int, double> item2 in mFeaturesToFix)
			{
				if (extFeatures.Contains(item2.Key))
				{
					value2.ExtFeatureVector[item2.Key] = item2.Value;
				}
			}
		}
	}

	internal bool FillExtFeatureVector(int QueryId, QueryDocData qdd, Features features)
	{
		FillQDocExtFeatureVectorWithDefaults(qdd, features);
		int num = FillStaticFeaturesForDoc(qdd, features);
		int num2 = FillDynamicFeaturesForDoc(QueryId, qdd, features);
		if (num == 0)
		{
			return num2 != 0;
		}
		return true;
	}

	private void FillQDocExtFeatureVectorWithDefaults(QueryDocData qdd, Features features)
	{
		foreach (KeyValuePair<int, double> item in GetDefaultValsByFeatureID(features))
		{
			int num = features.OffsetByID(item.Key);
			qdd.ExtFeatureVector[num] = item.Value;
		}
	}

	private int FillStaticFeaturesForDoc(QueryDocData qdd, Features features)
	{
		Dictionary<int, double> dictionary = ((!mRunningAsProxy) ? mRankingTuner.GetStaticFeaturesForDoc(qdd.DocID) : mRemoteRankingTuner.GetStaticFeaturesForDoc(qdd.DocID));
		int num = 0;
		foreach (KeyValuePair<int, double> item in dictionary)
		{
			int key = item.Key;
			double value = item.Value;
			if (features.ContainsID(key))
			{
				int num2 = features.OffsetByID(key);
				qdd.ExtFeatureVector[num2] = value;
				num++;
			}
		}
		return num;
	}

	private int FillDynamicFeaturesForDoc(int QueryId, QueryDocData qdd, Features features)
	{
		Dictionary<int, double> dictionary = ((!mRunningAsProxy) ? mRankingTuner.GetDynamicFeaturesForQDoc(QueryId, qdd.DocID) : mRemoteRankingTuner.GetDynamicFeaturesForQDoc(QueryId, qdd.DocID));
		int num = 0;
		foreach (KeyValuePair<int, double> item in dictionary)
		{
			int key = item.Key;
			double value = item.Value;
			if (features.ContainsID(key))
			{
				int num2 = features.OffsetByID(key);
				qdd.ExtFeatureVector[num2] = value;
				num++;
			}
		}
		return num;
	}

	private Dictionary<int, double> GetDefaultValsByFeatureID(Features features)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (Feature feature in features)
		{
			if (!dictionary.ContainsKey(feature.ID))
			{
				dictionary.Add(feature.ID, feature.DefaultValue);
			}
		}
		return dictionary;
	}

	public virtual void Reset()
	{
		mCurrent = null;
		mQueryOffset = -1;
		mFirstSuccessfullyLoadedQueryOffset = -1;
		mBigN = 0L;
	}

	public virtual bool MoveNext()
	{
		QueryDataRaw queryDataRaw = null;
		mQueryOffset++;
		try
		{
			queryDataRaw = LoadNextQuery(mFirstSuccessfullyLoadedQueryOffset < 0);
		}
		catch (Exception)
		{
			mCurrent.OK = false;
			return queryDataRaw != null;
		}
		if (queryDataRaw != null)
		{
			if (mFeatureSrc != null)
			{
				if (mFirstSuccessfullyLoadedQueryOffset < 0)
				{
					mFeatureSrc.Reset(queryDataRaw);
				}
				try
				{
					mCurrent = mFeatureSrc.ComputeFeatures(queryDataRaw);
				}
				catch (CoffinException)
				{
					mCurrent = queryDataRaw;
					mCurrent.OK = false;
					return queryDataRaw != null;
				}
			}
			else
			{
				mCurrent = queryDataRaw;
			}
		}
		if (mFirstSuccessfullyLoadedQueryOffset < 0)
		{
			mFirstSuccessfullyLoadedQueryOffset = mQueryOffset;
		}
		return queryDataRaw != null;
	}

	public IEnumerator GetEnumerator()
	{
		return this;
	}
}
