using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

public sealed class PeopleExpertiseSearch : IExpertiseSearcher
{
	private static string componentName = typeof(PeopleExpertiseSearch).Name;

	private int MinedResultsThreshold { get; set; }

	public int FetchTopResults
	{
		get
		{
			if (MinedResultsThreshold <= 0)
			{
				return Constants.DefaultExpertiseResultsThreshold;
			}
			return MinedResultsThreshold;
		}
	}

	private void UpdateAuthorNodeInformation(string queryToken, string[] entityTokens, List<string> authors, ref Dictionary<string, AuthorNode> nameNodeMapping, int docIndex, ExpertiseMiningLocation miningLocation)
	{
		foreach (string b in entityTokens)
		{
			if (!string.Equals(queryToken, b, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (string author in authors)
			{
				if (nameNodeMapping.ContainsKey(author))
				{
					AuthorNode authorNode = nameNodeMapping[author];
					if (authorNode.LastUpdatedDocument != docIndex)
					{
						authorNode.DocumentsAuthored++;
						authorNode.LastUpdatedDocument = docIndex;
					}
					authorNode.NodeWeight += Constants.ExpertiseMetadataWeights[(int)miningLocation];
				}
				else
				{
					AuthorNode authorNode2 = new AuthorNode();
					authorNode2.DocumentsAuthored = 1;
					authorNode2.NodeWeight = Constants.ExpertiseMetadataWeights[(int)miningLocation];
					authorNode2.LastUpdatedDocument = docIndex;
					nameNodeMapping.Add(author, authorNode2);
				}
			}
		}
	}

	private void ExtractMinedAuthors(QueryWord queryWord, string[] queryTokens, ref Dictionary<string, AuthorNode> nameNodeMapping, Dictionary<int, List<string>> documentAuthorMapping, ExpertiseMiningLocation miningLocation)
	{
		IEnumerator<string> enumerator = null;
		switch (miningLocation)
		{
		case ExpertiseMiningLocation.TitleNode:
			enumerator = queryWord.GetTitles().GetEnumerator();
			break;
		case ExpertiseMiningLocation.LeafUrlNode:
		case ExpertiseMiningLocation.InnerUrlNode:
			enumerator = queryWord.GetUrls().GetEnumerator();
			break;
		}
		int num = -1;
		while (enumerator.MoveNext())
		{
			num++;
			List<string> list = (documentAuthorMapping.ContainsKey(num) ? documentAuthorMapping[num] : null);
			if (list == null || list.Count < 1)
			{
				continue;
			}
			string current = enumerator.Current;
			if (string.IsNullOrEmpty(current))
			{
				continue;
			}
			string[] array = Utilities.Tokenize(current);
			if (array == null || array.Length < 1)
			{
				continue;
			}
			foreach (string text in queryTokens)
			{
				if (current.IndexOf(text, 0, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				if (miningLocation == ExpertiseMiningLocation.TitleNode)
				{
					UpdateAuthorNodeInformation(text, array, list, ref nameNodeMapping, num, miningLocation);
					continue;
				}
				string[] array2 = current.Split(Constants.UrlSeperator, StringSplitOptions.RemoveEmptyEntries);
				if (array2 == null || array2.Length < 1)
				{
					continue;
				}
				int num2 = array2.Length;
				int num3 = (int)Math.Ceiling((double)num2 / (double)Constants.DefaultUrlDepth);
				for (int num4 = num2 - 1; num4 > num2 - num3 - 1; num4--)
				{
					ExpertiseMiningLocation miningLocation2 = ExpertiseMiningLocation.InnerUrlNode;
					string text2 = array2[num4];
					if (!string.IsNullOrEmpty(text2))
					{
						if (num4 == num2 - 1)
						{
							miningLocation2 = ExpertiseMiningLocation.LeafUrlNode;
							text2 = text2.Split(Constants.LeafUrlNodeSeperator, StringSplitOptions.RemoveEmptyEntries)[0];
						}
						if (!string.IsNullOrEmpty(text2) && text2.IndexOf(text, 0, StringComparison.OrdinalIgnoreCase) > -1)
						{
							UpdateAuthorNodeInformation(text, Utilities.Tokenize(text2), list, ref nameNodeMapping, num, miningLocation2);
						}
					}
				}
			}
		}
	}

	private List<MinedTerm> NormalizeMinedCandidates(Dictionary<string, MinedTerm> authorRankMapping)
	{
		List<MinedTerm> list = new List<MinedTerm>();
		foreach (MinedTerm value in authorRankMapping.Values)
		{
			string rawString = value?.CandidateTerm;
			if (Utilities.CountTokens(rawString) >= Constants.MinimumCandidateNameLength)
			{
				list.Add(value);
			}
		}
		if (list.Count > 0)
		{
			list.Sort();
			int num = ((FetchTopResults > list.Count) ? list.Count : FetchTopResults);
			list.RemoveRange(num, list.Count - num);
			double confidence = list[0].Confidence;
			foreach (MinedTerm item in list)
			{
				item.Confidence /= confidence;
			}
		}
		return list;
	}

	private Dictionary<string, MinedTerm> GetLevel1MinedAuthors(QueryWord query, Dictionary<int, List<string>> documentAuthorMapping)
	{
		if (documentAuthorMapping == null || documentAuthorMapping.Count < 1)
		{
			return null;
		}
		string queryString = query.QueryString;
		if (string.IsNullOrEmpty(queryString))
		{
			return null;
		}
		string[] array = queryString.Split(Constants.QueryBuilderDelimiter, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length < 1)
		{
			return null;
		}
		Dictionary<string, AuthorNode> nameNodeMapping = new Dictionary<string, AuthorNode>();
		ExtractMinedAuthors(query, array, ref nameNodeMapping, documentAuthorMapping, ExpertiseMiningLocation.TitleNode);
		if (nameNodeMapping.Count < 1)
		{
			return null;
		}
		int count = query.Count;
		Dictionary<string, MinedTerm> dictionary = new Dictionary<string, MinedTerm>();
		Dictionary<string, AuthorNode>.Enumerator enumerator = nameNodeMapping.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, AuthorNode> current = enumerator.Current;
			double num = (double)current.Value.DocumentsAuthored / (double)count;
			MinedTerm value = new MinedTerm(current.Key, current.Value.NodeWeight * num, current.Value.DocumentsIds);
			dictionary.Add(current.Key, value);
		}
		return dictionary;
	}

	private void GetLevel0MinedAuthors(ref Dictionary<string, MinedTerm> authorRankMapping)
	{
		double confidence = authorRankMapping.OrderByDescending((KeyValuePair<string, MinedTerm> x) => x.Value.Confidence).ElementAt(0).Value.Confidence;
		if (confidence == 0.0)
		{
			return;
		}
		foreach (MinedTerm value in authorRankMapping.Values)
		{
			value.Confidence /= confidence;
		}
	}

	private ExpertiseAnalysis ExecuteCoreSearcher(QueryWord query, out List<MinedTerm> minedResultCollection)
	{
		minedResultCollection = null;
		IEnumerator<string> enumerator = query.GetAuthors().GetEnumerator();
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		Dictionary<string, MinedTerm> dictionary2 = new Dictionary<string, MinedTerm>();
		int num = -1;
		while (enumerator.MoveNext())
		{
			num++;
			string current = enumerator.Current;
			if (string.IsNullOrEmpty(current))
			{
				continue;
			}
			string[] array = current.Split(Constants.MultiValuePropDelimiter, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length < 1)
			{
				continue;
			}
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string text2 = text;
				if (!string.IsNullOrEmpty(text2) && !list.Contains(text2))
				{
					list.Add(text2);
					if (dictionary2.ContainsKey(text2))
					{
						dictionary2[text2].Confidence += query.GetRank(num);
						dictionary2[text2].Paths.Add(num);
					}
					else
					{
						dictionary2.Add(text2, new MinedTerm(text2, query.GetRank(num), new List<int> { num }));
					}
				}
			}
			dictionary.Add(num, list);
		}
		if (dictionary2 == null || dictionary2.Count < 1)
		{
			return ExpertiseAnalysis.NoAltNames;
		}
		minedResultCollection = NormalizeMinedCandidates(dictionary2);
		if (minedResultCollection.Count <= 0)
		{
			return ExpertiseAnalysis.NoAltNames;
		}
		return ExpertiseAnalysis.AltNames;
	}

	public bool InitializeSearcher(Dictionary<ExpertiseExposedProperties, string> exposedProperties, out string initErrorMessg)
	{
		bool result = true;
		initErrorMessg = null;
		if (exposedProperties != null)
		{
			Dictionary<ExpertiseExposedProperties, string>.Enumerator enumerator = exposedProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<ExpertiseExposedProperties, string> current = enumerator.Current;
				if (current.Key == ExpertiseExposedProperties.MinedResultsThreshold)
				{
					int result2 = 0;
					if (int.TryParse(current.Value, out result2))
					{
						MinedResultsThreshold = result2;
					}
				}
			}
		}
		return result;
	}

	public ExpertiseAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> minedResultCollection, out string errMessage)
	{
		DateTime dateTime = DateTime.MinValue;
		ExpertiseAnalysis result = ExpertiseAnalysis.NoAltNames;
		minedResultCollection = null;
		errMessage = null;
		try
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				dateTime = DateTime.UtcNow;
			}
			result = ExecuteCoreSearcher(query, out minedResultCollection);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow - dateTime;
				ULS.SendTraceTag(2199833u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "ExpertiseSearcher_WatchAnalysis took total time: {0} Milliseconds to execute Expertise Search.", new object[1] { timeSpan.TotalMilliseconds }));
			}
		}
		catch (Exception ex)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "Failed to execute expertise query. Exception: {0} : {1}", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			});
		}
		return result;
	}
}
