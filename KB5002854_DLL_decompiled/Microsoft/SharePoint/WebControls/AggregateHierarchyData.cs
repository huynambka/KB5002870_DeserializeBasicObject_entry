using System.Collections;
using System.Web.UI;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal sealed class AggregateHierarchyData : IHierarchyData
{
	private XPathNavigator _navigator;

	bool IHierarchyData.HasChildren
	{
		get
		{
			if (!_navigator.HasChildren)
			{
				return _navigator.HasAttributes;
			}
			return true;
		}
	}

	object IHierarchyData.Item => _navigator;

	string IHierarchyData.Path => CreateRecursivePath(_navigator);

	string IHierarchyData.Type => _navigator.Name;

	internal AggregateHierarchyData(XPathNavigator navigator)
	{
		_navigator = navigator;
	}

	private string CreateRecursivePath(XPathNavigator navigator)
	{
		XPathNavigator xPathNavigator = navigator.Clone();
		if (!xPathNavigator.MoveToParent())
		{
			return string.Empty;
		}
		return CreateRecursivePath(xPathNavigator) + "/" + FindNodePosition(xPathNavigator, navigator);
	}

	private string FindNodePosition(XPathNavigator parentNavigator, XPathNavigator navigator)
	{
		if (navigator == null || parentNavigator == null)
		{
			return string.Empty;
		}
		XPathNavigator xPathNavigator = parentNavigator.Clone();
		if (navigator.NodeType == XPathNodeType.Element)
		{
			if (xPathNavigator.MoveToFirstChild())
			{
				do
				{
					if (xPathNavigator.IsSamePosition(navigator))
					{
						return navigator.Name;
					}
				}
				while (xPathNavigator.MoveToNext());
			}
		}
		else if (navigator.NodeType == XPathNodeType.Attribute && xPathNavigator.MoveToFirstAttribute())
		{
			do
			{
				if (xPathNavigator.IsSamePosition(navigator))
				{
					return "@" + xPathNavigator.Name;
				}
			}
			while (xPathNavigator.MoveToNextAttribute());
		}
		return string.Empty;
	}

	public override string ToString()
	{
		if (_navigator.NodeType == XPathNodeType.Attribute)
		{
			return _navigator.Value;
		}
		if (_navigator.Name != string.Empty)
		{
			return _navigator.Name;
		}
		return "root";
	}

	private ArrayList GetChildrenNodes()
	{
		ArrayList arrayList = new ArrayList();
		XPathNavigator xPathNavigator = _navigator.Clone();
		if (xPathNavigator.MoveToFirstChild())
		{
			arrayList.Add(xPathNavigator.Clone());
			while (xPathNavigator.MoveToNext())
			{
				arrayList.Add(xPathNavigator.Clone());
			}
		}
		else if (xPathNavigator.MoveToFirstAttribute())
		{
			arrayList.Add(xPathNavigator.Clone());
			while (xPathNavigator.MoveToNextAttribute())
			{
				arrayList.Add(xPathNavigator.Clone());
			}
		}
		return arrayList;
	}

	IHierarchicalEnumerable IHierarchyData.GetChildren()
	{
		ArrayList childrenNodes = GetChildrenNodes();
		if (childrenNodes.Count > 0)
		{
			return new AggregateHierarchicalEnumerable(childrenNodes);
		}
		return null;
	}

	IHierarchyData IHierarchyData.GetParent()
	{
		if (_navigator.MoveToParent())
		{
			return new AggregateHierarchyData(_navigator);
		}
		return null;
	}
}
