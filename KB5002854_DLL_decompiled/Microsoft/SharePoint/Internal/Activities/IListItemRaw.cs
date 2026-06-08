using System;

namespace Microsoft.SharePoint.Internal.Activities;

public interface IListItemRaw
{
	int itemId { get; }

	Guid uniqueId { get; }

	Guid listId { get; }
}
