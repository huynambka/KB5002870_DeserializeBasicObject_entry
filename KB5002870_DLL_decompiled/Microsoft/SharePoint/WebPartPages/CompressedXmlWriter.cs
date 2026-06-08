using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class CompressedXmlWriter : XmlWriter
{
	private BinaryWriter bw;

	private Stack namespaces;

	private bool isEmpty = true;

	public bool IsEmpty => isEmpty;

	private string CurrentNamespace => (string)namespaces.Peek();

	public override WriteState WriteState => WriteState.Start;

	public override string XmlLang => null;

	public override XmlSpace XmlSpace
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public CompressedXmlWriter(Stream stream)
	{
		bw = new BinaryWriter(stream);
		namespaces = new Stack(5);
		namespaces.Push(string.Empty);
	}

	private void WriteNodeType(XmlNodeType t)
	{
		bw.Write((byte)t);
	}

	private void WritePredefinedString(string s)
	{
		if (s == null)
		{
			s = string.Empty;
		}
		ushort num = WebPartNameTable.LookupPredefinedStringConstant(s);
		bw.Write(num);
		if (num == ushort.MaxValue)
		{
			bw.Write(s);
		}
	}

	public override void Close()
	{
		bw.Close();
	}

	public override void Flush()
	{
		bw.Flush();
	}

	public override string LookupPrefix(string ns)
	{
		return null;
	}

	public override void WriteAttributes(XmlReader reader, bool defattr)
	{
		throw new NotImplementedException();
	}

	public override void WriteBase64(byte[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteBinHex(byte[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteCData(string text)
	{
		WriteNodeType(XmlNodeType.CDATA);
		WritePredefinedString(text);
	}

	public override void WriteCharEntity(char ch)
	{
		throw new NotImplementedException();
	}

	public override void WriteChars(char[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteComment(string text)
	{
		throw new NotImplementedException();
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		throw new NotImplementedException();
	}

	public override void WriteEndAttribute()
	{
		WriteNodeType(XmlNodeType.None);
	}

	public override void WriteEndDocument()
	{
		throw new NotImplementedException();
	}

	public override void WriteEndElement()
	{
		WriteNodeType(XmlNodeType.EndElement);
		namespaces.Pop();
	}

	public override void WriteEntityRef(string name)
	{
		throw new NotImplementedException();
	}

	public override void WriteFullEndElement()
	{
		WriteEndElement();
	}

	public override void WriteName(string name)
	{
		throw new NotImplementedException();
	}

	public override void WriteNmToken(string name)
	{
		throw new NotImplementedException();
	}

	public override void WriteNode(XmlReader reader, bool defattr)
	{
		throw new NotImplementedException();
	}

	public override void WriteProcessingInstruction(string name, string text)
	{
		throw new NotImplementedException();
	}

	public override void WriteQualifiedName(string localName, string ns)
	{
		throw new NotImplementedException();
	}

	public override void WriteRaw(char[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteRaw(string data)
	{
		WriteString(data);
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		if (ns == CurrentNamespace)
		{
			ns = null;
		}
		WriteNodeType(XmlNodeType.Attribute);
		WritePredefinedString(prefix);
		WritePredefinedString(localName);
		WritePredefinedString(ns);
	}

	public override void WriteStartDocument()
	{
	}

	public override void WriteStartDocument(bool standalone)
	{
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		string obj = ns;
		if (ns == CurrentNamespace)
		{
			ns = null;
		}
		if (namespaces.Count > 1)
		{
			isEmpty = false;
		}
		namespaces.Push(obj);
		WriteNodeType(XmlNodeType.Element);
		WritePredefinedString(localName);
		WritePredefinedString(ns);
	}

	public override void WriteString(string text)
	{
		WriteNodeType(XmlNodeType.Text);
		WritePredefinedString(text);
	}

	public override void WriteSurrogateCharEntity(char lowChar, char highChar)
	{
		throw new NotImplementedException();
	}

	public override void WriteWhitespace(string ws)
	{
	}
}
