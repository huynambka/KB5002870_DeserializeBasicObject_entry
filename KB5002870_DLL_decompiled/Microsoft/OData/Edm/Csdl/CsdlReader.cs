using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Csdl.Parsing;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl;

public class CsdlReader
{
	private static readonly Dictionary<string, Action> EmptyParserLookup = new Dictionary<string, Action>();

	private readonly Dictionary<string, Action> edmxParserLookup;

	private readonly Dictionary<string, Action> runtimeParserLookup;

	private readonly Dictionary<string, Action> conceptualModelsParserLookup;

	private readonly Dictionary<string, Action> dataServicesParserLookup;

	private readonly XmlReader reader;

	private readonly List<EdmError> errors;

	private readonly List<IEdmReference> edmReferences;

	private readonly CsdlParser csdlParser;

	private readonly Func<Uri, XmlReader> getReferencedModelReaderFunc;

	private bool targetParsed;

	private bool ignoreUnexpectedAttributesAndElements;

	private string source;

	private CsdlReader(XmlReader reader, Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		this.reader = reader;
		this.getReferencedModelReaderFunc = getReferencedModelReaderFunc;
		errors = new List<EdmError>();
		edmReferences = new List<IEdmReference>();
		csdlParser = new CsdlParser();
		edmxParserLookup = new Dictionary<string, Action>
		{
			{ "DataServices", ParseDataServicesElement },
			{ "Reference", ParseReferenceElement },
			{ "Runtime", ParseRuntimeElement }
		};
		dataServicesParserLookup = new Dictionary<string, Action> { { "Schema", ParseSchemaElement } };
		runtimeParserLookup = new Dictionary<string, Action> { { "ConceptualModels", ParseConceptualModelsElement } };
		conceptualModelsParserLookup = new Dictionary<string, Action> { { "Schema", ParseSchemaElement } };
	}

	public static bool TryParse(XmlReader reader, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		CsdlReader csdlReader = new CsdlReader(reader, null);
		return csdlReader.TryParse(Enumerable.Empty<IEdmModel>(), out model, out errors);
	}

	public static bool TryParse(XmlReader reader, bool ignoreUnexpectedAttributesAndElements, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		CsdlReader csdlReader = new CsdlReader(reader, null);
		csdlReader.ignoreUnexpectedAttributesAndElements = ignoreUnexpectedAttributesAndElements;
		return csdlReader.TryParse(Enumerable.Empty<IEdmModel>(), out model, out errors);
	}

	public static IEdmModel Parse(XmlReader reader)
	{
		if (!TryParse(reader, out var model, out var parseErrors))
		{
			throw new EdmParseException(parseErrors);
		}
		return model;
	}

	public static bool TryParse(XmlReader reader, Func<Uri, XmlReader> getReferencedModelReaderFunc, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		CsdlReader csdlReader = new CsdlReader(reader, getReferencedModelReaderFunc);
		return csdlReader.TryParse(Enumerable.Empty<IEdmModel>(), out model, out errors);
	}

	public static bool TryParse(XmlReader reader, IEnumerable<IEdmModel> references, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(references, "references");
		CsdlReader csdlReader = new CsdlReader(reader, null);
		return csdlReader.TryParse(references, out model, out errors);
	}

	public static bool TryParse(XmlReader reader, IEdmModel reference, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		CsdlReader csdlReader = new CsdlReader(reader, null);
		return csdlReader.TryParse(new IEdmModel[1] { reference }, out model, out errors);
	}

	public static IEdmModel Parse(XmlReader reader, IEnumerable<IEdmModel> referencedModels)
	{
		if (!TryParse(reader, referencedModels, out var model, out var parseErrors))
		{
			throw new EdmParseException(parseErrors);
		}
		return model;
	}

	public static IEdmModel Parse(XmlReader reader, IEdmModel referencedModel)
	{
		if (!TryParse(reader, referencedModel, out var model, out var parseErrors))
		{
			throw new EdmParseException(parseErrors);
		}
		return model;
	}

	public static IEdmModel Parse(XmlReader reader, Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		if (!TryParse(reader, getReferencedModelReaderFunc, out var model, out var parseErrors))
		{
			throw new EdmParseException(parseErrors);
		}
		return model;
	}

	public static bool TryParse(XmlReader reader, IEnumerable<IEdmModel> references, CsdlReaderSettings settings, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(references, "references");
		if (settings == null)
		{
			return TryParse(reader, references, out model, out errors);
		}
		CsdlReader csdlReader = new CsdlReader(reader, settings.GetReferencedModelReaderFunc);
		csdlReader.ignoreUnexpectedAttributesAndElements = settings.IgnoreUnexpectedAttributesAndElements;
		CsdlReader csdlReader2 = csdlReader;
		return csdlReader2.TryParse(references, out model, out errors);
	}

	private static bool TryParseVersion(string input, out Version version)
	{
		version = null;
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		input = input.Trim();
		string[] array = input.Split('.');
		if (array.Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			return false;
		}
		version = new Version(result, result2);
		return true;
	}

