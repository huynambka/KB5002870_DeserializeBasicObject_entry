using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionXsfValidator : ISolutionComponent, IBinarySerializable
{
	private delegate void LogError(string xPtah, XPathNavigator node, ConverterLogId converterLogId);

	private class CachedXmlSchemaSet
	{
		private XmlSchemaSet _schemaSet;

		internal XmlSchemaSet SchemaSet => _schemaSet;

		internal CachedXmlSchemaSet(XmlSchemaSet schemaSet)
		{
			_schemaSet = schemaSet;
		}
	}

	private const string Xsf2Namespace = "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions";

	private const string Xsf3Namespace = "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions";

	private const string XsfSchemaResource = "ServerXsfSchema.xsd";

	private const string Xsf2SchemaResource = "ServerXsf2.xsd";

	private const string Xsf3SchemaResource = "ServerXsf3.xsd";

	private const string ResourceStreamName = "Microsoft.Office.InfoPath.Server.resources";

	private const string CacheEntryId = "Microsoft.Office.InfoPath.Server.SolutionLifetime.ServerXsfSchema";

	private static string[] UnsupportedFeatureXPaths = new string[7] { "xsf:xDocumentClass/xsf:hwsWorkflow", "xsf:xDocumentClass/xsf:roles", "xsf:xDocumentClass/xsf:scripts", "xsf:xDocumentClass/xsf:save", "xsf:xDocumentClass/xsf:importParameters[@useScriptHandler=\"yes\"]", "xsf:xDocumentClass/xsf:dataAdapters/xsf:hwsAdapter", "xsf:xDocumentClass[./xsf:query/xsf:bdcAdapter and (./xsf:dataAdapters/* or ./xsf:dataObjects/xsf:dataObject/xsf:query/*[not(self::xsf:xmlFileAdapter)] or ./xsf:dataObjects/xsf:dataObject/xsf:query/xsf:xmlFileAdapter[not(starts-with(@fileUrl, 'x-soln:///'))])]" };

	private static ConverterLogId[] UnsupportedFeatureErrors = new ConverterLogId[7]
	{
		ConverterLogId.ConverterXsfUnsupportedFeatureHwsWorkflow,
		ConverterLogId.ConverterXsfUnsupportedFeatureRoles,
		ConverterLogId.ConverterXsfUnsupportedFeatureScripts,
		ConverterLogId.ConverterXsfUnsupportedFeatureSaveEvent,
		ConverterLogId.ConverterXsfUnsupportedMerge,
		ConverterLogId.ConverterXsfUnsupportedFeatureHwsAdapter,
		ConverterLogId.ConverterXsfUnsupportedFeatureBdcAdditionalAdapters
	};

	private static string[] IgnoredFeatureXPaths = new string[5] { "xsf:xDocumentClass/xsf:taskpane", "xsf:xDocumentClass/xsf:externalViews", "xsf:xDocumentClass/xsf:views/xsf:view/xsf:printSettings/xsf:header", "xsf:xDocumentClass/xsf:views/xsf:view/xsf:printSettings/xsf:footer", "xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:mergedPrintView" };

	private static ConverterLogId[] IgnoredFeatureWarnings = new ConverterLogId[5]
	{
		ConverterLogId.ConverterXsfUnsupportedFeatureTaskPane,
		ConverterLogId.ConverterXsfUnsupportedExternalViews,
		ConverterLogId.ConverterXsfUnsupportedPrintHeader,
		ConverterLogId.ConverterXsfUnsupportedPrintFooter,
		ConverterLogId.ConverterXsfUnsupportedMergedPrintView
	};

	private static string[] O12UnsupportedControlXPaths = new string[2] { "xsf:editing/xsf:xmlToEdit/xsf:editWith[@component=\"xImage\"]", "xsf:editing/xsf:xmlToEdit/xsf:editWith[@component=\"xReplace\"]" };

	private static ConverterLogId[] O12UnsupportedControlErrors = new ConverterLogId[2]
	{
		ConverterLogId.ConverterControlUnknownControlImage,
		ConverterLogId.ConverterControlUnknownControlReplace
	};

	private static string[] O14UnsupportedControlXPaths = new string[1] { "xsf:editing/xsf:xmlToEdit/xsf:editWith[@component=\"xImage\"]" };

	private static ConverterLogId[] O14UnsupportedControlErrors = new ConverterLogId[1] { ConverterLogId.ConverterControlUnknownControlImage };

	private Solution _solution;

	private static object _lock = new object();

	internal SolutionXsfValidator(Solution solution)
	{
		_solution = solution;
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		ValidateSolution(_solution, documentClassNode, solutionNamespaceManager, context);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal static bool ValidateSolution(Solution solution, XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.Clone();
		xPathNavigator.MoveToRoot();
		bool fatalErrorLogged = false;
		bool flag = false;
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/@runtimeCompatibility", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			string[] array = xPathNavigator2.Value.Split(' ');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == "server")
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				if (xPathNavigator.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server", solutionNamespaceManager) == null)
				{
					flag = false;
				}
				else if (context.Mode != ConversionContext.ConversionMode.Verification && xPathNavigator.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:solutionPropertiesExtension/*[@browserEnable='no']", solutionNamespaceManager) != null)
				{
					ULS.SendTraceTag(1831954535u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Solution was marked as browser compatible but published without browser enabling");
					flag = false;
				}
			}
		}
		if (!flag)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterXsfUnsupportedRuntimeCompatibility, ConverterLogLocation.Manifest(xPathNavigator2));
			fatalErrorLogged = true;
		}
		string value = null;
		XPathNavigator xPathNavigator3 = xPathNavigator.SelectSingleNode("/xsf:xDocumentClass/@publishUrl", solutionNamespaceManager);
		if (xPathNavigator3 != null)
		{
			value = xPathNavigator3.Value;
		}
		if (!string.IsNullOrEmpty(value))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterXsfUnsupportedPublishUrl, ConverterLogLocation.Manifest(xPathNavigator3));
			fatalErrorLogged = true;
		}
		ProcessCheckList(IgnoredFeatureXPaths, IgnoredFeatureWarnings, delegate(string xPath, XPathNavigator node, ConverterLogId message)
		{
			solution.ConverterLog.Add(message, ConverterLogLocation.Manifest(node));
		}, solutionNamespaceManager, xPathNavigator);
		ProcessCheckList(UnsupportedFeatureXPaths, UnsupportedFeatureErrors, delegate(string xPath, XPathNavigator node, ConverterLogId message)
		{
			solution.ConverterLog.Add(message, ConverterLogLocation.Manifest(node));
			fatalErrorLogged = true;
		}, solutionNamespaceManager, xPathNavigator);
		foreach (string item in Views.SelectNonClientOnlyViews(xPathNavigator, solutionNamespaceManager))
		{
			if (item.Contains("\""))
			{
				continue;
			}
			XPathNavigator xPathNavigator4 = xPathNavigator.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "xsf:xDocumentClass/xsf:views/xsf:view[@name=\"{0}\"]", new object[1] { item }), solutionNamespaceManager);
			if (solution.Information.MinimalClientToOpen < ClientVersion.InfoPath14)
			{
				ProcessCheckList(O12UnsupportedControlXPaths, O12UnsupportedControlErrors, delegate(string xPath, XPathNavigator node, ConverterLogId converterLogId)
				{
					solution.ConverterLog.Add(converterLogId, ConverterLogLocation.Manifest(node));
					fatalErrorLogged = true;
				}, solutionNamespaceManager, xPathNavigator4);
			}
			XPathNodeIterator xPathNodeIterator = xPathNavigator4.Select("xsf:editing/xsf:xmlToEdit/xsf:editWith[@type='rich']", solutionNamespaceManager);
			foreach (XPathNavigator item2 in xPathNodeIterator)
			{
				if (!item2.MoveToParent())
				{
					continue;
				}
				bool validRichText = false;
				string attribute = item2.GetAttribute("name", "");
				string xpath = string.Format(CultureInfo.InvariantCulture, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension[@ref={0}]/xsf2:xmlToEditExtension[@ref={1}]", new object[2]
				{
					XPathPrintVisitor.EscapeQuotesForXPath(item),
					XPathPrintVisitor.EscapeQuotesForXPath(attribute)
				});
				XPathNavigator richTextExtensionNode = xPathNavigator.SelectSingleNode(xpath, solutionNamespaceManager);
				if (richTextExtensionNode != null)
				{
					RichTextXsfNodeValidationHelper(solutionNamespaceManager, xPathNavigator, item, ref validRichText, attribute, ref richTextExtensionNode);
				}
				else
				{
					string xpath2 = string.Format(CultureInfo.InvariantCulture, "//xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension[@ref={0}]", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(item) });
					XPathNavigator xPathNavigator6 = xPathNavigator.SelectSingleNode(xpath2, solutionNamespaceManager);
					if (xPathNavigator6 != null && xPathNavigator6.MoveToAttribute("clientOnly", ""))
					{
						validRichText = xPathNavigator6.Value == "yes";
					}
				}
				if (!validRichText)
				{
					solution.ConverterLog.Add(ConverterLogId.RichTextInvalidState, ConverterLogLocation.Manifest(item2));
				}
			}
		}
		if (fatalErrorLogged)
		{
			solution.ConverterLog.ThrowConverterException();
		}
		return SchemaValidateSolutionRootNode(solution, xPathNavigator);
	}

	private static void RichTextXsfNodeValidationHelper(XmlNamespaceManager solutionNamespaceManager, XPathNavigator manifest, string viewName, ref bool validRichText, string xmlToEditName, ref XPathNavigator richTextExtensionNode)
	{
		string attribute = richTextExtensionNode.GetAttribute("excludeEmbeddedImages", "");
		string attribute2 = richTextExtensionNode.GetAttribute("allowLinkedImages", "");
		validRichText = attribute == "yes" && attribute2 == "yes";
		if (!validRichText)
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:viewsExtension/xsf3:viewExtension[@ref={0}]/xsf3:xmlToEditExtension[@ref={1}]", new object[2]
			{
				XPathPrintVisitor.EscapeQuotesForXPath(viewName),
				XPathPrintVisitor.EscapeQuotesForXPath(xmlToEditName)
			});
			richTextExtensionNode = manifest.SelectSingleNode(xpath, solutionNamespaceManager);
			if (richTextExtensionNode != null)
			{
				string attribute3 = richTextExtensionNode.GetAttribute("excludeHyperlinks", "");
				string attribute4 = richTextExtensionNode.GetAttribute("excludeTables", "");
				validRichText = attribute == "yes" && attribute3 == "yes" && attribute4 == "yes";
			}
		}
	}

	internal static bool IsXsfDocument(XmlDocument document)
	{
		XmlSchemaSet schemaSet = GetSchemaSet();
		if (schemaSet == null)
		{
			return false;
		}
		if (!schemaSet.Contains(document.DocumentElement.NamespaceURI))
		{
			return false;
		}
		XPathNavigator xPathNavigator = document.CreateNavigator();
		xPathNavigator = xPathNavigator.SelectSingleNode("/xsf:xDocumentClass", XPathNamespaceManager.GetBuiltInManifestNamespaceManager());
		return xPathNavigator != null;
	}

	private static bool SchemaValidateSolutionRootNode(Solution solution, XPathNavigator manifest)
	{
		XmlSchemaSet schemaSet = GetSchemaSet();
		bool result = false;
		if (schemaSet != null)
		{
			SolutionXsfValidator solutionXsfValidator = new SolutionXsfValidator(solution);
			result = manifest.CheckValidity(schemaSet, solutionXsfValidator.ValidationCallback);
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.ServerGenericError, null);
		}
		return result;
	}

	private static void ProcessCheckList(string[] xPaths, ConverterLogId[] messages, LogError logError, XmlNamespaceManager solutionNamespaceManager, XPathNavigator contextNode)
	{
		for (int i = 0; i < xPaths.Length; i++)
		{
			string text = xPaths[i];
			XPathNodeIterator xPathNodeIterator = contextNode.Select(text, solutionNamespaceManager);
			if (xPathNodeIterator != null && xPathNodeIterator.MoveNext())
			{
				logError(text, xPathNodeIterator.Current, messages[i]);
			}
		}
	}

	private void ValidationCallback(object sender, ValidationEventArgs e)
	{
		if (_solution != null)
		{
			_solution.ConverterLog.Add(ConverterLogId.ConverterXsfSchemaValidationFailure, ConverterLogLocation.Create("manifest.xsf", new XmlSchemaExceptionLineInfo(e.Exception)), e.Message);
			return;
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterXsfSchemaValidationFailure, e.Message);
	}

	private static XmlSchemaSet GetSchemaSet()
	{
		CachedXmlSchemaSet cachedXmlSchemaSet = null;
		XmlSchemaSet schemaSet = null;
		if (CacheManager.GetItem("Microsoft.Office.InfoPath.Server.SolutionLifetime.ServerXsfSchema") is CachedXmlSchemaSet cachedXmlSchemaSet2)
		{
			schemaSet = cachedXmlSchemaSet2.SchemaSet;
		}
		if (schemaSet == null)
		{
			ULS.SendTraceTag(1831954538u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[SolutionXsfValidator] Taking lock for GetSchemaSet()");
			ULS.SendWatsonOnExceptionTag(1831954539u, ULSCat.msoulscat_formservices_deployment, "System.XML failure compiling XSF SchemaSet", fRethrowException: true, delegate
			{
				schemaSet = GetSchemaSetFromResources();
				lock (_lock)
				{
					CacheManager.Add("Microsoft.Office.InfoPath.Server.SolutionLifetime.ServerXsfSchema", new CachedXmlSchemaSet(schemaSet));
				}
			}, null, delegate
			{
				ULS.SendTraceTag(1831954540u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[SolutionXsfValidator] Releasing lock for GetSchemaSet()");
			});
		}
		return schemaSet;
	}

	private static XmlSchemaSet GetSchemaSetFromResources()
	{
		XmlSchemaSet xmlSchemaSet = null;
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Microsoft.Office.InfoPath.Server.resources");
		if (manifestResourceStream != null)
		{
			XmlReader xmlReader = null;
			XmlReader xmlReader2 = null;
			XmlReader xmlReader3 = null;
			try
			{
				ResourceReader resourceReader = new ResourceReader(manifestResourceStream);
				IDictionaryEnumerator enumerator = resourceReader.GetEnumerator();
				while (enumerator.MoveNext())
				{
					XmlReaderSettings settings = SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput);
					if (enumerator.Key.ToString() == "ServerXsfSchema.xsd")
					{
						xmlReader = XmlReader.Create(new MemoryStream(enumerator.Value as byte[]), settings);
						if (xmlReader3 != null && xmlReader2 != null && xmlReader != null)
						{
							break;
						}
					}
					else if (enumerator.Key.ToString() == "ServerXsf2.xsd")
					{
						xmlReader2 = XmlReader.Create(new MemoryStream(enumerator.Value as byte[]), settings);
						if (xmlReader3 != null && xmlReader2 != null && xmlReader != null)
						{
							break;
						}
					}
					else if (enumerator.Key.ToString() == "ServerXsf3.xsd")
					{
						xmlReader3 = XmlReader.Create(new MemoryStream(enumerator.Value as byte[]), settings);
						if (xmlReader3 != null && xmlReader2 != null && xmlReader != null)
						{
							break;
						}
					}
				}
				if (xmlReader != null)
				{
					xmlSchemaSet = new XmlSchemaSet();
					xmlSchemaSet.XmlResolver = null;
					xmlSchemaSet.Add("http://schemas.microsoft.com/office/infopath/2003/solutionDefinition", xmlReader);
					if (xmlReader2 == null)
					{
						ULS.SendTraceTag(1831954541u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Failed to get ServerXsf2.xsd from assembly resources - XSF cannot be validated, deployment will fail");
						ULS.ShipAssertTag(1831954542u, ULSCat.msoulscat_formservices_runtime, xmlReader2 != null, "XSF Extensions Schema was not found in resources - XSF cannot be validated, deployment will fail");
						return null;
					}
					xmlSchemaSet.Add("http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions", xmlReader2);
					if (xmlReader3 == null)
					{
						ULS.SendTraceTag(1831954543u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Failed to get ServerXsf2.xsd from assembly resources - XSF cannot be validated, deployment will fail");
						ULS.ShipAssertTag(1831954544u, ULSCat.msoulscat_formservices_runtime, xmlReader2 != null, "XSF Extensions Schema was not found in resources - XSF cannot be validated, deployment will fail");
						return null;
					}
					xmlSchemaSet.Add("http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions", xmlReader3);
					xmlSchemaSet.Compile();
				}
			}
			finally
			{
				xmlReader?.Close();
				xmlReader2?.Close();
				xmlReader3?.Close();
			}
		}
		if (xmlSchemaSet == null)
		{
			ULS.SendTraceTag(1831954545u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Failed to get ServerXsfSchema.xsd from assembly resources - XSF cannot be validated, deployment will fail");
			ULS.ShipAssertTag(1831954546u, ULSCat.msoulscat_formservices_deployment, xmlSchemaSet != null, "Failed to get the XSF schema from the assembly resources - XSF cannot be validated, deployment will fail");
		}
		return xmlSchemaSet;
	}
}
