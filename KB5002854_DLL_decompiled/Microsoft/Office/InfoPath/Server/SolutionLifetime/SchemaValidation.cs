using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SchemaValidation : ISolutionComponent, IBinarySerializable, IXPathNavigable
{
	internal const string ResourceIdForNillableViolation = "Sch_InvalidXsiNill";

	private const string ValidationErrorResourceIdProperty = "GetRes";

	private static readonly StringDictionary DatatypeValidationErrorResourceIds = InitializeDatatypeValidationErrorResourceIds();

	private Solution _solution;

	private XmlSchemaSet _documentSchemas;

	private SchemaAnnotation _schemaAnnotation;

	private XmlQualifiedName _documentElement;

	private bool _allowedToSetXmlLangAttribute = true;

	private Dictionary<string, string> _namespaceFileNameMap;

	internal XmlSchemaSet SchemaSet => _documentSchemas;

	internal Dictionary<string, string> NamespaceFileNameMap => _namespaceFileNameMap;

	internal bool AllowedToSetXmlLangAttribute => _allowedToSetXmlLangAttribute;

	private static StringDictionary InitializeDatatypeValidationErrorResourceIds()
	{
		StringDictionary stringDictionary = new StringDictionary();
		stringDictionary.Add("Sch_InvalidValue", "Sch_InvalidValue");
		stringDictionary.Add("Sch_InvalidValueDetailed", "Sch_InvalidValueDetailed");
		stringDictionary.Add("Sch_ElementValueDataType", "Sch_ElementValueDataType");
		stringDictionary.Add("Sch_ElementValueDataTypeDetailed", "Sch_ElementValueDataTypeDetailed");
		stringDictionary.Add("Sch_AttributeValueDataTypeDetailed", "Sch_AttributeValueDataTypeDetailed");
		stringDictionary.Add("Sch_AttributeDefaultDataType", "Sch_AttributeDefaultDataType");
		stringDictionary.Add("Sch_InvalidXsdAttributeValue", "Sch_InvalidXsdAttributeValue");
		stringDictionary.Add("Sch_InvalidXsdAttributeDatatypeValue", "Sch_InvalidXsdAttributeDatatypeValue");
		stringDictionary.Add("Sch_MissingKey", "Sch_MissingKey");
		stringDictionary.Add("Sch_DuplicateKey", "Sch_DuplicateKey");
		stringDictionary.Add("Sch_FixedElementValue", "Sch_FixedElementValue");
		stringDictionary.Add("Sch_FixedAttributeValue", "Sch_FixedAttributeValue");
		return stringDictionary;
	}

	internal SchemaValidation(Solution solution)
	{
		_solution = solution;
		_namespaceFileNameMap = new Dictionary<string, string>(StringComparer.Ordinal);
	}

	internal static void Validate(Document document)
	{
		Validate(document, document.MainXml.CreateNavigator(), (XmlOperation)0);
	}

	internal static void Validate(Document document, XPathNavigator subtreeToValidate, XmlOperation operation)
	{
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Invalid comparison between Unknown and I4
		List<ValidationEventArgs> datatypeErrors = new List<ValidationEventArgs>();
		List<ValidationEventArgs> fatalErrors = new List<ValidationEventArgs>();
		ValidationEventHandler validationEventHandler = delegate(object sender, ValidationEventArgs e)
		{
			HandleValidationEvent(datatypeErrors, fatalErrors, e);
		};
		switch (subtreeToValidate.NodeType)
		{
		case XPathNodeType.Root:
			document.ErrorBoard.RemoveStaleEntries();
			document.ErrorBoard.RemoveSchemaValidationErrorsFromSubTree(subtreeToValidate);
			using (new InfoPathXmlDocument.InternalBehaviorPermitted(((IGetXmlDocument)subtreeToValidate).OwningDocument, permitInternalBehavior: true))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831953512u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering schema validation. FormTemplate: {0}", (document != null && document.Solution != null) ? document.Solution.Information.Name.ToString() : string.Empty);
				}
				try
				{
					XmlNode node2;
					using (new InfoPathXmlDocument.InternalBehaviorPermitted(document.MainXml, permitInternalBehavior: true))
					{
						node2 = ((IHasXmlNode)subtreeToValidate).GetNode();
					}
					PreValidate(document.MainXml, node2);
					InfoPathXmlDocument.RemoveElementDefaultAnnotations removeElementDefaultAnnotations2 = new InfoPathXmlDocument.RemoveElementDefaultAnnotations(document.MainXml);
					using (removeElementDefaultAnnotations2)
					{
						document.MainXml.Validate(validationEventHandler, node2);
					}
					if (removeElementDefaultAnnotations2.DidSomething)
					{
						document.DataObjects[""].ElementDefaultSuppressionIncrementSQM();
					}
				}
				catch (SchemaValidationException)
				{
					throw;
				}
				catch (InvalidOperationException innerException2)
				{
					ULS.SendTraceTag(1831953513u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Turning document well-formedness exception into validation error to trigger change rollback");
					string message2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NavigatorExceptionCheckValidity);
					throw new SchemaValidationException(message2, innerException2);
				}
				finally
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831953514u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving schema validation. FormTemplate: {0}", (document != null && document.Solution != null) ? document.Solution.Information.Name.ToString() : string.Empty);
					}
				}
			}
			break;
		case XPathNodeType.Element:
			using (new InfoPathXmlDocument.InternalBehaviorPermitted(((IGetXmlDocument)subtreeToValidate).OwningDocument, permitInternalBehavior: true))
			{
				if (document.MainXml.Schemas == null)
				{
					document.MainXml.Schemas = document.Solution.SchemaValidation._documentSchemas;
				}
				if ((int)operation == 2)
				{
					document.ErrorBoard.RemoveStaleEntries();
				}
				document.ErrorBoard.RemoveSchemaValidationErrorsFromSubTree(subtreeToValidate);
				try
				{
					XmlNode node;
					using (new InfoPathXmlDocument.InternalBehaviorPermitted(document.MainXml, permitInternalBehavior: true))
					{
						node = ((IHasXmlNode)subtreeToValidate).GetNode();
					}
					PreValidate(document.MainXml, node);
					InfoPathXmlDocument.RemoveElementDefaultAnnotations removeElementDefaultAnnotations = new InfoPathXmlDocument.RemoveElementDefaultAnnotations(document.MainXml);
					using (removeElementDefaultAnnotations)
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1831953515u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering schema validation. FormTemplate: {0}", (document != null && document.Solution != null) ? document.Solution.Information.Name.ToString() : string.Empty);
						}
						try
						{
							document.MainXml.Validate(validationEventHandler, node);
						}
						catch (XmlSchemaException exception)
						{
							string text = ExtractErrorMessageResourceId(exception);
							if (text.Equals("XmlDocument_NoNodeSchemaInfo", StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(1831953516u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "A full-tree validation was required due to a NoNodeSchemaInfo exception on node {0}.", node.Name);
								document.MainXml.Validate(validationEventHandler);
							}
						}
						finally
						{
							if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
							{
								ULS.SendTraceTag(1831953517u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving schema validation. FormTemplate: {0}", (document != null && document.Solution != null) ? document.Solution.Information.Name.ToString() : string.Empty);
							}
						}
					}
					if (removeElementDefaultAnnotations.DidSomething)
					{
						document.DataObjects[""].ElementDefaultSuppressionIncrementSQM();
					}
				}
				catch (InvalidOperationException innerException)
				{
					ULS.SendTraceTag(1831953518u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Turning document well-formedness exception into validation error to trigger change rollback");
					string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NavigatorExceptionCheckValidity);
					throw new SchemaValidationException(message, innerException);
				}
			}
			break;
		case XPathNodeType.Text:
			subtreeToValidate.MoveToParent();
			if (subtreeToValidate.NodeType != XPathNodeType.Attribute)
			{
				goto case XPathNodeType.Element;
			}
			goto case XPathNodeType.Attribute;
		case XPathNodeType.Attribute:
			subtreeToValidate.MoveToParent();
			goto case XPathNodeType.Element;
		case XPathNodeType.Namespace:
		case XPathNodeType.All:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlSubtreeInvalidType), new object[1] { subtreeToValidate.NodeType }));
		}
		if (fatalErrors.Count > 0)
		{
			throw new SchemaValidationException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlNonDataTypeFatal), fatalErrors);
		}
		AddToErrorBoard(document, datatypeErrors);
	}

	private static void PreValidate(XmlDocument document, XmlNode nodeToValidate)
	{
		if (document.DocumentElement == null || (nodeToValidate.NodeType != XmlNodeType.Document && (nodeToValidate.NodeType != XmlNodeType.Element || nodeToValidate != document.DocumentElement)) || document.Schemas.Contains(document.DocumentElement.NamespaceURI))
		{
			return;
		}
		string message = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ElementNamespaceUndefined), new object[2]
		{
			document.DocumentElement.NamespaceURI,
			document.DocumentElement.LocalName
		});
		throw new SchemaValidationException(message);
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	private static void HandleValidationEvent(List<ValidationEventArgs> datatypeErrors, List<ValidationEventArgs> fatalErrors, ValidationEventArgs e)
	{
		string text = ExtractErrorMessageResourceId(e.Exception);
		if (DatatypeValidationErrorResourceIds.ContainsKey(text))
		{
			datatypeErrors.Add(e);
		}
		else if (e.Severity == XmlSeverityType.Warning && (text == "Sch_NoElementSchemaFound" || text == "Sch_NoAttributeSchemaFound"))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953523u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Ignoring warning {0} ({1}), probably due to xsd:any with processContent=\"lax\"", e.Exception.Message, text);
			}
		}
		else
		{
			fatalErrors.Add(e);
		}
	}

	private static void AddToErrorBoard(Document document, List<ValidationEventArgs> datatypeErrors)
	{
		foreach (ValidationEventArgs datatypeError in datatypeErrors)
		{
			XmlSchemaValidationException ex = (XmlSchemaValidationException)datatypeError.Exception;
			XmlNode xmlNode = (XmlNode)ex.SourceObject;
			XPathNavigator xmlNode2 = xmlNode.CreateNavigator();
			SchemaValidationErrorMessageTranslator.ErrorMessage errorMessage = SchemaValidationErrorMessageTranslator.TranslateToFriendlyErrorMessage(ex, document.Solution.SchemaValidation._documentSchemas);
			document.ErrorBoard.AddSchemaValidationError(xmlNode2, errorMessage.ShortId, errorMessage.LongId, errorMessage.Arguments);
		}
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	internal static bool IsNillable(XPathNavigator element)
	{
		if (element.NodeType != XPathNodeType.Element)
		{
			ULS.ShipAssertTag(1831953524u, ULSCat.msoulscat_formservices_runtime, false, "The type of the node was not an element.");
			throw new ArgumentException(string.Empty, "element");
		}
		bool elementIsNillable;
		using ((element is IGetXmlDocument getXmlDocument) ? new DomEvents.EventsEnabled(getXmlDocument.OwningDocument.DomEvents, enable: false) : null)
		{
			XPathNavigator xPathNavigator = element.CreateNavigator();
			bool flag;
			string value;
			if (xPathNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
			{
				flag = false;
				value = xPathNavigator.Value;
				xPathNavigator.SetValue("true");
			}
			else
			{
				flag = true;
				value = null;
				element.CreateAttribute("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				if (!xPathNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
				{
					ULS.ShipAssertTag(1831953525u, ULSCat.msoulscat_formservices_runtime, false, "Failed to move to xsi:nil attribute immediately after creating it.");
					throw new InvalidOperationException();
				}
			}
			elementIsNillable = true;
			element.CheckValidity(null, delegate(object sender, ValidationEventArgs e)
			{
				string text = ExtractErrorMessageResourceId(e.Exception);
				if (text == "Sch_InvalidXsiNill")
				{
					elementIsNillable = false;
				}
			});
			if (flag)
			{
				xPathNavigator.DeleteSelf();
			}
			else
			{
				xPathNavigator.SetValue(value);
			}
		}
		return elementIsNillable;
	}

	internal static string ExtractErrorMessageResourceId(XmlSchemaException exception)
	{
		string text = (string)typeof(XmlSchemaException).InvokeMember("GetRes", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetProperty, null, exception, null, CultureInfo.InvariantCulture);
		text.Equals("XmlDocument_NoNodeSchemaInfo", StringComparison.OrdinalIgnoreCase);
		return text;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("/xsf:xDocumentClass/xsf:documentSchemas/xsf:documentSchema/@location", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			ExtractNamespaceUriAndFileName(xPathNodeIterator.Current.Value, _solution, out var namespaceUri, out var fileName);
			if (!_solution.Files.ContainsKey(fileName))
			{
				_solution.ConverterLog.Add(ConverterLogId.XsdNotInSolution, ConverterLogLocation.Manifest(xPathNodeIterator.Current), fileName);
			}
			if (_namespaceFileNameMap.ContainsKey(namespaceUri))
			{
				_solution.ConverterLog.Add(ConverterLogId.XsdDuplicateNamespace, ConverterLogLocation.Manifest(xPathNodeIterator.Current), namespaceUri);
			}
			_namespaceFileNameMap.Add(namespaceUri, fileName);
		}
		_documentSchemas = PopulateDocumentSchemas(isConversionTime: true);
		ULS.SendTraceTag(1831953714u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering solution component parse schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		try
		{
			_documentSchemas.Compile();
		}
		catch (XmlSchemaException ex)
		{
			_solution.ConverterLog.Add(ConverterLogId.ConverterXsfSchemaValidationFailureAdminMessage, ConverterLogLocation.Create(null, null, ex.LineNumber, ex.LinePosition), ex.Message);
		}
		finally
		{
			ULS.SendTraceTag(1831953715u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving solution component parse schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		CreateSchemaAnnotation();
		ValidateXmlLangOnTemplate();
	}

	private XmlSchemaSet PopulateDocumentSchemas(bool isConversionTime)
	{
		XmlNameTable xmlNameTable = _solution.NameTable;
		if (!GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
		{
			xmlNameTable = new InfoPathNameTable(xmlNameTable);
		}
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet(xmlNameTable);
		xmlSchemaSet.XmlResolver = new SchemaXmlResolver(_solution, _namespaceFileNameMap);
		foreach (KeyValuePair<string, string> item in _namespaceFileNameMap)
		{
			string key = item.Key;
			string value = item.Value;
			SolutionFile solutionFile = _solution.Files[value];
			if (solutionFile.FindStringProperty("rootElement") != null)
			{
				_documentElement = new XmlQualifiedName(solutionFile.FindStringProperty("rootElement"), solutionFile.FindStringProperty("namespace"));
				_solution.DataObjects[string.Empty].DocumentElement = _documentElement;
			}
			using XmlReader schemaDocument = XmlReader.Create(solutionFile.ReadFile(), SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
			try
			{
				xmlSchemaSet.Add(key, schemaDocument);
			}
			catch (XmlSchemaException innerException)
			{
				if (isConversionTime)
				{
					_solution.ConverterLog.Add(ConverterLogId.ConverterInvalidXsdFailure, ConverterLogLocation.NoInformation(), value);
					continue;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterInvalidXsdFailure, innerException, value);
			}
			catch (XmlException innerException2)
			{
				if (isConversionTime)
				{
					_solution.ConverterLog.Add(ConverterLogId.ConverterInvalidXsdFailure, ConverterLogLocation.NoInformation(), value);
					continue;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterInvalidXsdFailure, innerException2, value);
			}
			catch (InfoPathException ex)
			{
				if (isConversionTime)
				{
					_solution.ConverterLog.Add(ConverterLogId.XsdNotInSolution, ConverterLogLocation.NoInformation(), ex.Message);
					continue;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.XsdNotInSolution, ex, ex.Message);
			}
		}
		return xmlSchemaSet;
	}

	private void CreateSchemaAnnotation()
	{
		_schemaAnnotation = new SchemaAnnotation();
		SchemaNavigator schemaNavigator = (SchemaNavigator)((IXPathNavigable)_solution.SchemaValidation).CreateNavigator();
		_schemaAnnotation.AnnotateSchemas(schemaNavigator);
	}

	private void ValidateXmlLangOnTemplate()
	{
		XmlDocument xmlDocument = _solution.Files.InstantiateTemplateFile();
		if (!DocumentPIData.TryParse(xmlDocument, out var piData))
		{
			ULS.ShipAssertTag(1831953718u, ULSCat.msoulscat_formservices_deployment, false, "Error while attempting to parse out PI data from the template.");
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		xmlDocument.Schemas = _documentSchemas;
		Document.SetDocumentLangSetting(xmlDocument, _solution, piData);
		MemoryStream memoryStream = new MemoryStream();
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831953719u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering Xml document save. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			xmlDocument.Save(memoryStream);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953720u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving Xml document save. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
		memoryStream.Position = 0L;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationFlags &= ~XmlSchemaValidationFlags.AllowXmlAttributes;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas = _solution.SchemaValidation._documentSchemas;
		xmlReaderSettings.XmlResolver = new SchemaXmlResolver(_solution, _namespaceFileNameMap);
		xmlReaderSettings.ValidationEventHandler += delegate(object o, ValidationEventArgs vea)
		{
			XmlSchemaValidationException ex4 = vea.Exception as XmlSchemaValidationException;
			XmlReader xmlReader2 = o as XmlReader;
			if (ex4 != null && xmlReader2 != null)
			{
				string text = ExtractErrorMessageResourceId(ex4);
				if (text.Equals("Sch_UndeclaredAttribute", StringComparison.OrdinalIgnoreCase) && xmlReader2.NodeType == XmlNodeType.Attribute && xmlReader2.NamespaceURI.Equals("http://www.w3.org/XML/1998/namespace", StringComparison.OrdinalIgnoreCase) && xmlReader2.Name.Equals("xml:lang", StringComparison.OrdinalIgnoreCase))
				{
					_allowedToSetXmlLangAttribute = false;
				}
			}
		};
		try
		{
			using XmlReader xmlReader = XmlReader.Create(memoryStream, xmlReaderSettings);
			xmlReader.MoveToContent();
			while (xmlReader.Read())
			{
			}
		}
		catch (XmlException)
		{
			_allowedToSetXmlLangAttribute = false;
		}
		catch (IOException)
		{
			_allowedToSetXmlLangAttribute = false;
		}
		catch (XmlSchemaException)
		{
			_allowedToSetXmlLangAttribute = false;
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_allowedToSetXmlLangAttribute);
		writer.WriteMap(_namespaceFileNameMap);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_allowedToSetXmlLangAttribute = reader.ReadBoolean();
		reader.ReadMap(_namespaceFileNameMap);
		_documentSchemas = PopulateDocumentSchemas(isConversionTime: false);
		ULS.SendTraceTag(1831953721u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering deserialize schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		try
		{
			_documentSchemas.Compile();
		}
		finally
		{
			ULS.SendTraceTag(1831953761u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving deserialize schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		CreateSchemaAnnotation();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	private static void ExtractNamespaceUriAndFileName(string documentSchemaLocation, Solution solution, out string namespaceUri, out string fileName)
	{
		MatchCollection matchCollection = Regex.Matches(documentSchemaLocation, "\\s");
		bool flag = matchCollection.Count <= 2;
		if (flag)
		{
			foreach (Match item in matchCollection)
			{
				flag = item.Value.Length == 1 && item.Value == " ";
			}
		}
		if (flag)
		{
			string[] array = documentSchemaLocation.Split(' ');
			string urlToDecode = array[array.Length - 1];
			namespaceUri = ((array.Length == 2) ? array[0] : string.Empty);
			fileName = HttpEncodingUtility.UrlPathDecode(urlToDecode);
		}
		else
		{
			namespaceUri = null;
			fileName = null;
			solution?.ConverterLog.Add(ConverterLogId.ConverterInvalidDocumentSchemaLocation, ConverterLogLocation.NoInformation(), documentSchemaLocation);
		}
	}

	XPathNavigator IXPathNavigable.CreateNavigator()
	{
		return new SchemaNavigator(_documentSchemas, _schemaAnnotation, string.Empty, _documentElement);
	}
}
