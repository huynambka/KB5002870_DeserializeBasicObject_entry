using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging.Validators;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPAppPart
{
	protected PackagePart basePart;

	private PackagePart configPart;

	private Uri pathUri;

	private bool isExternal;

	private ValidationErrorContext errorContext;

	private byte[] partFingerprint;

	private XElement configSettings;

	protected string extractedBasePartFilePath;

	protected bool isExtracted;

	private List<Tuple<Uri, string>> incomingDependencies = new List<Tuple<Uri, string>>(4);

	private static IEnumerable<IAppPartValidator> GenericAppPartValidators = new IAppPartValidator[1]
	{
		new SPGenericAppPartValidator()
	};

	internal Guid AppPartId { get; private set; }

	internal SPAppDeploymentGroup DeploymentGroup { get; set; }

	internal SPAppPackage AppPackage { get; set; }

	internal ValidationErrorContext ErrorContext => errorContext;

	internal XElement ConfigSettings => configSettings;

	internal PackagePart BasePart => basePart;

	internal bool HasValidationErrors
	{
		get
		{
			if (ErrorContext == null)
			{
				return false;
			}
			if (ErrorContext.ErrorMessageCount > 0)
			{
				return true;
			}
			return false;
		}
	}

	internal IEnumerable<Tuple<Uri, string>> IncomingDependencies => incomingDependencies;

	internal bool IsExternal => isExternal;

	internal bool IsExtracted => isExtracted;

	internal abstract string ManifestRelationshipType { get; }

	internal Uri PathUri => pathUri;

	protected abstract IEnumerable<IAppPartValidator> Validators { get; }

	internal SPAppPart(PackagePart part)
	{
		if (part == null)
		{
			throw new ArgumentNullException("part");
		}
		basePart = part;
		pathUri = part.Uri;
		isExternal = false;
		isExtracted = false;
		extractedBasePartFilePath = null;
		ParseConfiguration();
		PopulateDependencies(part);
	}

	internal byte[] GetPartFingerprint()
	{
		if (partFingerprint == null)
		{
			partFingerprint = CalculatePartFingerprint();
		}
		return (byte[])partFingerprint.Clone();
	}

	protected virtual byte[] CalculatePartFingerprint()
	{
		return ComputeHash(basePart);
	}

	protected static byte[] ComputeHash(PackagePart part)
	{
		using HashAlgorithm hashAlgorithm = new SHA512Managed();
		return hashAlgorithm.ComputeHash(part.GetStream());
	}

	internal virtual void Extract(string baseExtractDir)
	{
		if (string.IsNullOrEmpty(baseExtractDir))
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "baseExtractDir"));
		}
		if (!IsExtracted)
		{
			Extract(basePart, baseExtractDir);
		}
	}

	internal Stream GetStream()
	{
		return basePart.GetStream();
	}

	internal void Validate()
	{
		bool flag = true;
		foreach (IAppPartValidator genericAppPartValidator in GenericAppPartValidators)
		{
			string[] validationErrors = null;
			flag &= genericAppPartValidator.IsValid(this, out validationErrors);
			if (!flag && validationErrors != null)
			{
				AddMessagesToErrorContext(validationErrors);
			}
		}
		foreach (IAppPartValidator validator in Validators)
		{
			string[] validationErrors2 = null;
			flag &= validator.IsValid(this, out validationErrors2);
			if (!flag && validationErrors2 != null)
			{
				AddMessagesToErrorContext(validationErrors2);
			}
		}
		if (HasValidationErrors)
		{
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed", configPart.Uri), null, ErrorContext);
		}
	}

	private void Extract(PackagePart part, string extractDir)
	{
		extractedBasePartFilePath = SPPackageUtility.ExtractPart(part, extractDir);
		isExtracted = true;
	}

	private void ParseConfiguration()
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			configPart = SPPackageUtility.GetTargetPartOfRelationship(basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration", throwIfNotExists: true);
			ULS.SendTraceTag(787400u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Parsing app part config file '{0}'.", configPart.Uri);
			XmlReaderSettings settings = CreateXmlReaderSettings(SPUtility.GetVersionedGenericSetupPath("template\\xml\\apppartconfig.xsd", 15));
			using XmlReader reader = XmlReader.Create(configPart.GetStream(), settings);
			XDocument xDocument = LoadConfigXml(reader);
			if (HasValidationErrors)
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigValidationErrors", configPart.Uri), null, ErrorContext);
			}
			XElement xElement = xDocument.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}AppPartConfig");
			XElement xElement2 = xElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}Id");
			string value = xElement2.Value;
			Guid result = Guid.Empty;
			Guid.TryParse(value, out result);
			AppPartId = result;
			configSettings = xElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration}Settings");
		});
	}

	private XDocument LoadConfigXml(XmlReader reader)
	{
		XDocument xDocument = null;
		try
		{
			xDocument = XDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(787406u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: XMLException was thrown during App Part config validation: {0}", ex.ToString());
			AddMessageToErrorContext(ex.Message);
		}
		if (xDocument != null)
		{
			if (!string.Equals(xDocument.Root.Name.NamespaceName, "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(787407u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The Part configuration file '{0}' does not contain the proper namespace. Expected: '{1}'. Actual: '{2}'.", PathUri, "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", xDocument.Root.Name.NamespaceName);
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigWrongNamespace", PathUri, "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", xDocument.Root.Name.NamespaceName);
				AddMessageToErrorContext(message);
			}
			if (!string.Equals(xDocument.Root.Name.LocalName, "AppPartConfig", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(787408u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The Part configuration file '{0}' does not contain the proper root node name. Expected: '{1}'. Actual: '{2}'.", PathUri, "AppPartConfig", xDocument.Root.Name.LocalName);
				string message2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigWrongRootNodeName", PathUri, "AppPartConfig", xDocument.Root.Name.LocalName);
				AddMessageToErrorContext(message2);
			}
		}
		return xDocument;
	}

	private void PopulateDependencies(PackagePart part)
	{
		PopulateDependencies(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring");
		PopulateDependencies(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/searchconfigdependency");
	}

	private void PopulateDependencies(PackagePart part, string relationshipType)
	{
		PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType(relationshipType);
		foreach (PackageRelationship item in relationshipsByType)
		{
			if (item.TargetMode != TargetMode.External)
			{
				incomingDependencies.Add(new Tuple<Uri, string>(item.TargetUri, relationshipType));
			}
		}
	}

	private XmlReaderSettings CreateXmlReaderSettings(string xsdFilePath)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration", xsdFilePath);
		xmlReaderSettings.ValidationEventHandler += ValidationHandler;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		return xmlReaderSettings;
	}

	private void ValidationHandler(object sender, ValidationEventArgs e)
	{
		XmlSchemaException exception = e.Exception;
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppXmlValidationError", exception.Message, exception.LineNumber, exception.LinePosition);
		ULS.SendTraceTag(787411u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: App Part Config XML: Validation error thrown: {0}", text);
		AddMessageToErrorContext(text);
	}

	private void AddMessageToErrorContext(string message)
	{
		if (errorContext == null)
		{
			errorContext = new ValidationErrorContext();
		}
		errorContext.AddErrorMessage(message);
	}

	private void AddMessagesToErrorContext(string[] messages)
	{
		if (errorContext == null)
		{
			errorContext = new ValidationErrorContext();
		}
		errorContext.AddErrorMessages(messages);
	}
}
