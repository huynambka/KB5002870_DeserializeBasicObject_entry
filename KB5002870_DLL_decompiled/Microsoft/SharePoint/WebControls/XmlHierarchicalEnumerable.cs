using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class XmlHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
{
	private string _path;

	private XmlNodeList _nodeList;

	internal string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
		}
	}

	internal XmlHierarchicalEnumerable(XmlNodeList nodeList)
	{
		_nodeList = nodeList;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (XmlNode node in _nodeList)
		{
			if (node.NodeType == XmlNodeType.Element || node.NodeType == XmlNodeType.CDATA)
			{
				yield return new XmlHierarchyData(this, node);
			}
		}
	}

	IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
	{
		return (IHierarchyData)enumeratedItem;
	}
}
