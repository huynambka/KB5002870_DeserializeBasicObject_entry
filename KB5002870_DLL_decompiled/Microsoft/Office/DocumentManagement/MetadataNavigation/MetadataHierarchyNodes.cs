using System.Collections;
using System.Collections.ObjectModel;
using System.Web.UI;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal class MetadataHierarchyNodes : KeyedCollection<string, MetadataHierarchyNode>, IHierarchicalEnumerable, IEnumerable
{
	protected override string GetKeyForItem(MetadataHierarchyNode item)
	{
		if (item != null)
		{
			return item.Path;
		}
		return string.Empty;
	}

	public IHierarchyData GetHierarchyData(object enumeratedItem)
	{
		return enumeratedItem as IHierarchyData;
	}

	internal static MetadataHierarchyNodes WrapHierarchyNodes(string parentNodePath, IHierarchicalEnumerable nodesToWrap)
	{
		MetadataHierarchyNodes metadataHierarchyNodes = new MetadataHierarchyNodes();
		foreach (IHierarchyData item2 in nodesToWrap)
		{
			if (item2 is MetadataHierarchyNode item)
			{
				metadataHierarchyNodes.Add(item);
			}
			else
			{
				metadataHierarchyNodes.Add(new MetadataHierarchyNodeSiteObject(parentNodePath, item2));
			}
		}
		return metadataHierarchyNodes;
	}
}