	private bool TryParse(IEnumerable<IEdmModel> referencedModels, out IEdmModel model, out IEnumerable<EdmError> parsingErrors)
	{
		TryParseCsdlFileToCsdlModel(out var csdlVersion, out var csdlModel);
		if (!HasIntolerableError())
		{
			List<CsdlModel> referencedCsdlModels = LoadAndParseReferencedCsdlFiles(csdlVersion);
			csdlParser.GetResult(out csdlModel, out var enumerable);
			if (enumerable != null)
			{
				errors.AddRange(enumerable.Except(errors));
			}
			if (!HasIntolerableError())
			{
				CsdlSemanticsModel csdlSemanticsModel = new CsdlSemanticsModel(csdlModel, new CsdlSemanticsDirectValueAnnotationsManager(), referencedCsdlModels);
				csdlSemanticsModel.AddToReferencedModels(referencedModels);
				model = csdlSemanticsModel;
				model.SetEdmxVersion(csdlVersion);
			}
			else
			{
				model = null;
			}
		}
		else
		{
			model = null;
		}
		parsingErrors = errors;
		return !HasIntolerableError();
	}

	private List<CsdlModel> LoadAndParseReferencedCsdlFiles(Version mainCsdlVersion)
	{
		List<CsdlModel> list = new List<CsdlModel>();
		if (getReferencedModelReaderFunc == null)
		{
			return list;
		}
		foreach (IEdmReference edmReference in edmReferences)
		{
			if (!edmReference.Includes.Any() && !edmReference.IncludeAnnotations.Any())
			{
				RaiseError(EdmErrorCode.ReferenceElementMustContainAtLeastOneIncludeOrIncludeAnnotationsElement, Strings.EdmxParser_InvalidReferenceIncorrectNumberOfIncludes);
			}
			else
			{
				if (edmReference.Uri != null && (edmReference.Uri.OriginalString.EndsWith("/Org.OData.Core.V1.xml", StringComparison.Ordinal) || edmReference.Uri.OriginalString.EndsWith("/Org.OData.Capabilities.V1.xml", StringComparison.Ordinal) || edmReference.Uri.OriginalString.EndsWith("/OData.Community.Keys.V1.xml", StringComparison.Ordinal)))
				{
					continue;
				}
				XmlReader xmlReader = getReferencedModelReaderFunc(edmReference.Uri);
				if (xmlReader == null)
				{
					RaiseError(EdmErrorCode.UnresolvedReferenceUriInEdmxReference, Strings.EdmxParser_UnresolvedReferenceUriInEdmxReference);
					continue;
				}
				CsdlReader csdlReader = new CsdlReader(xmlReader, null);
				csdlReader.source = ((edmReference.Uri != null) ? edmReference.Uri.OriginalString : null);
				csdlReader.ignoreUnexpectedAttributesAndElements = ignoreUnexpectedAttributesAndElements;
				if (csdlReader.TryParseCsdlFileToCsdlModel(out var csdlVersion, out var csdlModel))
				{
					if (!mainCsdlVersion.Equals(csdlVersion))
					{
						errors.Add(null);
					}
					csdlModel.AddParentModelReferences(edmReference);
					list.Add(csdlModel);
				}
				errors.AddRange(csdlReader.errors);
			}
		}
		return list;
	}

	private bool TryParseCsdlFileToCsdlModel(out Version csdlVersion, out CsdlModel csdlModel)
	{
		csdlVersion = null;
		csdlModel = null;
		try
		{
			if (reader.NodeType != XmlNodeType.Element)
			{
				while (reader.Read() && reader.NodeType != XmlNodeType.Element)
				{
				}
			}
			if (reader.EOF)
			{
				RaiseEmptyFile();
				return false;
			}
			if (reader.LocalName != "Edmx" || !CsdlConstants.SupportedEdmxNamespaces.TryGetValue(reader.NamespaceURI, out csdlVersion))
			{
				RaiseError(EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnexpectedRootElement(reader.Name, "Edmx"));
				return false;
			}
			ParseEdmxElement(csdlVersion);
			if (!csdlParser.GetResult(out csdlModel, out var collection))
			{
				errors.AddRange(collection);
				if (HasIntolerableError())
				{
					return false;
				}
			}
		}
		catch (XmlException ex)
		{
			errors.Add(new EdmError(new CsdlLocation(source, ex.LineNumber, ex.LinePosition), EdmErrorCode.XmlError, ex.Message));
			return false;
		}
		csdlModel.AddCurrentModelReferences(edmReferences);
		return true;
	}

	private bool HasIntolerableError()
	{
		if (ignoreUnexpectedAttributesAndElements)
		{
			return errors.Any((EdmError error) => error.ErrorCode != EdmErrorCode.UnexpectedXmlElement && error.ErrorCode != EdmErrorCode.UnexpectedXmlAttribute);
		}
		return errors.Any();
	}

