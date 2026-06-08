using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal static class DesignPackageValidator
{
	private const string schemaName = "HtmlDesignPackageSchema.xsd";

	private static readonly string schemasPath = SPUtility.GetVersionedGenericSetupPath("Template\\XML", SPUtility.ContextCompatibilityLevel);

	private static readonly string[] validRootElements = new string[3] { "Solution", "Feature", "Elements" };

	private static readonly XmlSchemaSet schemas = GetXmlSchemaSet();

	private static XmlSchemaSet GetXmlSchemaSet()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		XmlSchemaSet schemas = new XmlSchemaSet();
		string defaultSchemaPath = Path.Combine(schemasPath, "HtmlDesignPackageSchema.xsd");
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			if (File.Exists(defaultSchemaPath))
			{
				using (Stream input = File.Open(defaultSchemaPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					XmlSchema schema = XmlSchema.Read(XmlReader.Create(input), null);
					schemas.Add(schema);
					return;
				}
			}
			throw new FileNotFoundException(string.Format(CultureInfo.CurrentCulture, "Validation schema file '{0}' not found.", new object[1] { defaultSchemaPath }));
		});
		schemas.Compile();
		return schemas;
	}

	internal static void ValidateSolution(Stream solutionFile)
	{
		CommonUtilities.ConfirmNotNull(solutionFile, "solutionFile");
		ULS.SendTraceTag(1406662u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Validating Solution Begin");
		using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
		{
			IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(solutionFile);
			ULS.SendTraceTag(1406663u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Got files from wsp.");
			foreach (CabinetFileInfo item in fileInfo)
			{
				if (!item.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string text = Path.Combine(item.Path, item.Name);
				using Stream stream = cabinetExtractor.Extract(solutionFile, text);
				ULS.SendTraceTag(1406665u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Extracted xml file");
				if (stream == null)
				{
					continue;
				}
				try
				{
					XDocument xDocument = XDocument.Load(stream);
					XElement root = xDocument.Root;
					if (root != null && root.Name.Namespace.Equals(DesignPackageUtilities.SharePointXNamespace))
					{
						ValidateXml(xDocument);
					}
				}
				catch (XmlException innerException)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Package validation failed. File: {0}", new object[1] { text });
					ULS.SendTraceTag(1406666u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, text2);
					throw new InvalidOperationException(text2, innerException);
				}
			}
		}
		ULS.SendTraceTag(1406667u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Validating Solution End");
	}

	private static void ValidateXml(XDocument xmlDoc)
	{
		CommonUtilities.ConfirmNotNull(xmlDoc, "xmlDoc");
		ULS.SendTraceTag(1406668u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Validating Xml Begin");
		if (xmlDoc.Root == null)
		{
			string text = "Xml Validation failed - No root";
			ULS.SendTraceTag(1406669u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, text);
			throw new XmlException(text);
		}
		bool flag = false;
		string localName = xmlDoc.Root.Name.LocalName;
		string[] array = validRootElements;
		foreach (string text2 in array)
		{
			if (text2.Equals(localName, StringComparison.Ordinal))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		if (schemas == null)
		{
			ULS.SendTraceTag(2142814u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Xml Validation aborted - Schema files not found or invalid.");
			return;
		}
		XmlSchemaObject xmlSchemaObject = schemas.GlobalElements[new XmlQualifiedName(xmlDoc.Root.Name.LocalName, xmlDoc.Root.Name.NamespaceName)];
		if (xmlSchemaObject == null || !flag)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Xml Validation failed - Root {0} not valid.", new object[1] { xmlDoc.Root });
			ULS.SendTraceTag(1406670u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, text3);
			throw new XmlException(text3);
		}
		xmlDoc.Root.Validate(xmlSchemaObject, schemas, delegate(object sender, ValidationEventArgs e)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Xml Validation failed. Exception: {0}", new object[1] { e.Exception });
			ULS.SendTraceTag(1406671u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, output);
			throw new XmlException("Xml Validation failed", e.Exception);
		});
		ULS.SendTraceTag(1406672u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Validating Xml End");
	}
}
