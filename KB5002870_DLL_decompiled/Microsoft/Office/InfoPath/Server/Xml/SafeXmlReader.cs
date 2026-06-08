using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal class SafeXmlReader : XmlReader, IDisposable
{
	private const int MaxXmlDepth = 100;

	private XmlReader _innerReader;

	public override XmlReaderSettings Settings => _innerReader.Settings;

	public override XmlNodeType NodeType => _innerReader.NodeType;

	public override string Name => _innerReader.Name;

	public override string LocalName => _innerReader.LocalName;

	public override string NamespaceURI => _innerReader.NamespaceURI;

	public override string Prefix => _innerReader.Prefix;

	public override bool HasValue => _innerReader.HasValue;

	public override string Value => _innerReader.Value;

	public override int Depth => _innerReader.Depth;

	public override string BaseURI => _innerReader.BaseURI;

	public override bool IsEmptyElement => _innerReader.IsEmptyElement;

	public override bool IsDefault => _innerReader.IsDefault;

	public override char QuoteChar => _innerReader.QuoteChar;

	public override XmlSpace XmlSpace => _innerReader.XmlSpace;

	public override string XmlLang => _innerReader.XmlLang;

	public override IXmlSchemaInfo SchemaInfo => _innerReader.SchemaInfo;

	public override Type ValueType => _innerReader.ValueType;

	public override int AttributeCount => _innerReader.AttributeCount;

	public override string this[int i] => _innerReader[i];

	public override string this[string name] => _innerReader[name];

	public override string this[string name, string namespaceURI] => _innerReader[name, namespaceURI];

	public override bool EOF => _innerReader.EOF;

	public override ReadState ReadState => _innerReader.ReadState;

	public override XmlNameTable NameTable => _innerReader.NameTable;

	public override bool CanResolveEntity => _innerReader.CanResolveEntity;

	public override bool CanReadBinaryContent => _innerReader.CanReadBinaryContent;

	public override bool CanReadValueChunk => _innerReader.CanReadValueChunk;

	public override bool HasAttributes => _innerReader.HasAttributes;

	internal SafeXmlReader(XmlReader inner)
	{
		_innerReader = inner;
	}

	public override object ReadContentAsObject()
	{
		return _innerReader.ReadContentAsObject();
	}

	public override bool ReadContentAsBoolean()
	{
		return _innerReader.ReadContentAsBoolean();
	}

	public override DateTime ReadContentAsDateTime()
	{
		return _innerReader.ReadContentAsDateTime();
	}

	public override double ReadContentAsDouble()
	{
		return _innerReader.ReadContentAsDouble();
	}

	public override float ReadContentAsFloat()
	{
		return _innerReader.ReadContentAsFloat();
	}

	public override decimal ReadContentAsDecimal()
	{
		return _innerReader.ReadContentAsDecimal();
	}

	public override int ReadContentAsInt()
	{
		return _innerReader.ReadContentAsInt();
	}

	public override long ReadContentAsLong()
	{
		return _innerReader.ReadContentAsLong();
	}

	public override string ReadContentAsString()
	{
		return _innerReader.ReadContentAsString();
	}

	public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
	{
		return _innerReader.ReadContentAs(returnType, namespaceResolver);
	}

	public override object ReadElementContentAsObject()
	{
		return _innerReader.ReadElementContentAsObject();
	}

	public override object ReadElementContentAsObject(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsObject(localName, namespaceURI);
	}

	public override bool ReadElementContentAsBoolean()
	{
		return _innerReader.ReadElementContentAsBoolean();
	}

	public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsBoolean(localName, namespaceURI);
	}

	public override DateTime ReadElementContentAsDateTime()
	{
		return _innerReader.ReadElementContentAsDateTime();
	}

	public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsDateTime(localName, namespaceURI);
	}

	public override double ReadElementContentAsDouble()
	{
		return _innerReader.ReadElementContentAsDouble();
	}

	public override double ReadElementContentAsDouble(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsDouble(localName, namespaceURI);
	}

	public override float ReadElementContentAsFloat()
	{
		return _innerReader.ReadElementContentAsFloat();
	}

	public override float ReadElementContentAsFloat(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsFloat(localName, namespaceURI);
	}

	public override decimal ReadElementContentAsDecimal()
	{
		return _innerReader.ReadElementContentAsDecimal();
	}

	public override decimal ReadElementContentAsDecimal(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsDecimal(localName, namespaceURI);
	}

	public override int ReadElementContentAsInt()
	{
		return _innerReader.ReadElementContentAsInt();
	}

	public override int ReadElementContentAsInt(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsInt(localName, namespaceURI);
	}

	public override long ReadElementContentAsLong()
	{
		return _innerReader.ReadElementContentAsLong();
	}

	public override long ReadElementContentAsLong(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsLong(localName, namespaceURI);
	}

	public override string ReadElementContentAsString()
	{
		return _innerReader.ReadElementContentAsString();
	}

	public override string ReadElementContentAsString(string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAsString(localName, namespaceURI);
	}

	public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
	{
		return _innerReader.ReadElementContentAs(returnType, namespaceResolver);
	}

	public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
	{
		return _innerReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
	}

	public override string GetAttribute(string name)
	{
		return _innerReader.GetAttribute(name);
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		return _innerReader.GetAttribute(name, namespaceURI);
	}

	public override string GetAttribute(int i)
	{
		return _innerReader.GetAttribute(i);
	}

	public override bool MoveToAttribute(string name)
	{
		return _innerReader.MoveToAttribute(name);
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		return _innerReader.MoveToAttribute(name, ns);
	}

	public override void MoveToAttribute(int i)
	{
		_innerReader.MoveToAttribute(i);
	}

	public override bool MoveToFirstAttribute()
	{
		return _innerReader.MoveToFirstAttribute();
	}

	public override bool MoveToNextAttribute()
	{
		return _innerReader.MoveToNextAttribute();
	}

	public override bool MoveToElement()
	{
		return _innerReader.MoveToElement();
	}

	public override bool ReadAttributeValue()
	{
		return _innerReader.ReadAttributeValue();
	}

	public override bool Read()
	{
		ThrowIfXmlMaxDepth();
		return _innerReader.Read();
	}

	public override void Close()
	{
		_innerReader.Close();
	}

	public override void Skip()
	{
		_innerReader.Skip();
	}

	public override string LookupNamespace(string prefix)
	{
		return _innerReader.LookupNamespace(prefix);
	}

	public override void ResolveEntity()
	{
		_innerReader.ResolveEntity();
	}

	public override int ReadContentAsBase64(byte[] buffer, int index, int count)
	{
		return _innerReader.ReadContentAsBase64(buffer, index, count);
	}

	public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
	{
		return _innerReader.ReadElementContentAsBase64(buffer, index, count);
	}

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
	{
		return _innerReader.ReadContentAsBinHex(buffer, index, count);
	}

	public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
	{
		return _innerReader.ReadElementContentAsBinHex(buffer, index, count);
	}

	public override int ReadValueChunk(char[] buffer, int index, int count)
	{
		return _innerReader.ReadValueChunk(buffer, index, count);
	}

	public override string ReadString()
	{
		return _innerReader.ReadString();
	}

	public override XmlNodeType MoveToContent()
	{
		return _innerReader.MoveToContent();
	}

	public override void ReadStartElement()
	{
		_innerReader.ReadStartElement();
	}

	public override void ReadStartElement(string name)
	{
		_innerReader.ReadStartElement(name);
	}

	public override void ReadStartElement(string name, string ns)
	{
		_innerReader.ReadStartElement(name, ns);
	}

	public override string ReadElementString()
	{
		return _innerReader.ReadElementString();
	}

	public override string ReadElementString(string name)
	{
		return _innerReader.ReadElementString(name);
	}

	public override string ReadElementString(string name, string ns)
	{
		return _innerReader.ReadElementString(name, ns);
	}

	public override void ReadEndElement()
	{
		_innerReader.ReadEndElement();
	}

	public override bool IsStartElement()
	{
		return _innerReader.IsStartElement();
	}

	public override bool IsStartElement(string name)
	{
		return _innerReader.IsStartElement(name);
	}

	public override bool IsStartElement(string name, string ns)
	{
		return _innerReader.IsStartElement(name, ns);
	}

	public override bool ReadToFollowing(string name)
	{
		return _innerReader.ReadToFollowing(name);
	}

	public override bool ReadToFollowing(string name, string namespaceURI)
	{
		return _innerReader.ReadToFollowing(name, namespaceURI);
	}

	public override bool ReadToDescendant(string name)
	{
		return _innerReader.ReadToDescendant(name);
	}

	public override bool ReadToDescendant(string name, string namespaceURI)
	{
		return _innerReader.ReadToDescendant(name, namespaceURI);
	}

	public override bool ReadToNextSibling(string name)
	{
		return _innerReader.ReadToNextSibling(name);
	}

	public override bool ReadToNextSibling(string name, string namespaceURI)
	{
		return _innerReader.ReadToNextSibling(name, namespaceURI);
	}

	public override string ReadInnerXml()
	{
		return _innerReader.ReadInnerXml();
	}

	public override string ReadOuterXml()
	{
		return _innerReader.ReadOuterXml();
	}

	public override XmlReader ReadSubtree()
	{
		return _innerReader.ReadSubtree();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (ReadState != ReadState.Closed)
			{
				Close();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public new static XmlReader Create(string inputUri)
	{
		XmlReader inner = XmlReader.Create(inputUri);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(string inputUri, XmlReaderSettings settings)
	{
		XmlReader inner = XmlReader.Create(inputUri, settings);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(string inputUri, XmlReaderSettings settings, XmlParserContext inputContext)
	{
		XmlReader inner = XmlReader.Create(inputUri, settings, inputContext);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(Stream input)
	{
		XmlReader inner = XmlReader.Create(input);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(Stream input, XmlReaderSettings settings)
	{
		XmlReader inner = XmlReader.Create(input, settings);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(Stream input, XmlReaderSettings settings, string baseUri)
	{
		XmlReader inner = XmlReader.Create(input, settings, baseUri);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(Stream input, XmlReaderSettings settings, XmlParserContext inputContext)
	{
		XmlReader inner = XmlReader.Create(input, settings, inputContext);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(TextReader input)
	{
		XmlReader inner = XmlReader.Create(input);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(TextReader input, XmlReaderSettings settings)
	{
		XmlReader inner = XmlReader.Create(input, settings);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(TextReader input, XmlReaderSettings settings, string baseUri)
	{
		XmlReader inner = XmlReader.Create(input, settings, baseUri);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(TextReader input, XmlReaderSettings settings, XmlParserContext inputContext)
	{
		XmlReader inner = XmlReader.Create(input, settings, inputContext);
		return new SafeXmlReader(inner);
	}

	public new static XmlReader Create(XmlReader input, XmlReaderSettings settings)
	{
		XmlReader inner = XmlReader.Create(input, settings);
		return new SafeXmlReader(inner);
	}

	void IDisposable.Dispose()
	{
		((IDisposable)_innerReader).Dispose();
		Dispose(disposing: true);
	}

	private void ThrowIfXmlMaxDepth()
	{
		if (_innerReader.Depth > 100)
		{
			int num = 0;
			int num2 = 0;
			if (_innerReader is IXmlLineInfo xmlLineInfo)
			{
				num = xmlLineInfo.LineNumber;
				num2 = xmlLineInfo.LinePosition;
			}
			ULS.SendTraceTag(1831955817u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Xml depth exceeded at line {0} position {1}", new object[2] { num, num2 }));
			throw new XmlException();
		}
	}
}
