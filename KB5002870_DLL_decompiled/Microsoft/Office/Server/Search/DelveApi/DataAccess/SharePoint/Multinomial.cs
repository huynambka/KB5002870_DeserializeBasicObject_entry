using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class Multinomial
{
	private Random rand;

	private Dictionary<EdgeType, long> categoryPriorities;

	internal List<Tuple<EdgeType, double>> CategorySelectionThresholds;

	public Multinomial(int seed, Dictionary<EdgeType, long> categoryPriorities)
	{
		rand = new Random(seed);
		this.categoryPriorities = categoryPriorities;
	}

	public Multinomial()
	{
	}

	public EdgeType Next()
	{
		EdgeType result = EdgeType.TrendingAround;
		double num = rand.NextDouble();
		foreach (Tuple<EdgeType, double> categorySelectionThreshold in CategorySelectionThresholds)
		{
			if (num <= categorySelectionThreshold.Item2)
			{
				result = categorySelectionThreshold.Item1;
				break;
			}
		}
		return result;
	}

	internal int GetSeedFromResultSet(IDictionary<EdgeType, List<ContentItem>> sourcesToFederate, int maxRank = 10)
	{
		int num = 0;
		foreach (EdgeType item in sourcesToFederate.Keys.OrderBy((EdgeType r) => (int)r))
		{
			int num2 = 0;
			foreach (ContentItem item2 in sourcesToFederate[item])
			{
				num ^= item2.Id.GetHashCode();
				if (num2++ > maxRank)
				{
					break;
				}
			}
		}
		return num;
	}

	internal void SeedRandomizerFromResultSet(IDictionary<EdgeType, List<ContentItem>> sourcesToFederate, int maxRank = 10)
	{
		rand = new Random(GetSeedFromResultSet(sourcesToFederate, maxRank));
	}

	private int NumCategories()
	{
		return categoryPriorities.Count;
	}

	public void RemoveCategoryAndRenormalize(EdgeType category)
	{
		categoryPriorities.Remove(category);
		if (NumCategories() > 0)
		{
			Normalize();
		}
	}

	internal void Normalize()
	{
		long categorySum = 0L;
		if (NumCategories() > 0)
		{
			categorySum = categoryPriorities.Sum((KeyValuePair<EdgeType, long> r) => r.Value);
		}
		ComputeThresholds(categorySum);
	}

	private void ComputeThresholds(long categorySum)
	{
		if ((double)categorySum < 0.0001)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InfeedFederationError, "Category priorities are too low.");
		}
		CategorySelectionThresholds = new List<Tuple<EdgeType, double>>();
		double num = 0.0;
		foreach (KeyValuePair<EdgeType, long> categoryPriority in categoryPriorities)
		{
			num += (double)categoryPriority.Value;
			CategorySelectionThresholds.Add(new Tuple<EdgeType, double>(categoryPriority.Key, num / (double)categorySum));
		}
	}

	public Dictionary<EdgeType, IEnumerable<ContentItem>> GroupContentItemsPerEdgeType(IList<ContentItem> contentItems)
	{
		GetEdgePropertiesForList(contentItems);
		Dictionary<EdgeType, IEnumerable<ContentItem>> dictionary = new Dictionary<EdgeType, IEnumerable<ContentItem>>();
		foreach (IGrouping<EdgeType, ContentItem> item in from item in contentItems
			group item by item.InternalActivityData.Edges.First().Action)
		{
			dictionary[item.Key] = item;
		}
		return dictionary;
	}

	public IDictionary<ContentItem, IDictionary<string, object>> GetEdgePropertiesForList(IList<ContentItem> contentItems)
	{
		Dictionary<ContentItem, IDictionary<string, object>> dictionary = new Dictionary<ContentItem, IDictionary<string, object>>();
		foreach (ContentItem contentItem in contentItems)
		{
			dictionary[contentItem] = GetEdgePropertiesFromItem(contentItem);
		}
		return dictionary;
	}

	public T GetPropertyFromItem<T>(ContentItem item, string propertyKey)
	{
		return GetPropertyFromEdgeProperties<T>(GetEdgePropertiesFromItem(item), propertyKey);
	}

	public IDictionary<string, object> GetEdgePropertiesFromItem(ContentItem contentItem)
	{
		ContentItemProperty contentItemProperty = contentItem.Properties.FirstOrDefault((ContentItemProperty contentItemProperty2) => contentItemProperty2.Name == "Edges");
		if (contentItemProperty != null)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)new JavaScriptSerializer().Deserialize<object[]>(contentItemProperty.Value).FirstOrDefault();
			if (dictionary != null)
			{
				KeyValuePair<string, object> keyValuePair = dictionary.FirstOrDefault((KeyValuePair<string, object> item) => item.Key == "Properties");
				if (keyValuePair.Key != null)
				{
					return (Dictionary<string, object>)keyValuePair.Value;
				}
			}
		}
		return new Dictionary<string, object>();
	}

	public T GetPropertyFromEdgeProperties<T>(IDictionary<string, object> properties, string propertyKey)
	{
		KeyValuePair<string, object> keyValuePair = properties.FirstOrDefault((KeyValuePair<string, object> p) => p.Key == propertyKey);
		if (keyValuePair.Key != null)
		{
			if (typeof(T).FullName == "Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.EdgeType")
			{
				return (T)keyValuePair.Value;
			}
			return (T)Convert.ChangeType(keyValuePair.Value, typeof(T));
		}
		return default(T);
	}
}
