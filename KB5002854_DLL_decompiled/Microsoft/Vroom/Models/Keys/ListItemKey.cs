using System;

namespace Microsoft.Vroom.Models.Keys;

internal class ListItemKey
{
	public string Id { get; private set; }

	public Guid UniqueId { get; private set; }

	public ListItemKey(string listItemId)
	{
		Id = listItemId;
	}

	public ListItemKey(Guid uniqueId)
	{
		UniqueId = uniqueId;
	}
}
