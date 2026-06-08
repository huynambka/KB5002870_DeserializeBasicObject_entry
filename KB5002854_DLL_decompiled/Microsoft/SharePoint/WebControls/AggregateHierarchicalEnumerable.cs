using System.Collections;
using System.Web.UI;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal class AggregateHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
{
	private ArrayList _navigatorList;

	public AggregateHierarchicalEnumerable(ArrayList navigatorList)
	{
		_navigatorList = navigatorList;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		ArrayList arrayList = new ArrayList(_navigatorList.Count);
		foreach (XPathNavigator navigator in _navigatorList)
		{
			arrayList.Add(new AggregateHierarchyData(navigator));
		}
		if (arrayList.Count == 0)
		{
			return null;
		}
		return arrayList.GetEnumerator();
	}

	IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
	{
		return (IHierarchyData)enumeratedItem;
	}
}
