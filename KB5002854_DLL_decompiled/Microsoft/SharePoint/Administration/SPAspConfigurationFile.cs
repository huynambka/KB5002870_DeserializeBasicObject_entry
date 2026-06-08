using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web.Configuration;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal static class SPAspConfigurationFile
{
	private enum SupportedXmlDocutmentActions
	{
		None = 0,
		Add = 1,
		Remove = 2,
		Update = 4
	}

	internal const string ValidationAlg = "HMACSHA256";

	internal const string WEB_CONFIG_PATH = "config";

	internal const int SupportedMaxAllowedContentLengthValue = int.MaxValue;

	internal const bool SupportedAllowDoubleEscapingValue = true;

	private const int nMaxControls = 200;

	internal static void Copy(FileInfo srcFile, DirectoryInfo destDir, string validationKey, string decryptionKey, bool bMergeWebConfig, bool bBackupExistingFile)
	{
		ULS.SendTraceTag(943208046u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "entering SPAspConfigurationFile.Copy");
		FileInfo fileInfo = new FileInfo(destDir.ToString() + "\\web.config");
		ULS.SendTraceTag(943208047u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "srcFile: " + srcFile.ToString());
		ULS.SendTraceTag(943208048u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "destFile: " + fileInfo.ToString());
		if (bBackupExistingFile && fileInfo.Exists)
		{
			try
			{
				DateTime now = DateTime.Now;
				string destFileName = string.Format(CultureInfo.InvariantCulture, "{0}web_{1}_{2}_{3}_{4}_{5}.config", destDir.ToString(), now.Year, now.Month, now.Day, now.Hour, now.Minute);
				fileInfo.CopyTo(destFileName, overwrite: true);
			}
			catch
			{
			}
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(srcFile.ToString());
		if (xmlDocument.FirstChild.NodeType != XmlNodeType.XmlDeclaration)
		{
			xmlDocument.PrependChild(xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", "yes"));
		}
		UpdateMachineKeysInWebConfigXmlDocument(xmlDocument, srcFile.ToString(), validationKey, decryptionKey);
		UpdateNumberOfMaxControlsInWebConfigXmlDocument(xmlDocument);
		if (bMergeWebConfig)
		{
			ULS.SendTraceTag(4318924u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAspConfigurationFile.Copy: Merging web.config for file '{0}'.", srcFile.ToString());
			MergeWebConfig(xmlDocument);
		}
		xmlDocument.Save(fileInfo.ToString());
		ULS.SendTraceTag(943208049u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "exiting SPAspConfigurationFile.Copy");
	}

	internal static void SetValidationDecryptionKeys(DirectoryInfo destDir, string validationKey, string decryptionKey)
	{
		FileInfo fileInfo = new FileInfo(destDir.ToString() + "\\web.config");
		ULS.SendTraceTag(4318925u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "webConfigFile: " + fileInfo.ToString());
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(fileInfo.ToString());
		UpdateMachineKeysInWebConfigXmlDocument(xmlDocument, fileInfo.ToString(), validationKey, decryptionKey);
		xmlDocument.Save(fileInfo.ToString());
	}

	internal static void UpdateAuthorizationInWebConfigXmlDocument(XmlDocument xdWebConfig, string srcFile)
	{
		XmlElement xmlElement = xdWebConfig.CreateElement("authorization");
		XmlElement xmlElement2 = xdWebConfig.CreateElement("allow");
		xmlElement2.SetAttribute("roles", new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null).Translate(typeof(NTAccount)).Value);
		xmlElement.AppendChild(xmlElement2);
		NTAccount adminProcessGroup = SPServer.AdminProcessGroup;
		XmlElement xmlElement3 = xdWebConfig.CreateElement("allow");
		xmlElement3.SetAttribute("roles", adminProcessGroup.Value);
		xmlElement.AppendChild(xmlElement3);
		XmlElement xmlElement4 = xdWebConfig.CreateElement("allow");
		SecurityIdentifier securityIdentifier = (SecurityIdentifier)adminProcessGroup.Translate(typeof(SecurityIdentifier));
		adminProcessGroup = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
		xmlElement4.SetAttribute("roles", adminProcessGroup.Value);
		xmlElement.AppendChild(xmlElement4);
		XmlElement xmlElement5 = xdWebConfig.CreateElement("deny");
		xmlElement5.SetAttribute("users", "*");
		xmlElement.AppendChild(xmlElement5);
		XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
		if (xmlNodeList.Count != 1)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", srcFile));
		}
		XmlNode xmlNode = xmlNodeList[0];
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("authorization");
		if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", srcFile, "authorization"));
		}
		if (xmlNode2 != null)
		{
			xmlNode.ReplaceChild(xmlElement, xmlNode2);
		}
		else
		{
			xmlNode.AppendChild(xmlElement);
		}
	}

	internal static void EnsureOwssvrHandler(SPIisSettings settings)
	{
		FileInfo fileInfo = new FileInfo(settings.Path.ToString() + "\\web.config");
		string filename = fileInfo.ToString();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(filename);
		if (EnsureOwssvrHandler(xmlDocument))
		{
			xmlDocument.Save(filename);
		}
	}

	internal static bool EnsureOwssvrHandler(XmlDocument xdWebConfig)
	{
		bool result = false;
		XmlNode xmlNode = xdWebConfig.SelectSingleNode("configuration");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("system.webServer");
		if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
		{
			xmlNode.AppendChild(xdWebConfig.CreateElement("system.webServer"));
			result = true;
			xmlNode2 = xmlNode.SelectSingleNode("system.webServer");
		}
		XmlNode xmlNode3 = xmlNode2.SelectSingleNode("handlers");
		if (xmlNode3 == null || xmlNode3.NodeType != XmlNodeType.Element)
		{
			xmlNode2.AppendChild(xdWebConfig.CreateElement("handlers"));
			result = true;
			xmlNode3 = xmlNode2.SelectSingleNode("handlers");
		}
		if (AddHandler(xdWebConfig, xmlNode3, "OwssvrHandler", "_vti_bin/owssvr.dll", "isapi\\owssvr.dll", null, null, null))
		{
			result = true;
		}
		if (AddHandler(xdWebConfig, xmlNode3, "AuthorHandler", "_vti_bin/_vti_aut/author.dll", "isapi\\_vti_aut\\author.dll", "File", "Execute", "true"))
		{
			result = true;
		}
		if (AddHandler(xdWebConfig, xmlNode3, "AdminHandler", "_vti_bin/_vti_adm/admin.dll", "isapi\\_vti_adm\\admin.dll", "File", "Execute", "true"))
		{
			result = true;
		}
		if (AddHandler(xdWebConfig, xmlNode3, "ShtmlHandler", "_vti_bin/shtml.dll", "isapi\\shtml.dll", "File", "Execute", "true"))
		{
			result = true;
		}
		return result;
	}

	private static bool AddHandler(XmlDocument xdWebConfig, XmlNode xnHandlers, string handlerName, string handlerPath, string setupPath, string resourceType, string requireAccess, string allowPathInfo)
	{
		bool result = false;
		XmlNode xmlNode = xnHandlers.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "add[@name='{0}']", new object[1] { handlerName }));
		XmlElement xmlElement = xmlNode as XmlElement;
		if (xmlNode == null || xmlNode.NodeType != XmlNodeType.Element)
		{
			xmlElement = xdWebConfig.CreateElement("add");
			xmlElement.SetAttribute("name", handlerName);
			xmlElement.SetAttribute("path", handlerPath);
			xmlElement.SetAttribute("verb", "*");
			xmlElement.SetAttribute("modules", "IsapiModule");
			xmlElement.SetAttribute("preCondition", "integratedMode");
			if (resourceType != null)
			{
				xmlElement.SetAttribute("resourceType", resourceType);
			}
			if (requireAccess != null)
			{
				xmlElement.SetAttribute("requireAccess", requireAccess);
			}
			if (allowPathInfo != null)
			{
				xmlElement.SetAttribute("allowPathInfo", allowPathInfo);
			}
			xnHandlers.AppendChild(xmlElement);
			result = true;
			ULS.SendTraceTag(4773791u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Added the {0} handler entry node.", handlerName);
		}
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(setupPath);
		if (!SPUtility.StsCompareStrings(xmlElement.GetAttribute("scriptProcessor"), currentGenericSetupPath))
		{
			xmlElement.SetAttribute("scriptProcessor", currentGenericSetupPath);
			result = true;
			ULS.SendTraceTag(4773792u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Set the scriptProcessor path for the {0} handler entry.", handlerName);
		}
		return result;
	}

	private static string GetZoneLogonUrl(Uri responseUri, SPIisSettings settings, bool includeFullPath)
	{
		string text = null;
		if (settings.UseClaimsAuthentication)
		{
			if (null != settings.ClaimsAuthenticationRedirectionUrl)
			{
				return settings.ClaimsAuthenticationRedirectionUrl.ToString();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}_login/default.aspx", new object[1] { includeFullPath ? responseUri.ToString() : "/" });
		}
		return "/_layouts/login.aspx";
	}

	private static void AddXmlIfMissing(XmlDocument webConfig, string parentNodePath, string nodeSubPathFromParent, string xlmToAdd)
	{
		XmlElement xmlElement = webConfig.SelectSingleNode(parentNodePath + "/" + nodeSubPathFromParent) as XmlElement;
		if (xmlElement == null)
		{
			XmlNode xmlNode = null;
			XmlDocumentFragment xmlDocumentFragment = webConfig.CreateDocumentFragment();
			if (string.Equals("configuration/system.web", parentNodePath, StringComparison.OrdinalIgnoreCase))
			{
				XmlNodeList xmlNodeList = webConfig.SelectNodes("configuration/system.web");
				xmlNode = xmlNodeList[0];
			}
			else
			{
				xmlNode = webConfig.SelectSingleNode(parentNodePath);
			}
			xmlDocumentFragment.InnerXml = xlmToAdd;
			xmlNode.AppendChild(xmlDocumentFragment);
		}
	}

	private static void ApplyClaimAuthConfigurationSectionToWebConfig(SPIisSettings settings, XmlDocument webConfig)
	{
		bool useClaimsAuthentication = settings.UseClaimsAuthentication;
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\identitymodel");
		string text = "webconfig.identitymodel.remove.xml";
		if (useClaimsAuthentication)
		{
			text = "webconfig.identitymodel.add.xml";
		}
		FileInfo fileInfo = new FileInfo(currentGenericSetupPath + "\\" + text);
		if (!fileInfo.Exists)
		{
			throw new FileNotFoundException(SPResource.GetString("FileNotFoundExceptionMessage", fileInfo.FullName));
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(fileInfo.FullName);
		if (useClaimsAuthentication)
		{
			AddXmlIfMissing(webConfig, "configuration/system.web", "membership", "<membership><providers></providers></membership>");
			AddXmlIfMissing(webConfig, "configuration/system.web", "roleManager", "<roleManager><providers></providers></roleManager>");
			AddXmlIfMissing(webConfig, "configuration/system.web/membership", "providers", "<providers></providers>");
			AddXmlIfMissing(webConfig, "configuration/system.web/roleManager", "providers", "<providers></providers>");
			ApplyActionToXmlDocument(xmlDocument, webConfig, fileInfo.FullName);
			XmlElement xmlElement = webConfig.SelectSingleNode("configuration/system.web/roleManager") as XmlElement;
			xmlElement.SetAttribute("defaultProvider", "c");
			xmlElement.SetAttribute("enabled", "true");
			xmlElement.SetAttribute("cacheRolesInCookie", "false");
			XmlElement xmlElement2 = webConfig.SelectSingleNode("configuration/system.web/membership") as XmlElement;
			xmlElement2.SetAttribute("defaultProvider", "i");
		}
		else
		{
			RemoveActionFromXmlDocument(xmlDocument, webConfig, fileInfo.FullName);
			if (webConfig.SelectSingleNode("configuration/system.web/roleManager") is XmlElement xmlElement3)
			{
				xmlElement3.RemoveAttribute("defaultProvider");
				xmlElement3.RemoveAttribute("enabled");
				xmlElement3.RemoveAttribute("cacheRolesInCookie");
			}
			if (webConfig.SelectSingleNode("configuration/system.web/membership") is XmlElement xmlElement4)
			{
				xmlElement4.RemoveAttribute("defaultProvider");
			}
		}
	}

	internal static void ApplyZoneSettingsToWebConfig(Uri responseUri, SPIisSettings settings)
	{
		FileInfo fileInfo = new FileInfo(settings.Path.ToString() + "\\web.config");
		string filename = fileInfo.ToString();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(filename);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("configuration/system.web");
		XmlNode xmlNode = xmlNodeList[0];
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("authentication");
		if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", fileInfo, "authentication"));
		}
		XmlElement xmlElement = xmlNode2 as XmlElement;
		XmlDocumentFragment xmlDocumentFragment = xmlDocument.CreateDocumentFragment();
		if (settings.AuthenticationMode == AuthenticationMode.Windows)
		{
			xmlElement.SetAttribute("mode", "Windows");
		}
		else if (settings.AuthenticationMode == AuthenticationMode.Forms)
		{
			xmlElement.SetAttribute("mode", "Forms");
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("forms");
			XmlElement xmlElement2 = null;
			if (xmlNode3 == null)
			{
				xmlDocumentFragment.InnerXml = string.Format(CultureInfo.InvariantCulture, "<forms loginUrl=\"{0}\" />", new object[1] { GetZoneLogonUrl(responseUri, settings, includeFullPath: false) });
				xmlElement.AppendChild(xmlDocumentFragment);
			}
			else if (xmlNode3 is XmlElement xmlElement3)
			{
				xmlElement3.SetAttribute("loginUrl", GetZoneLogonUrl(responseUri, settings, includeFullPath: false));
			}
		}
		else
		{
			xmlElement.SetAttribute("mode", "None");
		}
		XmlNode xmlNode4 = xmlNode.SelectSingleNode("authorization");
		if (xmlNode4 == null || xmlNode4.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", fileInfo, "authorization"));
		}
		XmlNode xmlNode5 = xmlNode4.SelectSingleNode("allow[@users='*']");
		XmlNode xmlNode6 = xmlNode4.SelectSingleNode("deny[@users='?']");
		if (settings.AllowAnonymous || settings.UseClaimsAuthentication || settings.AuthenticationMode == AuthenticationMode.Windows)
		{
			if (xmlNode6 != null)
			{
				xmlNode4.RemoveChild(xmlNode6);
			}
			if (xmlNode5 == null)
			{
				xmlDocumentFragment.InnerXml = "<allow users=\"*\" />";
				xmlNode4.AppendChild(xmlDocumentFragment);
			}
		}
		else
		{
			if (xmlNode5 != null)
			{
				xmlNode4.RemoveChild(xmlNode5);
			}
			if (xmlNode6 == null)
			{
				xmlDocumentFragment.InnerXml = "<deny users=\"?\" />";
				xmlNode4.AppendChild(xmlDocumentFragment);
			}
		}
		if (settings.AuthenticationMode == AuthenticationMode.Windows)
		{
			XmlNode xmlNode7 = xmlDocument.SelectSingleNode("configuration/appSettings");
			if (xmlNode7 != null)
			{
				XmlNode xmlNode8 = xmlNode7.SelectSingleNode("add[@key='aspnet:AllowAnonymousImpersonation']");
				if (xmlNode8 != null)
				{
					xmlNode7.RemoveChild(xmlNode8);
				}
			}
		}
		else
		{
			EnsureElement(xmlDocument, new string[2] { "configuration", "appSettings" }, "add", new Dictionary<string, string> { { "key", "aspnet:AllowAnonymousImpersonation" } }, new Dictionary<string, string> { { "value", "true" } });
		}
		ApplyClaimAuthConfigurationSectionToWebConfig(settings, xmlDocument);
		xmlDocument.Save(filename);
	}

	internal static void UpdateNumberOfMaxControlsInWebConfigXmlDocument(XmlDocument xdWebConfig)
	{
		ULS.SendTraceTag(943208051u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "entering UpdateNumberOfMaxControlsInWebConfigXmlDocument");
		SPUtility.GetCurrentGenericSetupPath("config");
		XmlNode xmlNode = xdWebConfig.SelectSingleNode("configuration/SharePoint/SafeMode");
		if (xmlNode is XmlElement)
		{
			int num = 0;
			XmlAttribute xmlAttribute = xmlNode.Attributes["MaxControls"];
			if (xmlAttribute != null)
			{
				num = int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture);
			}
			ULS.SendTraceTag(943208052u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "current MaxControl: " + num.ToString(CultureInfo.InvariantCulture));
			if (num < 200)
			{
				xmlAttribute.Value = 200.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(943208053u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "new MaxControl: " + xmlAttribute.Value.ToString());
			}
		}
		ULS.SendTraceTag(943208054u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "exiting UpdateNumberOfMaxControlsInWebConfigXmlDocument");
	}

	internal static string GenerateRandomMachineKey()
	{
		byte[] array = new byte[32];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		StringBuilder stringBuilder = new StringBuilder(32);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			string value = string.Format(CultureInfo.InvariantCulture, "{0:X2}", new object[1] { b });
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	private static void ApplyActionToXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName)
	{
		ApplyActionToXmlDocument(xdAction, xd, sourceFileName, (SupportedXmlDocutmentActions)7);
	}

	private static void CheckMergedActionsConfiguration(XmlDocument xd, string sourceFileName, bool createMergedActionsConfiguration)
	{
		XmlNode xmlNode = xd.SelectSingleNode("configuration/configSections/sectionGroup[@name='SharePoint']/section[@name='MergedActions']");
		if (xmlNode == null)
		{
			XmlNode xmlNode2 = xd.SelectSingleNode("configuration/configSections/sectionGroup[@name='SharePoint']");
			if (xmlNode2 == null)
			{
				throw new InvalidDataException(SPResource.GetString("WebConfigInvalidElement", sourceFileName, "configuration/configSections/sectionGroup[@name='SharePoint']"));
			}
			if (createMergedActionsConfiguration)
			{
				xmlNode = xmlNode2.AppendChild(xd.CreateElement("section"));
				xmlNode.Attributes.Append(xd.CreateAttribute("name")).Value = "MergedActions";
				xmlNode.Attributes.Append(xd.CreateAttribute("type")).Value = "System.Configuration.SingleTagSectionHandler, System, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
			}
		}
	}

	private static XmlNode GetMergedActions(XmlDocument xd, bool createMergedActions)
	{
		XmlNode documentElement = xd.DocumentElement;
		XmlNode xmlNode = documentElement["SharePoint"];
		XmlNode xmlNode2 = null;
		if (createMergedActions && xmlNode == null)
		{
			xmlNode = documentElement.AppendChild(xd.CreateElement("SharePoint"));
		}
		if (xmlNode != null)
		{
			xmlNode2 = xmlNode["MergedActions"];
			if (createMergedActions && xmlNode2 == null)
			{
				xmlNode2 = xmlNode.AppendChild(xd.CreateElement("MergedActions"));
			}
		}
		return xmlNode2;
	}

	private static void ApplyActionToXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName, SupportedXmlDocutmentActions supportedActions)
	{
		bool flag = (supportedActions & SupportedXmlDocutmentActions.Add) == SupportedXmlDocutmentActions.Add;
		bool flag2 = (supportedActions & SupportedXmlDocutmentActions.Remove) == SupportedXmlDocutmentActions.Remove;
		bool flag3 = (supportedActions & SupportedXmlDocutmentActions.Update) == SupportedXmlDocutmentActions.Update;
		XmlNodeList childNodes = xdAction.DocumentElement.ChildNodes;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
		xmlNamespaceManager.AddNamespace("ns", "urn:schemas-microsoft-com:asm.v1");
		CheckMergedActionsConfiguration(xd, sourceFileName, createMergedActionsConfiguration: true);
		XmlNode mergedActions = GetMergedActions(xd, createMergedActions: true);
		Dictionary<Guid, bool> dictionary = ExtractMergedActionIds(xd);
		foreach (XmlNode item in childNodes)
		{
			Guid guid = Guid.Empty;
			XmlAttribute xmlAttribute = item.Attributes["id"];
			if (xmlAttribute != null)
			{
				try
				{
					string value = xmlAttribute.Value;
					guid = new Guid(value);
					if (dictionary.ContainsKey(guid))
					{
						ULS.SendTraceTag(943208055u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Action {0} from {1} has already been applied to the web.config and will be bypassed.", value, sourceFileName);
						continue;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208056u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while processing {0} for existing web.config merge actions.  The action may be reapplied to the web.config, causing duplicate data: {1}", sourceFileName, ex.Message);
					guid = Guid.Empty;
				}
			}
			else
			{
				ULS.SendTraceTag(943208057u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An action in {0} does not contain an id attribute with a unique guid value.  This action may be performed repeatedly, causing duplicate entries in the web.config.", sourceFileName);
			}
			if (item.NodeType != XmlNodeType.Element)
			{
				ULS.SendTraceTag(1681091937u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because it is not an Xml element.", guid.ToString(), sourceFileName);
				continue;
			}
			if (item.Attributes["path"] == null)
			{
				ULS.SendTraceTag(1681091938u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because it does not have a path attribute.", guid.ToString(), sourceFileName);
				continue;
			}
			string value2 = item.Attributes["path"].Value;
			XmlNode xmlNode2 = xd.SelectSingleNode(value2, xmlNamespaceManager);
			if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
			{
				if (item.Name != "remove")
				{
					ULS.SendTraceTag(1681091939u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the path {2} does not exist. You can create the path node and rerun the merge to apply this action.", guid.ToString(), sourceFileName, value2);
					continue;
				}
			}
			else if (item.Name == "add")
			{
				if (!flag)
				{
					ULS.SendTraceTag(1681091940u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support additions.", guid.ToString(), sourceFileName);
					continue;
				}
				HashSet<string> hashSet = new HashSet<string>();
				foreach (XmlNode childNode in xmlNode2.ChildNodes)
				{
					if (childNode.Attributes.Count == 0)
					{
						hashSet.Add(childNode.Name);
					}
				}
				foreach (XmlNode childNode2 in item.ChildNodes)
				{
					if (childNode2.HasChildNodes || childNode2.Attributes.Count != 0 || !hashSet.Contains(childNode2.Name))
					{
						xmlNode2.AppendChild(xd.ImportNode(childNode2, deep: true));
					}
				}
			}
			else if (item.Name == "remove")
			{
				if (xmlNode2.ParentNode != null)
				{
					if (!flag2)
					{
						ULS.SendTraceTag(1681091941u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support removing nodes.", guid.ToString(), sourceFileName);
						continue;
					}
					XmlNode parentNode = xmlNode2.ParentNode;
					parentNode.RemoveChild(xmlNode2);
				}
			}
			else
			{
				if (!(item.Name == "update"))
				{
					ULS.SendTraceTag(1681091943u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the action type '{2}' is not supported.", guid.ToString(), sourceFileName, item.Name);
					continue;
				}
				if (!flag3)
				{
					ULS.SendTraceTag(1681091942u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support updating nodes.", guid.ToString(), sourceFileName);
					continue;
				}
				foreach (XmlNode childNode3 in item.ChildNodes)
				{
					XmlNode node = xmlNode2.SelectSingleNode(childNode3.Name);
					foreach (XmlAttribute attribute in childNode3.Attributes)
					{
						SPGlobal.SetNamedStringItem(xd, node, attribute.Name, attribute.Value);
					}
				}
			}
			if (guid != Guid.Empty)
			{
				XmlNode xmlNode6 = mergedActions.AppendChild(xd.CreateElement("Action"));
				XmlAttribute xmlAttribute3 = xd.CreateAttribute("id");
				xmlAttribute3.Value = guid.ToString();
				xmlNode6.Attributes.Append(xmlAttribute3);
				XmlAttribute xmlAttribute4 = xd.CreateAttribute("sourceFile");
				xmlAttribute4.Value = sourceFileName;
				xmlNode6.Attributes.Append(xmlAttribute4);
				dictionary[guid] = true;
			}
		}
	}

	private static void RemoveActionFromXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName)
	{
		bool flag = false;
		XmlNodeList childNodes = xdAction.DocumentElement.ChildNodes;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
		xmlNamespaceManager.AddNamespace("ns", "urn:schemas-microsoft-com:asm.v1");
		foreach (XmlNode item in childNodes)
		{
			if (item.NodeType == XmlNodeType.Element && item.Name != "remove")
			{
				throw new InvalidDataException("Cannot remove configuration elements that are not of type 'remove'");
			}
			XmlAttribute xmlAttribute = item.Attributes["id"];
			if (xmlAttribute != null)
			{
				flag = true;
			}
		}
		XmlNode mergedActions = GetMergedActions(xd, createMergedActions: false);
		if (flag && mergedActions == null)
		{
			ULS.SendTraceTag(963129959u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An action in {0} contain an id attribute but there are no actions to undo in the web.config.", sourceFileName);
			return;
		}
		Dictionary<Guid, bool> dictionary = ExtractMergedActionIds(xd);
		foreach (XmlNode item2 in childNodes)
		{
			Guid guid = Guid.Empty;
			XmlAttribute xmlAttribute2 = item2.Attributes["id"];
			if (xmlAttribute2 != null)
			{
				string value = xmlAttribute2.Value;
				guid = new Guid(value);
				if (!dictionary.ContainsKey(guid))
				{
					continue;
				}
			}
			if (item2.NodeType == XmlNodeType.Element && item2.Attributes["path"] != null)
			{
				string value2 = item2.Attributes["path"].Value;
				XmlNode xmlNode3 = xd.SelectSingleNode(value2, xmlNamespaceManager);
				if (xmlNode3 != null && xmlNode3.NodeType == XmlNodeType.Element && xmlNode3.ParentNode != null)
				{
					XmlNode parentNode = xmlNode3.ParentNode;
					parentNode.RemoveChild(xmlNode3);
				}
			}
			if (guid != Guid.Empty)
			{
				XmlNode xmlNode4 = mergedActions.SelectSingleNode("Action[@id='" + guid.ToString() + "']");
				xmlNode4?.ParentNode.RemoveChild(xmlNode4);
				dictionary[guid] = false;
			}
		}
	}

	internal static void MergeWebConfig(XmlDocument xdWebConfig)
	{
		MergeWebConfig(xdWebConfig, "webconfig.*.xml");
	}

	internal static void MergeWebConfig(XmlDocument xdWebConfig, string fileMask)
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
		DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
		FileInfo[] files = directoryInfo.GetFiles(fileMask);
		if (files.Length != 0)
		{
			EnsureSystemWebServerSection(xdWebConfig);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileInfo.FullName);
				ApplyActionToXmlDocument(xmlDocument, xdWebConfig, fileInfo.FullName);
			}
		}
	}

	internal static bool EnsureSystemWebServerSection(XmlDocument xdWebConfig)
	{
		bool bChangesMade = false;
		EnsureElement(xdWebConfig, new string[3] { "configuration", "system.webServer", "modules" }, ref bChangesMade);
		EnsureElement(xdWebConfig, new string[3] { "configuration", "system.webServer", "handlers" }, ref bChangesMade);
		return bChangesMade;
	}

	private static Dictionary<Guid, bool> ExtractMergedActionIds(XmlDocument doc)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		XmlNode xmlNode = doc.DocumentElement["SharePoint"];
		if (xmlNode == null)
		{
			return dictionary;
		}
		XmlNode xmlNode2 = xmlNode["MergedActions"];
		if (xmlNode2 == null)
		{
			return dictionary;
		}
		foreach (XmlNode childNode in xmlNode2.ChildNodes)
		{
			try
			{
				XmlAttribute xmlAttribute = childNode.Attributes["id"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					Guid key = new Guid(value);
					dictionary[key] = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943208058u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An unexpected exception occured while attempting to parse a web.config file for merged actions.  Duplicate actions may be performed on the web.config file.  The exception contained the following additional information: {0}.", ex.Message);
			}
		}
		return dictionary;
	}

	internal static void UpdateMachineKeysInWebConfigXmlDocument(XmlDocument xdWebConfig, string srcFile, string strValidationKey, string strDecryptionKey)
	{
		XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
		if (xmlNodeList.Count != 1)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", srcFile));
		}
		XmlNode xmlNode = xmlNodeList[0];
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
		if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", srcFile, "machineKey"));
		}
		if (strValidationKey != null && strDecryptionKey != null)
		{
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlNode.AppendChild(xdWebConfig.CreateElement("machineKey"));
			}
			XmlElement xmlElement = (XmlElement)xmlNode2;
			xmlElement.SetAttribute("validationKey", strValidationKey);
			xmlElement.SetAttribute("decryptionKey", strDecryptionKey);
			xmlElement.SetAttribute("validation", "HMACSHA256");
		}
	}

	internal static void UpdateMachineKeysInWebConfigXmlDocumentForEncryptedAndUnencrypted(XmlDocument xdWebConfig, string srcFile, string strValidationKey, string strDecryptionKey)
	{
		XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
		if (xmlNodeList.Count != 1)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", srcFile));
		}
		XmlNode xmlNode = xmlNodeList[0];
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
		if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", srcFile, "machineKey"));
		}
		if (strValidationKey != null && strDecryptionKey != null)
		{
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlNode.AppendChild(xdWebConfig.CreateElement("machineKey"));
			}
			xmlNode2.RemoveAll();
			XmlElement xmlElement = (XmlElement)xmlNode2;
			xmlElement.SetAttribute("validationKey", strValidationKey);
			xmlElement.SetAttribute("decryptionKey", strDecryptionKey);
			xmlElement.SetAttribute("validation", "HMACSHA256");
		}
	}

	internal static void GetMachineKeysFromWebConfigXmlDocument(XmlDocument xdWebConfig, out string strValidationKey, out string strDecryptionKey, out string validation)
	{
		XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
		if (xmlNodeList.Count != 1)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", string.Empty));
		}
		XmlNode xmlNode = xmlNodeList[0];
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
		if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
		{
			throw new SPException(SPResource.GetString("WebConfigInvalidElement", string.Empty, "machineKey"));
		}
		if (xmlNode2 == null)
		{
			strValidationKey = (strDecryptionKey = (validation = string.Empty));
			return;
		}
		XmlElement xmlElement = (XmlElement)xmlNode2;
		strValidationKey = xmlElement.GetAttribute("validationKey");
		strDecryptionKey = xmlElement.GetAttribute("decryptionKey");
		validation = xmlElement.GetAttribute("validation");
	}

	internal static bool EnsureRemoveEntry(XmlDocument xd, string xpath, string name)
	{
		bool bChangesMade = false;
		XmlNode xmlNode = xd.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "{0}/remove[@name='{1}']", new object[2] { xpath, name }));
		if (xmlNode == null)
		{
			string[] parentNodes = xpath.Split('/');
			XmlNode xmlNode2 = EnsureElement(xd, parentNodes, ref bChangesMade);
			XmlDocumentFragment xmlDocumentFragment = xd.CreateDocumentFragment();
			xmlDocumentFragment.InnerXml = "<remove name=\"" + name + "\" />";
			xmlNode2.PrependChild(xmlDocumentFragment);
			bChangesMade = true;
		}
		return bChangesMade;
	}

	internal static bool EnsureRequestFilteringSettings(XmlDocument xdWebConfig, bool bForce)
	{
		bool bChangesMade = false;
		if (!(EnsureElement(xdWebConfig, new string[4] { "configuration", "system.webServer", "security", "requestFiltering" }, ref bChangesMade) is XmlElement xmlElement))
		{
			return false;
		}
		if (!(EnsureElement(xmlElement, new string[1] { "requestLimits" }, ref bChangesMade) is XmlElement xe))
		{
			return false;
		}
		SetAttributeIfMissing(xmlElement, "allowDoubleEscaping", "true", bForce, ref bChangesMade);
		SetAttributeIfMissing(xe, "maxAllowedContentLength", int.MaxValue.ToString(CultureInfo.InvariantCulture), bForce, ref bChangesMade);
		if (!(EnsureElement(xmlElement, new string[2] { "fileExtensions", "clear" }, ref bChangesMade) is XmlElement))
		{
			return false;
		}
		if (!(EnsureElement(xmlElement, new string[2] { "hiddenSegments", "clear" }, ref bChangesMade) is XmlElement))
		{
			return false;
		}
		return bChangesMade;
	}

	internal static bool ValidateRequestFilteringSettings(XmlDocument xdWebConfig)
	{
		if (!(xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/@allowDoubleEscaping") is XmlAttribute xmlAttribute))
		{
			return false;
		}
		bool result = false;
		if (!bool.TryParse(xmlAttribute.Value, out result))
		{
			return false;
		}
		if (!result)
		{
			return false;
		}
		if (!(xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/requestLimits/@maxAllowedContentLength") is XmlAttribute xmlAttribute2))
		{
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(xmlAttribute2.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
		{
			return false;
		}
		if (result2 != int.MaxValue)
		{
			return false;
		}
		if (!(xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/fileExtensions/clear") is XmlElement))
		{
			return false;
		}
		if (!(xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/hiddenSegments/clear") is XmlElement))
		{
			return false;
		}
		return true;
	}

	private static XmlNode EnsureElement(XmlNode xnRoot, string[] parentNodes, ref bool bChangesMade)
	{
		XmlDocument xmlDocument = ((xnRoot is XmlDocument xmlDocument2) ? xmlDocument2 : xnRoot.OwnerDocument);
		XmlNode xmlNode = xnRoot;
		foreach (string text in parentNodes)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
			if (xmlNode2 == null)
			{
				XmlElement newChild = xmlDocument.CreateElement(text);
				xmlNode2 = xmlNode.AppendChild(newChild);
				bChangesMade = true;
			}
			xmlNode = xmlNode2;
		}
		return xmlNode;
	}

	internal static bool EnsureElement(XmlNode xnRoot, string[] parentNodes, string elementTagName, Dictionary<string, string> matchAttributes, Dictionary<string, string> setAttributes)
	{
		bool bChangesMade = false;
		XmlNode xmlNode = EnsureElement(xnRoot, parentNodes, ref bChangesMade);
		string text = string.Empty;
		if (matchAttributes != null && matchAttributes.Count > 0)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> matchAttribute in matchAttributes)
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "@{0}='{1}'", new object[2] { matchAttribute.Key, matchAttribute.Value }));
			}
			text = "[" + string.Join(" and ", list.ToArray()) + "]";
		}
		XmlElement xmlElement = xmlNode.SelectSingleNode(elementTagName + text) as XmlElement;
		if (xmlElement == null)
		{
			XmlDocument xmlDocument = (xnRoot as XmlDocument) ?? xnRoot.OwnerDocument;
			xmlElement = xmlDocument.CreateElement(elementTagName);
			if (matchAttributes != null)
			{
				foreach (KeyValuePair<string, string> matchAttribute2 in matchAttributes)
				{
					xmlElement.SetAttribute(matchAttribute2.Key, matchAttribute2.Value);
				}
			}
			xmlNode.AppendChild(xmlElement);
			bChangesMade = true;
		}
		if (setAttributes != null)
		{
			foreach (KeyValuePair<string, string> setAttribute in setAttributes)
			{
				if (string.CompareOrdinal(setAttribute.Value, xmlElement.GetAttribute(setAttribute.Key)) != 0)
				{
					xmlElement.SetAttribute(setAttribute.Key, setAttribute.Value);
					bChangesMade = true;
				}
			}
		}
		return bChangesMade;
	}

	private static void SetAttributeIfMissing(XmlElement xe, string sAttributeName, string sAttributeValue, bool bForce, ref bool bChangesMade)
	{
		string attribute = xe.GetAttribute(sAttributeName);
		if (string.IsNullOrEmpty(attribute) || (bForce && string.Compare(sAttributeValue, attribute, StringComparison.Ordinal) != 0))
		{
			xe.SetAttribute(sAttributeName, sAttributeValue);
			bChangesMade = true;
		}
	}
}
