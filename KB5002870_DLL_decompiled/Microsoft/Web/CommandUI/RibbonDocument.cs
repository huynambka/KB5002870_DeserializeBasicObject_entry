using System.IO;
using System.Xml;

namespace Microsoft.Web.CommandUI;

public class RibbonDocument
{
	private DataNode _elementNode;

	public DataNode DocumentElement => _elementNode.ChildNodes[0];

	public RibbonDocument()
	{
		_elementNode = new DataNode(null);
	}

	public virtual void Save(TextWriter w)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		xmlTextWriter.WriteStartDocument();
		foreach (DataNode childNode in _elementNode.ChildNodes)
		{
			childNode.WriteTo(xmlTextWriter);
		}
		xmlTextWriter.Flush();
	}

	public DataNode SelectSingleNode(string xpath)
	{
		if (DocumentElement == null)
		{
			return null;
		}
		xpath = xpath.TrimStart('/');
		return DocumentElement.SelectSingleNode(xpath);
	}

	public RibbonNodeList SelectNodes(string xpath)
	{
		xpath = xpath.TrimStart('/');
		return _elementNode.SelectNodes(xpath);
	}

	public void AppendChild(DataNode ribbonNode, bool bClone)
	{
		_elementNode.AppendChild(ribbonNode, bClone);
	}
}