	private void ParseElement(string elementName, Dictionary<string, Action> elementParsers)
	{
		if (reader.IsEmptyElement)
		{
			reader.Read();
			return;
		}
		reader.Read();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (elementParsers.ContainsKey(reader.LocalName))
				{
					elementParsers[reader.LocalName]();
				}
				else
				{
					ParseElement(reader.LocalName, EmptyParserLookup);
				}
			}
			else if (!reader.Read())
			{
				break;
			}
		}
		reader.Read();
	}

	private void ParseEdmxElement(Version edmxVersion)
	{
		string attributeValue = GetAttributeValue(null, "Version");
		if (attributeValue != null && (!TryParseVersion(attributeValue, out var version) || version != edmxVersion))
		{
			RaiseError(EdmErrorCode.InvalidVersionNumber, Strings.EdmxParser_EdmxVersionMismatch);
		}
		ParseElement("Edmx", edmxParserLookup);
	}

	private string GetAttributeValue(string namespaceUri, string localName)
	{
		string namespaceURI = reader.NamespaceURI;
		string result = null;
		bool flag = reader.MoveToFirstAttribute();
		while (flag)
		{
			if (((namespaceUri != null && reader.NamespaceURI == namespaceUri) || string.IsNullOrEmpty(reader.NamespaceURI) || reader.NamespaceURI == namespaceURI) && reader.LocalName == localName)
			{
				result = reader.Value;
				break;
			}
			flag = reader.MoveToNextAttribute();
		}
		reader.MoveToElement();
		return result;
	}

	private void ParseRuntimeElement()
	{
		ParseTargetElement("Runtime", runtimeParserLookup);
	}

	private void ParseDataServicesElement()
	{
		ParseTargetElement("DataServices", dataServicesParserLookup);
	}

	private void ParseTargetElement(string elementName, Dictionary<string, Action> elementParsers)
	{
		if (!targetParsed)
		{
			targetParsed = true;
		}
		else
		{
			RaiseError(EdmErrorCode.UnexpectedXmlElement, Strings.EdmxParser_BodyElement("DataServices"));
			elementParsers = EmptyParserLookup;
		}
		ParseElement(elementName, elementParsers);
	}

	private void ParseConceptualModelsElement()
	{
		ParseElement("ConceptualModels", conceptualModelsParserLookup);
	}

	private void ParseReferenceElement()
	{
		EdmReference edmReference = new EdmReference(new Uri(GetAttributeValue(null, "Uri"), UriKind.RelativeOrAbsolute));
		if (reader.IsEmptyElement)
		{
			reader.Read();
			edmReferences.Add(edmReference);
			return;
		}
		reader.Read();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			while (reader.NodeType == XmlNodeType.Whitespace && reader.Read())
			{
			}
			if (reader.NodeType != XmlNodeType.Element)
			{
				break;
			}
			if (reader.LocalName == "Include")
			{
				IEdmInclude edmInclude = new EdmInclude(GetAttributeValue(null, "Alias"), GetAttributeValue(null, "Namespace"));
				edmReference.AddInclude(edmInclude);
			}
			else if (reader.LocalName == "IncludeAnnotations")
			{
				IEdmIncludeAnnotations edmIncludeAnnotations = new EdmIncludeAnnotations(GetAttributeValue(null, "TermNamespace"), GetAttributeValue(null, "Qualifier"), GetAttributeValue(null, "TargetNamespace"));
				edmReference.AddIncludeAnnotations(edmIncludeAnnotations);
			}
			else
			{
				if (reader.LocalName == "Annotation")
				{
					reader.Skip();
					RaiseError(EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnexpectedElement(reader.LocalName));
					continue;
				}
				RaiseError(EdmErrorCode.UnexpectedXmlElement, Strings.XmlParser_UnexpectedElement(reader.LocalName));
			}
			if (!reader.IsEmptyElement)
			{
				reader.Read();
				while (reader.NodeType == XmlNodeType.Whitespace && reader.Read())
				{
				}
			}
			reader.Read();
		}
		reader.Read();
		edmReferences.Add(edmReference);
	}

	private void ParseSchemaElement()
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		if (reader is IXmlLineInfo xmlLineInfo && xmlLineInfo.HasLineInfo())
		{
			xmlReaderSettings.LineNumberOffset = xmlLineInfo.LineNumber - 1;
			xmlReaderSettings.LinePositionOffset = xmlLineInfo.LinePosition - 2;
		}
		using StringReader input = new StringReader(reader.ReadOuterXml());
		using XmlReader csdlReader = XmlReader.Create(input, xmlReaderSettings);
		csdlParser.AddReader(csdlReader, source);
	}

	private void RaiseEmptyFile()
	{
		RaiseError(EdmErrorCode.EmptyFile, Strings.XmlParser_EmptySchemaTextReader);
	}

	private CsdlLocation Location()
	{
		int number = 0;
		int position = 0;
		if (reader is IXmlLineInfo xmlLineInfo && xmlLineInfo.HasLineInfo())
		{
			number = xmlLineInfo.LineNumber;
			position = xmlLineInfo.LinePosition;
		}
		return new CsdlLocation(source, number, position);
	}

	private void RaiseError(EdmErrorCode errorCode, string errorMessage)
	{
		errors.Add(new EdmError(Location(), errorCode, errorMessage));
	}
}
