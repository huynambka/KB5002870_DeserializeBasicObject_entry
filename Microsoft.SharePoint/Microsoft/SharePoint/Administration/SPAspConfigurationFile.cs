using System;
using System.Collections;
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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200074E RID: 1870
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static class SPAspConfigurationFile
	{
		// Token: 0x060048DE RID: 18654 RVA: 0x0023B124 File Offset: 0x00239324
		internal static void Copy(FileInfo srcFile, DirectoryInfo destDir, string validationKey, string decryptionKey, bool bMergeWebConfig, bool bBackupExistingFile)
		{
			ULS.SendTraceTag(943208046U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "entering SPAspConfigurationFile.Copy");
			FileInfo fileInfo = new FileInfo(destDir.ToString() + "\\web.config");
			ULS.SendTraceTag(943208047U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "srcFile: " + srcFile.ToString() });
			ULS.SendTraceTag(943208048U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "destFile: " + fileInfo.ToString() });
			if (bBackupExistingFile && fileInfo.Exists)
			{
				try
				{
					DateTime now = DateTime.Now;
					string text = string.Format(CultureInfo.InvariantCulture, "{0}web_{1}_{2}_{3}_{4}_{5}.config", new object[]
					{
						destDir.ToString(),
						now.Year,
						now.Month,
						now.Day,
						now.Hour,
						now.Minute
					});
					fileInfo.CopyTo(text, true);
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
			SPAspConfigurationFile.UpdateMachineKeysInWebConfigXmlDocument(xmlDocument, srcFile.ToString(), validationKey, decryptionKey);
			SPAspConfigurationFile.UpdateNumberOfMaxControlsInWebConfigXmlDocument(xmlDocument);
			if (bMergeWebConfig)
			{
				ULS.SendTraceTag(4318924U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPAspConfigurationFile.Copy: Merging web.config for file '{0}'.", new object[] { srcFile.ToString() });
				SPAspConfigurationFile.MergeWebConfig(xmlDocument);
			}
			xmlDocument.Save(fileInfo.ToString());
			ULS.SendTraceTag(943208049U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "exiting SPAspConfigurationFile.Copy");
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x0023B318 File Offset: 0x00239518
		internal static void SetValidationDecryptionKeys(DirectoryInfo destDir, string validationKey, string decryptionKey)
		{
			FileInfo fileInfo = new FileInfo(destDir.ToString() + "\\web.config");
			ULS.SendTraceTag(4318925U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "webConfigFile: " + fileInfo.ToString() });
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fileInfo.ToString());
			SPAspConfigurationFile.UpdateMachineKeysInWebConfigXmlDocument(xmlDocument, fileInfo.ToString(), validationKey, decryptionKey);
			xmlDocument.Save(fileInfo.ToString());
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x0023B398 File Offset: 0x00239598
		internal static void UpdateAuthorizationInWebConfigXmlDocument(XmlDocument xdWebConfig, string srcFile)
		{
			XmlElement xmlElement = xdWebConfig.CreateElement("authorization");
			XmlElement xmlElement2 = xdWebConfig.CreateElement("allow");
			xmlElement2.SetAttribute("roles", new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null).Translate(typeof(NTAccount)).Value);
			xmlElement.AppendChild(xmlElement2);
			NTAccount ntaccount = SPServer.AdminProcessGroup;
			XmlElement xmlElement3 = xdWebConfig.CreateElement("allow");
			xmlElement3.SetAttribute("roles", ntaccount.Value);
			xmlElement.AppendChild(xmlElement3);
			XmlElement xmlElement4 = xdWebConfig.CreateElement("allow");
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
			ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			xmlElement4.SetAttribute("roles", ntaccount.Value);
			xmlElement.AppendChild(xmlElement4);
			XmlElement xmlElement5 = xdWebConfig.CreateElement("deny");
			xmlElement5.SetAttribute("users", "*");
			xmlElement.AppendChild(xmlElement5);
			XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
			if (xmlNodeList.Count != 1)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", new object[] { srcFile }));
			}
			XmlNode xmlNode = xmlNodeList[0];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("authorization");
			if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[] { srcFile, "authorization" }));
			}
			if (xmlNode2 != null)
			{
				xmlNode.ReplaceChild(xmlElement, xmlNode2);
				return;
			}
			xmlNode.AppendChild(xmlElement);
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x0023B534 File Offset: 0x00239734
		internal static void EnsureOwssvrHandler(SPIisSettings settings)
		{
			FileInfo fileInfo = new FileInfo(settings.Path.ToString() + "\\web.config");
			string text = fileInfo.ToString();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			if (SPAspConfigurationFile.EnsureOwssvrHandler(xmlDocument))
			{
				xmlDocument.Save(text);
			}
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x0023B580 File Offset: 0x00239780
		internal static bool EnsureOwssvrHandler(XmlDocument xdWebConfig)
		{
			bool flag = false;
			XmlNode xmlNode = xdWebConfig.SelectSingleNode("configuration");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("system.webServer");
			if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
			{
				xmlNode.AppendChild(xdWebConfig.CreateElement("system.webServer"));
				flag = true;
				xmlNode2 = xmlNode.SelectSingleNode("system.webServer");
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("handlers");
			if (xmlNode3 == null || xmlNode3.NodeType != XmlNodeType.Element)
			{
				xmlNode2.AppendChild(xdWebConfig.CreateElement("handlers"));
				flag = true;
				xmlNode3 = xmlNode2.SelectSingleNode("handlers");
			}
			if (SPAspConfigurationFile.AddHandler(xdWebConfig, xmlNode3, "OwssvrHandler", "_vti_bin/owssvr.dll", "isapi\\owssvr.dll", null, null, null))
			{
				flag = true;
			}
			if (SPAspConfigurationFile.AddHandler(xdWebConfig, xmlNode3, "AuthorHandler", "_vti_bin/_vti_aut/author.dll", "isapi\\_vti_aut\\author.dll", "File", "Execute", "true"))
			{
				flag = true;
			}
			if (SPAspConfigurationFile.AddHandler(xdWebConfig, xmlNode3, "AdminHandler", "_vti_bin/_vti_adm/admin.dll", "isapi\\_vti_adm\\admin.dll", "File", "Execute", "true"))
			{
				flag = true;
			}
			if (SPAspConfigurationFile.AddHandler(xdWebConfig, xmlNode3, "ShtmlHandler", "_vti_bin/shtml.dll", "isapi\\shtml.dll", "File", "Execute", "true"))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x0023B6A4 File Offset: 0x002398A4
		private static bool AddHandler(XmlDocument xdWebConfig, XmlNode xnHandlers, string handlerName, string handlerPath, string setupPath, string resourceType, string requireAccess, string allowPathInfo)
		{
			bool flag = false;
			XmlNode xmlNode = xnHandlers.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "add[@name='{0}']", new object[] { handlerName }));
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
				flag = true;
				ULS.SendTraceTag(4773791U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Added the {0} handler entry node.", new object[] { handlerName });
			}
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(setupPath);
			if (!SPUtility.StsCompareStrings(xmlElement.GetAttribute("scriptProcessor"), currentGenericSetupPath))
			{
				xmlElement.SetAttribute("scriptProcessor", currentGenericSetupPath);
				flag = true;
				ULS.SendTraceTag(4773792U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Set the scriptProcessor path for the {0} handler entry.", new object[] { handlerName });
			}
			return flag;
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x0023B7F4 File Offset: 0x002399F4
		private static string GetZoneLogonUrl(Uri responseUri, SPIisSettings settings, bool includeFullPath)
		{
			string text;
			if (settings.UseClaimsAuthentication)
			{
				if (null != settings.ClaimsAuthenticationRedirectionUrl)
				{
					text = settings.ClaimsAuthenticationRedirectionUrl.ToString();
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}_login/default.aspx", new object[] { includeFullPath ? responseUri.ToString() : "/" });
				}
			}
			else
			{
				text = "/_layouts/login.aspx";
			}
			return text;
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x0023B85C File Offset: 0x00239A5C
		private static void AddXmlIfMissing(XmlDocument webConfig, string parentNodePath, string nodeSubPathFromParent, string xlmToAdd)
		{
			if (!(webConfig.SelectSingleNode(parentNodePath + "/" + nodeSubPathFromParent) is XmlElement))
			{
				XmlDocumentFragment xmlDocumentFragment = webConfig.CreateDocumentFragment();
				XmlNode xmlNode;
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

		// Token: 0x060048E6 RID: 18662 RVA: 0x0023B8C8 File Offset: 0x00239AC8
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
				throw new FileNotFoundException(SPResource.GetString("FileNotFoundExceptionMessage", new object[] { fileInfo.FullName }));
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fileInfo.FullName);
			if (useClaimsAuthentication)
			{
				SPAspConfigurationFile.AddXmlIfMissing(webConfig, "configuration/system.web", "membership", "<membership><providers></providers></membership>");
				SPAspConfigurationFile.AddXmlIfMissing(webConfig, "configuration/system.web", "roleManager", "<roleManager><providers></providers></roleManager>");
				SPAspConfigurationFile.AddXmlIfMissing(webConfig, "configuration/system.web/membership", "providers", "<providers></providers>");
				SPAspConfigurationFile.AddXmlIfMissing(webConfig, "configuration/system.web/roleManager", "providers", "<providers></providers>");
				SPAspConfigurationFile.ApplyActionToXmlDocument(xmlDocument, webConfig, fileInfo.FullName);
				XmlElement xmlElement = webConfig.SelectSingleNode("configuration/system.web/roleManager") as XmlElement;
				xmlElement.SetAttribute("defaultProvider", "c");
				xmlElement.SetAttribute("enabled", "true");
				xmlElement.SetAttribute("cacheRolesInCookie", "false");
				XmlElement xmlElement2 = webConfig.SelectSingleNode("configuration/system.web/membership") as XmlElement;
				xmlElement2.SetAttribute("defaultProvider", "i");
				return;
			}
			SPAspConfigurationFile.RemoveActionFromXmlDocument(xmlDocument, webConfig, fileInfo.FullName);
			XmlElement xmlElement3 = webConfig.SelectSingleNode("configuration/system.web/roleManager") as XmlElement;
			if (xmlElement3 != null)
			{
				xmlElement3.RemoveAttribute("defaultProvider");
				xmlElement3.RemoveAttribute("enabled");
				xmlElement3.RemoveAttribute("cacheRolesInCookie");
			}
			XmlElement xmlElement4 = webConfig.SelectSingleNode("configuration/system.web/membership") as XmlElement;
			if (xmlElement4 != null)
			{
				xmlElement4.RemoveAttribute("defaultProvider");
			}
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x0023BA84 File Offset: 0x00239C84
		internal static void ApplyZoneSettingsToWebConfig(Uri responseUri, SPIisSettings settings)
		{
			FileInfo fileInfo = new FileInfo(settings.Path.ToString() + "\\web.config");
			string text = fileInfo.ToString();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("configuration/system.web");
			XmlNode xmlNode = xmlNodeList[0];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("authentication");
			if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[] { fileInfo, "authentication" }));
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
				XmlElement xmlElement2;
				if (xmlNode3 == null)
				{
					xmlDocumentFragment.InnerXml = string.Format(CultureInfo.InvariantCulture, "<forms loginUrl=\"{0}\" />", new object[] { SPAspConfigurationFile.GetZoneLogonUrl(responseUri, settings, false) });
					xmlElement.AppendChild(xmlDocumentFragment);
				}
				else if ((xmlElement2 = xmlNode3 as XmlElement) != null)
				{
					xmlElement2.SetAttribute("loginUrl", SPAspConfigurationFile.GetZoneLogonUrl(responseUri, settings, false));
				}
			}
			else
			{
				xmlElement.SetAttribute("mode", "None");
			}
			XmlNode xmlNode4 = xmlNode.SelectSingleNode("authorization");
			if (xmlNode4 == null || xmlNode4.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[] { fileInfo, "authorization" }));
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
				SPAspConfigurationFile.EnsureElement(xmlDocument, new string[] { "configuration", "appSettings" }, "add", new Dictionary<string, string> { { "key", "aspnet:AllowAnonymousImpersonation" } }, new Dictionary<string, string> { { "value", "true" } });
			}
			SPAspConfigurationFile.ApplyClaimAuthConfigurationSectionToWebConfig(settings, xmlDocument);
			xmlDocument.Save(text);
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x0023BD54 File Offset: 0x00239F54
		internal static void UpdateNumberOfMaxControlsInWebConfigXmlDocument(XmlDocument xdWebConfig)
		{
			ULS.SendTraceTag(943208051U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "entering UpdateNumberOfMaxControlsInWebConfigXmlDocument");
			SPUtility.GetCurrentGenericSetupPath("config");
			XmlNode xmlNode = xdWebConfig.SelectSingleNode("configuration/SharePoint/SafeMode");
			XmlElement xmlElement = xmlNode as XmlElement;
			if (xmlElement != null)
			{
				int num = 0;
				XmlAttribute xmlAttribute = xmlNode.Attributes["MaxControls"];
				if (xmlAttribute != null)
				{
					num = int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture);
				}
				ULS.SendTraceTag(943208052U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "current MaxControl: " + num.ToString(CultureInfo.InvariantCulture) });
				if (num < 200)
				{
					xmlAttribute.Value = 200.ToString(CultureInfo.InvariantCulture);
					ULS.SendTraceTag(943208053U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "new MaxControl: " + xmlAttribute.Value.ToString() });
				}
			}
			ULS.SendTraceTag(943208054U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "exiting UpdateNumberOfMaxControlsInWebConfigXmlDocument" });
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x0023BE80 File Offset: 0x0023A080
		internal static string GenerateRandomMachineKey()
		{
			byte[] array = new byte[32];
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			rngcryptoServiceProvider.GetBytes(array);
			StringBuilder stringBuilder = new StringBuilder(32);
			foreach (byte b in array)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0:X2}", new object[] { b });
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x0023BEFA File Offset: 0x0023A0FA
		private static void ApplyActionToXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName)
		{
			SPAspConfigurationFile.ApplyActionToXmlDocument(xdAction, xd, sourceFileName, (SPAspConfigurationFile.SupportedXmlDocutmentActions)7);
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x0023BF08 File Offset: 0x0023A108
		private static void CheckMergedActionsConfiguration(XmlDocument xd, string sourceFileName, bool createMergedActionsConfiguration)
		{
			if (xd.SelectSingleNode("configuration/configSections/sectionGroup[@name='SharePoint']/section[@name='MergedActions']") == null)
			{
				XmlNode xmlNode = xd.SelectSingleNode("configuration/configSections/sectionGroup[@name='SharePoint']");
				if (xmlNode == null)
				{
					throw new InvalidDataException(SPResource.GetString("WebConfigInvalidElement", new object[] { sourceFileName, "configuration/configSections/sectionGroup[@name='SharePoint']" }));
				}
				if (createMergedActionsConfiguration)
				{
					XmlNode xmlNode2 = xmlNode.AppendChild(xd.CreateElement("section"));
					xmlNode2.Attributes.Append(xd.CreateAttribute("name")).Value = "MergedActions";
					xmlNode2.Attributes.Append(xd.CreateAttribute("type")).Value = "System.Configuration.SingleTagSectionHandler, System, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
				}
			}
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x0023BFB0 File Offset: 0x0023A1B0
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

		// Token: 0x060048ED RID: 18669 RVA: 0x0023C014 File Offset: 0x0023A214
		private static void ApplyActionToXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName, SPAspConfigurationFile.SupportedXmlDocutmentActions supportedActions)
		{
			bool flag = (supportedActions & SPAspConfigurationFile.SupportedXmlDocutmentActions.Add) == SPAspConfigurationFile.SupportedXmlDocutmentActions.Add;
			bool flag2 = (supportedActions & SPAspConfigurationFile.SupportedXmlDocutmentActions.Remove) == SPAspConfigurationFile.SupportedXmlDocutmentActions.Remove;
			bool flag3 = (supportedActions & SPAspConfigurationFile.SupportedXmlDocutmentActions.Update) == SPAspConfigurationFile.SupportedXmlDocutmentActions.Update;
			XmlNodeList childNodes = xdAction.DocumentElement.ChildNodes;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
			xmlNamespaceManager.AddNamespace("ns", "urn:schemas-microsoft-com:asm.v1");
			SPAspConfigurationFile.CheckMergedActionsConfiguration(xd, sourceFileName, true);
			XmlNode mergedActions = SPAspConfigurationFile.GetMergedActions(xd, true);
			Dictionary<Guid, bool> dictionary = SPAspConfigurationFile.ExtractMergedActionIds(xd);
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				Guid guid = Guid.Empty;
				XmlAttribute xmlAttribute = xmlNode.Attributes["id"];
				if (xmlAttribute != null)
				{
					try
					{
						string value = xmlAttribute.Value;
						guid = new Guid(value);
						if (dictionary.ContainsKey(guid))
						{
							ULS.SendTraceTag(943208055U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Action {0} from {1} has already been applied to the web.config and will be bypassed.", new object[] { value, sourceFileName });
							continue;
						}
						goto IL_0143;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943208056U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while processing {0} for existing web.config merge actions.  The action may be reapplied to the web.config, causing duplicate data: {1}", new object[] { sourceFileName, ex.Message });
						guid = Guid.Empty;
						goto IL_0143;
					}
					goto IL_011E;
				}
				goto IL_011E;
				IL_0143:
				if (xmlNode.NodeType != XmlNodeType.Element)
				{
					ULS.SendTraceTag(1681091937U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because it is not an Xml element.", new object[]
					{
						guid.ToString(),
						sourceFileName
					});
					continue;
				}
				if (xmlNode.Attributes["path"] == null)
				{
					ULS.SendTraceTag(1681091938U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because it does not have a path attribute.", new object[]
					{
						guid.ToString(),
						sourceFileName
					});
					continue;
				}
				string value2 = xmlNode.Attributes["path"].Value;
				XmlNode xmlNode2 = xd.SelectSingleNode(value2, xmlNamespaceManager);
				if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.Element)
				{
					if (xmlNode.Name != "remove")
					{
						ULS.SendTraceTag(1681091939U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the path {2} does not exist. You can create the path node and rerun the merge to apply this action.", new object[]
						{
							guid.ToString(),
							sourceFileName,
							value2
						});
						continue;
					}
				}
				else
				{
					if (xmlNode.Name == "add")
					{
						if (!flag)
						{
							ULS.SendTraceTag(1681091940U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support additions.", new object[]
							{
								guid.ToString(),
								sourceFileName
							});
							continue;
						}
						HashSet<string> hashSet = new HashSet<string>();
						foreach (object obj2 in xmlNode2.ChildNodes)
						{
							XmlNode xmlNode3 = (XmlNode)obj2;
							if (xmlNode3.Attributes.Count == 0)
							{
								hashSet.Add(xmlNode3.Name);
							}
						}
						using (IEnumerator enumerator3 = xmlNode.ChildNodes.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								object obj3 = enumerator3.Current;
								XmlNode xmlNode4 = (XmlNode)obj3;
								if (xmlNode4.HasChildNodes || xmlNode4.Attributes.Count != 0 || !hashSet.Contains(xmlNode4.Name))
								{
									xmlNode2.AppendChild(xd.ImportNode(xmlNode4, true));
								}
							}
							goto IL_0540;
						}
					}
					if (!(xmlNode.Name == "remove"))
					{
						if (xmlNode.Name == "update")
						{
							if (!flag3)
							{
								ULS.SendTraceTag(1681091942U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support updating nodes.", new object[]
								{
									guid.ToString(),
									sourceFileName
								});
								continue;
							}
							using (IEnumerator enumerator4 = xmlNode.ChildNodes.GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									object obj4 = enumerator4.Current;
									XmlNode xmlNode5 = (XmlNode)obj4;
									XmlNode xmlNode6 = xmlNode2.SelectSingleNode(xmlNode5.Name);
									foreach (object obj5 in xmlNode5.Attributes)
									{
										XmlAttribute xmlAttribute2 = (XmlAttribute)obj5;
										SPGlobal.SetNamedStringItem(xd, xmlNode6, xmlAttribute2.Name, xmlAttribute2.Value);
									}
								}
								goto IL_0540;
							}
						}
						ULS.SendTraceTag(1681091943U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the action type '{2}' is not supported.", new object[]
						{
							guid.ToString(),
							sourceFileName,
							xmlNode.Name
						});
						continue;
					}
					if (xmlNode2.ParentNode != null)
					{
						if (!flag2)
						{
							ULS.SendTraceTag(1681091941U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The action {0} in {1} cannot be performed because the xml document does not support removing nodes.", new object[]
							{
								guid.ToString(),
								sourceFileName
							});
							continue;
						}
						XmlNode parentNode = xmlNode2.ParentNode;
						parentNode.RemoveChild(xmlNode2);
					}
				}
				IL_0540:
				if (guid != Guid.Empty)
				{
					XmlNode xmlNode7 = mergedActions.AppendChild(xd.CreateElement("Action"));
					XmlAttribute xmlAttribute3 = xd.CreateAttribute("id");
					xmlAttribute3.Value = guid.ToString();
					xmlNode7.Attributes.Append(xmlAttribute3);
					XmlAttribute xmlAttribute4 = xd.CreateAttribute("sourceFile");
					xmlAttribute4.Value = sourceFileName;
					xmlNode7.Attributes.Append(xmlAttribute4);
					dictionary[guid] = true;
					continue;
				}
				continue;
				IL_011E:
				ULS.SendTraceTag(943208057U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An action in {0} does not contain an id attribute with a unique guid value.  This action may be performed repeatedly, causing duplicate entries in the web.config.", new object[] { sourceFileName });
				goto IL_0143;
			}
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x0023C698 File Offset: 0x0023A898
		private static void RemoveActionFromXmlDocument(XmlDocument xdAction, XmlDocument xd, string sourceFileName)
		{
			bool flag = false;
			XmlNodeList childNodes = xdAction.DocumentElement.ChildNodes;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
			xmlNamespaceManager.AddNamespace("ns", "urn:schemas-microsoft-com:asm.v1");
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name != "remove")
				{
					throw new InvalidDataException("Cannot remove configuration elements that are not of type 'remove'");
				}
				XmlAttribute xmlAttribute = xmlNode.Attributes["id"];
				if (xmlAttribute != null)
				{
					flag = true;
				}
			}
			XmlNode mergedActions = SPAspConfigurationFile.GetMergedActions(xd, false);
			if (flag && mergedActions == null)
			{
				ULS.SendTraceTag(963129959U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An action in {0} contain an id attribute but there are no actions to undo in the web.config.", new object[] { sourceFileName });
				return;
			}
			Dictionary<Guid, bool> dictionary = SPAspConfigurationFile.ExtractMergedActionIds(xd);
			foreach (object obj2 in childNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj2;
				Guid empty = Guid.Empty;
				XmlAttribute xmlAttribute2 = xmlNode2.Attributes["id"];
				if (xmlAttribute2 != null)
				{
					string value = xmlAttribute2.Value;
					empty = new Guid(value);
					if (!dictionary.ContainsKey(empty))
					{
						continue;
					}
				}
				if (xmlNode2.NodeType == XmlNodeType.Element && xmlNode2.Attributes["path"] != null)
				{
					string value2 = xmlNode2.Attributes["path"].Value;
					XmlNode xmlNode3 = xd.SelectSingleNode(value2, xmlNamespaceManager);
					if (xmlNode3 != null && xmlNode3.NodeType == XmlNodeType.Element && xmlNode3.ParentNode != null)
					{
						XmlNode parentNode = xmlNode3.ParentNode;
						parentNode.RemoveChild(xmlNode3);
					}
				}
				if (empty != Guid.Empty)
				{
					XmlNode xmlNode4 = mergedActions.SelectSingleNode("Action[@id='" + empty.ToString() + "']");
					if (xmlNode4 != null)
					{
						xmlNode4.ParentNode.RemoveChild(xmlNode4);
					}
					dictionary[empty] = false;
				}
			}
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x0023C8EC File Offset: 0x0023AAEC
		internal static void MergeWebConfig(XmlDocument xdWebConfig)
		{
			SPAspConfigurationFile.MergeWebConfig(xdWebConfig, "webconfig.*.xml");
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x0023C8FC File Offset: 0x0023AAFC
		internal static void MergeWebConfig(XmlDocument xdWebConfig, string fileMask)
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
			DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
			FileInfo[] files = directoryInfo.GetFiles(fileMask);
			if (files.Length == 0)
			{
				return;
			}
			SPAspConfigurationFile.EnsureSystemWebServerSection(xdWebConfig);
			foreach (FileInfo fileInfo in files)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileInfo.FullName);
				SPAspConfigurationFile.ApplyActionToXmlDocument(xmlDocument, xdWebConfig, fileInfo.FullName);
			}
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x0023C970 File Offset: 0x0023AB70
		internal static bool EnsureSystemWebServerSection(XmlDocument xdWebConfig)
		{
			bool flag = false;
			SPAspConfigurationFile.EnsureElement(xdWebConfig, new string[] { "configuration", "system.webServer", "modules" }, ref flag);
			SPAspConfigurationFile.EnsureElement(xdWebConfig, new string[] { "configuration", "system.webServer", "handlers" }, ref flag);
			return flag;
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x0023C9D4 File Offset: 0x0023ABD4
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
			foreach (object obj in xmlNode2.ChildNodes)
			{
				XmlNode xmlNode3 = (XmlNode)obj;
				try
				{
					XmlAttribute xmlAttribute = xmlNode3.Attributes["id"];
					if (xmlAttribute != null)
					{
						string value = xmlAttribute.Value;
						Guid guid = new Guid(value);
						dictionary[guid] = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208058U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An unexpected exception occured while attempting to parse a web.config file for merged actions.  Duplicate actions may be performed on the web.config file.  The exception contained the following additional information: {0}.", new object[] { ex.Message });
				}
			}
			return dictionary;
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x0023CACC File Offset: 0x0023ACCC
		internal static void UpdateMachineKeysInWebConfigXmlDocument(XmlDocument xdWebConfig, string srcFile, string strValidationKey, string strDecryptionKey)
		{
			XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
			if (xmlNodeList.Count != 1)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", new object[] { srcFile }));
			}
			XmlNode xmlNode = xmlNodeList[0];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
			if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[] { srcFile, "machineKey" }));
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

		// Token: 0x060048F4 RID: 18676 RVA: 0x0023CBA0 File Offset: 0x0023ADA0
		internal static void UpdateMachineKeysInWebConfigXmlDocumentForEncryptedAndUnencrypted(XmlDocument xdWebConfig, string srcFile, string strValidationKey, string strDecryptionKey)
		{
			XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
			if (xmlNodeList.Count != 1)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", new object[] { srcFile }));
			}
			XmlNode xmlNode = xmlNodeList[0];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
			if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[] { srcFile, "machineKey" }));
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

		// Token: 0x060048F5 RID: 18677 RVA: 0x0023CC7C File Offset: 0x0023AE7C
		internal static void GetMachineKeysFromWebConfigXmlDocument(XmlDocument xdWebConfig, out string strValidationKey, out string strDecryptionKey, out string validation)
		{
			XmlNodeList xmlNodeList = xdWebConfig.SelectNodes("configuration/system.web");
			if (xmlNodeList.Count != 1)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidSystemWebSection", new object[] { string.Empty }));
			}
			XmlNode xmlNode = xmlNodeList[0];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("machineKey");
			if (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
			{
				throw new SPException(SPResource.GetString("WebConfigInvalidElement", new object[]
				{
					string.Empty,
					"machineKey"
				}));
			}
			if (xmlNode2 == null)
			{
				string empty;
				validation = (empty = string.Empty);
				string text;
				strDecryptionKey = (text = empty);
				strValidationKey = text;
				return;
			}
			XmlElement xmlElement = (XmlElement)xmlNode2;
			strValidationKey = xmlElement.GetAttribute("validationKey");
			strDecryptionKey = xmlElement.GetAttribute("decryptionKey");
			validation = xmlElement.GetAttribute("validation");
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x0023CD54 File Offset: 0x0023AF54
		internal static bool EnsureRemoveEntry(XmlDocument xd, string xpath, string name)
		{
			bool flag = false;
			if (xd.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "{0}/remove[@name='{1}']", new object[] { xpath, name })) == null)
			{
				string[] array = xpath.Split(new char[] { '/' });
				XmlNode xmlNode = SPAspConfigurationFile.EnsureElement(xd, array, ref flag);
				XmlDocumentFragment xmlDocumentFragment = xd.CreateDocumentFragment();
				xmlDocumentFragment.InnerXml = "<remove name=\"" + name + "\" />";
				xmlNode.PrependChild(xmlDocumentFragment);
				flag = true;
			}
			return flag;
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x0023CDDC File Offset: 0x0023AFDC
		internal static bool EnsureRequestFilteringSettings(XmlDocument xdWebConfig, bool bForce)
		{
			bool flag = false;
			XmlElement xmlElement = SPAspConfigurationFile.EnsureElement(xdWebConfig, new string[] { "configuration", "system.webServer", "security", "requestFiltering" }, ref flag) as XmlElement;
			if (xmlElement == null)
			{
				return false;
			}
			XmlElement xmlElement2 = SPAspConfigurationFile.EnsureElement(xmlElement, new string[] { "requestLimits" }, ref flag) as XmlElement;
			if (xmlElement2 == null)
			{
				return false;
			}
			SPAspConfigurationFile.SetAttributeIfMissing(xmlElement, "allowDoubleEscaping", "true", bForce, ref flag);
			SPAspConfigurationFile.SetAttributeIfMissing(xmlElement2, "maxAllowedContentLength", int.MaxValue.ToString(CultureInfo.InvariantCulture), bForce, ref flag);
			return SPAspConfigurationFile.EnsureElement(xmlElement, new string[] { "fileExtensions", "clear" }, ref flag) is XmlElement && SPAspConfigurationFile.EnsureElement(xmlElement, new string[] { "hiddenSegments", "clear" }, ref flag) is XmlElement && flag;
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x0023CEE8 File Offset: 0x0023B0E8
		internal static bool ValidateRequestFilteringSettings(XmlDocument xdWebConfig)
		{
			XmlAttribute xmlAttribute = xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/@allowDoubleEscaping") as XmlAttribute;
			if (xmlAttribute == null)
			{
				return false;
			}
			bool flag = false;
			if (!bool.TryParse(xmlAttribute.Value, out flag))
			{
				return false;
			}
			if (!flag)
			{
				return false;
			}
			XmlAttribute xmlAttribute2 = xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/requestLimits/@maxAllowedContentLength") as XmlAttribute;
			if (xmlAttribute2 == null)
			{
				return false;
			}
			int num = 0;
			return int.TryParse(xmlAttribute2.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) && num == int.MaxValue && xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/fileExtensions/clear") is XmlElement && xdWebConfig.SelectSingleNode("configuration/system.webServer/security/requestFiltering/hiddenSegments/clear") is XmlElement;
		}

		// Token: 0x060048F9 RID: 18681 RVA: 0x0023CF90 File Offset: 0x0023B190
		private static XmlNode EnsureElement(XmlNode xnRoot, string[] parentNodes, ref bool bChangesMade)
		{
			XmlDocument xmlDocument = xnRoot as XmlDocument;
			xmlDocument = ((xmlDocument != null) ? xmlDocument : xnRoot.OwnerDocument);
			XmlNode xmlNode = xnRoot;
			foreach (string text in parentNodes)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
				if (xmlNode2 == null)
				{
					XmlElement xmlElement = xmlDocument.CreateElement(text);
					xmlNode2 = xmlNode.AppendChild(xmlElement);
					bChangesMade = true;
				}
				xmlNode = xmlNode2;
			}
			return xmlNode;
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x0023CFF4 File Offset: 0x0023B1F4
		internal static bool EnsureElement(XmlNode xnRoot, string[] parentNodes, string elementTagName, Dictionary<string, string> matchAttributes, Dictionary<string, string> setAttributes)
		{
			bool flag = false;
			XmlNode xmlNode = SPAspConfigurationFile.EnsureElement(xnRoot, parentNodes, ref flag);
			string text = string.Empty;
			if (matchAttributes != null && matchAttributes.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, string> keyValuePair in matchAttributes)
				{
					list.Add(string.Format(CultureInfo.InvariantCulture, "@{0}='{1}'", new object[] { keyValuePair.Key, keyValuePair.Value }));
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
					foreach (KeyValuePair<string, string> keyValuePair2 in matchAttributes)
					{
						xmlElement.SetAttribute(keyValuePair2.Key, keyValuePair2.Value);
					}
				}
				xmlNode.AppendChild(xmlElement);
				flag = true;
			}
			if (setAttributes != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair3 in setAttributes)
				{
					if (string.CompareOrdinal(keyValuePair3.Value, xmlElement.GetAttribute(keyValuePair3.Key)) != 0)
					{
						xmlElement.SetAttribute(keyValuePair3.Key, keyValuePair3.Value);
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x0023D1BC File Offset: 0x0023B3BC
		private static void SetAttributeIfMissing(XmlElement xe, string sAttributeName, string sAttributeValue, bool bForce, ref bool bChangesMade)
		{
			string attribute = xe.GetAttribute(sAttributeName);
			if (string.IsNullOrEmpty(attribute) || (bForce && string.Compare(sAttributeValue, attribute, StringComparison.Ordinal) != 0))
			{
				xe.SetAttribute(sAttributeName, sAttributeValue);
				bChangesMade = true;
			}
		}

		// Token: 0x04002D98 RID: 11672
		internal const string ValidationAlg = "HMACSHA256";

		// Token: 0x04002D99 RID: 11673
		internal const string WEB_CONFIG_PATH = "config";

		// Token: 0x04002D9A RID: 11674
		internal const int SupportedMaxAllowedContentLengthValue = 2147483647;

		// Token: 0x04002D9B RID: 11675
		internal const bool SupportedAllowDoubleEscapingValue = true;

		// Token: 0x04002D9C RID: 11676
		private const int nMaxControls = 200;

		// Token: 0x0200074F RID: 1871
		private enum SupportedXmlDocutmentActions
		{
			// Token: 0x04002D9E RID: 11678
			None,
			// Token: 0x04002D9F RID: 11679
			Add,
			// Token: 0x04002DA0 RID: 11680
			Remove,
			// Token: 0x04002DA1 RID: 11681
			Update = 4
		}
	}
}
