using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class TuningEvaluationHelper
{
	protected SearchServiceApplicationProxy mSearchApplicationProxy;

	protected SearchObjectOwner mSearchObjectOwner;

	protected SearchObjectAccessChecker mAccessChecker;

	protected Guid mSourceId;

	protected List<Guid> mModelsOfInterest;

	internal TuningEvaluationHelper(SearchServiceApplicationProxy searchApplicationProxy, SearchObjectOwner searchObjectOwner, Guid SourceId, List<Guid> ModelsOfInterest)
	{
		mSearchApplicationProxy = searchApplicationProxy;
		mSearchObjectOwner = searchObjectOwner;
		mSourceId = SourceId;
		mModelsOfInterest = ModelsOfInterest;
		mAccessChecker = new SearchObjectAccessChecker();
		mAccessChecker.CheckChildFarmRights(mSearchObjectOwner, SearchObjectRight.Read, throwException: true);
	}

	internal Dictionary<Guid, double> ConductEvaluationRun(int querySetId, DisplayMetrics MetricType, int NumResults, out double judgementCoverage)
	{
		Dictionary<Guid, double> dictionary = new Dictionary<Guid, double>();
		Dictionary<Guid, int> dictionary2 = new Dictionary<Guid, int>();
		judgementCoverage = -1.0;
		List<TuningQuery> queriesInQuerySet = mSearchApplicationProxy.GetQueriesInQuerySet(mSearchObjectOwner, querySetId);
		int count = queriesInQuerySet.Count;
		if (count == 0)
		{
			return new Dictionary<Guid, double>();
		}
		int num = 0;
		do
		{
			try
			{
				TuningQuery tuningQuery = queriesInQuerySet[num];
				int queryId = tuningQuery.QueryId;
				double judgementCoverage2 = 0.0;
				Dictionary<Guid, double> dictionary3 = ConductEvaluation(queryId, MetricType, NumResults, out judgementCoverage2);
				foreach (Guid item in mModelsOfInterest)
				{
					if (dictionary3.ContainsKey(item) && dictionary3[item] != -1.0)
					{
						if (!dictionary.ContainsKey(item))
						{
							dictionary.Add(item, 0.0);
							dictionary2.Add(item, 0);
						}
						dictionary[item] += dictionary3[item];
						dictionary2[item]++;
					}
				}
				if (judgementCoverage2 != -1.0)
				{
					if (judgementCoverage == -1.0)
					{
						judgementCoverage = judgementCoverage2;
					}
					else
					{
						judgementCoverage += judgementCoverage2;
					}
				}
				num++;
			}
			catch (ThreadAbortException)
			{
				Thread.ResetAbort();
			}
		}
		while (num < count);
		foreach (Guid item2 in mModelsOfInterest)
		{
			if (dictionary.ContainsKey(item2) && dictionary2[item2] != 0)
			{
				dictionary[item2] /= dictionary2[item2];
			}
		}
		if (judgementCoverage != -1.0 && dictionary.ContainsKey(mModelsOfInterest[0]) && dictionary2[mModelsOfInterest[0]] != 0)
		{
			judgementCoverage /= dictionary2[mModelsOfInterest[0]];
		}
		LogEvaluationRun(querySetId, dictionary, judgementCoverage);
		return dictionary;
	}

	internal void LogEvaluationRun(int querySetId, Dictionary<Guid, double> evalMetrics, double judgementCoverage)
	{
		mAccessChecker.CheckChildFarmRights(mSearchObjectOwner, SearchObjectRight.Manage, throwException: true);
		foreach (Guid item in mModelsOfInterest)
		{
			if (evalMetrics.ContainsKey(item))
			{
				mSearchApplicationProxy.LogEvaluationRun(mSearchObjectOwner, item, querySetId, DisplayMetrics.DCGAt5, evalMetrics[item]);
			}
		}
		mSearchApplicationProxy.LogEvaluationRun(mSearchObjectOwner, mModelsOfInterest[0], querySetId, DisplayMetrics.JudgementCoverage, judgementCoverage);
	}

	internal Dictionary<Guid, double> ConductEvaluation(int tuningQueryId, DisplayMetrics MetricType, int NumResults, out double judgementCoverage)
	{
		TuningQuery tuningQuery = mSearchApplicationProxy.GetTuningQuery(mSearchObjectOwner, tuningQueryId);
		tuningQuery.ContextValues = mSearchApplicationProxy.GetContextValuesForTuningQuery(mSearchObjectOwner, tuningQueryId);
		List<JudgedDocument> judgementsForTuningQuery = mSearchApplicationProxy.GetJudgementsForTuningQuery(mSearchObjectOwner, tuningQueryId);
		Dictionary<Guid, double> dictionary = new Dictionary<Guid, double>();
		judgementCoverage = 0.0;
		Dictionary<int, JudgedDocument> dictionary2 = new Dictionary<int, JudgedDocument>();
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		foreach (JudgedDocument item in judgementsForTuningQuery)
		{
			string url = item.Url;
			int num = item.DocId;
			if (!dictionary3.ContainsKey(url))
			{
				dictionary3.Add(url, num);
			}
			else
			{
				int num2 = dictionary3[url];
				if (dictionary2.ContainsKey(num2) && (short)item.LabelId > (short)dictionary2[num2].LabelId)
				{
					num = num2;
				}
			}
			if (dictionary2.ContainsKey(num))
			{
				if ((short)item.LabelId > (short)dictionary2[num].LabelId)
				{
					dictionary2[num].LabelId = item.LabelId;
				}
			}
			else
			{
				dictionary2.Add(num, item);
			}
		}
		Dictionary<Guid, Dictionary<int, JudgedDocument>> dictionary4 = new Dictionary<Guid, Dictionary<int, JudgedDocument>>();
		foreach (Guid item2 in mModelsOfInterest)
		{
			dictionary4.Add(item2, new Dictionary<int, JudgedDocument>());
		}
		try
		{
			RemoteKeywordQueryHelper remoteKeywordQueryHelper = new RemoteKeywordQueryHelper(mSearchApplicationProxy, mSearchObjectOwner);
			foreach (Guid item3 in mModelsOfInterest)
			{
				List<string> orderedRelevantResultUrls = remoteKeywordQueryHelper.GetOrderedRelevantResultUrls(tuningQuery, item3, mSourceId, NumResults);
				if (orderedRelevantResultUrls == null || orderedRelevantResultUrls.Count <= 0)
				{
					continue;
				}
				int num3 = 0;
				foreach (string item4 in orderedRelevantResultUrls)
				{
					string text;
					if (JudgedDocument.NormalizeUrl)
					{
						try
						{
							text = UrlNormalizationUtils.NormalizeUrl(item4);
						}
						catch (UriFormatException)
						{
							text = item4;
						}
					}
					else
					{
						text = item4;
					}
					int num4 = -1;
					if (dictionary3.ContainsKey(text))
					{
						num4 = dictionary3[text];
					}
					else
					{
						num4 = mSearchApplicationProxy.AddTuningDocument(mSearchObjectOwner, text);
						dictionary3.Add(text, num4);
					}
					if (num4 != -1)
					{
						JudgedDocument judgedDocument = null;
						if (!dictionary2.ContainsKey(num4))
						{
							mSearchApplicationProxy.AddSingleJudgementForTuningQuery(mSearchObjectOwner, tuningQueryId, num4, 0);
							judgedDocument = new JudgedDocument(num4, text, TuningJudgementLabels.Unjudged, tuningQueryId);
						}
						else
						{
							judgedDocument = dictionary2[num4];
						}
						dictionary4[item3].Add(num3, judgedDocument);
						num3++;
					}
				}
				int num5 = int.MaxValue;
				foreach (KeyValuePair<int, JudgedDocument> item5 in dictionary2)
				{
					if (!dictionary4[item3].ContainsKey(item5.Key))
					{
						dictionary4[item3].Add(num5, item5.Value);
						num5--;
					}
				}
			}
		}
		catch (FaultException<ExceptionDetail> ex2)
		{
			throw ex2;
		}
		catch
		{
			return dictionary;
		}
		foreach (KeyValuePair<Guid, Dictionary<int, JudgedDocument>> item6 in dictionary4)
		{
			double num6 = RankerTuningUtils.CalculateMetric(item6.Value, MetricType);
			if (num6 != -1.0)
			{
				dictionary.Add(item6.Key, num6);
			}
		}
		List<JudgedDocument> list = new List<JudgedDocument>();
		Dictionary<int, JudgedDocument> dictionary5 = dictionary4[mModelsOfInterest[0]];
		for (int i = 0; i < 10; i++)
		{
			if (dictionary5.ContainsKey(i))
			{
				list.Add(dictionary5[i]);
			}
		}
		judgementCoverage = RankerTuningUtils.CalculateJudgementCoverage(list);
		LogEvaluation(tuningQueryId, dictionary, judgementCoverage);
		return dictionary;
	}

	internal void LogEvaluation(int queryId, Dictionary<Guid, double> evalMetrics, double judgementCoverage)
	{
		mAccessChecker.CheckChildFarmRights(mSearchObjectOwner, SearchObjectRight.Manage, throwException: true);
		foreach (Guid item in mModelsOfInterest)
		{
			if (evalMetrics.ContainsKey(item))
			{
				mSearchApplicationProxy.LogEvaluation(mSearchObjectOwner, item, queryId, DisplayMetrics.DCGAt5, evalMetrics[item]);
			}
		}
		mSearchApplicationProxy.LogEvaluation(mSearchObjectOwner, mModelsOfInterest[0], queryId, DisplayMetrics.JudgementCoverage, judgementCoverage);
	}
}
