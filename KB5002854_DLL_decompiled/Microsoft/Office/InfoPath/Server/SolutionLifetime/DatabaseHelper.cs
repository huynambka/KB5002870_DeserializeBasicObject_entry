using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DatabaseHelper
{
	internal static bool ContainsUnicodeChar(string value)
	{
		foreach (char c in value)
		{
			if (c >= 'Ā')
			{
				return true;
			}
		}
		return false;
	}

	internal static SchemaNavigator FindRootElement(SchemaNavigator schema, string namespaceUri)
	{
		ULS.SendTraceTag(1831952755u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering schema navigator find root element.");
		try
		{
			return FindRootElementRecursive(schema, namespaceUri, new StringDictionary());
		}
		finally
		{
			ULS.SendTraceTag(1831952756u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Leaving schema navigator find root element.");
		}
	}

	private static SchemaNavigator FindRootElementRecursive(SchemaNavigator schema, string namespaceUri, StringDictionary visitedElements)
	{
		string key = schema.QualifiedName.ToString();
		if (visitedElements.ContainsKey(key))
		{
			return null;
		}
		visitedElements.Add(key, null);
		if (schema.NamespaceURI == namespaceUri)
		{
			return schema;
		}
		SchemaNavigator schemaNavigator = schema.Clone() as SchemaNavigator;
		if (schemaNavigator.MoveToFirstChild())
		{
			do
			{
				SchemaNavigator schemaNavigator2 = FindRootElementRecursive(schemaNavigator, namespaceUri, visitedElements);
				if (schemaNavigator2 != null)
				{
					return schemaNavigator2;
				}
			}
			while (schemaNavigator.MoveToNext());
		}
		return null;
	}

	internal static void GetSchemaXml(string namespaceUri, Solution solution, string dataObjectName, out XPathNavigator originalSchema, out XmlNamespaceManager namespaceManager)
	{
		GetSchemaXml(namespaceUri, solution, dataObjectName, out var _, out originalSchema, out namespaceManager);
	}

	internal static void GetSchemaXml(string namespaceUri, Solution solution, string dataObjectName, out SchemaNavigator schema, out XPathNavigator originalSchema, out XmlNamespaceManager namespaceManager)
	{
		schema = null;
		originalSchema = null;
		namespaceManager = null;
		namespaceManager = new XmlNamespaceManager(new NameTable());
		namespaceManager.AddNamespace("xsd", "http://www.w3.org/2001/XMLSchema");
		namespaceManager.AddNamespace("d", namespaceUri);
		if (!string.IsNullOrEmpty(dataObjectName))
		{
			foreach (SolutionFile value in solution.Files.Values)
			{
				if (value.FindStringProperty("namespace") == namespaceUri && value.FindStringProperty("dataObject") == dataObjectName)
				{
					SafeXmlDocument safeXmlDocument;
					using (Stream inStream = value.ReadFile())
					{
						safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
						safeXmlDocument.SafeLoad(inStream);
					}
					originalSchema = safeXmlDocument.CreateNavigator().SelectSingleNode("/xsd:schema", namespaceManager);
					XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
					xmlSchemaSet.XmlResolver = null;
					using (Stream input = value.ReadFile())
					{
						XmlReader schemaDocument = XmlReader.Create(input, SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput));
						xmlSchemaSet.Add(namespaceUri, schemaDocument);
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831952757u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering get schema xml compile. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
					}
					try
					{
						xmlSchemaSet.Compile();
					}
					finally
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1831952758u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving get schema xml compile. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
						}
					}
					schema = new SchemaNavigator(xmlSchemaSet, null, null, null);
					break;
				}
			}
			return;
		}
		if (string.IsNullOrEmpty(namespaceUri))
		{
			return;
		}
		string text = solution.SchemaValidation.NamespaceFileNameMap[namespaceUri];
		if (!string.IsNullOrEmpty(text))
		{
			SolutionFile solutionFile = solution.Files[text];
			SafeXmlDocument safeXmlDocument2;
			using (Stream inStream2 = solutionFile.ReadFile())
			{
				safeXmlDocument2 = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument2.SafeLoad(inStream2);
			}
			originalSchema = safeXmlDocument2.CreateNavigator().SelectSingleNode("/xsd:schema", namespaceManager);
			schema = FindRootElement((SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator(), namespaceUri);
		}
	}

	private static bool IsAttributeOfTypeBoolean(SchemaNavigator schemaNav)
	{
		XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)schemaNav.SchemaObject;
		if (xmlSchemaAttribute.AttributeSchemaType.Content is XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction && xmlSchemaSimpleTypeRestriction.Facets.Count == 3)
		{
			StringCollection stringCollection = new StringCollection();
			foreach (XmlSchemaObject facet in xmlSchemaSimpleTypeRestriction.Facets)
			{
				if (facet is XmlSchemaEnumerationFacet xmlSchemaEnumerationFacet)
				{
					string text = xmlSchemaEnumerationFacet.Value.ToUpperInvariant();
					if (!stringCollection.Contains(text) && (string.Compare(text, "TRUE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "FALSE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, string.Empty, StringComparison.OrdinalIgnoreCase) == 0))
					{
						stringCollection.Add(text);
						continue;
					}
					break;
				}
				break;
			}
			return stringCollection.Count == 3;
		}
		return false;
	}

	internal static XmlTypeCode FindAttributeDataType(SchemaNavigator schemaElement, XPathNavigator attributeToFind)
	{
		SchemaNavigator schemaNavigator = schemaElement.Clone() as SchemaNavigator;
		if (schemaNavigator.MoveToFirstAttribute())
		{
			do
			{
				if (!(schemaNavigator.LocalName == attributeToFind.LocalName) || !(schemaNavigator.NamespaceURI == attributeToFind.NamespaceURI))
				{
					continue;
				}
				XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)schemaNavigator.SchemaType;
				if (xmlSchemaSimpleType.Datatype.TypeCode == XmlTypeCode.String && IsAttributeOfTypeBoolean(schemaNavigator))
				{
					return XmlTypeCode.Boolean;
				}
				switch (xmlSchemaSimpleType.Datatype.Variety)
				{
				case XmlSchemaDatatypeVariety.Atomic:
					return xmlSchemaSimpleType.Datatype.TypeCode;
				case XmlSchemaDatatypeVariety.List:
					return XmlTypeCode.None;
				case XmlSchemaDatatypeVariety.Union:
				{
					XmlSchemaSimpleTypeUnion xmlSchemaSimpleTypeUnion = xmlSchemaSimpleType.Content as XmlSchemaSimpleTypeUnion;
					XmlSchemaSimpleType[] baseMemberTypes = xmlSchemaSimpleTypeUnion.BaseMemberTypes;
					foreach (XmlSchemaSimpleType xmlSchemaSimpleType2 in baseMemberTypes)
					{
						if (xmlSchemaSimpleType2.TypeCode != XmlTypeCode.String)
						{
							return xmlSchemaSimpleType2.TypeCode;
						}
					}
					return XmlTypeCode.None;
				}
				}
			}
			while (schemaNavigator.MoveToNextAttribute());
		}
		schemaNavigator.MoveTo(schemaElement);
		if (schemaNavigator.MoveToFirstChild())
		{
			do
			{
				XmlTypeCode xmlTypeCode = FindAttributeDataType(schemaNavigator, attributeToFind);
				if (xmlTypeCode != XmlTypeCode.None)
				{
					return xmlTypeCode;
				}
			}
			while (schemaNavigator.MoveToNext());
		}
		return XmlTypeCode.None;
	}

	internal static XPathNavigator[] TransferFromNodeIteratorToArray(XPathNodeIterator nodeIterator)
	{
		XPathNavigator[] array = new XPathNavigator[nodeIterator.Count];
		int num = 0;
		foreach (XPathNavigator item in nodeIterator)
		{
			array[num] = item.Clone();
			num++;
		}
		return array;
	}

	internal static bool CharEqualIgnoreCase(char from, char match)
	{
		return char.ToUpperInvariant(from) == char.ToUpperInvariant(match);
	}

	internal static SchemaNavigator FindSchemaElement(SchemaNavigator schemaElement, string localName, string namespaceUri)
	{
		SchemaNavigator schemaNavigator = schemaElement.Clone() as SchemaNavigator;
		if (schemaNavigator.LocalName == localName && schemaNavigator.NamespaceURI == namespaceUri)
		{
			return schemaNavigator;
		}
		if (schemaNavigator.MoveToFirstChild())
		{
			do
			{
				SchemaNavigator schemaNavigator2 = FindSchemaElement(schemaNavigator, localName, namespaceUri);
				if (schemaNavigator2 != null)
				{
					return schemaNavigator2;
				}
			}
			while (schemaNavigator.MoveToNext());
		}
		return null;
	}

	internal static void CheckErrorBoard(Document document, DataAdapter adapter, XPathNavigator subtreeToCheck)
	{
		CheckErrorBoard(document, adapter, subtreeToCheck, schemaErrorOnly: false);
	}

	internal static void CheckErrorBoard(Document document, DataAdapter adapter, XPathNavigator subtreeToCheck, bool schemaErrorOnly)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		bool flag = adapter.Kind == DataAdapterKind.Query;
		foreach (FormError item in (FormErrorCollection)document.ErrorBoard)
		{
			FormError val = item;
			if ((subtreeToCheck == null || subtreeToCheck.IsDescendant(val.Site)) && ((int)val.FormErrorType == 1 || !schemaErrorOnly))
			{
				string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitErrorsDetails, InfoPathResourceManager.Conversion.ConvertToManaged), new object[2]
				{
					val.Site.Name,
					val.Message
				});
				string message = InfoPathResourceManager.GetString(flag ? InfoPathResourceManager.Ids.DataAdapterQueryValidationErrors : (IsMobileRendering() ? InfoPathResourceManager.Ids.DataAdapterSubmitErrorsInDocMobile : InfoPathResourceManager.Ids.DataAdapterSubmitErrorsInDoc)) + "\n\n" + text;
				DataAdapterException ex = new DataAdapterException(adapter, DataAdapterExceptionType.UserReadable, null, message);
				if (!flag)
				{
					ex.Cause = DataAdapterExceptionCause.ValidationErrorsExist;
				}
				else
				{
					ex.Cause = DataAdapterExceptionCause.QueryValidationErrorsExist;
				}
				throw ex;
			}
		}
	}

	internal static int GetAdminOMTimeout()
	{
		return FormsServiceHelper.DefaultDataConnectionTimeout;
	}

	internal static int GetAdminOMMaxTimeout()
	{
		return FormsServiceHelper.MaxDataConnectionTimeout;
	}

	internal static bool SPSiteExists(Uri siteUri)
	{
		if (SPSite.Exists(siteUri))
		{
			return true;
		}
		try
		{
			SPWeb val = SiteAndWebCache.Fetch().EnsureWeb(siteUri.ToString());
			return val != null && val.Exists;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (PathTooLongException)
		{
			return false;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1831952760u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "SPSiteExists failure: {0}", ex3.Message);
			if (UserMessages.IsFatalException(ex3))
			{
				throw;
			}
			return false;
		}
	}

	private static bool IsMobileRendering()
	{
		if (HttpContext.Current == null || PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return false;
		}
		return IsMobileRenderingHelper();
	}

	private static bool IsMobileRenderingHelper()
	{
		return MobileFormServerPage.IsMobileRendering(HttpContext.Current);
	}
}
