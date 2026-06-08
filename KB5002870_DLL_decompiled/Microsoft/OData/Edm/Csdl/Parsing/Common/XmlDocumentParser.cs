using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal abstract class XmlDocumentParser
{
	private class ElementScope
	{
		private static readonly IList<XmlElementValue> EmptyValues = new ReadOnlyCollection<XmlElementValue>(new XmlElementValue[0]);

		private List<XmlElementValue> childValues;

		internal XmlElementParser Parser { get; private set; }

		internal XmlElementInfo Element { get; private set; }

		internal IList<XmlElementValue> ChildValues => childValues ?? EmptyValues;

		internal ElementScope(XmlElementParser parser, XmlElementInfo element)
		{
			Parser = parser;
			Element = element;
		}

		internal void AddChildValue(XmlElementValue value)
		{
			if (childValues == null)
			{
				childValues = new List<XmlElementValue>();
			}
			childValues.Add(value);
		}
	}

	private readonly string docPath;

	private readonly Stack<ElementScope> currentBranch = new Stack<ElementScope>();

	private XmlReader reader;

	private IXmlLineInfo xmlLineInfo;

	private List<EdmError> errors;

	private StringBuilder currentText;

	private CsdlLocation currentTextLocation;

	private ElementScope currentScope;

	internal string DocumentPath => docPath;

	internal string DocumentNamespace { get; private set; }

	internal Version DocumentVersion { get; private set; }

	internal CsdlLocation DocumentElementLocation { get; private set; }

	internal bool HasErrors { get; private set; }

	internal XmlElementValue Result { get; private set; }

	internal CsdlLocation Location
	{
		get
		{
			int number = 0;
			int position = 0;
			if (xmlLineInfo != null && xmlLineInfo.HasLineInfo())
			{
				number = xmlLineInfo.LineNumber;
				position = xmlLineInfo.LinePosition;
			}
			return new CsdlLocation(DocumentPath, number, position);
		}
	}

	internal IEnumerable<EdmError> Errors => errors;

	private bool IsTextNode
	{
		get
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.SignificantWhitespace:
				return true;
			default:
				return false;
			}
		}
	}

	protected XmlDocumentParser(XmlReader underlyingReader, string documentPath)
	{
		reader = underlyingReader;
		docPath = documentPath;
		errors = new List<EdmError>();
	}

	internal void ParseDocumentElement()
	{
		reader = InitializeReader(reader);
		xmlLineInfo = reader as IXmlLineInfo;
		if (reader.NodeType != XmlNodeType.Element)
		{
			while (reader.Read() && reader.NodeType != XmlNodeType.Element)
			{
			}
		}
		if (reader.EOF)
		{
			ReportEmptyFile();
			return;
		}
		DocumentNamespace = reader.NamespaceURI;
		if (TryGetDocumentVersion(DocumentNamespace, out var version, out var expectedNamespaces))
		{
			DocumentVersion = version;
			DocumentElementLocation = Location;
			bool isEmptyElement = reader.IsEmptyElement;
			XmlElementInfo xmlElementInfo = ReadElement(reader.LocalName, DocumentElementLocation);
			if (!TryGetRootElementParser(DocumentVersion, xmlElementInfo, out var parser))
			{
				ReportUnexpectedRootElement(xmlElementInfo.Location, xmlElementInfo.Name, DocumentNamespace);
				return;
			}
			BeginElement(parser, xmlElementInfo);
			if (isEmptyElement)
			{
				EndElement();
			}
			else
			{
				Parse();
			}
		}
		else
		{
			ReportUnexpectedRootNamespace(reader.LocalName, DocumentNamespace, expectedNamespaces);
		}
	}

	protected void ReportError(CsdlLocation errorLocation, EdmErrorCode errorCode, string errorMessage)
	{
		errors.Add(new EdmError(errorLocation, errorCode, errorMessage));
		HasErrors = true;
	}

	protected abstract XmlReader InitializeReader(XmlReader inputReader);

	protected abstract bool TryGetDocumentVersion(string xmlNamespaceName, out Version version, out string[] expectedNamespaces);

	protected abstract bool TryGetRootElementParser(Version artifactVersion, XmlElementInfo rootElement, out XmlElementParser parser);

	protected virtual bool IsOwnedNamespace(string namespaceName)
	{
		return DocumentNamespace.EqualsOrdinal(namespaceName);
	}

	protected virtual XmlElementParser<TResult> Element<TResult>(string elementName, Func<XmlElementInfo, XmlElementValueCollection, TResult> parserFunc, params XmlElementParser[] childParsers)
	{
		return XmlElementParser.Create(elementName, parserFunc, childParsers, null);
	}

	private void Parse()
	{
		while (currentBranch.Count > 0 && reader.Read())
		{
			ProcessNode();
		}
		if (!reader.EOF)
		{
			reader.Read();
		}
	}

	private void EndElement()
	{
		ElementScope elementScope = currentBranch.Pop();
		currentScope = ((currentBranch.Count > 0) ? currentBranch.Peek() : null);
		XmlElementParser parser = elementScope.Parser;
		XmlElementValue xmlElementValue = parser.Parse(elementScope.Element, elementScope.ChildValues);
		if (xmlElementValue != null)
		{
			if (currentScope != null)
			{
				currentScope.AddChildValue(xmlElementValue);
			}
			else
			{
				Result = xmlElementValue;
			}
		}
		foreach (XmlAttributeInfo item in elementScope.Element.Attributes.Unused)
		{
			ReportUnexpectedAttribute(item.Location, item.Name);
		}
		IEnumerable<XmlElementValue> source = elementScope.ChildValues.Where((XmlElementValue v) => v.IsText);
		IEnumerable<XmlElementValue> source2 = source.Where((XmlElementValue t) => !t.IsUsed);
		if (source2.Any())
		{
			XmlTextValue xmlTextValue = ((source2.Count() != source.Count()) ? ((XmlTextValue)source2.First()) : ((XmlTextValue)source.First()));
			ReportTextNotAllowed(xmlTextValue.Location, xmlTextValue.Value);
		}
		foreach (XmlElementValue item2 in elementScope.ChildValues.Where((XmlElementValue v) => !v.IsText && !v.IsUsed))
		{
			ReportUnusedElement(item2.Location, item2.Name);
		}
	}

	private void BeginElement(XmlElementParser elementParser, XmlElementInfo element)
	{
		ElementScope item = new ElementScope(elementParser, element);
		currentBranch.Push(item);
		currentScope = item;
	}

	private void ProcessNode()
	{
		if (IsTextNode)
		{
			if (currentText == null)
			{
				currentText = new StringBuilder();
				currentTextLocation = Location;
			}
			currentText.Append(reader.Value);
			return;
		}
		if (currentText != null)
		{
			string text = currentText.ToString();
			CsdlLocation textLocation = currentTextLocation;
			currentText = null;
			currentTextLocation = null;
			if (!EdmUtil.IsNullOrWhiteSpaceInternal(text) && !string.IsNullOrEmpty(text))
			{
				currentScope.AddChildValue(new XmlTextValue(textLocation, text));
			}
		}
		switch (reader.NodeType)
		{
		case XmlNodeType.ProcessingInstruction:
		case XmlNodeType.Comment:
		case XmlNodeType.Notation:
		case XmlNodeType.Whitespace:
		case XmlNodeType.XmlDeclaration:
			break;
		case XmlNodeType.EntityReference:
		case XmlNodeType.DocumentType:
			reader.Skip();
			break;
		case XmlNodeType.Element:
			ProcessElement();
			break;
		case XmlNodeType.EndElement:
			EndElement();
			break;
		default:
			ReportUnexpectedNodeType(reader.NodeType);
			reader.Skip();
			break;
		}
	}

	private void ProcessElement()
	{
		bool isEmptyElement = reader.IsEmptyElement;
		string namespaceURI = reader.NamespaceURI;
		string localName = reader.LocalName;
		if (namespaceURI == DocumentNamespace)
		{
			if (!currentScope.Parser.TryGetChildElementParser(localName, out var elementParser))
			{
				ReportUnexpectedElement(Location, reader.Name);
				if (!isEmptyElement)
				{
					int depth = reader.Depth;
					do
					{
						reader.Read();
					}
					while (reader.Depth > depth);
				}
			}
			else
			{
				XmlElementInfo element = ReadElement(localName, Location);
				BeginElement(elementParser, element);
				if (isEmptyElement)
				{
					EndElement();
				}
			}
		}
		else if (string.IsNullOrEmpty(namespaceURI) || IsOwnedNamespace(namespaceURI))
		{
			ReportUnexpectedElement(Location, reader.Name);
			reader.Skip();
		}
		else
		{
			XmlReader xmlReader = reader.ReadSubtree();
			xmlReader.MoveToContent();
			string value = xmlReader.ReadOuterXml();
			currentScope.Element.AddAnnotation(new XmlAnnotationInfo(Location, namespaceURI, localName, value, isAttribute: false));
		}
	}

	private XmlElementInfo ReadElement(string elementName, CsdlLocation elementLocation)
	{
		List<XmlAttributeInfo> list = null;
		List<XmlAnnotationInfo> list2 = null;
		bool flag = reader.MoveToFirstAttribute();
		while (flag)
		{
			string namespaceURI = reader.NamespaceURI;
			if (string.IsNullOrEmpty(namespaceURI) || namespaceURI.EqualsOrdinal(DocumentNamespace))
			{
				if (list == null)
				{
					list = new List<XmlAttributeInfo>();
				}
				list.Add(new XmlAttributeInfo(reader.LocalName, reader.Value, Location));
			}
			else if (IsOwnedNamespace(namespaceURI))
			{
				ReportUnexpectedAttribute(Location, reader.Name);
			}
			else
			{
				if (list2 == null)
				{
					list2 = new List<XmlAnnotationInfo>();
				}
				list2.Add(new XmlAnnotationInfo(Location, reader.NamespaceURI, reader.LocalName, reader.Value, isAttribute: true));
			}
			flag = reader.MoveToNextAttribute();
		}
		return new XmlElementInfo(elementName, elementLocation, list, list2);
	}

	private void ReportEmptyFile()
	{
		string errorMessage = ((DocumentPath == null) ? Strings.XmlParser_EmptySchemaTextReader : Strings.XmlParser_EmptyFile(DocumentPath));
		ReportError(Location, EdmErrorCode.EmptyFile, errorMessage);
	}

	private void ReportUnexpectedRootNamespace(string elementName, string namespaceUri, string[] expectedNamespaces)
	{
		string text = string.Join(", ", expectedNamespaces);
		string errorMessage = (string.IsNullOrEmpty(namespaceUri) ? Strings.XmlParser_UnexpectedRootElementNoNamespace(text) : Strings.XmlParser_UnexpectedRootElementWrongNamespace(namespaceUri, text));
		ReportError(Location, EdmErrorCode.UnexpectedXmlElement, errorMessage);
	}

	private void ReportUnexpectedRootElement(CsdlLocation elementLocation, string elementName, string expectedNamespace)
	{
		ReportError(elementLocation, EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnexpectedRootElement(elementName, "Schema"));
	}

	private void ReportUnexpectedAttribute(CsdlLocation errorLocation, string attributeName)
	{
		ReportError(errorLocation, EdmErrorCode.UnexpectedXmlAttribute, Strings.XmlParser_UnexpectedAttribute(attributeName));
	}

	private void ReportUnexpectedNodeType(XmlNodeType nodeType)
	{
		ReportError(Location, EdmErrorCode.UnexpectedXmlNodeType, Strings.XmlParser_UnexpectedNodeType(nodeType));
	}

	private void ReportUnexpectedElement(CsdlLocation errorLocation, string elementName)
	{
		ReportError(errorLocation, EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnexpectedElement(elementName));
	}

	private void ReportUnusedElement(CsdlLocation errorLocation, string elementName)
	{
		ReportError(errorLocation, EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnusedElement(elementName));
	}

	private void ReportTextNotAllowed(CsdlLocation errorLocation, string textValue)
	{
		ReportError(errorLocation, EdmErrorCode.TextNotAllowed, Strings.XmlParser_TextNotAllowed(textValue));
	}
}
internal abstract class XmlDocumentParser<TResult> : XmlDocumentParser
{
	internal new XmlElementValue<TResult> Result
	{
		get
		{
			if (base.Result != null)
			{
				return (XmlElementValue<TResult>)base.Result;
			}
			return null;
		}
	}

	internal XmlDocumentParser(XmlReader underlyingReader, string documentPath)
		: base(underlyingReader, documentPath)
	{
	}

	protected sealed override bool TryGetRootElementParser(Version artifactVersion, XmlElementInfo rootElement, out XmlElementParser parser)
	{
		if (TryGetDocumentElementParser(artifactVersion, rootElement, out var parser2))
		{
			parser = parser2;
			return true;
		}
		parser = null;
		return false;
	}

	protected abstract bool TryGetDocumentElementParser(Version artifactVersion, XmlElementInfo rootElement, out XmlElementParser<TResult> parser);
}
