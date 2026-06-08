using System.Collections.Generic;
using System.Linq;
using System.Web.OData.Query;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItemRanking
{
	private const string ItemPopularityScoreProperty = "ItemPopularityScore";

	private const string ItemRankingScoreProperty = "ItemRankingScore";

	private const string PersonRankingScoreProperty = "PersonRankingScore";

	private const int DefaultTop = 10;

	private const string RecommendedFacetPath = "Recommended";

	private const string ItemPopularityScoreRelativePath = "Recommended/ItemPopularityScore";

	private const string ItemRankingScoreRelativePath = "Recommended/ItemRankingScore";

	private const string PersonRankingScoreRelativePath = "Recommended/PersonRankingScore";

	private ItemToItemBase ItemToItem { get; set; }

	private ItemToItemQueryParameters QueryParameters { get; set; }

	private ItemToItemJsonParser JsonParser { get; set; }

	private TaskManagerErrorData ErrorData { get; set; }

	internal IList<RequestQueryTemplate> RequestQueryTemplateList => QueryParameters.RequestQueryTemplateList;

	internal ItemToItemRanking(ItemToItemBase itemToItem, TaskManagerErrorData errorData)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemToItem, "itemToItem");
		ObjectExtensions.ThrowIfArgumentNull((object)errorData, "errorData");
		ItemToItem = itemToItem;
		ErrorData = errorData;
		QueryParameters = new ItemToItemQueryParameters(itemToItem, errorData);
		JsonParser = new ItemToItemJsonParser(itemToItem, QueryParameters, errorData);
	}

	internal void RankFetchedItemsAndSetResponse()
	{
		JsonParser.ParseItemsReturnFromExo();
		JsonParser.NormalizeItemPropertyValues();
		ComputeRankingScores();
		SetFacetResponse();
	}

	private void ComputeRankingScores()
	{
		foreach (ItemRecommendedExtended value in JsonParser.Items.Values)
		{
			double num = 0.0;
			int count = value.ParsedProperties.Keys.Count;
			int num2 = value.ParsedProperties.Keys.Sum((OrderByCondition x) => x.Position + 1);
			foreach (OrderByCondition key in value.ParsedPropertiesZeroToOneNormalized.Keys)
			{
				double num3 = (double)(count - key.Position) * 1.0 / (double)num2;
				double num4 = value.ParsedPropertiesZeroToOneNormalized[key];
				num += num3 * num4;
			}
			value.Item.Recommendation.ItemRankingScore = num;
		}
	}

	private void SetFacetResponse()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		FileServiceHelper.EncodeId(ItemToItem.ResourceHandle.DriveKey.SiteKey.SiteId, ItemToItem.ResourceHandle.DriveKey.SiteKey.WebId, ItemToItem.ResourceHandle.ItemKey.ItemId);
		ItemsFacet val = new ItemsFacet();
		IEnumerable<Item> source = JsonParser.Items.Select((KeyValuePair<string, ItemRecommendedExtended> x) => x.Value.Item);
		if (((ODataQueryOptions)ItemToItem.QueryOptions).OrderBy != null)
		{
			foreach (OrderByNode orderByNode in ((ODataQueryOptions)ItemToItem.QueryOptions).OrderBy.OrderByNodes)
			{
				OrderByOpenPropertyNode val2 = (OrderByOpenPropertyNode)(object)((orderByNode is OrderByOpenPropertyNode) ? orderByNode : null);
				if (val2 == null)
				{
					continue;
				}
				switch (val2.PropertyName)
				{
				case "ItemPopularityScore":
					source = (((int)((OrderByNode)val2).Direction == 1) ? source.OrderByDescending((Item x) => x.Recommendation.ItemPopularityScore) : source.OrderBy((Item x) => x.Recommendation.ItemPopularityScore));
					CollectionExtensions.SetOrderedBy<ItemsFacet>(val, "Recommended/ItemPopularityScore", ((OrderByNode)val2).Direction);
					break;
				case "ItemRankingScore":
					source = (((int)((OrderByNode)val2).Direction == 1) ? source.OrderByDescending((Item x) => x.Recommendation.ItemRankingScore) : source.OrderBy((Item x) => x.Recommendation.ItemRankingScore));
					CollectionExtensions.SetOrderedBy<ItemsFacet>(val, "Recommended/ItemRankingScore", ((OrderByNode)val2).Direction);
					break;
				}
			}
		}
		else
		{
			source = from x in source
				orderby x.Recommendation.ItemPopularityScore descending, x.Recommendation.ItemRankingScore descending
				select x;
		}
		int count = ((((ODataQueryOptions)ItemToItem.QueryOptions).Skip != null) ? ((ODataQueryOptions)ItemToItem.QueryOptions).Skip.Value : 0);
		source = source.Skip(count);
		int count2 = ((((ODataQueryOptions)ItemToItem.QueryOptions).Top != null) ? ((ODataQueryOptions)ItemToItem.QueryOptions).Top.Value : 10);
		source = source.Take(count2);
		List<Item> list = source.ToList();
		((Collection<Item>)(object)val).AddRange((IEnumerable<Item>)list);
		VroomObjectExtensions.SetExpandedOn<ItemsFacet>(val, new string[1] { "analytics" });
		ItemToItem.ItemsFacet = val;
	}
}
