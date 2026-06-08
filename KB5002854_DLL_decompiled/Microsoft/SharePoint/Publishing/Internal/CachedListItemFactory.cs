using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CachedListItemFactory
{
	public static ICachedListItem CreateCachedListItem(SPListItem item, SPListItem alternateItem, bool parentIsWeb, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo)
	{
		if (CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			return new CachedListItemByRequest(factory, item);
		}
		return CachedListItem.CreateCachedListItem(item, alternateItem, parentIsWeb, factory, ref fieldInfo);
	}
}
