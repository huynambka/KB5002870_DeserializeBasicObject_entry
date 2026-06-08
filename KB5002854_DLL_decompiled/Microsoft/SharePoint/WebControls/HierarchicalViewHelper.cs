using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

internal sealed class HierarchicalViewHelper
{
	public static IHierarchicalEnumerable SelectInternal(XmlDocument doc, string viewpath, string xpath)
	{
		XmlNodeList nodeList = SelectNodesOnDocument(doc, viewpath, xpath);
		return new XmlHierarchicalEnumerable(nodeList);
	}

	public static XmlNodeList SelectNodesOnDocument(XmlDocument doc, string viewpath, string xpath)
	{
		XmlNodeList result = null;
		if (string.IsNullOrEmpty(viewpath))
		{
			result = (string.IsNullOrEmpty(xpath) ? doc.ChildNodes : doc.SelectNodes(xpath));
		}
		else
		{
			XmlNode xmlNode = doc.SelectSingleNode(viewpath);
			if (xmlNode != null)
			{
				result = xmlNode.ChildNodes;
			}
		}
		return result;
	}
}
