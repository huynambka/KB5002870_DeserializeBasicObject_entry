using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class ColumnXmlReader : XmlReader
{
	private XmlReader srcReader;

	private string strXml;

	private string strColumnName;

	private string strColumnNamespace;

	private bool isDelegate;

	private int startDepth;

	private bool isClosed;

	private bool isDataSet;

	private bool originalSkipElements = true;

	internal bool IsDataSet => isDataSet;

	internal DataSet Dataset
	{
		get
		{
			DataSet dataSet = null;
			if (IsDataSet)
			{
				dataSet = new DataSet();
				dataSet.Locale = CultureInfo.InvariantCulture;
				dataSet.ReadXml(this, XmlReadMode.Auto);
			}
			return dataSet;
		}
	}

	public override int AttributeCount
	{
		get
		{
			if (EOF)
			{
				return 0;
			}
			return srcReader.AttributeCount;
		}
	}

	public override string BaseURI
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.BaseURI;
		}
	}

	public override bool CanResolveEntity
	{
		get
		{
			if (EOF)
			{
				return false;
			}
			return srcReader.CanResolveEntity;
		}
	}

	public override bool HasAttributes
	{
		get
		{
			if (EOF)
			{
				return false;
			}
			return srcReader.HasAttributes;
		}
	}

	public override bool HasValue
	{
		get
		{
			if (EOF)
			{
				return false;
			}
			return srcReader.HasValue;
		}
	}

	public override bool IsDefault
	{
		get
		{
			if (EOF)
			{
				return false;
			}
			return srcReader.IsDefault;
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			if (EOF)
			{
				return false;
			}
			return srcReader.IsEmptyElement;
		}
	}

	public override string LocalName
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.LocalName;
		}
	}

	public override string Name
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.Name;
		}
	}

	public override string NamespaceURI
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.NamespaceURI;
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			if (EOF)
			{
				return null;
			}
			return srcReader.NameTable;
		}
	}

	public override XmlNodeType NodeType
	{
		get
		{
			if (EOF)
			{
				return XmlNodeType.None;
			}
			return srcReader.NodeType;
		}
	}

	public override string Prefix
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.Prefix;
		}
	}

	public override char QuoteChar => srcReader.QuoteChar;

	public override string this[int i]
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader[i];
		}
	}

	public override string this[string name, string namespaceURI]
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader[name, namespaceURI];
		}
	}

	public override string this[string name]
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader[name];
		}
	}

	public override string Value
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.Value;
		}
	}

	public override string XmlLang
	{
		get
		{
			if (EOF)
			{
				return "";
			}
			return srcReader.XmlLang;
		}
	}

	public override XmlSpace XmlSpace
	{
		get
		{
			if (EOF)
			{
				return XmlSpace.None;
			}
			return srcReader.XmlSpace;
		}
	}

	public override int Depth => srcReader.Depth - startDepth;

	public override bool EOF
	{
		get
		{
			if (srcReader.EOF)
			{
				startDepth = srcReader.Depth;
			}
			bool flag = Depth < 0;
			if (flag)
			{
				Close();
			}
			return flag;
		}
	}

	public override ReadState ReadState
	{
		get
		{
			if (EOF)
			{
				if (isClosed)
				{
					return ReadState.Closed;
				}
				return ReadState.EndOfFile;
			}
			return srcReader.ReadState;
		}
	}

	internal ColumnXmlReader(XmlReader xmlReader, string columnName, string strNamespace)
	{
		strColumnName = columnName;
		strColumnNamespace = strNamespace;
		srcReader = xmlReader;
		strXml = string.Empty;
		isDelegate = true;
		isClosed = false;
		startDepth = srcReader.Depth;
		if (srcReader is XmlaReader xmlaReader)
		{
			originalSkipElements = xmlaReader.SkipElements;
			xmlaReader.SkipElements = false;
		}
		do
		{
			xmlReader.Read();
		}
		while (!xmlReader.IsStartElement() && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF);
		isDataSet = xmlReader.NamespaceURI == "urn:schemas-microsoft-com:xml-analysis:xmlDocumentDataset";
	}

	internal ColumnXmlReader(string strIn)
	{
		strXml = strIn;
		XmlReaderSettings settings = new XmlReaderSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		};
		srcReader = XmlReader.Create(new StringReader(strXml), settings, new XmlParserContext(null, null, null, XmlSpace.Default));
		isDelegate = false;
		isClosed = false;
		do
		{
			srcReader.Read();
		}
		while (!srcReader.IsStartElement() && !srcReader.EOF);
		isDataSet = srcReader.NamespaceURI == "urn:schemas-microsoft-com:xml-analysis:xmlDocumentDataset";
	}

	public override string ToString()
	{
		if (strXml.Length == 0)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteNode(this, defattr: true);
			if (isDelegate)
			{
				Close();
			}
			strXml = stringWriter.GetStringBuilder().ToString();
		}
		return strXml;
	}

	public override string GetAttribute(int i)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.GetAttribute(i);
	}

	public override string GetAttribute(string name)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.GetAttribute(name);
	}

	public override string GetAttribute(string name, string namespaceURI)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.GetAttribute(name, namespaceURI);
	}

	public override bool IsStartElement()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.IsStartElement();
	}

	public override bool IsStartElement(string localname, string ns)
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.IsStartElement(localname, ns);
	}

	public override bool IsStartElement(string name)
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.IsStartElement(name);
	}

	public override string LookupNamespace(string prefix)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.LookupNamespace(prefix);
	}

	public override void MoveToAttribute(int i)
	{
		if (!EOF)
		{
			srcReader.MoveToAttribute(i);
		}
	}

	public override bool MoveToAttribute(string name)
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.MoveToAttribute(name);
	}

	public override bool MoveToAttribute(string name, string ns)
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.MoveToAttribute(name, ns);
	}

	public override XmlNodeType MoveToContent()
	{
		if (EOF)
		{
			return XmlNodeType.None;
		}
		return srcReader.MoveToContent();
	}

	public override bool MoveToElement()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.MoveToElement();
	}

	public override bool MoveToFirstAttribute()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.MoveToFirstAttribute();
	}

	public override bool MoveToNextAttribute()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.MoveToNextAttribute();
	}

	public override bool Read()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.Read();
	}

	public override bool ReadAttributeValue()
	{
		if (EOF)
		{
			return false;
		}
		return srcReader.ReadAttributeValue();
	}

	public override string ReadElementString()
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadElementString();
	}

	public override string ReadElementString(string localname, string ns)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadElementString(localname, ns);
	}

	public override string ReadElementString(string name)
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadElementString(name);
	}

	public override void ReadEndElement()
	{
		if (!EOF)
		{
			srcReader.ReadEndElement();
		}
	}

	public override string ReadInnerXml()
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadInnerXml();
	}

	public override string ReadOuterXml()
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadOuterXml();
	}

	public override void ReadStartElement()
	{
		if (!EOF)
		{
			srcReader.ReadStartElement();
		}
	}

	public override void ReadStartElement(string localname, string ns)
	{
		if (!EOF)
		{
			srcReader.ReadStartElement(localname, ns);
		}
	}

	public override void ReadStartElement(string name)
	{
		if (!EOF)
		{
			srcReader.ReadStartElement(name);
		}
	}

	public override string ReadString()
	{
		if (EOF)
		{
			return "";
		}
		return srcReader.ReadString();
	}

	public override void ResolveEntity()
	{
		if (!EOF)
		{
			srcReader.ResolveEntity();
		}
	}

	public override void Skip()
	{
		if (!EOF)
		{
			srcReader.Skip();
		}
	}

	public override void Close()
	{
		if (isClosed)
		{
			return;
		}
		isClosed = true;
		if (!isDelegate)
		{
			srcReader.Close();
			return;
		}
		while (Depth >= 0 && (srcReader.NodeType != XmlNodeType.EndElement || strColumnName != srcReader.Name || strColumnNamespace != srcReader.NamespaceURI))
		{
			srcReader.Read();
		}
		srcReader.ReadEndElement();
		if (srcReader is XmlaReader xmlaReader)
		{
			xmlaReader.SkipElements = originalSkipElements;
		}
	}
}
