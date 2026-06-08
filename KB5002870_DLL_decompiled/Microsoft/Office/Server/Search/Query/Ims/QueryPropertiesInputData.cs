using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Ceres.InteractionEngine.Services;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Ims;

internal class QueryPropertiesInputData : InputData
{
	private static string componentName = typeof(QueryPropertiesInputData).FullName;

	private readonly KeywordQueryProperties properties;

	private readonly IList<IClaimsIdentity> claimsIdentities;

	public IEnumerable<KeyValuePair<string, object>> AdditionalFields { get; set; }

	public override bool Debug => false;

	public QueryPropertiesInputData(KeywordQueryProperties properties)
		: this(properties, null)
	{
	}

	public QueryPropertiesInputData(KeywordQueryProperties properties, IList<IClaimsIdentity> claimsIdentities)
	{
		this.properties = properties;
		this.claimsIdentities = claimsIdentities;
	}

	public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		Guid defaultPartitionId = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");
		foreach (KeyValuePair<string, object> property in (QueryProperties)properties)
		{
			KeyValuePair<string, object> keyValuePair = property;
			if (keyValuePair.Value is CultureInfo)
			{
				KeyValuePair<string, object> keyValuePair2 = property;
				string key = keyValuePair2.Key;
				KeyValuePair<string, object> keyValuePair3 = property;
				yield return new KeyValuePair<string, object>(key, keyValuePair3.Value.ToString());
				continue;
			}
			KeyValuePair<string, object> keyValuePair4 = property;
			if (keyValuePair4.Value is Guid)
			{
				KeyValuePair<string, object> keyValuePair5 = property;
				if (keyValuePair5.Key.Equals("PartitionId", StringComparison.Ordinal))
				{
					KeyValuePair<string, object> keyValuePair6 = property;
					if (((Guid)keyValuePair6.Value).Equals(Guid.Empty))
					{
						KeyValuePair<string, object> keyValuePair7 = property;
						yield return new KeyValuePair<string, object>(keyValuePair7.Key, defaultPartitionId);
						continue;
					}
					KeyValuePair<string, object> keyValuePair8 = property;
					string key2 = keyValuePair8.Key;
					KeyValuePair<string, object> keyValuePair9 = property;
					yield return new KeyValuePair<string, object>(key2, keyValuePair9.Value);
				}
				else
				{
					KeyValuePair<string, object> keyValuePair10 = property;
					string key3 = keyValuePair10.Key;
					KeyValuePair<string, object> keyValuePair11 = property;
					yield return new KeyValuePair<string, object>(key3, keyValuePair11.Value);
				}
				continue;
			}
			KeyValuePair<string, object> keyValuePair12 = property;
			if (keyValuePair12.Value is StringCollection)
			{
				KeyValuePair<string, object> keyValuePair13 = property;
				string key4 = keyValuePair13.Key;
				KeyValuePair<string, object> keyValuePair14 = property;
				yield return new KeyValuePair<string, object>(key4, QueryPropertiesExtension.ConvertStringCollectionToList((StringCollection)keyValuePair14.Value));
				continue;
			}
			KeyValuePair<string, object> keyValuePair15 = property;
			if (keyValuePair15.Value is SortCollection)
			{
				KeyValuePair<string, object> keyValuePair16 = property;
				string key5 = keyValuePair16.Key;
				KeyValuePair<string, object> keyValuePair17 = property;
				yield return new KeyValuePair<string, object>(key5, QueryPropertiesExtension.ConvertSortCollectionToList((SortCollection)keyValuePair17.Value));
				continue;
			}
			KeyValuePair<string, object> keyValuePair18 = property;
			if (keyValuePair18.Value is ReorderingRuleCollection)
			{
				KeyValuePair<string, object> keyValuePair19 = property;
				string key6 = keyValuePair19.Key;
				KeyValuePair<string, object> keyValuePair20 = property;
				yield return new KeyValuePair<string, object>(key6, QueryPropertiesExtension.ConvertReorderingRuleCollectionToList((ReorderingRuleCollection)keyValuePair20.Value));
				continue;
			}
			KeyValuePair<string, object> keyValuePair21 = property;
			if (keyValuePair21.Value is QueryPersonalizationData)
			{
				KeyValuePair<string, object> keyValuePair22 = property;
				string key7 = keyValuePair22.Key;
				KeyValuePair<string, object> keyValuePair23 = property;
				yield return new KeyValuePair<string, object>(key7, ((QueryPersonalizationData)keyValuePair23.Value).UserId.ToString());
				continue;
			}
			KeyValuePair<string, object> keyValuePair24 = property;
			if (keyValuePair24.Value is IDictionary<string, IList<RefinementInterval>>)
			{
				yield return new KeyValuePair<string, object>("CustomRefinementIntervals", GetCustomRefinementIntervals(properties.CustomRefinementIntervals));
				continue;
			}
			KeyValuePair<string, object> keyValuePair25 = property;
			if (keyValuePair25.Value is Enum)
			{
				KeyValuePair<string, object> keyValuePair26 = property;
				if (keyValuePair26.Value is Enum enumData)
				{
					int intVal = (int)Convert.ChangeType(enumData, enumData.GetTypeCode());
					KeyValuePair<string, object> keyValuePair27 = property;
					yield return new KeyValuePair<string, object>(keyValuePair27.Key, Convert.ToInt32(intVal));
				}
				else
				{
					yield return property;
				}
				continue;
			}
			KeyValuePair<string, object> keyValuePair28 = property;
			if (keyValuePair28.Value is short)
			{
				KeyValuePair<string, object> keyValuePair29 = property;
				string key8 = keyValuePair29.Key;
				KeyValuePair<string, object> keyValuePair30 = property;
				yield return new KeyValuePair<string, object>(key8, Convert.ToInt32((short)keyValuePair30.Value));
				continue;
			}
			KeyValuePair<string, object> keyValuePair31 = property;
			if (keyValuePair31.Value is AlertInfo)
			{
				KeyValuePair<string, object> keyValuePair32 = property;
				string key9 = keyValuePair32.Key;
				KeyValuePair<string, object> keyValuePair33 = property;
				yield return new KeyValuePair<string, object>(key9, ((object)((AlertInfo)keyValuePair33.Value).ChangeType).ToString());
			}
			else
			{
				KeyValuePair<string, object> keyValuePair34 = property;
				if (keyValuePair34.Key.Equals("HiddenConstraints", StringComparison.OrdinalIgnoreCase))
				{
					yield return new KeyValuePair<string, object>("HiddenConstraints", GetHiddenConstraints(properties.HiddenConstraints));
				}
				else
				{
					yield return property;
				}
			}
		}
		yield return new KeyValuePair<string, object>("Query", ((QueryProperties)properties).QueryText);
		if (((QueryProperties)properties).PartitionId.Equals(Guid.Empty))
		{
			yield return new KeyValuePair<string, object>("TenantId", defaultPartitionId);
		}
		else
		{
			yield return new KeyValuePair<string, object>("TenantId", ((QueryProperties)properties).PartitionId);
		}
		yield return new KeyValuePair<string, object>("TrimHits", ((QueryProperties)properties).RowLimit);
		yield return new KeyValuePair<string, object>("TrimOffset", ((QueryProperties)properties).StartRow);
		yield return new KeyValuePair<string, object>("TotalRowsExactMinimum", ((QueryProperties)properties).TotalRowsExactMinimum);
		yield return new KeyValuePair<string, object>("RankingModelId", ((QueryProperties)properties).RankingModelId);
		yield return new KeyValuePair<string, object>("RefinersFromSharePoint", properties.Refiners);
		yield return new KeyValuePair<string, object>("RefinementFilters", (properties.RefinementFilters != null) ? properties.RefinementFilters.Cast<string>().ToList() : null);
		string collapseSpecification = properties.CollapseSpecification;
		if (collapseSpecification.IndexOf(':') == -1 && properties.TrimDuplicatesKeepCount > 1)
		{
			collapseSpecification = collapseSpecification + ":" + properties.TrimDuplicatesKeepCount;
		}
		yield return new KeyValuePair<string, object>("CollapseSpecification", collapseSpecification);
		yield return new KeyValuePair<string, object>("ClaimsIdentities", claimsIdentities);
		yield return new KeyValuePair<string, object>("DuplicatesQuery", false);
		yield return new KeyValuePair<string, object>("UseFql", properties.EnableFQL);
		yield return new KeyValuePair<string, object>("KeywordInclusion", ((QueryProperties)properties).KeywordInclusion);
		yield return new KeyValuePair<string, object>("SelectPropertiesFromSharePoint", UpdateSelectPropertiesOrUseDefaultWhenNullOrEmpty(properties.SelectProperties));
		yield return new KeyValuePair<string, object>("language", ((QueryProperties)properties).Culture.ToString());
		yield return new KeyValuePair<string, object>("IsEDiscovery", ((QueryProperties)properties).IsEDiscoveryTemplate((IReadOnlyPropertyCollection)(object)properties));
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199764u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : The value of properties.Culture '{0}' is set to 'language' field in the flow.", new object[1] { ((QueryProperties)properties).Culture });
		}
		if (AdditionalFields == null)
		{
			yield break;
		}
		foreach (KeyValuePair<string, object> additionalField in AdditionalFields)
		{
			yield return additionalField;
		}
	}

	private static List<CustomRefiner> GetCustomRefinementIntervals(IDictionary<string, IList<RefinementInterval>> customRefinementIntervals)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		List<CustomRefiner> list = new List<CustomRefiner>(0);
		foreach (KeyValuePair<string, IList<RefinementInterval>> customRefinementInterval in customRefinementIntervals)
		{
			string key = customRefinementInterval.Key;
			CustomRefiner val = new CustomRefiner(key);
			IList<RefinementInterval> value = customRefinementInterval.Value;
			foreach (RefinementInterval item in value)
			{
				string customValue = item.CustomValue;
				NumericRefinementInterval val2 = (NumericRefinementInterval)(object)((item is NumericRefinementInterval) ? item : null);
				if (val2 != null)
				{
					long lowerNum = val2.LowerNum;
					long upperNum = val2.UpperNum;
					val.AddNumericRefinementInterval(customValue, lowerNum, upperNum);
				}
				DateRefinementInterval val3 = (DateRefinementInterval)(object)((item is DateRefinementInterval) ? item : null);
				if (val3 != null)
				{
					DateTime lowerDate = val3.LowerDate;
					DateTime upperDate = val3.UpperDate;
					val.AddDateTimeRefinementInterval(customValue, lowerDate, upperDate);
				}
			}
			list.Add(val);
		}
		return list;
	}

	private string GetHiddenConstraints(string hiddenconstraints)
	{
		if (hiddenconstraints == null)
		{
			return null;
		}
		Version contractVersion = ((QueryProperties)properties).ContractVersion;
		if (SPSearchUtility.IsVersionO14(contractVersion) || SPSearchUtility.IsVersionO14point5(contractVersion))
		{
			string queryText = hiddenconstraints;
			int num = hiddenconstraints.IndexOf(" AND (", StringComparison.OrdinalIgnoreCase);
			if (num > -1)
			{
				int num2 = num + 6;
				string text = hiddenconstraints.Substring(0, num2);
				string[] array = hiddenconstraints.Substring(num2).Split();
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].StartsWith("site=", StringComparison.OrdinalIgnoreCase))
					{
						array[i] = "site:" + array[i].Substring(5);
					}
					else if ((array[i].StartsWith("owstaxid", StringComparison.OrdinalIgnoreCase) || array[i].StartsWith("\"owstaxid", StringComparison.OrdinalIgnoreCase)) && array[i].Contains('='))
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2887888u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Rewrite backward compatible taxonomy refiner from using '=' to using ':'");
						}
						array[i] = array[i].Replace('=', ':');
					}
				}
				queryText = text + string.Join(" ", array);
			}
			return ImsQueryInternal.GetBackwardCompatModifiedQuery(queryText, enableFql: false);
		}
		return hiddenconstraints;
	}

	private static List<string> UpdateSelectPropertiesOrUseDefaultWhenNullOrEmpty(StringCollection collection)
	{
		if (collection == null || collection.Count == 0)
		{
			return CreateDefaultSelectProperties();
		}
		List<string> list = new List<string>();
		StringEnumerator enumerator = collection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!current.Equals("rank", StringComparison.OrdinalIgnoreCase) && !current.Equals("docId", StringComparison.OrdinalIgnoreCase))
				{
					if (current.Equals("ContentClass", StringComparison.OrdinalIgnoreCase))
					{
						list.Add("contentclass");
					}
					if (current.Equals("SiteName", StringComparison.OrdinalIgnoreCase))
					{
						list.Add("sitename");
					}
					list.Add(current);
				}
			}
			return list;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static string SetRefinersOrUseDefaultWhenNullOrEmpty(string refinersFromSharePoint)
	{
		if (string.IsNullOrEmpty(refinersFromSharePoint))
		{
			return "Author";
		}
		return refinersFromSharePoint;
	}

	private static List<string> CreateDefaultSelectProperties()
	{
		List<string> list = new List<string>();
		list.Add("WorkId");
		list.Add("Title");
		list.Add("Author");
		list.Add("Size");
		list.Add("Path");
		list.Add("Description");
		list.Add("Write");
		list.Add("sitename");
		list.Add("CollapsingStatus");
		list.Add("HitHighlightedSummary");
		list.Add("HitHighlightedProperties");
		list.Add("contentclass");
		list.Add("IsDocument");
		list.Add("PictureThumbnailURL");
		list.Add("PopularSocialTags");
		list.Add("PictureWidth");
		list.Add("PictureHeight");
		list.Add("DatePictureTaken");
		list.Add("ServerRedirectedURL");
		list.Add("docaclmeta");
		return list;
	}
}
