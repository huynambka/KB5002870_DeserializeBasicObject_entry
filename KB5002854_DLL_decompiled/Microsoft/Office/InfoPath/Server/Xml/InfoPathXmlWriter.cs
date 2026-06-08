using System;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class InfoPathXmlWriter : XmlWriter, IDisposable
{
	private InfoPathXmlDocument _doc;

	private XmlWriter _inner;

	public override WriteState WriteState => _inner.WriteState;

	public override XmlSpace XmlSpace => _inner.XmlSpace;

	public override string XmlLang => _inner.XmlLang;

	internal InfoPathXmlWriter(XmlWriter inner, InfoPathXmlDocument doc)
	{
		_inner = inner;
		_doc = doc;
	}

	internal static InfoPathXmlWriter Wrap(XmlWriter inner, InfoPathXmlDocument doc)
	{
		if (inner == null)
		{
			return null;
		}
		if (inner is InfoPathXmlWriter result)
		{
			return result;
		}
		return new InfoPathXmlWriter(inner, doc);
	}

	public override void WriteStartDocument()
	{
		_inner.WriteStartDocument();
	}

	public override void WriteStartDocument(bool standalone)
	{
		_inner.WriteStartDocument(standalone);
	}

	public override void WriteEndDocument()
	{
		_inner.WriteEndDocument();
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		_inner.WriteDocType(name, pubid, sysid, subset);
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		_inner.WriteStartElement(prefix, localName, ns);
	}

	public override void WriteEndElement()
	{
		_inner.WriteEndElement();
	}

	public override void WriteFullEndElement()
	{
		_inner.WriteFullEndElement();
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		_inner.WriteStartAttribute(prefix, localName, ns);
	}

	public override void WriteEndAttribute()
	{
		_inner.WriteEndAttribute();
	}

	public override void WriteCData(string text)
	{
		_inner.WriteCData(text);
	}

	public override void WriteComment(string text)
	{
		_inner.WriteComment(text);
	}

	public override void WriteProcessingInstruction(string name, string text)
	{
		_inner.WriteProcessingInstruction(name, text);
	}

	public override void WriteEntityRef(string name)
	{
		_inner.WriteEntityRef(name);
	}

	public override void WriteCharEntity(char ch)
	{
		_inner.WriteCharEntity(ch);
	}

	public override void WriteWhitespace(string ws)
	{
		_inner.WriteWhitespace(ws);
	}

	public override void WriteString(string text)
	{
		_inner.WriteString(text);
	}

	public override void WriteSurrogateCharEntity(char lowChar, char highChar)
	{
		_inner.WriteSurrogateCharEntity(lowChar, highChar);
	}

	public override void WriteChars(char[] buffer, int index, int count)
	{
		_inner.WriteChars(buffer, index, count);
	}

	public override void WriteRaw(char[] buffer, int index, int count)
	{
		_inner.WriteRaw(buffer, index, count);
	}

	public override void WriteRaw(string data)
	{
		_inner.WriteRaw(data);
	}

	public override void WriteBase64(byte[] buffer, int index, int count)
	{
		_inner.WriteBase64(buffer, index, count);
	}

	public override void WriteBinHex(byte[] buffer, int index, int count)
	{
		_inner.WriteBinHex(buffer, index, count);
	}

	public override void Close()
	{
		using (new DomEvents.AtomicEvent(_doc.DomEvents))
		{
			_inner.Close();
		}
	}

	public override void Flush()
	{
		_inner.Flush();
	}

	public override string LookupPrefix(string ns)
	{
		return _inner.LookupPrefix(ns);
	}

	public override void WriteNmToken(string name)
	{
		_inner.WriteNmToken(name);
	}

	public override void WriteName(string name)
	{
		_inner.WriteName(name);
	}

	public override void WriteQualifiedName(string localName, string ns)
	{
		_inner.WriteQualifiedName(localName, ns);
	}

	public override void WriteValue(object value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(string value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(bool value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(DateTime value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(double value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(int value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteValue(long value)
	{
		_inner.WriteValue(value);
	}

	public override void WriteAttributes(XmlReader reader, bool defattr)
	{
		_inner.WriteAttributes(reader, defattr);
	}

	public override void WriteNode(XmlReader reader, bool defattr)
	{
		_inner.WriteNode(reader, defattr);
	}

	public override void WriteNode(XPathNavigator navigator, bool defattr)
	{
		_inner.WriteNode(navigator, defattr);
	}

	public new void Dispose()
	{
		using (new DomEvents.AtomicEvent(_doc.DomEvents))
		{
			((IDisposable)_inner).Dispose();
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (WriteState != WriteState.Closed)
			{
				Close();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
