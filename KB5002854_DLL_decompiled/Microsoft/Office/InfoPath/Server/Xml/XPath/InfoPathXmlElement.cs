using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXmlElement : XmlElement, IInfoPathNodeMetadata
{
	private InfoPathNodeMetadata _metadata;

	public override string InnerText
	{
		get
		{
			return base.InnerText;
		}
		set
		{
			XmlNode firstChild = FirstChild;
			if (firstChild != null && firstChild.NodeType == XmlNodeType.CDATA && firstChild.NextSibling == null)
			{
				firstChild.Value = value;
			}
			else
			{
				base.InnerText = value;
			}
		}
	}

	public InfoPathNodeMetadata Metadata
	{
		get
		{
			return _metadata;
		}
		set
		{
			_metadata = value;
		}
	}

	public bool Exists => _metadata != null;

	public override IXmlSchemaInfo SchemaInfo
	{
		get
		{
			if (((InfoPathXmlDocument)OwnerDocument).HideSchemaInfo)
			{
				return null;
			}
			return base.SchemaInfo;
		}
	}

	internal InfoPathXmlElement(string prefix, string localName, string namespaceURI, XmlDocument doc)
		: base(prefix, localName, namespaceURI, doc)
	{
	}

	public override XmlNode ReplaceChild(XmlNode newChild, XmlNode oldChild)
	{
		if (oldChild != null && newChild != null && oldChild.NodeType == XmlNodeType.Text && newChild.NodeType == XmlNodeType.Text)
		{
			oldChild.Value = newChild.Value;
			return oldChild;
		}
		return base.ReplaceChild(newChild, oldChild);
	}
}
