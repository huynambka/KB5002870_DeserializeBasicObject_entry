using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class SearchCacheKeyGenerator
{
	private enum KeyLevel
	{
		Outer,
		Inner1
	}

	private class QueryPropertyMetadata
	{
		private bool includeInCacheKey;

		private object defaultValue;

		internal bool IncludeInCacheKey => includeInCacheKey;

		internal object DefaultValue => defaultValue;

		internal QueryPropertyMetadata(bool include, object objectDefaultValue)
		{
			includeInCacheKey = include;
			defaultValue = objectDefaultValue;
		}
	}

	private const string ValueSeperator = "$";

	private static readonly Guid KillSwitchSerializeList = new Guid("6e272733-cbcd-4058-a614-b26491ba3132");

	private static readonly Guid KillSwitchSerializeQueryPersonalizationData = new Guid("6c4e75e1-b040-47ec-babd-8fb3ed58e93b");

	private static Dictionary<string, QueryPropertyMetadata> defaultQueryProperties = null;

	private static string[] KeySeperators = new string[2] { "!", "~" };

	private static Dictionary<string, QueryPropertyMetadata> DefaultQueryProperties
	{
		get
		{
			if (defaultQueryProperties == null)
			{
				defaultQueryProperties = new Dictionary<string, QueryPropertyMetadata>(100);
				defaultQueryProperties["AuthenticationType"] = new QueryPropertyMetadata(include: true, QueryAuthenticationType.NtAuthenticatedQuery);
				defaultQueryProperties["BypassResultTypes"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["CollapseSpecification"] = new QueryPropertyMetadata(include: true, "DocumentSignature");
				defaultQueryProperties["Culture"] = new QueryPropertyMetadata(include: true, new CultureInfo("en-us"));
				defaultQueryProperties["CustomRefinementIntervals"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["DesiredSnippetLength"] = new QueryPropertyMetadata(include: true, 100);
				defaultQueryProperties["EnableFQL"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["EnableNickNames"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["EnableOrderingHitHighlightedProperty"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["EnableInterleaving"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["EnableSpellcheck"] = new QueryPropertyMetadata(include: true, SpellcheckMode.Suggest);
				defaultQueryProperties["EnableQueryRules"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["EnablePhonetic"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["EnableSpellcheck"] = new QueryPropertyMetadata(include: true, SpellcheckMode.Suggest);
				defaultQueryProperties["EnableStemming"] = new QueryPropertyMetadata(include: false, true);
				defaultQueryProperties["EnableUrlSmashing"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["GenerationId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["HiddenConstraints"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["Hint"] = new QueryPropertyMetadata(include: true, QueryHint.None);
				defaultQueryProperties["HitHighlightedMultivaluePropertyLimit"] = new QueryPropertyMetadata(include: true, -1);
				defaultQueryProperties["HitHighlightedProperties"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["IgnoreAllNoiseQuery"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["IntentQueryId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["KeywordInclusion"] = new QueryPropertyMetadata(include: true, KeywordInclusion.AllKeywords);
				defaultQueryProperties["MaxShallowRefinementHits"] = new QueryPropertyMetadata(include: true, 100);
				defaultQueryProperties["MaxSnippetLength"] = new QueryPropertyMetadata(include: true, 200);
				defaultQueryProperties["MaxSummaryLength"] = new QueryPropertyMetadata(include: true, 185);
				defaultQueryProperties["MaxUrlLength"] = new QueryPropertyMetadata(include: true, 2048);
				defaultQueryProperties["MergeWithDefaultPartition"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["PartitionId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["PersonalizationData"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["Priority"] = new QueryPropertyMetadata(include: true, (short)0);
				defaultQueryProperties["QueryTag"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["QueryText"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["QueryTemplate"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["RankingModelId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["RefinementFilters"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["Refiners"] = new QueryPropertyMetadata(include: true, "Author(filter=7),Write,FileExtension(filter=7)");
				defaultQueryProperties["ReorderingRules"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["RestrictToGroups"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["ResubmitFlags"] = new QueryPropertyMetadata(include: true, ResubmitFlag.NoResubmit);
				defaultQueryProperties["ResultTypes"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["RowLimit"] = new QueryPropertyMetadata(include: true, 10);
				defaultQueryProperties["RowsPerPage"] = new QueryPropertyMetadata(include: true, 10);
				defaultQueryProperties["SelectProperties"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["ShowPeopleNameSuggestions"] = new QueryPropertyMetadata(include: true, false);
				defaultQueryProperties["Sid"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["SimilarTo"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["SimilarType"] = new QueryPropertyMetadata(include: true, SimilarType.None);
				defaultQueryProperties["SiteId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["SortList"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["SortSimilar"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["SourceId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["StartRow"] = new QueryPropertyMetadata(include: true, 0);
				defaultQueryProperties["SummaryLength"] = new QueryPropertyMetadata(include: true, 150);
				defaultQueryProperties["Timeout"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["TimeZoneID"] = new QueryPropertyMetadata(include: true, -1);
				defaultQueryProperties["TotalRowsExactMinimum"] = new QueryPropertyMetadata(include: true, 200);
				defaultQueryProperties["TrimDuplicates"] = new QueryPropertyMetadata(include: true, true);
				defaultQueryProperties["TrimDuplicatesIncludeId"] = new QueryPropertyMetadata(include: true, 0L);
				defaultQueryProperties["TrimDuplicatesKeepCount"] = new QueryPropertyMetadata(include: true, 1);
				defaultQueryProperties["TrimDuplicatesOnProperty"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["UrlZone"] = new QueryPropertyMetadata(include: true, (object)(SPUrlZone)0);
				defaultQueryProperties["UserContextData"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["UserContextGroupID"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["WcfTimeout"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["WebId"] = new QueryPropertyMetadata(include: true, null);
				defaultQueryProperties["AlertInfo"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["CorrelationId"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["FarmId"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["Id"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["PagingCookie"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["QuerySession"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["ResultsProvider"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["ResultsUrl"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["Sid"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["Timeout"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["WcfTimeout"] = new QueryPropertyMetadata(include: false, null);
				defaultQueryProperties["User"] = new QueryPropertyMetadata(include: false, null);
			}
			return defaultQueryProperties;
		}
	}

	private static void AppendKey(ref StringBuilder sb, string key, KeyLevel level)
	{
		sb.Append(KeySeperators[(int)level]);
		sb.Append(key);
		sb.Append(KeySeperators[(int)level]);
	}

	private static void AppendValue(ref StringBuilder sb, object value)
	{
		sb.Append("$");
		sb.Append(value.GetHashCode().ToString(CultureInfo.InvariantCulture));
		sb.Append("$");
	}

	internal static string GetKey(QueryProperties queryProperties, string queryPrefix)
	{
		queryPrefix = ((queryPrefix == null) ? string.Empty : queryPrefix);
		string str = DeltaSerialize(queryProperties);
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", new object[3]
		{
			queryPrefix,
			queryProperties.PartitionId,
			GetCryptoHash(str)
		});
	}

	private static string DeltaSerialize(IPropertyCollection propColl)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		int num = 0;
		StringBuilder sb = new StringBuilder("$");
		SPMonitoredScope val = new SPMonitoredScope("DeltaSerialize", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, object> item in propColl)
			{
				list.Add(item.Key);
			}
			list.Sort();
			foreach (string item2 in list)
			{
				object value = propColl[item2];
				if (CheckIfRequiredInCacheKey(item2, value))
				{
					num++;
					AppendKey(ref sb, item2, KeyLevel.Outer);
					SerializeObject(value, ref sb);
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1401411u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::DeltaSerialize() - Number of (outer) keys in serialized  = '{0}'", num);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string text = sb.ToString();
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1401412u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::DeltaSerialize() - Delta Serialized Search Query = '{0}'", text);
		}
		return text;
	}

	private static void SerializeObject(object value, ref StringBuilder sb)
	{
		if (value == null)
		{
			return;
		}
		Type type = value.GetType();
		if (type.IsValueType || type.IsEnum || value is string || value is CultureInfo)
		{
			AppendValue(ref sb, value);
			return;
		}
		SortCollection sortCollection = value as SortCollection;
		Dictionary<string, IList<RefinementInterval>> dictionary = value as Dictionary<string, IList<RefinementInterval>>;
		StringCollection stringCollection = value as StringCollection;
		ReorderingRuleCollection reorderingRuleCollection = value as ReorderingRuleCollection;
		List<string> list = value as List<string>;
		QueryPersonalizationData queryPersonalizationData = value as QueryPersonalizationData;
		if (stringCollection != null)
		{
			Serialize(stringCollection, ref sb);
			return;
		}
		if (dictionary != null)
		{
			Serialize(dictionary, ref sb);
			return;
		}
		if (sortCollection != null)
		{
			Serialize(sortCollection, ref sb);
			return;
		}
		if (reorderingRuleCollection != null)
		{
			Serialize(reorderingRuleCollection, ref sb);
			return;
		}
		if (list != null)
		{
			Serialize(list, ref sb);
			return;
		}
		if (queryPersonalizationData != null)
		{
			Serialize(queryPersonalizationData, ref sb);
			return;
		}
		ULS.SendTraceTag(8746321u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "QueryCache.SerializeObject - Unsupported data type:{0}.", value.GetType().ToString());
		throw new NotSupportedException();
	}

	private static void Serialize(IList<RefinementInterval> refinementIntervals, ref StringBuilder sb)
	{
		if (!((refinementIntervals != null) & (refinementIntervals.Count > 0)))
		{
			return;
		}
		ULS.SendTraceTag(1401413u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - IList<RefinementInterval> with '{0}' RefinementIntervals", refinementIntervals.Count);
		foreach (RefinementInterval refinementInterval in refinementIntervals)
		{
			AppendValue(ref sb, refinementInterval);
		}
	}

	private static void Serialize(IDictionary<string, IList<RefinementInterval>> customRefinementIntervals, ref StringBuilder sb)
	{
		if (!((customRefinementIntervals != null) & (customRefinementIntervals.Count > 0)))
		{
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1401414u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - Serializing IDictionary<string, IList<RefinementInterval>> with '{0}' customRefinementIntervals", customRefinementIntervals.Count);
		}
		List<string> list = new List<string>();
		foreach (string key in customRefinementIntervals.Keys)
		{
			list.Add(key);
		}
		list.Sort();
		foreach (string item in list)
		{
			AppendKey(ref sb, item.GetHashCode().ToString(CultureInfo.InvariantCulture), KeyLevel.Inner1);
			Serialize(customRefinementIntervals[item], ref sb);
		}
	}

	private static void Serialize(StringCollection strColl, ref StringBuilder sb)
	{
		if (!((strColl != null) & (strColl.Count > 0)))
		{
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1401415u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - Serializing StringCollection with '{0}' strings", strColl.Count);
		}
		StringEnumerator enumerator = strColl.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				AppendValue(ref sb, current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static void Serialize(SortCollection sortColl, ref StringBuilder sb)
	{
		if (!((sortColl != null) & (sortColl.Count > 0)))
		{
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1401416u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - Serializing SortCollection with '{0}' sorts", sortColl.Count);
		}
		foreach (Sort item in sortColl)
		{
			AppendValue(ref sb, item);
		}
	}

	private static void Serialize(ReorderingRuleCollection ruleColl, ref StringBuilder sb)
	{
		if (!((ruleColl != null) & (ruleColl.Count > 0)))
		{
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1623520u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - Serializing ReorderingRuleCollection with '{0}' rules", ruleColl.Count);
		}
		foreach (ReorderingRule item in ruleColl)
		{
			AppendValue(ref sb, item.ToString());
		}
	}

	private static void Serialize(IList<string> list, ref StringBuilder sb)
	{
		if (!((list != null) & (list.Count > 0)))
		{
			return;
		}
		if (!SPKillSwitch.IsActivated(KillSwitchSerializeList, "10/19/2017", "Serialize a list for using in the cache key for cahched queries."))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(25261914u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - IList<String> with '{0}' Size count", list.Count);
			}
			{
				foreach (string item in list)
				{
					AppendValue(ref sb, item);
				}
				return;
			}
		}
		ULS.SendTraceTag(25261915u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "QueryCache.SerializeObject - Unsupported data type:{0}.", list.GetType().ToString());
		throw new NotSupportedException();
	}

	private static void Serialize(QueryPersonalizationData queryPersonalizationData, ref StringBuilder sb)
	{
		if (queryPersonalizationData != null)
		{
			if (SPKillSwitch.IsActivated(KillSwitchSerializeQueryPersonalizationData, "10/19/2017", "Serialize a QueryPersonalizationData for using in the cache key for cahched queries."))
			{
				ULS.SendTraceTag(25261917u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "QueryCache.SerializeObject - Unsupported data type:{0}.", queryPersonalizationData.GetType().ToString());
				throw new NotSupportedException();
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(25261916u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::Serialize() - Serializing queryPersonalizationData with guid '{0}'", queryPersonalizationData.UserId);
			}
			AppendValue(ref sb, queryPersonalizationData.UserId.ToString());
		}
	}

	private static bool IsDefaultValue(object o)
	{
		bool flag = false;
		if (o == null)
		{
			flag = true;
		}
		else
		{
			switch (Convert.GetTypeCode(o))
			{
			case TypeCode.Int32:
				flag = (int)o == 0;
				break;
			case TypeCode.Boolean:
				flag = !(bool)o;
				break;
			case TypeCode.String:
			{
				string value = o as string;
				flag = string.IsNullOrWhiteSpace(value);
				break;
			}
			case TypeCode.Object:
			{
				IDictionary dictionary = o as IDictionary;
				IList list = o as IList;
				ICollection collection = o as ICollection;
				SortCollection sortCollection = o as SortCollection;
				ReorderingRuleCollection reorderingRuleCollection = o as ReorderingRuleCollection;
				IList<string> list2 = o as IList<string>;
				QueryPersonalizationData queryPersonalizationData = o as QueryPersonalizationData;
				if (o is Guid)
				{
					flag = (Guid)o == Guid.Empty;
				}
				else if (collection != null)
				{
					flag = collection.Count == 0;
				}
				else if (sortCollection != null)
				{
					flag = sortCollection.Count == 0;
				}
				else if (dictionary != null)
				{
					flag = dictionary.Count == 0;
				}
				else if (list != null)
				{
					flag = list.Count == 0;
				}
				else if (reorderingRuleCollection != null)
				{
					flag = reorderingRuleCollection.Count == 0;
				}
				else if (list2 != null)
				{
					flag = list2.Count == 0;
				}
				else if (queryPersonalizationData != null)
				{
					flag = queryPersonalizationData.UserId == Guid.Empty;
				}
				break;
			}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1401417u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::IsDefaultValue() - Object Type is '{0}'. isDefault = '{1}' ", o.GetType(), flag);
			}
		}
		return flag;
	}

	private static string GetCryptoHash(string str)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		string text = string.Empty;
		Encoder encoder = Encoding.Unicode.GetEncoder();
		SPMonitoredScope val = new SPMonitoredScope("GetCryptoHash", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			byte[] array = new byte[str.Length * 2];
			encoder.GetBytes(str.ToCharArray(), 0, str.Length, array, 0, flush: true);
			byte[] bytes;
			using (SHA256 sHA = new SHA256CryptoServiceProvider())
			{
				bytes = sHA.ComputeHash(array);
			}
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			text = uTF8Encoding.GetString(bytes);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(1401418u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::GetKey() - Cryptographic hash of the input string = '{0}'", text);
		return text;
	}

	private static bool CheckIfRequiredInCacheKey(string key, object value)
	{
		bool flag = false;
		bool flag2 = true;
		if (DefaultQueryProperties.ContainsKey(key))
		{
			flag2 = DefaultQueryProperties[key].IncludeInCacheKey;
			if (flag2)
			{
				flag = DefaultQueryProperties[key].DefaultValue?.Equals(value) ?? IsDefaultValue(value);
			}
		}
		else
		{
			ULS.SendTraceTag(1401419u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::RequiredInCacheKey() - This key '{0}' is not defined in the DefaultQueryProperties", key);
		}
		ULS.SendTraceTag(1401420u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Verbose, "SearchCacheKeyGenerator::RequiredInCacheKey() - hasDefaultValue = '{0}', includeInCacheKey = '{1}'", flag, flag2);
		return !flag && flag2;
	}
}
