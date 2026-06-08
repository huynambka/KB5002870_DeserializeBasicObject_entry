using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItem : ItemToItemBase
{
	internal override IList<RequestQueryTemplate> FanOutQueryTemplateList => ItemToItemRanking.RequestQueryTemplateList;

	private ItemToItemRanking ItemToItemRanking { get; set; }

	internal ItemToItem(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
		: base(resourceHandle, queryOptions)
	{
	}

	protected ItemToItem()
	{
	}

	protected override async Task<bool> FetchGroupMembershipToken(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		GroupMembership itemToItemGroupMembership = new GroupMembership(this, errorData);
		return await itemToItemGroupMembership.FetchGroupMembershipToken(cancellationToken);
	}

	protected override async Task<bool> FetchRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		await Task.Yield();
		ItemToItemPeopleProvider itemToItemPeopleProvider = new ItemToItemPeopleProvider(this);
		return await itemToItemPeopleProvider.GetRelevantPeople(errorData, cancellationToken);
	}

	protected override async Task<bool> FetchItemsForRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken)
	{
		ItemToItemRanking = new ItemToItemRanking(this, errorData);
		ItemsForRelevantPeople itemsForRelevantPeople = new ItemsForRelevantPeople(this, errorData);
		return await itemsForRelevantPeople.FanOut(cancellationToken);
	}

	protected override bool RankFetchedItems(TaskManagerErrorData errorData)
	{
		ItemToItemRanking.RankFetchedItemsAndSetResponse();
		return true;
	}
}
