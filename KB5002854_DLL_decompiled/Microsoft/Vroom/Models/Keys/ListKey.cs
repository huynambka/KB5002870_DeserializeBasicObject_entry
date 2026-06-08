using System;

namespace Microsoft.Vroom.Models.Keys;

internal class ListKey
{
	public Guid ListId { get; private set; }

	public string ListTitle { get; private set; }

	public ListKey(Guid listId)
	{
		ListId = listId;
	}

	public ListKey(string listTitle)
	{
		ListId = Guid.Empty;
		ListTitle = listTitle;
	}
}
