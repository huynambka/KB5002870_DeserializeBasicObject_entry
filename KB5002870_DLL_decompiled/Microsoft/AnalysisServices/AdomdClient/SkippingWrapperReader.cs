using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class SkippingWrapperReader : XmlReader
{
	private XmlReader reader;

	private NamespacesMgr namespacesManager;

	public override XmlNodeType NodeType => reader.NodeType;

	public override string Name => reader.Name;

	public override string LocalName => reader.LocalName;

	public override string NamespaceURI => reader.NamespaceURI;

	public override string Prefix => reader.Prefix;

	public override bool HasValue => reader.HasValue;

	public override string Value => reader.Value;

	public override int Depth => reader.Depth;

	public override string BaseURI => reader.BaseURI;

	public override bool IsEmptyElement => reader.IsEmptyElement;

	public override bool IsDefault => reader.IsDefault;

	public override char QuoteChar => reader.QuoteChar;

	public override XmlSpace XmlSpace => reader.XmlSpace;

	public override string XmlLang => reader.XmlLang;

	public override int AttributeCount => reader.AttributeCount;

	public override bool CanResolveEntity => reader.CanResolveEntity;

	public override bool EOF => reader.EOF;

	public override ReadState ReadState => reader.ReadState;

	public override bool HasAttributes => reader.HasAttributes;

	public override XmlNameTable NameTable => reader.NameTable;

	public override string this[int i] => reader[i];

	public override string this[string name] => reader[name];

	public override string this[string name, string namespaceURI] => reader[name, namespaceURI];

	internal SkippingWrapperReader(XmlReader reader)
	{
		this.reader = reader;
		namespacesManager = new NamespacesMgr();
	}

	public override string GetAttribute(string name)
	{
		return reader.GetAttribute(name);
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		return reader.GetAttribute(name, namespaceURI);
	}

	public override string GetAttribute(int i)
	{
		return reader.GetAttribute(i);
	}

	public override bool MoveToAttribute(string name)
	{
		return reader.MoveToAttribute(name);
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		return reader.MoveToAttribute(name, ns);
	}

	public override void MoveToAttribute(int i)
	{
		reader.MoveToAttribute(i);
	}

	public override bool MoveToFirstAttribute()
	{
		return reader.MoveToFirstAttribute();
	}

	public override bool MoveToNextAttribute()
	{
		return reader.MoveToNextAttribute();
	}

	public override bool MoveToElement()
	{
		return reader.MoveToElement();
	}

	public override bool Read()
	{
		return reader.Read();
	}

	public override void Close()
	{
	}

	public override void Skip()
	{
		reader.Skip();
	}

	public override string ReadString()
	{
		return reader.ReadString();
	}

	public override XmlNodeType MoveToContent()
	{
		while (reader.MoveToContent() == XmlNodeType.Element)
		{
			if (namespacesManager.IsNamespaceSkippable(NamespaceURI))
			{
				reader.Skip();
				continue;
			}
			return NodeType;
		}
		return NodeType;
	}

	public override void ReadStartElement()
	{
		MoveToContent();
		reader.ReadStartElement();
	}

	public override void ReadStartElement(string name)
	{
		MoveToContent();
		reader.ReadStartElement(name);
	}

	public override void ReadStartElement(string localname, string ns)
	{
		MoveToContent();
		reader.ReadStartElement(localname, ns);
	}

	public override string ReadElementString()
	{
		MoveToContent();
		return reader.ReadElementString();
	}

	public override string ReadElementString(string name)
	{
		MoveToContent();
		return reader.ReadElementString(name);
	}

	public override string ReadElementString(string localname, string ns)
	{
		MoveToContent();
		return reader.ReadElementString(localname, ns);
	}

	public override void ReadEndElement()
	{
		MoveToContent();
		reader.ReadEndElement();
	}

	public override bool IsStartElement()
	{
		MoveToContent();
		return reader.IsStartElement();
	}

	public override bool IsStartElement(string name)
	{
		MoveToContent();
		return reader.IsStartElement(name);
	}

	public override bool IsStartElement(string localname, string ns)
	{
		MoveToContent();
		return reader.IsStartElement(localname, ns);
	}

	public override string ReadInnerXml()
	{
		MoveToContent();
		return reader.ReadInnerXml();
	}

	public override string ReadOuterXml()
	{
		MoveToContent();
		return reader.ReadOuterXml();
	}

	public override string LookupNamespace(string prefix)
	{
		return reader.LookupNamespace(prefix);
	}

	public override void ResolveEntity()
	{
		reader.ResolveEntity();
	}

	public override bool ReadAttributeValue()
	{
		return reader.ReadAttributeValue();
	}
}
