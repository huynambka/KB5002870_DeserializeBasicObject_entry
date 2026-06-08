using System;
using System.IO;
using System.Text;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal abstract class VGSXmlParser
{
	private string xmlString;

	public string XmlString
	{
		get
		{
			return xmlString;
		}
		set
		{
			xmlString = value;
		}
	}

	public void PopulateDataFromStream(Stream stream)
	{
		XPathDocument document = VwaUtility.CreateSafeXPathDocument(stream);
		PopulateDataHelper(document);
	}

	public void PopulateData(Stream stream, bool needXml)
	{
		if (needXml)
		{
			XmlString = StreamToString(stream);
		}
		PopulateDataFromStream(stream);
	}

	public void PopulateData(string str)
	{
		XPathDocument document = VwaUtility.CreateSafeXPathDocument(str);
		PopulateDataHelper(document);
	}

	public void PopulateDataHelper(XPathDocument document)
	{
		try
		{
			XPathNavigator xPathNavigator = document.CreateNavigator();
			xPathNavigator.MoveToRoot();
			NavigateTree(xPathNavigator);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718578740u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "In VGSXmlParser.PopulateDataHelper. Failed to navigate the xml data. {0}", ex.ToString());
			throw;
		}
	}

	public void NavigateTree(XPathNavigator navigator)
	{
		if (navigator.HasChildren && navigator.MoveToFirstChild())
		{
			do
			{
				SetValue(navigator);
				NavigateTree(navigator);
			}
			while (navigator.MoveToNext());
			navigator.MoveToParent();
		}
	}

	public void PopulateRootAttributeData(Stream stream)
	{
		XPathDocument document = VwaUtility.CreateSafeXPathDocument(stream);
		PopulateRootAttributeDataHelper(document);
	}

	public void PopulateRootAttributeData(string str)
	{
		XPathDocument document = VwaUtility.CreateSafeXPathDocument(str);
		PopulateRootAttributeDataHelper(document);
	}

	public void PopulateRootAttributeDataHelper(XPathDocument document)
	{
		XPathNavigator xPathNavigator = document.CreateNavigator();
		xPathNavigator.MoveToRoot();
		if (xPathNavigator.HasChildren && xPathNavigator.MoveToFirstChild())
		{
			SetValue(xPathNavigator);
			xPathNavigator.MoveToParent();
		}
	}

	internal static string StreamToString(Stream stream)
	{
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, checked((int)stream.Length));
		stream.Seek(0L, SeekOrigin.Begin);
		return Encoding.UTF8.GetString(array);
	}

	protected virtual void SetCurrentComplexDataName(string complexDataName)
	{
	}

	protected virtual void SetAttributeValue(string attributeName, string attributeValue)
	{
	}

	protected virtual void SetElementValue(string elementName, string elementValue)
	{
	}

	private void SetValue(XPathNavigator navigator)
	{
		if (navigator.HasChildren || navigator.HasAttributes)
		{
			SetCurrentComplexDataName(navigator.Name);
		}
		if (navigator.NodeType == XPathNodeType.Element && !navigator.IsEmptyElement)
		{
			SetElementValue(navigator.Name, navigator.Value);
		}
		if (navigator.HasAttributes && navigator.MoveToFirstAttribute())
		{
			do
			{
				SetAttributeValue(navigator.Name, navigator.Value);
			}
			while (navigator.MoveToNextAttribute());
			navigator.MoveToParent();
		}
	}
}
