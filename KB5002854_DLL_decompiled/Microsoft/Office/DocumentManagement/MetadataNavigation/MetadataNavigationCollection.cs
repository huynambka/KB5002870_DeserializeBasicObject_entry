using System;
using System.Collections.ObjectModel;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class MetadataNavigationCollection<TItemType> : KeyedCollection<Guid, TItemType> where TItemType : MetadataNavigationItem
{
	protected override Guid GetKeyForItem(TItemType metaDataNavigationItem)
	{
		return metaDataNavigationItem.FieldId;
	}

	public void AddIfKeyNotContained(TItemType item)
	{
		KeyedCollectionHelper.AddIfKeyNotContained(GetKeyForItem(item), item, this);
	}
}
