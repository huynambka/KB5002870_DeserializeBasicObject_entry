using System;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200302D RID: 12333
	internal sealed class HierarchicalViewHelper
	{
		// Token: 0x0601DDF4 RID: 122356 RVA: 0x00A50D58 File Offset: 0x00A4EF58
		public static IHierarchicalEnumerable SelectInternal(XmlDocument doc, string viewpath, string xpath)
		{
			XmlNodeList xmlNodeList = HierarchicalViewHelper.SelectNodesOnDocument(doc, viewpath, xpath);
			return new XmlHierarchicalEnumerable(xmlNodeList);
		}

		// Token: 0x0601DDF5 RID: 122357 RVA: 0x00A50D74 File Offset: 0x00A4EF74
		public static XmlNodeList SelectNodesOnDocument(XmlDocument doc, string viewpath, string xpath)
		{
			XmlNodeList xmlNodeList = null;
			if (!string.IsNullOrEmpty(viewpath))
			{
				XmlNode xmlNode = doc.SelectSingleNode(viewpath);
				if (xmlNode != null)
				{
					xmlNodeList = xmlNode.ChildNodes;
				}
			}
			else if (!string.IsNullOrEmpty(xpath))
			{
				xmlNodeList = doc.SelectNodes(xpath);
			}
			else
			{
				xmlNodeList = doc.ChildNodes;
			}
			return xmlNodeList;
		}
	}
}
