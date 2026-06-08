using System;
using System.Collections;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class CompressedXmlReader : XmlReader
{
	private class WebPartXmlAttribute
	{
		public string localName;

		public string prefix;

		public string ns;

		public string val;
	}

	private const int ATTRIBUTE_NIL = -1;

	private BinaryReader br;

	private XmlNodeType type;

	private ArrayList attributes = new ArrayList();

	private int iAttribute = -1;

	private XmlNamespaceManager nsManager;

	private WebPartNameTable nameTable;

	private string localName;

	private string ns;

	private string text;

	private int depth;

	private bool eof;

	private byte[] personal;

	private byte[] global;

	private bool usePersonal;

	private bool _needToPopScope;

	public override string XmlLang
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override int AttributeCount => attributes.Count;

	public override string BaseURI => string.Empty;

	public override int Depth => depth;

	public override bool EOF => eof;

	public override bool HasValue
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool IsDefault => false;

	public override bool IsEmptyElement => false;

	public override string this[int i]
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string this[string name]
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string this[string name, string ns]
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string LocalName => type switch
	{
		XmlNodeType.Element => localName, 
		XmlNodeType.Attribute => ((WebPartXmlAttribute)attributes[iAttribute]).localName, 
		_ => null, 
	};

	public override string Name
	{
		get
		{
			if (Prefix.Length == 0)
			{
				return LocalName;
			}
			return Prefix + ":" + LocalName;
		}
	}

	public override string NamespaceURI
	{
		get
		{
			string text = string.Empty;
			switch (type)
			{
			case XmlNodeType.Element:
				text = ns;
				break;
			case XmlNodeType.Attribute:
				text = ((WebPartXmlAttribute)attributes[iAttribute]).ns;
				break;
			}
			if (text.Length == 0)
			{
				text = ((Prefix.Length <= 0) ? nsManager.DefaultNamespace : LookupNamespace(Prefix));
			}
			return text;
		}
	}

	public override XmlNameTable NameTable => nameTable;

	public override XmlNodeType NodeType => type;

	public override string Prefix
	{
		get
		{
			XmlNodeType xmlNodeType = type;
			if (xmlNodeType == XmlNodeType.Attribute)
			{
				return ((WebPartXmlAttribute)attributes[iAttribute]).prefix;
			}
			return string.Empty;
		}
	}

	public override char QuoteChar
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override ReadState ReadState
	{
		get
		{
			if (eof)
			{
				return ReadState.EndOfFile;
			}
			return ReadState.Interactive;
		}
	}

	public override string Value
	{
		get
		{
			switch (type)
			{
			case XmlNodeType.Element:
				return text;
			case XmlNodeType.CDATA:
				if (text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
				{
					text = text.Substring(9, text.Length - 12);
				}
				return text;
			case XmlNodeType.Attribute:
				return ((WebPartXmlAttribute)attributes[iAttribute]).val;
			case XmlNodeType.Text:
				if (iAttribute >= 0)
				{
					return ((WebPartXmlAttribute)attributes[iAttribute]).val;
				}
				return text;
			default:
				return null;
			}
		}
	}

	public override XmlSpace XmlSpace
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	private void SetBinaryReader(bool usePersonal)
	{
		byte[] buffer = personal;
		this.usePersonal = usePersonal;
		if (!usePersonal)
		{
			buffer = global;
		}
		br = new BinaryReader(new MemoryStream(buffer));
	}

	public CompressedXmlReader(XmlNamespaceManager nsManager, byte[] personal, byte[] global)
	{
		ULS.ShipAssertTag(943272301u, ULSCat.msoulscat_WSS_WebParts, personal != null || global != null);
		this.personal = personal;
		this.global = global;
		nameTable = WebPartNameTable.GlobalNameTable();
		this.nsManager = nsManager;
		SetBinaryReader(personal != null);
		ULS.ShipAssertTag(943272302u, ULSCat.msoulscat_WSS_WebParts, br != null);
	}

	private XmlNodeType PeekNodeType()
	{
		ULS.ShipAssertTag(943272303u, ULSCat.msoulscat_WSS_WebParts, !eof);
		return (XmlNodeType)br.PeekChar();
	}

	private string ReadPredefinedString()
	{
		return ReadPredefinedString(addToNameTable: true);
	}

	private string ReadPredefinedString(bool addToNameTable)
	{
		string text = null;
		ushort num = br.ReadUInt16();
		if (num == ushort.MaxValue)
		{
			text = ((!addToNameTable) ? br.ReadString() : nameTable.Add(br.ReadString()));
		}
		else
		{
			text = nameTable.LookupPredefinedString(num);
			if (text == null)
			{
				switch (num)
				{
				case 97:
					text = "http://schemas.microsoft.com/WebPart/v2/PivotView";
					break;
				case 49:
					text = "CaptureMethod";
					break;
				}
			}
		}
		return text;
	}

	private void ReadAttributes()
	{
		attributes.Clear();
		while (PeekNodeType() == XmlNodeType.Attribute)
		{
			br.ReadByte();
			WebPartXmlAttribute webPartXmlAttribute = new WebPartXmlAttribute();
			webPartXmlAttribute.prefix = ReadPredefinedString();
			webPartXmlAttribute.localName = ReadPredefinedString();
			webPartXmlAttribute.ns = ReadPredefinedString();
			text = null;
			while (Read() && type != XmlNodeType.None)
			{
			}
			webPartXmlAttribute.val = text;
			if (webPartXmlAttribute.prefix == "xmlns")
			{
				nsManager.AddNamespace(webPartXmlAttribute.localName, webPartXmlAttribute.val);
			}
			attributes.Add(webPartXmlAttribute);
		}
		iAttribute = -1;
	}

	private void PopToElement()
	{
		switch (type)
		{
		case XmlNodeType.Attribute:
			depth--;
			break;
		case XmlNodeType.Text:
			depth -= 2;
			break;
		}
		type = XmlNodeType.Element;
	}

	public override bool Read()
	{
		if (eof)
		{
			return false;
		}
		if (_needToPopScope)
		{
			_needToPopScope = false;
			nsManager.PopScope();
		}
		else if (iAttribute >= 0)
		{
			PopToElement();
			iAttribute = -1;
			attributes.Clear();
		}
		XmlNodeType xmlNodeType = (XmlNodeType)br.ReadByte();
		switch (xmlNodeType)
		{
		case XmlNodeType.Element:
			nsManager.PushScope();
			localName = ReadPredefinedString();
			ns = ReadPredefinedString();
			if (ns.Length > 0)
			{
				nsManager.AddNamespace(string.Empty, ns);
			}
			text = null;
			depth++;
			ReadAttributes();
			break;
		case XmlNodeType.Text:
			text = ReadPredefinedString(addToNameTable: false);
			break;
		case XmlNodeType.CDATA:
			text = ReadPredefinedString(addToNameTable: false);
			break;
		case XmlNodeType.EndElement:
			depth--;
			_needToPopScope = true;
			if (depth == 0)
			{
				br = null;
				if (usePersonal && global != null)
				{
					type = XmlNodeType.None;
					SetBinaryReader(usePersonal: false);
					MoveToContent();
					Read();
					xmlNodeType = type;
				}
				else
				{
					eof = true;
				}
			}
			break;
		default:
			ULS.ShipAssertTag(943272314u, ULSCat.msoulscat_WSS_WebParts, condition: false);
			break;
		case XmlNodeType.None:
			break;
		}
		type = xmlNodeType;
		return true;
	}

	public override void Close()
	{
		br.Close();
	}

	public override string GetAttribute(int i)
	{
		throw new NotImplementedException();
	}

	public override string GetAttribute(string name)
	{
		throw new NotImplementedException();
	}

	public override string GetAttribute(string name, string ns)
	{
		foreach (WebPartXmlAttribute attribute in attributes)
		{
			if (attribute.localName == name && attribute.ns == ns)
			{
				return attribute.val;
			}
		}
		return null;
	}

	public override string LookupNamespace(string prefix)
	{
		return nsManager.LookupNamespace(nameTable.Get(prefix));
	}

	public override void MoveToAttribute(int i)
	{
		throw new NotImplementedException();
	}

	public override bool MoveToAttribute(string name)
	{
		throw new NotImplementedException();
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		throw new NotImplementedException();
	}

	public override bool MoveToElement()
	{
		bool result = false;
		if (iAttribute >= 0)
		{
			PopToElement();
			result = true;
		}
		return result;
	}

	public override bool MoveToFirstAttribute()
	{
		bool result = false;
		iAttribute = -1;
		if (type == XmlNodeType.Element && attributes.Count > 0)
		{
			depth++;
			type = XmlNodeType.Attribute;
			iAttribute = 0;
			result = true;
		}
		return result;
	}

	public override bool MoveToNextAttribute()
	{
		switch (type)
		{
		case XmlNodeType.Element:
			return MoveToFirstAttribute();
		case XmlNodeType.Text:
			depth--;
			type = XmlNodeType.Attribute;
			break;
		default:
			return false;
		case XmlNodeType.Attribute:
			break;
		}
		if (iAttribute + 1 < attributes.Count)
		{
			iAttribute++;
			return true;
		}
		return false;
	}

	public override bool ReadAttributeValue()
	{
		bool result = false;
		if (type == XmlNodeType.Attribute)
		{
			depth++;
			type = XmlNodeType.Text;
			result = true;
		}
		return result;
	}

	public override string ReadInnerXml()
	{
		throw new NotImplementedException();
	}

	public override string ReadOuterXml()
	{
		throw new NotImplementedException();
	}

	public override string ReadString()
	{
		string text = "";
		while (type != XmlNodeType.EndElement)
		{
			if (type == XmlNodeType.Text)
			{
				text += this.text;
			}
			if (!Read())
			{
				break;
			}
		}
		return text;
	}

	public override void ResolveEntity()
	{
		throw new NotImplementedException();
	}
}
