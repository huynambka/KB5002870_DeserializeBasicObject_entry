using System;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal sealed class XmlReaderController : IDisposable
{
	public const string VsdxNamespaceV15Prerelease01 = "http://schemas.microsoft.com/office/visio/2011/1/core";

	public const string VsdxNamespaceV15 = "http://schemas.microsoft.com/office/visio/2012/main";

	public const string VsdxNamespace = "http://schemas.microsoft.com/office/visio/2012/main";

	private XmlTextReader reader;

	private VsdxMetroPart vsdxPart;

	private VObject root;

	private string lastWhitespacePlainText;

	private VObject currentVObject;

	private string acbElementName;

	private bool acbPickedOneChoice;

	private string visioNamespacePrefix;

	public VObject Root => root;

	public Document Document
	{
		get
		{
			Document document = Root as Document;
			if (document == null)
			{
				document = Root.Parent as Document;
			}
			return document;
		}
	}

	public VsdxMetroPart VsdxPart => vsdxPart;

	public string LastWhitespacePlainText
	{
		get
		{
			return lastWhitespacePlainText;
		}
		set
		{
			lastWhitespacePlainText = value;
		}
	}

	public VObject CurrentVObject
	{
		get
		{
			return currentVObject;
		}
		set
		{
			currentVObject = value;
		}
	}

	internal string AcbElementName
	{
		get
		{
			return acbElementName;
		}
		set
		{
			acbElementName = value;
		}
	}

	internal string VisioNamespacePrefix
	{
		get
		{
			return visioNamespacePrefix;
		}
		set
		{
			visioNamespacePrefix = value;
		}
	}

	internal bool AcbPickedOneChoice
	{
		get
		{
			return acbPickedOneChoice;
		}
		set
		{
			acbPickedOneChoice = value;
		}
	}

	internal bool HasExtensionCellDefs => root.OwnerDocument.Info.HasExtensionCellDefs;

	internal string CurrentXmlNamespacePrefix => reader.Prefix;

	internal string CurrentXMLElementLocalName => reader.LocalName;

	internal string CurrentXMLElementUri => reader.NamespaceURI;

	internal int CurrentXmlLineNumber => reader.LineNumber;

	internal int CurrentXmlLinePosition => reader.LinePosition;

	public XmlReaderController(VsdxMetroPart vsdxPart, VObject root)
	{
		this.vsdxPart = vsdxPart;
		this.root = root;
		reader = new XmlTextReader(vsdxPart.Stream);
		reader.XmlResolver = null;
		reader.DtdProcessing = DtdProcessing.Prohibit;
	}

	public void LoadContents(XmlLoadText loadTextFunction, XmlLoadChild loadChildFunction, object theObject)
	{
		if (reader.IsEmptyElement)
		{
			return;
		}
		bool flag = false;
		string localName = reader.LocalName;
		while ((flag || reader.Read()) && reader.NodeType != XmlNodeType.EndElement)
		{
			flag = false;
			switch (reader.NodeType)
			{
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				if (reader.Value.Length <= 0)
				{
					break;
				}
				if (theObject is RichTextStream)
				{
					LastWhitespacePlainText = reader.Value;
					break;
				}
				if (loadTextFunction == null)
				{
					break;
				}
				goto case XmlNodeType.Text;
			case XmlNodeType.Text:
				loadTextFunction?.Invoke(reader.Value, theObject, this);
				break;
			case XmlNodeType.Element:
				if (loadChildFunction == null || !loadChildFunction(theObject, this, localName))
				{
					reader.Skip();
					flag = true;
				}
				break;
			}
		}
	}

	public string GetAttribute(string attributeName)
	{
		return reader.GetAttribute(attributeName);
	}

	public bool GetAttributeAsInt(string attributeName, ref int outValue)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute != null)
		{
			outValue = XmlConvert.ToInt32(attribute);
			return true;
		}
		return false;
	}

	public bool GetAttributeAsLong(string attributeName, ref long outValue)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute != null)
		{
			outValue = XmlConvert.ToInt64(attribute);
			return true;
		}
		return false;
	}

	public bool GetAttributeAsDouble(string attributeName, ref double outValue)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute != null)
		{
			outValue = XmlConvert.ToDouble(attribute);
			return true;
		}
		return false;
	}

	public bool GetAttributeAsBool(string attributeName, ref bool outValue)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute != null)
		{
			outValue = XmlConvert.ToBoolean(attribute);
			return true;
		}
		return false;
	}

	public bool GetAttributeAsGuid(string attributeName, ref Guid outValue)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute != null)
		{
			outValue = new Guid(attribute);
			return true;
		}
		return false;
	}

	public void Close()
	{
		if (reader != null)
		{
			reader.Close();
		}
	}

	public void ValidateParentXmlElement(string parentXmlElement, XmlNameID expectedParent)
	{
		if (XmlNameMap.GetXmlNameID(parentXmlElement) != expectedParent)
		{
			string message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.InvalidParentErrorFormat, new object[2] { reader.Name, parentXmlElement });
			throw new InvalidOperationException(message);
		}
	}

	public void ValidateParentXmlElement(string parentXmlElement, XmlNameID expectedParent1, XmlNameID expectedParent2)
	{
		if (XmlNameMap.GetXmlNameID(parentXmlElement) != expectedParent1 && XmlNameMap.GetXmlNameID(parentXmlElement) != expectedParent2)
		{
			string message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.InvalidParentErrorFormat, new object[2] { reader.Name, parentXmlElement });
			throw new InvalidOperationException(message);
		}
	}

	public void Dispose()
	{
		if (reader != null)
		{
			((IDisposable)reader).Dispose();
		}
	}
}
