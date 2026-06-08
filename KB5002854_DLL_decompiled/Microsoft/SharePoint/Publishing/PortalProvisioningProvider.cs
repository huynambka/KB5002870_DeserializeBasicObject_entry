using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PortalProvisioningProvider : SPWebProvisioningProvider
{
	internal const string RootNodeTag = "portal";

	internal const string TemplateDirectory = "Template";

	internal const string WebTempDirectory = "XML";

	internal const string PortalXsdSchemaFileName = "PortalTemplate.xsd";

	public override void Provision(SPWebProvisioningProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		ULS.SendTraceTag(828860523u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Portal provisioning handler PortalProvisioningProvider.Provision invoked.");
		try
		{
			SPWeb web = properties.Web;
			CmsSecurityUtilities.RunWithWebCulture(web, delegate
			{
				CommonUtilities.ConfirmNotCentralAdminWebApp(web);
				string data = properties.Data;
				CreatePortal(data, web);
				ULS.SendTraceTag(828860524u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Portal created successfully.");
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926248813u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Portal provisioning handler callout failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	private static string GetXsdSchemaFilePath(int compatLevel)
	{
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\xml", compatLevel);
		return Path.Combine(versionedGenericSetupPath, "PortalTemplate.xsd");
	}

	private static void LoadValidatedDocument(XmlDocument xmlDoc, string xmlAbsoluteFilePath, int compatLevel)
	{
		XmlReader xmlReader = null;
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.Schemas.Add(null, GetXsdSchemaFilePath(compatLevel));
			xmlReader = XmlReader.Create(xmlAbsoluteFilePath, xmlReaderSettings, null);
			xmlDoc.Load(xmlReader);
		}
		finally
		{
			xmlReader?.Close();
		}
	}

	internal void CreatePortal(string xmlFile, SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(xmlFile, "xmlFile");
		XmlDocument xmlDocument = new XmlDocument();
		int compatibilityLevel = rootWeb.Site.CompatibilityLevel;
		string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template", compatibilityLevel), xmlFile);
		try
		{
			if (File.Exists(text))
			{
				LoadValidatedDocument(xmlDocument, text, compatibilityLevel);
			}
			else
			{
				LoadDocumentFromWebTempDirectory(xmlDocument, xmlFile, rootWeb);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235762u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreatePortal failed loading the portal manifest.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningLoadingPortalXml"), ex);
		}
		WebElement webElement = null;
		try
		{
			XmlElement documentElement = xmlDocument.DocumentElement;
			ULS.ShipAssertTag(895842146u, ULSCat.msoulscat_CMS_Provisioning, documentElement.Name.Equals("portal"));
			webElement = new WebElement(CommonUtilities.FindChildXmlNodeByName(documentElement, "web"));
			ULS.SendTraceTag(892565880u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Applying web template '{0}' to root web.", webElement.SiteDefinition);
			rootWeb.ApplyWebTemplate(webElement.SiteDefinition);
			if (string.IsNullOrEmpty(rootWeb.Title) && !string.IsNullOrEmpty(webElement.DisplayName))
			{
				rootWeb.Title = webElement.DisplayName;
			}
			if (string.IsNullOrEmpty(rootWeb.Description) && !string.IsNullOrEmpty(webElement.Description))
			{
				rootWeb.Description = webElement.Description;
			}
			ULS.SendTraceTag(892565881u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Portal root web created.");
			ULS.SendTraceTag(892565882u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating child webs.");
			CreateChildWebs(webElement, rootWeb);
			ULS.SendTraceTag(828860526u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Portal provisioning completed successfully.");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(946235763u, ULSCat.msoulscat_CMS_Provisioning, ex2, "CreatePortal failed creating portal webs.");
			string text2 = null;
			text2 = ((!(rootWeb.ID == rootWeb.Site.RootWeb.ID)) ? Resources.GetString("ErrorProvisioningPortalRootWeb") : Resources.GetString("ErrorProvisioningSiteCollection"));
			throw ProvisioningHelper.HandleProvisioningError(text2, ex2);
		}
	}

	private void CreateChildWebs(WebElement parentWebElement, SPWeb parentWeb)
	{
		XmlNode websXmlNode = parentWebElement.GetWebsXmlNode();
		if (websXmlNode == null)
		{
			return;
		}
		foreach (XmlNode childNode in websXmlNode.ChildNodes)
		{
			WebElement webElement = null;
			SPWeb val = null;
			try
			{
				try
				{
					webElement = new WebElement(childNode);
					ULS.SendTraceTag(892566064u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating child web '{0}' with template '{1}'.", webElement.UrlName, webElement.SiteDefinition);
					val = parentWeb.Webs.Add(webElement.UrlName, webElement.DisplayName, webElement.Description, parentWeb.Language, webElement.SiteDefinition, false, false);
					ULS.SendTraceTag(892566065u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Child web '{0}' created.", val.Url);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(892566066u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Exception when try to create child web.  Exception Type: {0} Message: {1} ", ex.GetType().ToString(), ex.Message);
					SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
					string text = parentWeb.Url + "/" + webElement.UrlName;
					string text2 = ((ex2 == null || ex2.ErrorCode != -2147024713) ? Resources.GetFormattedString("ErrorProvisioningPortalSubweb", text) : Resources.GetFormattedString("ErrorProvisioningPortalSubwebDuplicateUrl", text));
					ULS.SendExceptionTag(946235764u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateChildWebs failed.");
					throw ProvisioningHelper.HandleProvisioningError(text2.ToString(), ex);
				}
				CreateChildWebs(webElement, val);
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
			}
		}
	}

	private static void LoadDocumentFromWebTempDirectory(XmlDocument xmlDoc, string xmlFileName, SPWeb rootWeb)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(896219492u, ULSCat.msoulscat_CMS_Provisioning, !string.IsNullOrEmpty(xmlFileName));
		string[] array = xmlFileName.Split(Path.DirectorySeparatorChar, '/');
		ULS.ShipAssertTag(896219493u, ULSCat.msoulscat_CMS_Provisioning, array.Length > 0);
		string path = array[checked(array.Length - 1)];
		int compatibilityLevel = rootWeb.Site.CompatibilityLevel;
		string text = Path.Combine(Path.Combine(Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template", compatibilityLevel), rootWeb.Language.ToString(CultureInfo.InvariantCulture)), "XML"), path);
		if (File.Exists(text))
		{
			LoadValidatedDocument(xmlDoc, text, compatibilityLevel);
			return;
		}
		throw new SPException(Resources.GetFormattedString("ErrorProvisioningCannotFindPortalXml", text));
	}
}
