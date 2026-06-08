using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItemJsonParser
{
	private ItemToItemBase ItemToItem { get; set; }

	private ItemToItemQueryParameters QueryParameters { get; set; }

	private TaskManagerErrorData ErrorData { get; set; }

	private Dictionary<OrderByCondition, List<ValueWrapper>> ValuesPerCondition { get; set; }

	private Dictionary<OrderByCondition, double> MeanPerCondition { get; set; }

	private Dictionary<OrderByCondition, double> StandardDeviationPerCondition { get; set; }

	private Dictionary<OrderByCondition, double> MinStdDevNormalizedValuesPerCondition { get; set; }

	private Dictionary<OrderByCondition, double> MaxStdDevNormalizedValuesPerCondition { get; set; }

	internal Dictionary<string, ItemRecommendedExtended> Items { get; set; }

	internal ItemToItemJsonParser(ItemToItemBase itemToItem, ItemToItemQueryParameters queryParameters, TaskManagerErrorData errorData)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemToItem, "itemToItem");
		ObjectExtensions.ThrowIfArgumentNull((object)queryParameters, "queryParameters");
		ItemToItem = itemToItem;
		QueryParameters = queryParameters;
		ErrorData = errorData;
	}

	internal void ParseItemsReturnFromExo()
	{
		Items = new Dictionary<string, ItemRecommendedExtended>();
		ValuesPerCondition = new Dictionary<OrderByCondition, List<ValueWrapper>>();
		foreach (ItemToItemPerson itemToItemPerson in ItemToItem.ItemToItemPersonList)
		{
			if (itemToItemPerson.RelevantItemsJObjectList == null)
			{
				continue;
			}
			for (int i = 0; i < itemToItemPerson.RelevantItemsJObjectList.Count; i++)
			{
				JObject val = itemToItemPerson.RelevantItemsJObjectList.ElementAt(i);
				List<OrderByCondition> includedFilters = QueryParameters.IncludedFiltersList.ElementAt(i);
				foreach (JToken item in (IEnumerable<JToken>)val["value"])
				{
					string itemIdFromItemJson = GetItemIdFromItemJson(item);
					if (Items.ContainsKey(itemIdFromItemJson))
					{
						ItemRecommendationFacet recommendation = Items[itemIdFromItemJson].Item.Recommendation;
						recommendation.ItemPopularityScore += itemToItemPerson.RankedPerson.RankScore;
					}
					else
					{
						ItemRecommendedExtended value = ParseItemJson(itemIdFromItemJson, item, includedFilters, itemToItemPerson);
						Items.Add(itemIdFromItemJson, value);
					}
				}
			}
		}
	}

	internal void NormalizeItemPropertyValues()
	{
		MeanPerCondition = new Dictionary<OrderByCondition, double>();
		StandardDeviationPerCondition = new Dictionary<OrderByCondition, double>();
		foreach (OrderByCondition key in ValuesPerCondition.Keys)
		{
			IEnumerable<double> enumerable = ValuesPerCondition[key].Select((ValueWrapper x) => x.GetDoubleRepresentation());
			double num = enumerable.Average();
			double value = CalculateStdDev(enumerable, num);
			MeanPerCondition.Add(key, num);
			StandardDeviationPerCondition.Add(key, value);
		}
		MinStdDevNormalizedValuesPerCondition = new Dictionary<OrderByCondition, double>();
		MaxStdDevNormalizedValuesPerCondition = new Dictionary<OrderByCondition, double>();
		foreach (ItemRecommendedExtended value3 in Items.Values)
		{
			value3.ParsedPropertiesStandardDeviationNormalized = new SortedDictionary<OrderByCondition, double>();
			foreach (OrderByCondition key2 in value3.ParsedProperties.Keys)
			{
				double doubleRepresentation = value3.ParsedProperties[key2].GetDoubleRepresentation();
				double num2 = MeanPerCondition[key2];
				double num3 = StandardDeviationPerCondition[key2];
				double num4 = ((num3 == 0.0) ? 0.0 : ((doubleRepresentation - num2) / num3));
				value3.ParsedPropertiesStandardDeviationNormalized.Add(key2, num4);
				UpdateMinAndMaxStdDevNormalizedValues(key2, num4);
			}
		}
		foreach (ItemRecommendedExtended value4 in Items.Values)
		{
			value4.ParsedPropertiesZeroToOneNormalized = new SortedDictionary<OrderByCondition, double>();
			foreach (OrderByCondition key3 in value4.ParsedProperties.Keys)
			{
				double num5 = MinStdDevNormalizedValuesPerCondition[key3];
				double num6 = MaxStdDevNormalizedValuesPerCondition[key3];
				double num7 = value4.ParsedPropertiesStandardDeviationNormalized[key3];
				double num8 = num6 - num5;
				double value2 = ((!key3.IsDescending) ? ((num8 == 0.0) ? 0.0 : ((num6 - num7) / num8)) : ((num8 == 0.0) ? 0.0 : ((num7 - num5) / num8)));
				value4.ParsedPropertiesZeroToOneNormalized.Add(key3, value2);
			}
		}
	}

	private string GetItemIdFromItemJson(JToken itemJson)
	{
		string graphId = ((object)itemJson[(object)"Id"]).ToString();
		return AnalyticsHelper.GetItemIdFromGraphId(graphId);
	}

	private ItemRecommendedExtended ParseItemJson(string itemId, JToken itemJson, List<OrderByCondition> includedFilters, ItemToItemPerson person)
	{
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected O, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		SortedDictionary<OrderByCondition, ValueWrapper> sortedDictionary = new SortedDictionary<OrderByCondition, ValueWrapper>();
		foreach (OrderByCondition standardOrderByCondition in QueryParameters.StandardOrderByConditions)
		{
			string input = FindPropertyValueInJson(itemJson, standardOrderByCondition.Property, standardOrderByCondition.CVT);
			ValueWrapper value = new ValueWrapper(input);
			sortedDictionary.Add(standardOrderByCondition, value);
			UpdateValuesPerCondition(standardOrderByCondition, value);
		}
		foreach (OrderByCondition includedFilter in includedFilters)
		{
			ValueWrapper value2 = new ValueWrapper(input: true);
			sortedDictionary.Add(includedFilter, value2);
			UpdateValuesPerCondition(includedFilter, value2);
		}
		foreach (OrderByCondition item2 in QueryParameters.FilterOrderByConditions.Except(includedFilters).ToList())
		{
			ValueWrapper value3 = new ValueWrapper(input: false);
			sortedDictionary.Add(item2, value3);
			UpdateValuesPerCondition(item2, value3);
		}
		string name = ((object)itemJson[(object)"FileName"]).ToString();
		long value4 = ((itemJson[(object)"FileSize"] != null) ? Convert.ToInt64(itemJson[(object)"FileSize"]) : 0);
		JToken val = itemJson[(object)"SharePointItem"];
		string displayName = string.Empty;
		string contentClass = string.Empty;
		if (val != null)
		{
			displayName = ((val[(object)"ModifiedByDisplayName"] != null) ? ((object)val[(object)"ModifiedByDisplayName"]).ToString() : string.Empty);
			contentClass = ((val[(object)"ContentClass"] != null) ? ((object)val[(object)"ContentClass"]).ToString() : string.Empty);
		}
		DateTimeOffset? lastModifiedDateTime = ((itemJson[(object)"FileModifiedTime"] != null) ? ((DateTimeOffset?)itemJson[(object)"FileModifiedTime"]) : ((DateTimeOffset?)null));
		DateTimeOffset? createdDateTime = ((itemJson[(object)"FileCreatedTime"] != null) ? ((DateTimeOffset?)itemJson[(object)"FileCreatedTime"]) : ((DateTimeOffset?)null));
		JToken val2 = itemJson[(object)"Visualization"];
		string webUrl = string.Empty;
		if (val2 != null)
		{
			webUrl = ((val2[(object)"AccessUrl"] != null) ? ((object)val2[(object)"AccessUrl"]).ToString() : string.Empty);
		}
		string graphId = ((object)itemJson[(object)"Id"]).ToString();
		string spoDriveIdFromGraphId = ItemToItemHelper.GetSpoDriveIdFromGraphId(graphId, ErrorData);
		string driveType = ItemToItemHelper.GetDriveType(contentClass);
		ItemAnalytics val3 = new ItemAnalytics();
		if (itemJson[(object)"AllTimeAnalyticsStats"] != null)
		{
			ItemActivityStat val4 = new ItemActivityStat();
			val4.Access = new ItemActionStatFacet();
			ItemActivityStat activityStat = val4;
			AnalyticsHelper.UpdateActivityStatFromAnalyticsStatsJson(itemJson[(object)"AllTimeAnalyticsStats"], ref activityStat, null);
			val3.AllTime = activityStat;
			VroomObjectExtensions.SetExpandedOn<ItemAnalytics>(val3, new string[1] { "allTime" });
		}
		if (itemJson[(object)"LastSevenDaysAnalyticsStats"] != null)
		{
			ItemActivityStat val5 = new ItemActivityStat();
			val5.Access = new ItemActionStatFacet();
			ItemActivityStat activityStat2 = val5;
			AnalyticsHelper.UpdateActivityStatFromAnalyticsStatsJson(itemJson[(object)"LastSevenDaysAnalyticsStats"], ref activityStat2, null);
			val3.LastSevenDays = activityStat2;
			VroomObjectExtensions.SetExpandedOn<ItemAnalytics>(val3, new string[1] { "lastSevenDays" });
		}
		Item val6 = new Item();
		val6.Id = itemId;
		val6.Name = name;
		val6.Size = value4;
		val6.CreatedDateTime = createdDateTime;
		val6.LastModifiedDateTime = lastModifiedDateTime;
		val6.WebUrl = webUrl;
		IdentitySet val7 = new IdentitySet();
		Identity val8 = new Identity();
		val8.DisplayName = displayName;
		val7.User = val8;
		val6.LastModifiedBy = val7;
		ItemReference val9 = new ItemReference();
		val9.DriveId = spoDriveIdFromGraphId;
		val9.DriveType = driveType;
		val6.ParentReference = val9;
		ItemRecommendationFacet val10 = new ItemRecommendationFacet();
		val10.ItemPopularityScore = person.RankedPerson.RankScore;
		val6.Recommendation = val10;
		val6.Analytics = val3;
		Item item = val6;
		ItemRecommendedExtended itemRecommendedExtended = new ItemRecommendedExtended();
		itemRecommendedExtended.Item = item;
		itemRecommendedExtended.ParsedProperties = sortedDictionary;
		return itemRecommendedExtended;
	}

	private void UpdateValuesPerCondition(OrderByCondition key, ValueWrapper value)
	{
		if (!ValuesPerCondition.TryGetValue(key, out var value2))
		{
			value2 = new List<ValueWrapper>();
			ValuesPerCondition.Add(key, value2);
		}
		value2.Add(value);
	}

	private void UpdateMinAndMaxStdDevNormalizedValues(OrderByCondition orderByCondition, double normalizedValue)
	{
		double value;
		bool flag = MinStdDevNormalizedValuesPerCondition.TryGetValue(orderByCondition, out value);
		if (!flag || (flag && normalizedValue < value))
		{
			MinStdDevNormalizedValuesPerCondition[orderByCondition] = normalizedValue;
		}
		double value2;
		bool flag2 = MaxStdDevNormalizedValuesPerCondition.TryGetValue(orderByCondition, out value2);
		if (!flag2 || (flag2 && normalizedValue > value2))
		{
			MaxStdDevNormalizedValuesPerCondition[orderByCondition] = normalizedValue;
		}
	}

	private double CalculateStdDev(IEnumerable<double> values, double mean)
	{
		double result = 0.0;
		if (values.Count() > 0)
		{
			double num = values.Sum((double d) => Math.Pow(d - mean, 2.0));
			result = Math.Sqrt(num / (double)(values.Count() - 1));
		}
		return result;
	}

	private static string FindPropertyValueInJson(JToken json, string propName, string additionalLayer = null)
	{
		JToken val = json;
		if (json != null)
		{
			if (additionalLayer != null)
			{
				val = json[(object)additionalLayer];
			}
			if (val != null)
			{
				JToken val2 = val[(object)propName];
				if (val2 != null)
				{
					return ((object)val2).ToString();
				}
			}
		}
		return null;
	}
}
