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

namespace Microsoft.SharePoint
{
	// Token: 0x0200103D RID: 4157
	internal class SPExternalApplication
	{
		// Token: 0x0600A8A1 RID: 43169 RVA: 0x004440C2 File Offset: 0x004422C2
		private SPExternalApplication()
		{
			this.WindowlessMode = true;
		}

		// Token: 0x0600A8A2 RID: 43170 RVA: 0x004440D4 File Offset: 0x004422D4
		internal static SPExternalApplication GetDefaultValues()
		{
			return new SPExternalApplication();
		}

		// Token: 0x0600A8A3 RID: 43171 RVA: 0x004440E8 File Offset: 0x004422E8
		internal static void CheckForMultiplePropertiesInXml(XmlDocument xdoc, XmlNamespaceManager xnm, string nameOfProperty)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='{0}']", new object[] { nameOfProperty });
			XmlNodeList xmlNodeList = xdoc.SelectNodes(text, xnm);
			if (xmlNodeList != null && xmlNodeList.Count > 1)
			{
				throw new SPExternalApplicationRegistrationException(SPResource.GetString("MultipleInstancesOfPropertyInApplicationXml", new object[] { nameOfProperty }));
			}
		}

		// Token: 0x0600A8A4 RID: 43172 RVA: 0x00444144 File Offset: 0x00442344
		internal static void ValidateApplicationAccount(string appLoginName)
		{
			SPUser spuser = null;
			bool flag = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					spuser = SPContext.Current.Web.SiteUsers.GetByLoginNoThrow(appLoginName);
				}
				catch (UnauthorizedAccessException)
				{
					flag = false;
				}
			}
			if (flag && (spuser == null || !spuser.IsApplicationPrincipal))
			{
				throw new SPExternalApplicationRegistrationException(SPResource.GetString("ApplicationPrincipalDoesNotExist", new object[0]));
			}
		}

		// Token: 0x0600A8A5 RID: 43173 RVA: 0x004441C4 File Offset: 0x004423C4
		internal static SPExternalApplication ParseFromXml(string xml)
		{
			return SPExternalApplication.ParseFromXml(xml, false, true);
		}

		// Token: 0x0600A8A6 RID: 43174 RVA: 0x004441D0 File Offset: 0x004423D0
		internal static SPExternalApplication ParseFromXml(string xml, bool bParseMetadataOnly, bool bStrictValidation)
		{
			SPExternalApplication spexternalApplication = new SPExternalApplication();
			XmlDocument xmlDocument = new XmlDocument();
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), permissionSet);
			xmlDocument.XmlResolver = xmlSecureResolver;
			StringReader stringReader = null;
			XmlReader xmlReader = null;
			try
			{
				SPExternalApplication.SPExternalApplicationXmlValidator spexternalApplicationXmlValidator = null;
				stringReader = new StringReader(xml);
				if (bStrictValidation)
				{
					spexternalApplicationXmlValidator = new SPExternalApplication.SPExternalApplicationXmlValidator();
					xmlReader = spexternalApplicationXmlValidator.CreateValidatingReader(stringReader);
				}
				else
				{
					xmlReader = XmlReader.Create(stringReader);
				}
				xmlDocument.Load(xmlReader);
				if (bStrictValidation)
				{
					spexternalApplicationXmlValidator.Run(xmlDocument);
					if (!spexternalApplicationXmlValidator.IsValid)
					{
						throw new SPExternalApplicationRegistrationException(spexternalApplicationXmlValidator.ErrorMessages);
					}
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("t", "http://schemas.microsoft.com/sharepoint/2009/fluidapp");
				XmlNode xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:applicationId", xmlNamespaceManager);
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
				{
					spexternalApplication.Id = new Guid(xmlNode.InnerText);
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:applicationUrl", xmlNamespaceManager);
				if (xmlNode != null)
				{
					spexternalApplication.Url = xmlNode.InnerText;
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:sharepointRequestHandlerUrl", xmlNamespaceManager);
				if (xmlNode != null)
				{
					spexternalApplication.ForwardUrl = xmlNode.InnerText;
				}
				xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:metaData/t:principal", xmlNamespaceManager);
				if (xmlNode != null)
				{
					spexternalApplication.LoginName = xmlNode.InnerText;
					if (!bParseMetadataOnly && bStrictValidation)
					{
						SPExternalApplication.ValidateApplicationAccount(spexternalApplication.LoginName);
					}
				}
				if (!bParseMetadataOnly)
				{
					if (bStrictValidation)
					{
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Title");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Description");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Height");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Width");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "HelpUrl");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "HelpMode");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "Direction");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "WindowlessMode");
						SPExternalApplication.CheckForMultiplePropertiesInXml(xmlDocument, xmlNamespaceManager, "MinRuntimeVersion");
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Title']", xmlNamespaceManager);
					if (xmlNode != null)
					{
						spexternalApplication.Title = xmlNode.InnerText;
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Description']", xmlNamespaceManager);
					if (xmlNode != null)
					{
						spexternalApplication.Description = xmlNode.InnerText;
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Height']", xmlNamespaceManager);
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						spexternalApplication.Height = new Unit(xmlNode.InnerText, CultureInfo.InvariantCulture);
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Width']", xmlNamespaceManager);
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						spexternalApplication.Width = new Unit(xmlNode.InnerText, CultureInfo.InvariantCulture);
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpUrl']", xmlNamespaceManager);
					if (xmlNode != null)
					{
						spexternalApplication.HelpUrl = xmlNode.InnerText;
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpMode']", xmlNamespaceManager);
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						spexternalApplication.HelpMode = (WebPartHelpMode)Enum.Parse(typeof(WebPartHelpMode), xmlNode.InnerText);
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Direction']", xmlNamespaceManager);
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						spexternalApplication.Direction = (ContentDirection)Enum.Parse(typeof(ContentDirection), xmlNode.InnerText);
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='WindowlessMode']", xmlNamespaceManager);
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						spexternalApplication.WindowlessMode = bool.Parse(xmlNode.InnerText);
					}
					xmlNode = xmlDocument.SelectSingleNode("t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='MinRuntimeVersion']", xmlNamespaceManager);
					if (xmlNode != null)
					{
						spexternalApplication.MinRuntimeVersion = xmlNode.InnerText;
					}
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					if (stringReader != null)
					{
						stringReader.Close();
					}
					xmlReader.Close();
				}
			}
			return spexternalApplication;
		}

		// Token: 0x0600A8A7 RID: 43175 RVA: 0x0044457C File Offset: 0x0044277C
		internal static string RemoveWebPartProperties(string applicationXml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), permissionSet);
			xmlDocument.XmlResolver = xmlSecureResolver;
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
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
				{
					Indent = true,
					Encoding = Encoding.Unicode
				}))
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
						ULS.SendTraceTag(1714972011U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Application XML Maximum length limit was reached after re-indenting XML. Using original Application XML.");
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

		// Token: 0x1700332A RID: 13098
		// (get) Token: 0x0600A8A8 RID: 43176 RVA: 0x004446D8 File Offset: 0x004428D8
		// (set) Token: 0x0600A8A9 RID: 43177 RVA: 0x004446E0 File Offset: 0x004428E0
		public Guid Id { get; set; }

		// Token: 0x1700332B RID: 13099
		// (get) Token: 0x0600A8AA RID: 43178 RVA: 0x004446E9 File Offset: 0x004428E9
		// (set) Token: 0x0600A8AB RID: 43179 RVA: 0x004446F1 File Offset: 0x004428F1
		public string Url { get; set; }

		// Token: 0x1700332C RID: 13100
		// (get) Token: 0x0600A8AC RID: 43180 RVA: 0x004446FA File Offset: 0x004428FA
		// (set) Token: 0x0600A8AD RID: 43181 RVA: 0x00444702 File Offset: 0x00442902
		public string ForwardUrl { get; set; }

		// Token: 0x1700332D RID: 13101
		// (get) Token: 0x0600A8AE RID: 43182 RVA: 0x0044470B File Offset: 0x0044290B
		// (set) Token: 0x0600A8AF RID: 43183 RVA: 0x00444713 File Offset: 0x00442913
		public string LoginName { get; set; }

		// Token: 0x1700332E RID: 13102
		// (get) Token: 0x0600A8B0 RID: 43184 RVA: 0x0044471C File Offset: 0x0044291C
		// (set) Token: 0x0600A8B1 RID: 43185 RVA: 0x00444724 File Offset: 0x00442924
		public string Title { get; set; }

		// Token: 0x1700332F RID: 13103
		// (get) Token: 0x0600A8B2 RID: 43186 RVA: 0x0044472D File Offset: 0x0044292D
		// (set) Token: 0x0600A8B3 RID: 43187 RVA: 0x00444735 File Offset: 0x00442935
		public string Description { get; set; }

		// Token: 0x17003330 RID: 13104
		// (get) Token: 0x0600A8B4 RID: 43188 RVA: 0x0044473E File Offset: 0x0044293E
		// (set) Token: 0x0600A8B5 RID: 43189 RVA: 0x00444746 File Offset: 0x00442946
		public Unit Height { get; set; }

		// Token: 0x17003331 RID: 13105
		// (get) Token: 0x0600A8B6 RID: 43190 RVA: 0x0044474F File Offset: 0x0044294F
		// (set) Token: 0x0600A8B7 RID: 43191 RVA: 0x00444757 File Offset: 0x00442957
		public Unit Width { get; set; }

		// Token: 0x17003332 RID: 13106
		// (get) Token: 0x0600A8B8 RID: 43192 RVA: 0x00444760 File Offset: 0x00442960
		// (set) Token: 0x0600A8B9 RID: 43193 RVA: 0x00444768 File Offset: 0x00442968
		public string HelpUrl { get; set; }

		// Token: 0x17003333 RID: 13107
		// (get) Token: 0x0600A8BA RID: 43194 RVA: 0x00444771 File Offset: 0x00442971
		// (set) Token: 0x0600A8BB RID: 43195 RVA: 0x00444779 File Offset: 0x00442979
		public WebPartHelpMode HelpMode { get; set; }

		// Token: 0x17003334 RID: 13108
		// (get) Token: 0x0600A8BC RID: 43196 RVA: 0x00444782 File Offset: 0x00442982
		// (set) Token: 0x0600A8BD RID: 43197 RVA: 0x0044478A File Offset: 0x0044298A
		public ContentDirection Direction { get; set; }

		// Token: 0x17003335 RID: 13109
		// (get) Token: 0x0600A8BE RID: 43198 RVA: 0x00444793 File Offset: 0x00442993
		// (set) Token: 0x0600A8BF RID: 43199 RVA: 0x0044479B File Offset: 0x0044299B
		public bool WindowlessMode { get; set; }

		// Token: 0x17003336 RID: 13110
		// (get) Token: 0x0600A8C0 RID: 43200 RVA: 0x004447A4 File Offset: 0x004429A4
		// (set) Token: 0x0600A8C1 RID: 43201 RVA: 0x004447AC File Offset: 0x004429AC
		public string MinRuntimeVersion { get; set; }

		// Token: 0x040060E1 RID: 24801
		private const string NS = "http://schemas.microsoft.com/sharepoint/2009/fluidapp";

		// Token: 0x040060E2 RID: 24802
		private const string XpathAppId = "t:applicationParts/t:applicationPart/t:metaData/t:applicationId";

		// Token: 0x040060E3 RID: 24803
		private const string XpathAppUrl = "t:applicationParts/t:applicationPart/t:metaData/t:applicationUrl";

		// Token: 0x040060E4 RID: 24804
		private const string XpathAppPrincipal = "t:applicationParts/t:applicationPart/t:metaData/t:principal";

		// Token: 0x040060E5 RID: 24805
		private const string XpathAppForwardUrl = "t:applicationParts/t:applicationPart/t:metaData/t:sharepointRequestHandlerUrl";

		// Token: 0x040060E6 RID: 24806
		private const string XpathAppWebPartProperties = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties";

		// Token: 0x040060E7 RID: 24807
		private const string XpathAppTitle = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Title']";

		// Token: 0x040060E8 RID: 24808
		private const string XpathAppDescription = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Description']";

		// Token: 0x040060E9 RID: 24809
		private const string XpathAppHeight = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Height']";

		// Token: 0x040060EA RID: 24810
		private const string XpathAppWidth = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Width']";

		// Token: 0x040060EB RID: 24811
		private const string XpathAppHelpUrl = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpUrl']";

		// Token: 0x040060EC RID: 24812
		private const string XpathAppHelpMode = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='HelpMode']";

		// Token: 0x040060ED RID: 24813
		private const string XpathAppDirection = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='Direction']";

		// Token: 0x040060EE RID: 24814
		private const string XpathAppWindowlessMode = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='WindowlessMode']";

		// Token: 0x040060EF RID: 24815
		private const string XpathAppMinRuntimeVersion = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='MinRuntimeVersion']";

		// Token: 0x040060F0 RID: 24816
		private const string XpathAppPropertyFormat = "t:applicationParts/t:applicationPart/t:data/t:webPartProperties/t:property[@name='{0}']";

		// Token: 0x0200103E RID: 4158
		internal class SPExternalApplicationXmlValidator
		{
			// Token: 0x17003337 RID: 13111
			// (get) Token: 0x0600A8C2 RID: 43202 RVA: 0x004447B5 File Offset: 0x004429B5
			// (set) Token: 0x0600A8C3 RID: 43203 RVA: 0x004447BD File Offset: 0x004429BD
			internal bool IsValid { get; set; }

			// Token: 0x0600A8C4 RID: 43204 RVA: 0x004447C6 File Offset: 0x004429C6
			internal SPExternalApplicationXmlValidator()
			{
				this.IsValid = true;
				this.sbValidationMessages = new StringBuilder();
			}

			// Token: 0x0600A8C5 RID: 43205 RVA: 0x004447E0 File Offset: 0x004429E0
			internal XmlReader CreateValidatingReader(StringReader srXml)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\Xml\\FluidApplicationSettings.xsd", 15);
				xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2009/fluidapp", versionedGenericSetupPath);
				xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings;
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.ValidationEventHandler += this.AppXmlValidationEventHandler;
				return XmlReader.Create(srXml, xmlReaderSettings);
			}

			// Token: 0x17003338 RID: 13112
			// (get) Token: 0x0600A8C6 RID: 43206 RVA: 0x0044483B File Offset: 0x00442A3B
			internal string ErrorMessages
			{
				get
				{
					return this.sbValidationMessages.ToString();
				}
			}

			// Token: 0x0600A8C7 RID: 43207 RVA: 0x00444848 File Offset: 0x00442A48
			internal void Run(XmlDocument xDoc)
			{
				xDoc.Validate(new ValidationEventHandler(this.AppXmlValidationEventHandlerNoLog));
			}

			// Token: 0x0600A8C8 RID: 43208 RVA: 0x0044485C File Offset: 0x00442A5C
			private void AppXmlValidationEventHandlerNoLog(object sender, ValidationEventArgs e)
			{
				this.IsValid = false;
			}

			// Token: 0x0600A8C9 RID: 43209 RVA: 0x00444865 File Offset: 0x00442A65
			private void AppXmlValidationEventHandler(object sender, ValidationEventArgs e)
			{
				this.IsValid = false;
				this.sbValidationMessages.AppendLine(e.Message);
			}

			// Token: 0x040060FE RID: 24830
			private const string schemaFileLocation = "Template\\Xml\\FluidApplicationSettings.xsd";

			// Token: 0x040060FF RID: 24831
			private StringBuilder sbValidationMessages;
		}
	}
}
