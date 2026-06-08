using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class SearchResultsFederator
{
	private SharePointSearchDataSource sharePointSearchDataSource;

	internal Multinomial Multinominal { get; set; }

	internal static HashSet<EdgeType> SpoEdgesToFederate { get; set; }

	static SearchResultsFederator()
	{
		SpoEdgesToFederate = new HashSet<EdgeType>
		{
			EdgeType.Attachments,
			EdgeType.PopularAndDistant,
			EdgeType.TrendingAround
		};
	}

	public SearchResultsFederator(SharePointSearchDataSource sharePointSearchDataSource)
	{
		this.sharePointSearchDataSource = sharePointSearchDataSource;
		Multinominal = new Multinomial();
	}

	public async Task<IList<ContentItem>> GetFederatedFeed(int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		Stopwatch sw = new Stopwatch();
		sw.Start();
		try
		{
			ULS.SendTraceTag(8402509u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetFederatedFeed({0}) start.");
			IList<ContentItem> contentItems = await sharePointSearchDataSource.GetFederatedFeedItems(0, 130, selectProperties, excludedItemTypes);
			ULS.SendTraceTag(8402510u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetFederatedFeedItems - Got results from SP - Elapsed time:{0}", sw.ElapsedMilliseconds);
			sw.Restart();
			Dictionary<EdgeType, IEnumerable<ContentItem>> groupedContentItems = Multinominal.GroupContentItemsPerEdgeType(contentItems);
			ULS.SendTraceTag(8402511u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetFederatedFeed - Parsed results and grouped per edge type - Elapsed time:{0}", sw.ElapsedMilliseconds);
			sw.Restart();
			IList<ContentItem> federatedFeed = GenerateFederatedFeed(groupedContentItems, skip, limit);
			ULS.SendTraceTag(8402512u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetFederatedFeed - Generated federated feed - Elapsed time:{0}", sw.ElapsedMilliseconds);
			sw.Stop();
			return federatedFeed;
		}
		finally
		{
			ULS.SendTraceTag(8402513u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetFederatedFeed end.");
		}
	}

	public IList<ContentItem> GenerateFederatedFeed(IDictionary<EdgeType, IEnumerable<ContentItem>> groupedContentItems, int skip = 0, int limit = 100)
	{
		if (groupedContentItems == null)
		{
			throw new ArgumentNullException("groupedContentItems");
		}
		List<ContentItem> list = (groupedContentItems.ContainsKey(EdgeType.Attachments) ? groupedContentItems[EdgeType.Attachments].OrderByDescending((ContentItem item) => Multinominal.GetPropertyFromItem<DateTime>(item, "Time")).Take(20).ToList() : new List<ContentItem>());
		List<ContentItem> list2 = (groupedContentItems.ContainsKey(EdgeType.TrendingAround) ? groupedContentItems[EdgeType.TrendingAround].OrderByDescending((ContentItem item) => Multinominal.GetPropertyFromItem<int>(item, "Weight")).Take(100).ToList() : new List<ContentItem>());
		List<ContentItem> list3 = (groupedContentItems.ContainsKey(EdgeType.PopularAndDistant) ? groupedContentItems[EdgeType.PopularAndDistant].OrderByDescending((ContentItem item) => Multinominal.GetPropertyFromItem<int>(item, "Weight")).Take(10).ToList() : new List<ContentItem>());
		List<ContentItem> list4 = new List<ContentItem>();
		int num = list.Count + list2.Count + list3.Count;
		int count = Math.Min(limit, num - skip);
		Dictionary<EdgeType, List<ContentItem>> dictionary = new Dictionary<EdgeType, List<ContentItem>>();
		dictionary.Add(EdgeType.TrendingAround, list2);
		dictionary.Add(EdgeType.Attachments, list);
		dictionary.Add(EdgeType.PopularAndDistant, list3);
		Dictionary<EdgeType, List<ContentItem>> sourcesToFederate = dictionary;
		Multinominal = new Multinomial(0, new Dictionary<EdgeType, long>
		{
			{
				EdgeType.Attachments,
				30L
			},
			{
				EdgeType.PopularAndDistant,
				30L
			},
			{
				EdgeType.TrendingAround,
				50L
			}
		});
		Multinominal.SeedRandomizerFromResultSet(sourcesToFederate);
		Multinominal.Normalize();
		return GenerateAdaptiveFeed(sourcesToFederate).Skip(skip).Take(count).ToList();
	}

	private List<ContentItem> GenerateAdaptiveFeed(IDictionary<EdgeType, List<ContentItem>> sourcesToFederate)
	{
		foreach (EdgeType key in sourcesToFederate.Keys)
		{
			if (sourcesToFederate[key].Count == 0)
			{
				Multinominal.RemoveCategoryAndRenormalize(key);
			}
		}
		List<ContentItem> list = new List<ContentItem>();
		int num = 0;
		while (sourcesToFederate.Sum((KeyValuePair<EdgeType, List<ContentItem>> x) => x.Value.Count()) > 0 && Multinominal.CategorySelectionThresholds.Count > 0 && num++ < 200)
		{
			EdgeType edgeType = Multinominal.Next();
			if (sourcesToFederate.ContainsKey(edgeType) && sourcesToFederate[edgeType].Any())
			{
				ContentItem contentItem = sourcesToFederate[edgeType].First();
				if (contentItem.Properties != null)
				{
					if (!contentItem.Properties.Any((ContentItemProperty x) => x.Name == "SourceRanker" && !string.IsNullOrEmpty(x.Value)))
					{
						contentItem.Properties.Add(new ContentItemProperty("SourceRanker", edgeType.ToString()));
					}
				}
				else
				{
					contentItem.Properties = new List<ContentItemProperty>
					{
						new ContentItemProperty("SourceRanker", edgeType.ToString())
					};
				}
				list.Add(contentItem);
				sourcesToFederate[edgeType].Remove(contentItem);
			}
			if (sourcesToFederate.ContainsKey(edgeType) && !sourcesToFederate[edgeType].Any())
			{
				Multinominal.RemoveCategoryAndRenormalize(edgeType);
			}
		}
		return list;
	}
}
