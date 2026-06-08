using System;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal static class XmlUtilities
{
	internal static XmlReader CreateXmlReader(string markup, XmlSchemaSet schemaSet, bool validate)
	{
		if (string.IsNullOrEmpty(markup))
		{
			return null;
		}
		StringReader input = new StringReader(markup);
		XmlReaderSettings settings = CreateXmlReaderSettings(schemaSet, validate);
		return XmlReader.Create(input, settings);
	}

	internal static XmlReader CreateXmlReader(Stream stream)
	{
		XmlReaderSettings settings = CreateXmlReaderSettings(null, validate: false);
		return XmlReader.Create(stream, settings);
	}

	internal static XmlSchemaSet CreateSchemaSet(string[] schemaResourceNames)
	{
		return CreateSchemaSet(schemaResourceNames, Assembly.GetExecutingAssembly());
	}

	internal static XmlSchemaSet CreateSchemaSet(string[] schemaResourceNames, Assembly containingAssembly)
	{
		try
		{
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			foreach (string name in schemaResourceNames)
			{
				Stream manifestResourceStream = containingAssembly.GetManifestResourceStream(name);
				using XmlReader reader = XmlReader.Create(manifestResourceStream);
				xmlSchemaSet.Add(XmlSchema.Read(reader, ValidationCallBack));
			}
			xmlSchemaSet.Compile();
			return xmlSchemaSet;
		}
		catch (Exception ex)
		{
			ULS.ShipAssertTag(5277130u, ULSCat.msoulscat_ACCSRV14_Publish, false, "Axl.CreateAxlSchema: Failed to load the AXL schema from the assembly, exception {0}.", ex.Message);
		}
		return null;
	}

	private static void ValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		ULS.SendTraceTag(5277131u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "XmlUtilities.ValidationCallBack: Failed XSD validation {{{0}}}. Line: {1}, Position: {2}", exception, exception.LineNumber, exception.LinePosition);
		throw exception;
	}

	private static XmlReaderSettings CreateXmlReaderSettings(XmlSchemaSet schemaSet, bool validate)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		if (validate)
		{
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
			xmlReaderSettings.Schemas.Add(schemaSet);
			xmlReaderSettings.ValidationEventHandler += ValidationCallBack;
		}
		else
		{
			xmlReaderSettings.ValidationType = ValidationType.None;
		}
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.MaxCharactersFromEntities = 1L;
		return xmlReaderSettings;
	}
}
