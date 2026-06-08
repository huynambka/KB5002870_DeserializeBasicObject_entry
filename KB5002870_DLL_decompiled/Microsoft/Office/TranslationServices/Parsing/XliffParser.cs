using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.TranslationServices.Parsing;

internal class XliffParser : IDocumentParser
{
	private enum DataType
	{
		PlainText,
		Html,
		Unsupported
	}

	private struct TranslationUnit
	{
		public PlainTextParser plainTextParser;

		public HtmlParser htmlParser;

		public int paragraphCount;

		public XmlNode target;
	}

	private XmlDocument m_xml;

	private List<TranslationUnit> m_units;

	public string DisplayName => ResourceHelper.GetString(LocStringId.XliffParserName);

	public IEnumerable<string> SupportedFileExtensions
	{
		get
		{
			yield return "xlf";
		}
	}

	public ParsedDocument ParseDocument(string inputFile)
	{
		List<DocumentParagraph> paragraphs = new List<DocumentParagraph>(200);
		m_units = new List<TranslationUnit>(200);
		m_xml = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(inputFile))
		{
			m_xml.Load(reader);
		}
		foreach (XmlNode childNode in m_xml.DocumentElement.ChildNodes)
		{
			if (!(childNode is XmlElement xmlElement) || string.CompareOrdinal(xmlElement.Name, "file") != 0)
			{
				continue;
			}
			CultureInfo sourceLanguage = null;
			try
			{
				XmlAttribute xmlAttribute = xmlElement.Attributes["source-language"];
				if (xmlAttribute != null)
				{
					sourceLanguage = CultureInfo.GetCultureInfo(xmlAttribute.Value);
				}
			}
			catch (ArgumentException)
			{
			}
			foreach (XmlNode item in xmlElement.GetElementsByTagName("trans-unit"))
			{
				TranslateUnit((XmlElement)item, sourceLanguage, paragraphs);
			}
		}
		ParsedDocument parsedDocument = new ParsedDocument();
		parsedDocument.Paragraphs = paragraphs;
		return parsedDocument;
	}

	public void ConstructDocument(string outputFile, ParsedDocument document, CultureInfo language)
	{
		int num = 0;
		foreach (TranslationUnit unit in m_units)
		{
			ParsedDocument parsedDocument = new ParsedDocument();
			parsedDocument.Paragraphs = new List<DocumentParagraph>(unit.paragraphCount);
			int num2 = 0;
			while (num2 < unit.paragraphCount)
			{
				parsedDocument.Paragraphs.Add(document.Paragraphs[num]);
				num2++;
				num++;
			}
			string data = ((unit.plainTextParser == null) ? unit.htmlParser.ConstructDocumentString(parsedDocument, language) : unit.plainTextParser.ConstructDocumentString(parsedDocument));
			XmlNode newChild = m_xml.CreateCDataSection(data);
			unit.target.RemoveAll();
			unit.target.AppendChild(newChild);
		}
		m_xml.Save(outputFile);
	}

	private void TranslateUnit(XmlElement unitElement, CultureInfo sourceLanguage, List<DocumentParagraph> paragraphs)
	{
		DataType dataType = GetDataType(unitElement);
		if (dataType != DataType.Unsupported && GetSourceAndTargetElements(unitElement, out var sourceElement, out var targetElement))
		{
			TranslationUnit item = default(TranslationUnit);
			ParsedDocument parsedDocument;
			if (dataType == DataType.PlainText)
			{
				item.plainTextParser = new PlainTextParser();
				parsedDocument = item.plainTextParser.ParseDocumentString(sourceElement.InnerText);
			}
			else
			{
				item.htmlParser = new HtmlParser();
				parsedDocument = item.htmlParser.ParseDocumentString(sourceElement.InnerText);
			}
			if (sourceLanguage != null)
			{
				ApplyDefaultSourceLanguage(parsedDocument, sourceLanguage);
			}
			item.paragraphCount = parsedDocument.Paragraphs.Count;
			paragraphs.AddRange(parsedDocument.Paragraphs);
			item.target = targetElement;
			m_units.Add(item);
		}
	}

	private DataType GetDataType(XmlElement unitElement)
	{
		string text = unitElement.Attributes["datatype"]?.Value;
		if (text == null || string.CompareOrdinal(text, "plaintext") == 0)
		{
			return DataType.PlainText;
		}
		if (string.CompareOrdinal(text, "asp") == 0 || string.CompareOrdinal(text, "html") == 0 || string.CompareOrdinal(text, "htmlbody") == 0 || string.CompareOrdinal(text, "xhtml") == 0)
		{
			return DataType.Html;
		}
		return DataType.Unsupported;
	}

	private bool GetSourceAndTargetElements(XmlElement unitElement, out XmlElement sourceElement, out XmlElement targetElement)
	{
		XmlElement xmlElement = null;
		sourceElement = null;
		targetElement = null;
		foreach (XmlNode childNode in unitElement.ChildNodes)
		{
			if (childNode is XmlElement xmlElement2)
			{
				if (string.CompareOrdinal(xmlElement2.Name, "source") == 0)
				{
					sourceElement = xmlElement2;
				}
				else if (string.CompareOrdinal(xmlElement2.Name, "target") == 0)
				{
					targetElement = xmlElement2;
				}
				else if (xmlElement == null && string.CompareOrdinal(xmlElement2.Name, "seg-source") != 0)
				{
					xmlElement = xmlElement2;
				}
			}
		}
		if (sourceElement == null)
		{
			return false;
		}
		if (targetElement == null)
		{
			targetElement = m_xml.CreateElement("target", m_xml.DocumentElement.NamespaceURI);
			if (xmlElement != null)
			{
				unitElement.InsertBefore(targetElement, xmlElement);
			}
			else
			{
				unitElement.AppendChild(targetElement);
			}
		}
		return true;
	}

	private void ApplyDefaultSourceLanguage(ParsedDocument document, CultureInfo sourceLanguage)
	{
		foreach (DocumentParagraph paragraph in document.Paragraphs)
		{
			for (int i = 0; i < paragraph.Runs.Count; i++)
			{
				DocumentRun value = paragraph.Runs[i];
				if (value.Language == null)
				{
					value.Language = sourceLanguage;
					paragraph.Runs[i] = value;
				}
			}
		}
	}
}
