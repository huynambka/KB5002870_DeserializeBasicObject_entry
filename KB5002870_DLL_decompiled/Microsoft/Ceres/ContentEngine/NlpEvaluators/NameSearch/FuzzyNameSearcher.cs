using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

internal sealed class FuzzyNameSearcher : FuzzyNameSearch, IFuzzySearcher, IDisposable
{
	private Dictionary<string, CCANameProjector> m_localeToProjectorMapping;

	private CCAMemoryContainer m_ccaMemoryContainer;

	private object lockProjectorObject;

	private object lockBootStrappingObject;

	private static string componentName = typeof(FuzzyNameSearcher).Name;

	private bool m_disposed;

	private object LockProjectorObject
	{
		get
		{
			if (lockProjectorObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockProjectorObject, value, null);
			}
			return lockProjectorObject;
		}
	}

	private object LockBootStrappingObject
	{
		get
		{
			if (lockBootStrappingObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockBootStrappingObject, value, null);
			}
			return lockBootStrappingObject;
		}
	}

	public FuzzyNameSearcher(IEvaluationService service, IOperatorDecorator decorator)
	{
		m_ccaMemoryContainer = new CCAMemoryContainer(service, decorator);
		m_localeToProjectorMapping = new Dictionary<string, CCANameProjector>();
	}

	private List<MinedTerm> SuggestionsMatching(List<MinedTerm> minedCandidates, string originalQuery, CCANameSearch ccaNameSearcher)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		DateTime dateTime = DateTime.MinValue;
		Dictionary<int, double> dictionary = null;
		bool flag = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200);
		int num = ((FuzzyNameSearch)this).CountCandidatesToPostProcess(((CCANameSearch)ccaNameSearcher).Level0PostProcessTopCandidates, ((CCANameSearch)ccaNameSearcher).Level1PostProcessTopCandidates, minedCandidates.Count);
		if (((CCANameSearch)ccaNameSearcher).UsePrefixMatch)
		{
			if (flag)
			{
				dateTime = DateTime.UtcNow;
			}
			try
			{
				Trie val = new Trie();
				for (int i = 0; i < num; i++)
				{
					val.AddString(minedCandidates[i].CandidateTerm, (object)new QuerySuggestionsTerm(i, 0.0));
				}
				List<List<object>> list = val.PrefixSearch(originalQuery);
				if (list != null && list.Count > 0)
				{
					dictionary = ((FuzzyNameSearch)this).GetPrefixMatches(list);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2458000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception: {0} encountered while attempting to create prefix tree for query. Query Suggestions for this term will be inconsistent. StackTrace: {1}", new object[2]
				{
					ex.GetType(),
					ex.StackTrace
				});
			}
			if (flag)
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow - dateTime;
				ULS.SendTraceTag(2458001u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : QuerySuggestion_WatchAnalysis took time: {0} Milliseconds to Build and search Trie for Candidate count :{1}.", new object[2] { timeSpan.TotalMilliseconds, num });
			}
		}
		List<MinedTerm> list2 = new List<MinedTerm>();
		for (int j = 0; j < num; j++)
		{
			MinedTerm val2 = minedCandidates[j];
			if (val2 == null || !val2.IsComparable)
			{
				continue;
			}
			double num2 = 0.0;
			if (((CCANameSearch)ccaNameSearcher).UseJaroWinker)
			{
				num2 = ((CCANameSearch)ccaNameSearcher).JaroWinkerFactor * FuzzyNameSearch.jaroWinkerDistance.Invoke(Utilities.GetJaroWinkerDistance_word(originalQuery, val2.CandidateTerm));
				if (num2 < ((CCANameSearch)ccaNameSearcher).JaroDistanceThreshold(1))
				{
					continue;
				}
			}
			int num3 = val2.TermCount;
			if (num3 == 0)
			{
				num3 = Utilities.CountTokens(val2.CandidateTerm);
				if (num3 == 0)
				{
					continue;
				}
			}
			double num4 = 0.0;
			if (dictionary != null && dictionary.ContainsKey(j))
			{
				num4 = ((CCANameSearch)ccaNameSearcher).PrefixMatchFactor * FuzzyNameSearch.prefixDistance.Invoke(dictionary[j] / (double)num3);
			}
			double num5 = 0.0;
			num5 = ((CCANameSearch)ccaNameSearcher).GeometricSimilarityFactor * val2.Confidence + num2 + num4;
			val2.GeomSimilarity = ((val2.Confidence > Constants.MaximumGeometricSimilarity) ? Constants.MaximumGeometricSimilarity : val2.Confidence);
			val2.Confidence = num5;
			list2.Add(val2);
		}
		List<MinedTerm> list3 = null;
		if (list2.Count > 0)
		{
			int num6 = ((((CCANameSearch)ccaNameSearcher).FetchTopResults > list2.Count) ? list2.Count : ((CCANameSearch)ccaNameSearcher).FetchTopResults);
			list3 = new List<MinedTerm>();
			list2.Sort();
			double num7 = list2[0].GeomSimilarity * ((CCANameSearch)ccaNameSearcher).RelativeSimilarityCutoffThreshold;
			for (int k = 0; k < num6; k++)
			{
				if (list2[k] != null && list2[k].Confidence != 0.0)
				{
					double num8 = list2[k].Confidence / list2[0].Confidence;
					if (num8 < num7)
					{
						break;
					}
					list3.Add(new MinedTerm(list2[k].CandidateTerm, num8));
				}
			}
		}
		return list3;
	}

	private List<MinedTerm> RestrictiveMatching(List<MinedTerm> minedCandidates, string originalQuery, CCANameSearch ccaNameSearcher)
	{
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Expected O, but got Unknown
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Expected O, but got Unknown
		string[] array = Utilities.Tokenize(originalQuery);
		Dictionary<int, MinedTerm> dictionary = null;
		Dictionary<string, HashSet<int>> dictionary2 = null;
		List<MinedTerm> list = new List<MinedTerm>();
		bool flag = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length >= ((CCANameSearch)ccaNameSearcher).MinimumTokenCharactersForFuzzy)
			{
				continue;
			}
			flag = true;
			if (dictionary2 == null)
			{
				dictionary = new Dictionary<int, MinedTerm>();
				dictionary2 = new Dictionary<string, HashSet<int>>();
				for (int j = 0; j < minedCandidates.Count; j++)
				{
					dictionary.Add(j, minedCandidates[j]);
					string[] array3 = Utilities.Tokenize(minedCandidates[j].CandidateTerm);
					string[] array4 = array3;
					foreach (string key in array4)
					{
						if (!dictionary2.ContainsKey(key))
						{
							dictionary2.Add(key, new HashSet<int>());
							dictionary2[key].Add(j);
						}
						else if (!dictionary2[key].Contains(j))
						{
							dictionary2[key].Add(j);
						}
					}
				}
			}
			if (!dictionary2.ContainsKey(text))
			{
				continue;
			}
			HashSet<int> hashSet = dictionary2[text];
			foreach (int item2 in hashSet)
			{
				MinedTerm item = dictionary[item2];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (flag)
		{
			if (list.Count <= 0)
			{
				return null;
			}
			minedCandidates = list;
		}
		int num = ((FuzzyNameSearch)this).CountCandidatesToPostProcess(((CCANameSearch)ccaNameSearcher).Level0PostProcessTopCandidates, ((CCANameSearch)ccaNameSearcher).Level1PostProcessTopCandidates, minedCandidates.Count);
		List<MinedTerm> list2 = new List<MinedTerm>();
		List<MinedTerm> list3 = new List<MinedTerm>();
		for (int num2 = Constants.MaxProcessingLevels; num2 >= 0; num2--)
		{
			double num3 = ((CCANameSearch)ccaNameSearcher).GeometricDistanceThreshold(num2);
			double num4 = ((CCANameSearch)ccaNameSearcher).EditDistanceThreshold(num2);
			double num5 = ((CCANameSearch)ccaNameSearcher).JaroDistanceThreshold(num2);
			double num6 = ((CCANameSearch)ccaNameSearcher).CumulativeDistanceThreshold(num2);
			for (int l = 0; l < num; l++)
			{
				MinedTerm val = minedCandidates[l];
				if (val == null)
				{
					continue;
				}
				if (val.Confidence < num3)
				{
					break;
				}
				if (!val.IsComparable)
				{
					if (num2 == 1)
					{
						list3.Add(val);
					}
					continue;
				}
				if (num2 == 2)
				{
					if (!val.IsPartialMatch)
					{
						continue;
					}
					int num7 = val.TermCount;
					if (num7 == 0)
					{
						num7 = Utilities.CountTokens(val.CandidateTerm);
						if (num7 == 0)
						{
							continue;
						}
					}
					val.GeomSimilarity = ((val.Confidence > Constants.MaximumGeometricSimilarity) ? Constants.MaximumGeometricSimilarity : val.Confidence);
					val.Confidence /= (double)num7;
				}
				else
				{
					double num8 = 0.0;
					if (((CCANameSearch)ccaNameSearcher).UseEditDistance)
					{
						num8 = ((CCANameSearch)ccaNameSearcher).EditDistanceFactor * FuzzyNameSearch.editDistance.Invoke((double)Utilities.EditDistance_word(originalQuery, val.CandidateTerm));
						if (num8 < num4)
						{
							continue;
						}
					}
					double num9 = 0.0;
					if (((CCANameSearch)ccaNameSearcher).UseJaroWinker)
					{
						num9 = ((CCANameSearch)ccaNameSearcher).JaroWinkerFactor * FuzzyNameSearch.jaroWinkerDistance.Invoke(Utilities.GetJaroWinkerDistance_word(originalQuery, val.CandidateTerm));
						if (num9 < num5)
						{
							continue;
						}
					}
					double num10 = 0.0;
					int num11 = val.TermCount;
					if (num11 == 0)
					{
						num11 = Utilities.CountTokens(val.CandidateTerm);
					}
					num10 = ((CCANameSearch)ccaNameSearcher).GeometricSimilarityFactor * val.Confidence * (double)num11 + num8 + num9;
					if (num10 < num6)
					{
						continue;
					}
					val.GeomSimilarity = ((val.Confidence > Constants.MaximumGeometricSimilarity) ? Constants.MaximumGeometricSimilarity : val.Confidence);
					val.Confidence = num10;
				}
				list2.Add(val);
			}
			if (list2.Count > 0)
			{
				break;
			}
		}
		List<MinedTerm> list4 = new List<MinedTerm>();
		int num12 = ((((CCANameSearch)ccaNameSearcher).FetchTopResults > list2.Count) ? list2.Count : ((CCANameSearch)ccaNameSearcher).FetchTopResults);
		if (list2.Count > 0)
		{
			list2.Sort();
			if (list2.Count > 1 && list2[0] != null && list2[0].IsPartialMatch && list2[1] != null && list2[1].IsPartialMatch && list2[0].Confidence == list2[1].Confidence)
			{
				return list4;
			}
			for (int m = 0; m < num12; m++)
			{
				if (list2[m] != null && list2[m].Confidence != 0.0)
				{
					double num13 = list2[m].Confidence / list2[0].Confidence * list2[m].GeomSimilarity;
					list4.Add(new MinedTerm(list2[m].CandidateTerm, num13));
				}
			}
		}
		if (list3.Count > 0 && num12 < ((CCANameSearch)ccaNameSearcher).FetchTopResults)
		{
			int num14 = ((CCANameSearch)ccaNameSearcher).FetchTopResults - num12;
			num12 = ((num14 > list3.Count) ? list3.Count : num14);
			for (int n = 0; n < num12; n++)
			{
				if (list3[n] != null)
				{
					if (list3[n].Confidence < ((CCANameSearch)ccaNameSearcher).GeometricThresholdForNoStructuralSimilarity)
					{
						break;
					}
					if (!(list3[n].Confidence > Constants.MaximumGeometricSimilarity))
					{
						_ = list3[n].Confidence;
					}
					else
					{
						_ = Constants.MaximumGeometricSimilarity;
					}
					list4.Add(new MinedTerm(list3[n].CandidateTerm, list3[n].Confidence));
				}
			}
		}
		return list4;
	}

	private List<MinedTerm> RestrictivePostProcessing(CCANameSearch ccaNameSearcher, string cleanedQueryString, Dictionary<string, List<MinedTerm>> minedCandidateCollection, QueryWord query)
	{
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Invalid comparison between Unknown and I4
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Invalid comparison between Unknown and I4
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Invalid comparison between Unknown and I4
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Expected O, but got Unknown
		DateTime dateTime = DateTime.MinValue;
		DateTime maxValue = DateTime.MaxValue;
		bool flag = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200);
		List<string> list = m_ccaMemoryContainer.NameMapping(query.TenantId);
		if (list == null || list.Count == 0)
		{
			ULS.SendTraceTag(2458005u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : NameMapping does not exist for tenant: {0}. This is possible if no people profiles exist on this tenant. Not proceeding with Restrictive Post Processing", new object[1] { query.TenantId.ToString() });
			return null;
		}
		Dictionary<string, HashSet<int>> dictionary = m_ccaMemoryContainer.TermIndicesMapping(query.TenantId);
		if (dictionary == null || dictionary.Count == 0)
		{
			ULS.SendTraceTag(2458006u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : TermIndicesMapping does not exist for tenant: {0}. This is possible if no people profiles exist on this tenant. Not proceeding with Restrictive Post Processing", new object[1] { query.TenantId.ToString() });
			return null;
		}
		if (flag)
		{
			dateTime = DateTime.UtcNow;
		}
		Dictionary<string, HashSet<int>> dictionary2 = new Dictionary<string, HashSet<int>>();
		Dictionary<int, double> dictionary3 = new Dictionary<int, double>();
		Dictionary<int, bool> dictionary4 = new Dictionary<int, bool>();
		Dictionary<string, List<MinedTerm>>.Enumerator enumerator = minedCandidateCollection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, List<MinedTerm>> current = enumerator.Current;
			string key = current.Key;
			List<MinedTerm> value = current.Value;
			if (value == null)
			{
				continue;
			}
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.Add(key, new HashSet<int>());
			}
			for (int i = 0; i < value.Count; i++)
			{
				string candidateTerm = value[i].CandidateTerm;
				double confidence = value[i].Confidence;
				bool isComparable = value[i].IsComparable;
				if (!dictionary.ContainsKey(candidateTerm))
				{
					continue;
				}
				HashSet<int>.Enumerator enumerator2 = dictionary[candidateTerm].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (!dictionary3.ContainsKey(enumerator2.Current))
					{
						dictionary3.Add(enumerator2.Current, confidence);
						dictionary4.Add(enumerator2.Current, isComparable);
						dictionary2[key].Add(enumerator2.Current);
					}
					else if (!dictionary2[key].Contains(enumerator2.Current))
					{
						dictionary2[key].Add(enumerator2.Current);
						dictionary3[enumerator2.Current] += confidence;
						dictionary4[enumerator2.Current] &= isComparable;
					}
				}
			}
		}
		if (flag)
		{
			maxValue = DateTime.UtcNow;
			TimeSpan timeSpan = maxValue - dateTime;
			ULS.SendTraceTag(2458007u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : {0} : RestrictivePostProcessing_stage1 took time: {1} Milliseconds.", new object[2]
			{
				(ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive) ? "NameIntent_WatchAnalysis" : "QuerySuggestion_WatchAnalysis",
				timeSpan.TotalMilliseconds
			});
		}
		if (flag)
		{
			dateTime = DateTime.UtcNow;
		}
		foreach (string key2 in dictionary2.Keys)
		{
			HashSet<int> hashSet = dictionary2[key2];
			if (hashSet == null || hashSet.Count == 0)
			{
				return null;
			}
		}
		int num = Utilities.CountTokens(cleanedQueryString);
		if (num == 0)
		{
			return null;
		}
		List<MinedTerm> list2 = new List<MinedTerm>();
		Dictionary<int, double>.Enumerator enumerator4 = dictionary3.GetEnumerator();
		while (enumerator4.MoveNext())
		{
			KeyValuePair<int, double> current3 = enumerator4.Current;
			string text = list[current3.Key];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int num2 = Utilities.CountTokens(text);
			double num3 = current3.Value / (double)num;
			if ((float)num3 > (float)Constants.MaximumGeometricSimilarity || num3 < ((CCANameSearch)ccaNameSearcher).GeometricDistanceThreshold(0) || ((int)((CCANameSearch)ccaNameSearcher).CCANameSearchType == 2 && num2 < num))
			{
				continue;
			}
			bool flag2 = false;
			if ((int)((CCANameSearch)ccaNameSearcher).CCANameSearchType == 2 && num2 > num)
			{
				flag2 = true;
				if (num3 < ((CCANameSearch)ccaNameSearcher).GeometricDistanceThreshold(2))
				{
					continue;
				}
			}
			list2.Add(new MinedTerm(text, num3, dictionary4[current3.Key], num2, flag2));
		}
		if (list2.Count == 0)
		{
			return null;
		}
		list2.Sort();
		if (flag)
		{
			maxValue = DateTime.UtcNow;
			TimeSpan timeSpan2 = maxValue - dateTime;
			ULS.SendTraceTag(2458008u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : {0} : RestrictivePostProcessing_stage2 took time: {1} Milliseconds.", new object[2]
			{
				(ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive) ? "NameIntent_WatchAnalysis" : "QuerySuggestion_WatchAnalysis",
				timeSpan2.TotalMilliseconds
			});
		}
		if (flag)
		{
			dateTime = DateTime.UtcNow;
		}
		List<MinedTerm> result = (((int)((CCANameSearch)ccaNameSearcher).CCANameSearchType == 2) ? RestrictiveMatching(list2, cleanedQueryString, ccaNameSearcher) : SuggestionsMatching(list2, cleanedQueryString, ccaNameSearcher));
		if (flag)
		{
			maxValue = DateTime.UtcNow;
			TimeSpan timeSpan3 = maxValue - dateTime;
			ULS.SendTraceTag(2458009u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : {0} : RestrictivePostProcessing_stage3 took time: {1} Milliseconds.", new object[2]
			{
				(ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive) ? "NameIntent_WatchAnalysis" : "QuerySuggestion_WatchAnalysis",
				timeSpan3.TotalMilliseconds
			});
		}
		return result;
	}

	private List<MinedTerm> NoPostProcessing(CCANameSearch ccaNameSearcher, Dictionary<string, List<MinedTerm>> minedCandidateCollection)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		List<MinedTerm> list = new List<MinedTerm>();
		Dictionary<string, List<MinedTerm>>.Enumerator enumerator = minedCandidateCollection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, List<MinedTerm>> current = enumerator.Current;
			_ = current.Key;
			List<MinedTerm> value = current.Value;
			if (value == null)
			{
				continue;
			}
			int num = ((((CCANameSearch)ccaNameSearcher).FetchTopResults > value.Count) ? value.Count : ((CCANameSearch)ccaNameSearcher).FetchTopResults);
			for (int i = 0; i < num; i++)
			{
				if (value[i] != null)
				{
					double num2 = ((value[i].Confidence > Constants.MaximumGeometricSimilarity) ? Constants.MaximumGeometricSimilarity : value[i].Confidence);
					list.Add(new MinedTerm(value[i].CandidateTerm, num2));
				}
			}
		}
		return list;
	}

	private List<MinedTerm> PostProcessMinedCandidates(CCANameSearch ccaNameSearcher, string cleanedQueryString, Dictionary<string, List<MinedTerm>> minedCandidateCollection, QueryWord query)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		DateTime dateTime = DateTime.MinValue;
		List<MinedTerm> list = null;
		bool flag = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200);
		if (flag)
		{
			dateTime = DateTime.UtcNow;
		}
		if (ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive || ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.QuerySuggestions)
		{
			list = RestrictivePostProcessing(ccaNameSearcher, cleanedQueryString, minedCandidateCollection, query);
		}
		else if (ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Generic)
		{
			FuzzyNameSearch val = new FuzzyNameSearch();
			list = val.GenericPostProcessing((CCANameSearch)(object)ccaNameSearcher, minedCandidateCollection, query);
		}
		else
		{
			list = NoPostProcessing(ccaNameSearcher, minedCandidateCollection);
		}
		if (flag)
		{
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow - dateTime;
			ULS.SendTraceTag(2458012u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : {0} : PostProcessMinedCandidates took time: {1} Milliseconds.", new object[2]
			{
				(ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive) ? "NameIntent_WatchAnalysis" : "QuerySuggestion_WatchAnalysis",
				timeSpan.TotalMilliseconds
			});
		}
		return list;
	}

	private CCAAnalysis FetchCCAProjector(QueryWord query, CCANameSearch searcher, out Dictionary<string, CCANameProjector> languageProjectorMapping, out string sourceLanguage)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		languageProjectorMapping = null;
		sourceLanguage = null;
		string key = query.Locale.Trim().ToLowerInvariant();
		if (!Language.SurrogateToSupportedLocaleMapping.ContainsKey(key))
		{
			return CCAAnalysis.UnSupported;
		}
		string text = (sourceLanguage = Language.SurrogateToSupportedLocaleMapping[key]);
		lock (LockProjectorObject)
		{
			bool flag = false;
			CCANameProjector value;
			if (m_localeToProjectorMapping.ContainsKey(text))
			{
				value = m_localeToProjectorMapping[text];
			}
			else
			{
				if ((int)((CCANameSearch)searcher).CCANameSearchType == 3)
				{
					return CCAAnalysis.Failed;
				}
				CCANameProjector val = new CCANameProjector(false, text, searcher.ProjectionModelCatalog);
				if (!val.LoadCCAProjector())
				{
					ULS.SendTraceTag(2458013u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Failed to load the projection model for language: {0}.", new object[1] { text });
					return CCAAnalysis.Failed;
				}
				CCANameProjector val2 = (m_localeToProjectorMapping[text] = val);
				value = val2;
				flag = true;
			}
			if (languageProjectorMapping == null)
			{
				languageProjectorMapping = new Dictionary<string, CCANameProjector>();
			}
			languageProjectorMapping[text] = value;
			if (((CCANameSearch)searcher).PerformCrossLingualSearch)
			{
				HashSet<string> hashSet = (Language.PrimaryToSurrogateLocaleMapping.ContainsKey(text) ? Language.PrimaryToSurrogateLocaleMapping[text] : null);
				if (hashSet != null && hashSet.Count > 0)
				{
					List<string> allIndexedLanguages = m_ccaMemoryContainer.GetAllIndexedLanguages(query.TenantId);
					if (allIndexedLanguages != null && allIndexedLanguages.Count > 0)
					{
						foreach (string item in allIndexedLanguages)
						{
							if (!hashSet.Contains(item))
							{
								continue;
							}
							string text2 = item;
							if (Language.HasMultipleSurrogates.Contains(text))
							{
								text2 = Language.CombinePrimarySecondaryLanguages(text, text2);
							}
							CCANameProjector val4 = null;
							if (m_localeToProjectorMapping.ContainsKey(text2))
							{
								val4 = m_localeToProjectorMapping[text2];
							}
							else if (!flag)
							{
								CCANameProjector val5 = new CCANameProjector(false, text2, searcher.ProjectionModelCatalog);
								if (!val5.LoadCCAProjector())
								{
									ULS.SendTraceTag(2458014u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Failed to load the projection model for surrogate language: {0} of Primary language: {1}. Cross-Lingual Search for this language pair will be affected until the surrogate model is loaded", new object[2] { text2, text });
								}
								CCANameProjector val6 = (m_localeToProjectorMapping[text2] = val5);
								val4 = val6;
								flag = true;
							}
							else
							{
								ULS.SendTraceTag(2458015u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : One of the Surrogate Projection models for Primary Language: {0} has already been loaded. Not loading the Projection Model for Surrogate language: {1} of this Primary language. Cross-Lingual Search for this language pair will be affected until the surrogate model is loaded. This is expected.", new object[2] { text, text2 });
							}
							if (val4 != null)
							{
								languageProjectorMapping[item] = val4;
							}
						}
					}
				}
			}
		}
		return CCAAnalysis.ProceedToNextStage;
	}

	private List<MinedTerm> ExtractMinedCandidates(ref Dictionary<long, WordProjectionMapCollection> hashMapping, int origQueryTokenLength, long originalQueryhash, int[] queryProjection, CCANameSearch ccaNameSearch, bool isComparable, bool lowerThreshold, double bucketThresholdSubtractor, bool enableTokenLevelThresholding)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		List<MinedTerm> list = null;
		int num = ((CCANameSearch)ccaNameSearch).HammingDistance(isComparable, lowerThreshold, origQueryTokenLength, enableTokenLevelThresholding);
		double num2 = ((CCANameSearch)ccaNameSearch).NameBucketingThreshold(isComparable) - bucketThresholdSubtractor;
		HashSet<long> hashSet = Utilities.GenerateHashPermutations(originalQueryhash, (long)Constants.HashLength, num);
		foreach (long item in hashSet)
		{
			if (!hashMapping.ContainsKey(item))
			{
				continue;
			}
			WordProjectionMapCollection val = hashMapping[item];
			if (val == null)
			{
				continue;
			}
			Dictionary<string, int[]>.Enumerator enumerator2 = (Dictionary<string, int[]>.Enumerator)(object)val.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				KeyValuePair<string, int[]> current2 = enumerator2.Current;
				if (string.IsNullOrEmpty(current2.Key) || current2.Key.Length <= 1 || (isComparable && Math.Abs(origQueryTokenLength - current2.Key.Length) > ((CCANameSearch)ccaNameSearch).NameDistanceThreshold) || current2.Value == null)
				{
					continue;
				}
				double num3 = Utilities.CalculateSimilarity(current2.Value, queryProjection, Constants.CCADimensions);
				if (num3 >= num2)
				{
					if (list == null)
					{
						list = new List<MinedTerm>();
					}
					list.Add(new MinedTerm(current2.Key, num3, isComparable));
				}
			}
		}
		list?.Sort();
		return list;
	}

	public bool InitializeFuzzySearchSystem(CCANameSearch ccaNameSearcher, out string errMessage)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		bool result = true;
		errMessage = null;
		lock (LockProjectorObject)
		{
			if (!m_localeToProjectorMapping.ContainsKey(Language.DefaultLanguage))
			{
				CCANameProjector val = new CCANameProjector(false, Language.DefaultLanguage, ccaNameSearcher.ProjectionModelCatalog);
				if (val.LoadCCAProjector())
				{
					m_localeToProjectorMapping[Language.DefaultLanguage] = val;
				}
			}
		}
		return result;
	}

	public bool BootstrapFuzzySearchSystem(CCANameSearch ccaNameSearcher, Guid tenantId, out string errMessage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		TriState val = (TriState)2;
		errMessage = null;
		lock (LockBootStrappingObject)
		{
			if ((int)((CCANameSearch)ccaNameSearcher).CCANameSearchType == 3)
			{
				val = m_ccaMemoryContainer.BuildContainer((CCANameSearchType)3, tenantId, out errMessage);
				if ((int)val != 1)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Data cache for tenant: {0} has not been constructed yet. People query suggestions will work after the cache is generated. This is expected.", new object[1] { tenantId.ToString() });
				}
			}
			else
			{
				val = m_ccaMemoryContainer.BuildContainer((CCANameSearchType)1, tenantId, out errMessage);
				if ((int)val != 1)
				{
					if ((int)val == 0)
					{
						errMessage = string.Format(CultureInfo.InvariantCulture, "Core-CCA data cache for tenant:{0} is currently being constructed. Fuzzy Name search will start working after the cache is completely populated. This is expected. ", new object[1] { tenantId.ToString() });
					}
					else
					{
						errMessage = string.Format(CultureInfo.InvariantCulture, "Problem : `{0}` encountered while attempting to build the Core-CCA data cache for tenant: {1}. Fuzzy name search will fail until the cache is populated.", new object[2] { errMessage, tenantId });
					}
				}
				if ((int)((CCANameSearch)ccaNameSearcher).CCANameSearchType == 2)
				{
					val = m_ccaMemoryContainer.BuildContainer((CCANameSearchType)2, tenantId, out errMessage);
					if ((int)val != 1)
					{
						if ((int)val == 0)
						{
							errMessage = string.Format(CultureInfo.InvariantCulture, "Auxillary-CCA datacache for tenant:{0} is currently being constructed. People Intent search will start working after the cache is completely populated. This is expected. ", new object[1] { tenantId });
						}
						else
						{
							errMessage = string.Format(CultureInfo.InvariantCulture, "Problem : {0} encountered while attempting to build the auxilliary-CCA data cache for tenant: {1}. People intent name search will fail until the cache is populated.", new object[2] { errMessage, tenantId });
						}
					}
				}
			}
		}
		if ((int)val != 1)
		{
			return false;
		}
		return true;
	}

	public CCAAnalysis ExecuteQuery(QueryWord query, CCANameSearch ccaNameSearcher, out List<MinedTerm> resultCollection)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = DateTime.MinValue;
		resultCollection = null;
		if (string.IsNullOrEmpty(query.QueryString))
		{
			return CCAAnalysis.DirtyQuery;
		}
		string queryString = query.QueryString;
		if (ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive)
		{
			List<string> list = m_ccaMemoryContainer.NameMapping(query.TenantId);
			if (list == null || list.Count == 0)
			{
				return CCAAnalysis.NoAltNames;
			}
			if (list.BinarySearch(queryString) >= 0)
			{
				resultCollection = new List<MinedTerm>();
				resultCollection.Add(new MinedTerm(queryString, 1.0));
				return CCAAnalysis.AltNames;
			}
			if (Utilities.IgnoreQueryTerm(queryString))
			{
				return CCAAnalysis.DirtyQuery;
			}
		}
		string[] array = Utilities.Tokenize(queryString);
		if (array == null || array.Length < ((CCANameSearch)ccaNameSearcher).MinimumQueryTokens || array.Length > ((CCANameSearch)ccaNameSearcher).MaximumQueryTokens)
		{
			return CCAAnalysis.DirtyQuery;
		}
		Dictionary<string, CCANameProjector> languageProjectorMapping;
		string sourceLanguage;
		CCAAnalysis cCAAnalysis = FetchCCAProjector(query, ccaNameSearcher, out languageProjectorMapping, out sourceLanguage);
		if (cCAAnalysis != CCAAnalysis.ProceedToNextStage)
		{
			return cCAAnalysis;
		}
		if (languageProjectorMapping == null || languageProjectorMapping.Count < 1)
		{
			return CCAAnalysis.Failed;
		}
		Dictionary<string, List<MinedTerm>> dictionary = new Dictionary<string, List<MinedTerm>>();
		try
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (dictionary.ContainsKey(text))
				{
					continue;
				}
				if (text.Length < ((CCANameSearch)ccaNameSearcher).MinimumQueryTokenLength)
				{
					dictionary.Add(text, new List<MinedTerm>
					{
						new MinedTerm(text, Constants.MaximumGeometricSimilarity, true)
					});
					continue;
				}
				List<MinedTerm> list2 = null;
				foreach (string key in languageProjectorMapping.Keys)
				{
					Dictionary<long, WordProjectionMapCollection> hashMapping = m_ccaMemoryContainer.HashMapping(query.TenantId, key);
					if (hashMapping == null || hashMapping.Count == 0)
					{
						ULS.SendTraceTag(2458018u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Hash mapping does not exist for tenant: {0} in language: {1}. This is possible if no people profiles exist for this language on this tenant. Not proceeding with fuzzy name analysis", new object[2] { query.TenantId, key });
						if (!((CCANameSearch)ccaNameSearcher).PerformCrossLingualSearch)
						{
							return CCAAnalysis.NoAltNames;
						}
						continue;
					}
					CCANameProjector val = languageProjectorMapping[key];
					if (val == null)
					{
						if (!((CCANameSearch)ccaNameSearcher).PerformCrossLingualSearch)
						{
							return CCAAnalysis.Failed;
						}
						continue;
					}
					bool flag = Language.IsComparable(sourceLanguage, key);
					double bucketThresholdSubtractor = Language.DeductNameBucketThreshold(sourceLanguage);
					bool enableTokenLevelThresholding = Language.EnableTokenLevelThresholdingForHDComputations(sourceLanguage);
					bool flag2 = flag || !Language.IsConversionRequired(sourceLanguage);
					int[] array3 = val.ProjectWord(text, flag2, (CCALanguageConverter)(flag2 ? 2 : ((int)Language.GetCCALanguageConverter(sourceLanguage))));
					if (array3 == null)
					{
						if (ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive)
						{
							return CCAAnalysis.DirtyQuery;
						}
						continue;
					}
					long num = val.GenerateHash(array3);
					if (num == 0)
					{
						if (ccaNameSearcher.CCAPostProcessing == CCAPostProcessingType.Restrictive)
						{
							return CCAAnalysis.DirtyQuery;
						}
						continue;
					}
					bool flag3 = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200);
					if (flag3)
					{
						dateTime = DateTime.UtcNow;
					}
					List<MinedTerm> list3 = ExtractMinedCandidates(ref hashMapping, text.Length, num, array3, ccaNameSearcher, flag, query.LowerMiningThreshold, bucketThresholdSubtractor, enableTokenLevelThresholding);
					if (flag3)
					{
						DateTime utcNow = DateTime.UtcNow;
						_ = utcNow - dateTime;
					}
					if (list3 != null && list3.Count > 0)
					{
						if (list2 == null)
						{
							list2 = new List<MinedTerm>();
						}
						list2.AddRange(list3);
					}
				}
				if (list2 != null && list2.Count > 0)
				{
					dictionary.Add(text, list2);
				}
			}
			cCAAnalysis = CCAAnalysis.NoAltNames;
			if (dictionary.Count > 0)
			{
				resultCollection = PostProcessMinedCandidates(ccaNameSearcher, queryString, dictionary, query);
				if (resultCollection != null && resultCollection.Count > 0)
				{
					cCAAnalysis = CCAAnalysis.AltNames;
				}
			}
		}
		finally
		{
			if (dictionary.Count > 0)
			{
				dictionary.Clear();
			}
		}
		return cCAAnalysis;
	}

	public CCANameTriState VerifyIfNameTermExists(Guid tenantId, string queryTerm, double maxOccurrenceThreshold, out double occurrence, out HashSet<int> docIds)
	{
		occurrence = 0.0;
		docIds = null;
		if (string.IsNullOrEmpty(queryTerm))
		{
			return CCANameTriState.Unknown;
		}
		if (m_ccaMemoryContainer == null)
		{
			return CCANameTriState.Unknown;
		}
		Dictionary<string, HashSet<int>> dictionary = m_ccaMemoryContainer.TermIndicesMapping(tenantId);
		if (dictionary == null || dictionary.Count == 0)
		{
			return CCANameTriState.Unknown;
		}
		List<string> list = m_ccaMemoryContainer.NameMapping(tenantId);
		if (list == null || list.Count == 0)
		{
			return CCANameTriState.Unknown;
		}
		queryTerm = queryTerm.ToLowerInvariant();
		if (dictionary.ContainsKey(queryTerm))
		{
			occurrence = (double)dictionary[queryTerm].Count / (double)list.Count * 100.0;
			if (occurrence < maxOccurrenceThreshold)
			{
				docIds = new HashSet<int>(dictionary[queryTerm]);
			}
			return CCANameTriState.Exists;
		}
		return CCANameTriState.NotExists;
	}

	public Dictionary<Guid, List<string>> FetchAllPeopleNames()
	{
		if (m_ccaMemoryContainer == null)
		{
			return null;
		}
		return m_ccaMemoryContainer.FetchAllNameContainers();
	}

	private void Dispose(bool userRequested)
	{
		if (!m_disposed && userRequested && m_ccaMemoryContainer != null)
		{
			m_ccaMemoryContainer.Dispose();
		}
		m_disposed = true;
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}
}
