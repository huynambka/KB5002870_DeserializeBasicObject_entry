using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPExternalApplication
{
	internal class SPExternalApplicationXmlValidator
	{
		private const string schemaFileLocation = "Template\\Xml\\FluidApplicationSettings.xsd";

		private StringBuilder sbValidationMessages;

		internal bool IsValid { get; set; }

		internal string ErrorMessages => sbValidationMessages.ToString();

		internal SPExternalApplicationXmlValidator()
		{
			IsValid = true;
			sbValidationMessages = new StringBuilder();
		}

		internal XmlReader CreateValidatingReader(StringReader srXml)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\Xml\\FluidApplicationSettings.xsd", 15);
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2009/fluidapp", versionedGenericSetupPath);
			xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ValidationEventHandler += AppXmlValidationEventHandler;
			return XmlReader.Create(srXml, xmlReaderSettings);
		}

		internal void Run(XmlDocument xDoc)
		{
			xDoc.Validate(AppXmlValidationEventHandlerNoLog);
		}

		private void AppXmlValidationEventHandlerNoLog(object sender, ValidationEventArgs e)
		{
			IsValid = false;
		}

		private void AppXmlValidationEventHandler(object sender, ValidationEventArgs e)
		{
			IsValid = false;
			sbValidationMessages.AppendLine(e.Message);
		}
	}

	private const string NS = "http://schemas.microsoft.com/sharepoint/2009/fluidapp";

	private const string XpathAppId = "t:applicationParts/t:applicationPart/t:metaData/t:applicationId";

	private const string XpathAppUrl = "t:applicationParts/t:applicationPart/t:metaData/t:applicationUrl";

	private const string XpathAppPrincipal = "t:applicationParts/t:applicationPart/t:metaData/t:principal";

	private const string XpathAppForwardUrl = "t:applicationParts/t:applicationPart/t:metaData/t:sharepointRequestHandlerUrl";

	private const string XpathAppWebPartProperties = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties";

	private const string XpathAppTitle = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Title']";

	private const string XpathAppDescription = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Description']";

	private const string XpathAppHeight = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Height']";

	private const string XpathAppWidth = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Width']";

	private const string XpathAppHelpUrl = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpUrl']";

	private const string XpathAppHelpMode = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpMode']";

	private const string XpathAppDirection = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Direction']";

	private const string XpathAppWindowlessMode = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='WindowlessMode']";

	private const string XpathAppMinRuntimeVersion = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='MinRuntimeVersion']";

	private const string XpathAppPropertyFormat = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='{0}']";

	public Guid Id { get; set; }

	public string Url { get; set; }

	public string ForwardUrl { get; set; }

	public string LoginName { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public Unit Height { get; set; }

	public Unit Width { get; set; }

	public string HelpUrl { get; set; }

	public WebPartHelpMode HelpMode { get; set; }

	public ContentDirection Direction { get; set; }

	public bool WindowlessMode { get; set; }

	public string MinRuntimeVersion { get; set; }

	private SPExternalApplication()
	{
		WindowlessMode = true;
	}

	internal static SPExternalApplication GetDefaultValues()
	{
		return new SPExternalApplication();
	}

	internal static void CheckForMultiplePropertiesInXml(XmlDocument xdoc, XmlNamespaceManager xnm, string nameOfProperty)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='{0}']", new object[1] { nameOfProperty });
		XmlNodeList xmlNodeList = xdoc.SelectNodes(xpath, xnm);
		if (xmlNodeList != null && xmlNodeList.Count > 1)
		{
			throw new SPExternalApplicationRegistrationException(SPResource.GetString("MultipleInstancesOfPropertyInApplicationXml", nameOfProperty));
		}
	}

	internal static void ValidateApplicationAccount(string appLoginName)
	{
		SPUser sPUser = null;
		bool flag = true;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				sPUser = SPContext.Current.Web.SiteUsers.GetByLoginNoThrow(appLoginName);
			}
			catch (UnauthorizedAccessException)
			{
				flag = false;
			}
		}
		if (flag && (sPUser == null || !sPUser.IsApplicationPrincipal))
		{
			throw new SPExternalApplicationRegistrationException(SPResource.GetString("ApplicationPrincipalDoesNotExist"));
		}
	}

	internal static SPExternalApplication ParseFromXml(string xml)
	{
		return ParseFromXml(xml, bParseMetadataOnly: false, bStrictValidation: true);
	}

	internal static SPExternalApplication ParseFromXml(string xml, bool bParseMetadataOnly, bool bStrictValidation)
	{
		SPExternalApplication sPExternalApplication = new SPExternalApplication();
		XmlDocument xmlDocument = new XmlDocument();
		PermissionSet permissionSet = new PermissionSet(PermissionState.None);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), permissionSet);
		xmlDocument.XmlResolver = xmlResolver;
		StringReader stringReader = null;
		XmlReader xmlReader = null;
		try
		{
			SPExternalApplicationXmlValidator sPExternalApplicationXmlValidator = null;
			stringReader = new StringReader(xml);
			if (bStrictValidation)
			{
				sPExternalApplicationXmlValidator = new SPExternalApplicationXmlValidator();
				xmlReader = sPExternalApplicationXmlValidator.CreateValidatingReader(stringReader);
			}
			else
			{
				xmlReader = XmlReader.Create(stringReader);
			}
			xmlDocument.Load(xmlReader);
			if (bStrictValidation)
			{
				sPExternalApplicationXmlValidator.Run(xmlDocument);
				if (!sPExternalApplicationXmlValidator.IsValid)
				{
					throw new SPExternalApplicationRegistrationException(sPExternalApplicationXmlValidator.ErrorMessages);
				}
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("t", "http://schemas.microsoft.com/sharepoint/2009/fluidapp");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:applicationId", xmlNamespaceManager);
			if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
			{
				sPExternalApplication.Id = new Guid(xmlNode.InnerText);
			}
			xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:applicationUrl", xmlNamespaceManager);
			if (xmlNode != null)
			{
				sPExternalApplication.Url = xmlNode.InnerText;
			}
			xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:sharepointRequestHandlerUrl", xmlNamespaceManager);
			if (xmlNode != null)
			{
				sPExternalApplication.ForwardUrl = xmlNode.InnerText;
			}
			xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:principal", xmlNamespaceManager);
			if (xmlNode != null)
			{
				sPExternalApplication.LoginName = xmlNode.InnerText;
				if (!bParseMetadataOnly && bStrictValidation)
				{
					ValidateApplicationAccount(sPExternalApplication.LoginName);
				}
			}
			if (!bParseMetadataOnly)
			{
				if (bStrictValidation)
				{
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Title");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Description");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Height");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Width");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "HelpUrl");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "HelpMode");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Direction");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "WindowlessMode");
					CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "MinRuntimeVersion");
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Title']", xmlNamespaceManager);
				if (xmlNode != null)
				{
					sPExternalApplication.Title = xmlNode.InnerText;
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Description']", xmlNamespaceManager);
				if (xmlNode != null)
				{
					sPExternalApplication.Description = xmlNode.InnerText;
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Height']", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					sPExternalApplication.Height = new Unit(xmlNode.InnerText, CultureInfo.InvariantCulture);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Width']", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					sPExternalApplication.Width = new Unit(xmlNode.InnerText, CultureInfo.InvariantCulture);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpUrl']", xmlNamespaceManager);
				if (xmlNode != null)
				{
					sPExternalApplication.HelpUrl = xmlNode.InnerText;
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpMode']", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					sPExternalApplication.HelpMode = (WebPartHelpMode)Enum.Parse(typeof(WebPartHelpMode), xmlNode.InnerText);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Direction']", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					sPExternalApplication.Direction = (ContentDirection)Enum.Parse(typeof(ContentDirection), xmlNode.InnerText);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='WindowlessMode']", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					sPExternalApplication.WindowlessMode = bool.Parse(xmlNode.InnerText);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='MinRuntimeVersion']", xmlNamespaceManager);
				if (xmlNode != null)
				{
					sPExternalApplication.MinRuntimeVersion = xmlNode.InnerText;
				}
			}
		}
		finally
		{
			if (xmlReader != null)
			{
				stringReader?.Close();
				xmlReader.Close();
			}
		}
		return sPExternalApplication;
	}

	internal static string RemoveWebPartProperties(string applicationXml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		PermissionSet permissionSet = new PermissionSet(PermissionState.None);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), permissionSet);
		xmlDocument.XmlResolver = xmlResolver;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(applicationXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("t", "http://schemas.microsoft.com/sharepoint/2009/fluidapp");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties", xmlNamespaceManager);
		string text;
		if (xmlNode != null)
		{
			xmlNode.ParentNode.RemoveChild(xmlNode);
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.Encoding = Encoding.Unicode;
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
			{
				xmlDocument.WriteTo(xmlWriter);
				xmlWriter.Flush();
				text = stringBuilder.ToString();
			}
			if (text.Length > applicationXml.Length)
			{
				int applicationXMLMaximum = SPWebService.ContentService.ExternalApplicationSettings.ApplicationXMLMaximum;
				if (text.Length > applicationXMLMaximum && applicationXml.Length <= applicationXMLMaximum)
				{
					ULS.SendTraceTag(1714972011u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Application XML Maximum length limit was reached after re-indenting XML. Using original Application XML.");
					text = applicationXml;
				}
			}
		}
		else
		{
			text = applicationXml;
		}
		return text;
	}
}
