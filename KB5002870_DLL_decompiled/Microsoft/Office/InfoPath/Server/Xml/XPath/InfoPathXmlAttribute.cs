using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXmlAttribute : XmlAttribute, IInfoPathNodeMetadata
{
	private InfoPathNodeMetadata _metadata;

	internal bool HasRealData
	{
		get
		{
			if (FirstChild is InfoPathXmlText infoPathXmlText)
			{
				return infoPathXmlText.HasRealData;
			}
			return true;
		}
		set
		{
			if (FirstChild is InfoPathXmlText infoPathXmlText)
			{
				infoPathXmlText.HasRealData = value;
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

	internal InfoPathXmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc)
		: base(prefix, localName, namespaceURI, doc)
	{
	}
}
