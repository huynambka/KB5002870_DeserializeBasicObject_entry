using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.2121.1000")]
internal class UpgradeWebConfig : SPWebConfigIisSiteAction
{
	private static string[] m_WssNameSpaces = new string[10] { "Microsoft.SharePoint", "Microsoft.SharePoint.WebPartPages", "Microsoft.SharePoint.WebControls", "Microsoft.SharePoint.ApplicationPages", "Microsoft.SharePoint.ApplicationPages.WebControls", "Microsoft.SharePoint.SoapServer", "Microsoft.SharePoint.Meetings", "Microsoft.SharePoint.Workflow", "Microsoft.SharePoint.Applications.GroupBoard.WebControls", "Microsoft.SharePoint.Applications.GroupBoard.WebPartPages" };

	private static string[] m_SearchNameSpaces = new string[2] { "Microsoft.SharePoint.Search.WebControls", "Microsoft.SharePoint.Search.Internal.WebControls" };

	private static string[] s_WssTypeNames = new string[10] { "ListViewWebPart", "ImageWebPart", "XsltListViewWebPart", "PageViewerWebPart", "TitleBarWebPart", "MembersWebPart", "PageViewerWebPart", "PictureLibrarySlideshowWebPart", "SPUserCodeWebPart", "ClientWebPart" };

	private static string[] s_WssOldTypeNames = new string[5] { "ListViewWebPart", "ImageWebPart", "PageViewerWebPart", "TitleBarWebPart", "MembersWebPart" };

	public override string Description => "Upgrade various components in application web.config so that they point to the latest version of Microsoft.SharePoint.dll.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467147u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		base.Log.InfoTag(2467148u, string.Format(CultureInfo.InvariantCulture, "Adding entries to safe control list."));
		if (EnsureSafeControlEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
		base.Log.InfoTag(2467149u, string.Format(CultureInfo.InvariantCulture, "Adding and fixing assembly redirection entries."));
		if (EnsureAssemblyRedirection(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
		base.Log.InfoTag(2467150u, string.Format(CultureInfo.InvariantCulture, "Fixing security policy file paths."));
		if (EnsureSecurityPolicyLevels(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
		base.Log.InfoTag(2467151u, string.Format(CultureInfo.InvariantCulture, "Fixing assembly versions."));
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/httpHandlers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/httpModules/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/compilation/assemblies/add", "assembly", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/compilation/expressionBuilders/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/configSections/sectionGroup/section", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/siteMap/providers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		if (FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/webParts/transformers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
		{
			base.AppWebConfigModified = true;
		}
		base.Log.InfoTag(2467152u, string.Format(CultureInfo.InvariantCulture, "Adding and fixing qualify assembly entries."));
		if (EnsureAssemblyQualify(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	private static bool EnsureAssemblyRedirection(XmlDocument webConfig)
	{
		bool result = false;
		Queue queue = new Queue();
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime");
		if (xmlNode == null)
		{
			XmlNode xmlNode2 = webConfig.SelectSingleNode("configuration");
			XmlNode refChild = webConfig.SelectSingleNode("configuration/system.web");
			xmlNode = webConfig.CreateNode(XmlNodeType.Element, "runtime", null);
			xmlNode2.InsertAfter(xmlNode, refChild);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xmlNode3 = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
		if (xmlNode3 == null)
		{
			queue.Clear();
			queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
			xmlNode3 = SPActionUtility.FillInXmlNode(webConfig, "assemblyBinding", queue);
			xmlNode.AppendChild(xmlNode3);
		}
		string text = null;
		XmlNode xmlNode4 = null;
		XmlNode xmlNode5 = null;
		string xpath = "//msasm:dependentAssembly";
		string xpath2 = "msasm:bindingRedirect";
		string[] wSSAssemblies = SPConstant.WSSAssemblies;
		foreach (string text2 in wSSAssemblies)
		{
			bool flag = true;
			string text3 = SPConstant.WSSCurrentStartBuildVersion.ToString();
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(xpath, xmlNamespaceManager);
			text = "msasm:assemblyIdentity[@name='" + text2 + "']";
			foreach (XmlNode item in xmlNodeList)
			{
				xmlNode4 = item.SelectSingleNode(text, xmlNamespaceManager);
				if (xmlNode4 == null || xmlNode4.ParentNode == null)
				{
					continue;
				}
				xmlNode5 = xmlNode4.ParentNode.SelectSingleNode(xpath2, xmlNamespaceManager);
				if (xmlNode5 != null)
				{
					XmlAttribute xmlAttribute = xmlNode5.Attributes["newVersion"];
					XmlAttribute xmlAttribute2 = xmlNode5.Attributes["oldVersion"];
					if (xmlAttribute2 != null && xmlAttribute2.Value == "12.0.0.0" && xmlAttribute != null && xmlAttribute.Value == "14.0.0.0")
					{
						xmlAttribute.Value = text3;
						result = true;
					}
					if (xmlAttribute2 != null && xmlAttribute2.Value == "14.0.0.0" && xmlAttribute != null && xmlAttribute.Value == text3)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
				XmlNode xmlNode7 = SPActionUtility.FillInXmlNode(webConfig, "dependentAssembly", queue);
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("name", text2));
				queue.Enqueue(new DictionaryEntry("publicKeyToken", "71e9bce111e9429c"));
				queue.Enqueue(new DictionaryEntry("culture", "neutral"));
				XmlNode newChild = SPActionUtility.FillInXmlNode(webConfig, "assemblyIdentity", queue);
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("oldVersion", "14.0.0.0"));
				queue.Enqueue(new DictionaryEntry("newVersion", SPConstant.WSSCurrentStartBuildVersion.ToString()));
				XmlNode newChild2 = SPActionUtility.FillInXmlNode(webConfig, "bindingRedirect", queue);
				xmlNode7.AppendChild(newChild);
				xmlNode7.AppendChild(newChild2);
				xmlNode3.AppendChild(xmlNode7);
				result = true;
			}
		}
		return result;
	}

	private bool FixAssemblyVersion(XmlDocument xmlDoc, string sxElement, string sxAttribute, string assembly, string oldVersion, string newVersion)
	{
		bool result = false;
		XmlNodeList xmlNodeList = xmlDoc.SelectNodes(sxElement);
		string text = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[3] { assembly, oldVersion, "71e9bce111e9429c" });
		string newValue = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[3] { assembly, newVersion, "71e9bce111e9429c" });
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes[sxAttribute];
			if (xmlAttribute != null && xmlAttribute.Value.IndexOf(text, StringComparison.InvariantCulture) != -1)
			{
				base.Log.InfoTag(2467153u, string.Format(CultureInfo.InvariantCulture, "Updating Assembly {0}, {1}, {2}, Version {3} -> {4}", sxElement, sxAttribute, assembly, oldVersion, newVersion));
				xmlAttribute.Value = xmlAttribute.Value.Replace(text, newValue);
				result = true;
			}
		}
		return result;
	}

	private string BuildSafeControlEntryKey(string assemblyAttrib, string namespaceAttrib, string typeAttrib)
	{
		string text = SPAssemblyLoader.AssemblyNameFromString(assemblyAttrib).ToString();
		string text2 = namespaceAttrib.Trim();
		string text3 = typeAttrib.Trim();
		return text + "|" + text2 + "|" + text3;
	}

	private void EnsureSafeControlEntry(XmlNode xnSafeControls, Hashtable safeEntries, string assemblyAttrib, string namespaceAttrib, string typeAttrib, bool safeDefaultvalue, ref bool bConfigChanged)
	{
		string key = BuildSafeControlEntryKey(assemblyAttrib, namespaceAttrib, typeAttrib);
		XmlNode xmlNode = safeEntries[key] as XmlNode;
		if (xmlNode == null)
		{
			Queue queue = new Queue();
			queue.Enqueue(new DictionaryEntry("Assembly", assemblyAttrib));
			queue.Enqueue(new DictionaryEntry("Namespace", namespaceAttrib));
			queue.Enqueue(new DictionaryEntry("TypeName", typeAttrib));
			queue.Enqueue(new DictionaryEntry("Safe", safeDefaultvalue.ToString()));
			queue.Enqueue(new DictionaryEntry("AllowRemoteDesigner", safeDefaultvalue.ToString()));
			queue.Enqueue(new DictionaryEntry("SafeAgainstScript", safeDefaultvalue.ToString()));
			xmlNode = SPActionUtility.FillInXmlNode(xnSafeControls.OwnerDocument, "SafeControl", queue);
			xnSafeControls.AppendChild(xmlNode);
			safeEntries[key] = xmlNode;
			bConfigChanged = true;
		}
	}

	private bool EnsureSafeControlEntries(XmlDocument xmlDoc)
	{
		bool bConfigChanged = false;
		try
		{
			XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/SharePoint/SafeControls");
			if (xmlNode != null)
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("SafeControl");
				Hashtable hashtable = new Hashtable();
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item.Attributes["Assembly"];
					XmlAttribute xmlAttribute2 = item.Attributes["Namespace"];
					XmlAttribute xmlAttribute3 = item.Attributes["TypeName"];
					if (xmlAttribute != null && xmlAttribute2 != null && xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !string.IsNullOrEmpty(xmlAttribute2.Value) && !string.IsNullOrEmpty(xmlAttribute3.Value))
					{
						hashtable[BuildSafeControlEntryKey(xmlAttribute.Value, xmlAttribute2.Value, xmlAttribute3.Value)] = item;
					}
				}
				string assemblyAttrib = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Search, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSCurrentStartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
				string assemblyAttrib2 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSCurrentStartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
				string assemblyAttrib3 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSv3StartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
				string assemblyAttrib4 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2] { "11.0.0.0", "71e9bce111e9429c" });
				string[] wssNameSpaces = m_WssNameSpaces;
				foreach (string namespaceAttrib in wssNameSpaces)
				{
					EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib2, namespaceAttrib, "*", safeDefaultvalue: true, ref bConfigChanged);
				}
				string[] searchNameSpaces = m_SearchNameSpaces;
				foreach (string namespaceAttrib2 in searchNameSpaces)
				{
					EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib, namespaceAttrib2, "*", safeDefaultvalue: true, ref bConfigChanged);
				}
				string[] array = s_WssTypeNames;
				foreach (string typeAttrib in array)
				{
					EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib2, "Microsoft.SharePoint.WebPartPages", typeAttrib, safeDefaultvalue: true, ref bConfigChanged);
				}
				string[] array2 = s_WssOldTypeNames;
				foreach (string typeAttrib2 in array2)
				{
					EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib3, "Microsoft.SharePoint.WebPartPages", typeAttrib2, safeDefaultvalue: true, ref bConfigChanged);
					EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib4, "Microsoft.SharePoint.WebPartPages", typeAttrib2, safeDefaultvalue: true, ref bConfigChanged);
				}
				EnsureSafeControlEntry(xmlNode, hashtable, "System.Web, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "Xml", safeDefaultvalue: false, ref bConfigChanged);
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Unexpected error updating SafeControl entries. {0}", new object[1] { ex.Message });
			base.Log.ErrorTag(2467154u, output);
		}
		return bConfigChanged;
	}

	private bool EnsureSecurityPolicyLevels(XmlDocument xmlDoc)
	{
		bool result = false;
		XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/system.web");
		XmlNode xmlNode2 = null;
		if (xmlNode != null)
		{
			xmlNode2 = xmlNode.SelectSingleNode("securityPolicy");
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlDoc.CreateNode(XmlNodeType.Element, "securityPolicy", null);
				xmlNode.AppendChild(xmlNode2);
				result = true;
			}
		}
		if (xmlNode2 == null)
		{
			string output = "Failed to create <securityPolicy> web.config element.";
			base.Log.WarningTag(2467155u, output);
		}
		XmlNode xmlNode3 = xmlDoc.SelectSingleNode("configuration/system.web/trust");
		if (xmlNode3 != null)
		{
			_ = xmlNode3.Attributes["level"]?.Value;
		}
		else if (xmlNode != null)
		{
			xmlNode3 = xmlDoc.CreateNode(XmlNodeType.Element, "trust", null);
			XmlAttribute xmlAttribute = xmlDoc.CreateAttribute(null, "level", null);
			xmlAttribute.Value = "WSS_Minimal";
			xmlNode3.Attributes.Append(xmlAttribute);
			xmlAttribute = xmlDoc.CreateAttribute(null, "originUrl", null);
			xmlAttribute.Value = "";
			xmlNode3.Attributes.Append(xmlAttribute);
			xmlNode.AppendChild(xmlNode3);
			result = true;
		}
		if (xmlNode3 == null)
		{
			string output2 = "Failed to create <trust> web.config element.";
			base.Log.WarningTag(2467156u, output2);
		}
		if (xmlNode2 != null && xmlNode3 != null)
		{
			string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("config");
			if (EnsureTrustLevelNode(xmlNode2, currentGenericSetupPath, "WSS_Medium", "wss_mediumtrust.config"))
			{
				result = true;
			}
			if (EnsureTrustLevelNode(xmlNode2, currentGenericSetupPath, "WSS_Minimal", "wss_minimaltrust.config"))
			{
				result = true;
			}
			XmlNodeList xmlNodeList = xmlNode2.SelectNodes("trustLevel");
			if (xmlNodeList != null)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute2 = item.Attributes["name"];
					if (xmlAttribute2 != null && !string.IsNullOrEmpty(xmlAttribute2.Value))
					{
						string value = xmlAttribute2.Value;
						if (string.Compare(value, "WSS_Medium", StringComparison.Ordinal) != 0 && string.Compare(value, "WSS_Minimal", StringComparison.Ordinal) != 0 && EnsureCustomTrustLevelUpgraded(value, item, currentGenericSetupPath))
						{
							result = true;
						}
					}
				}
			}
		}
		return result;
	}

	private bool EnsureCustomTrustLevelUpgraded(string trustLevelName, XmlNode xnTrustLevel, string strConfigPath)
	{
		bool result = false;
		string text = null;
		XmlAttribute xmlAttribute = xnTrustLevel.Attributes["policyFile"];
		if (xmlAttribute != null)
		{
			text = xmlAttribute.Value;
		}
		if (!string.IsNullOrEmpty(text) && !text.StartsWith(strConfigPath, StringComparison.OrdinalIgnoreCase))
		{
			XmlDocument xmlDocument = null;
			try
			{
				xmlDocument = new XmlDocument();
				xmlDocument.PreserveWhitespace = true;
				xmlDocument.Load(text);
			}
			catch (Exception ex)
			{
				xmlDocument = null;
				string output = string.Format(CultureInfo.InvariantCulture, "Error openning '{0}' trustLevel policy file. {1}", new object[2] { trustLevelName, ex.Message });
				base.Log.WarningTag(2467157u, output);
			}
			if (xmlDocument != null && UpgradePolicyFileXml(xmlDocument))
			{
				string text2 = GenerateNewPolicyFileName(strConfigPath, text);
				if (text2 != null)
				{
					bool flag = false;
					try
					{
						xmlDocument.Save(text2);
						flag = true;
					}
					catch (Exception ex2)
					{
						string output2 = string.Format(CultureInfo.InvariantCulture, "Error saving updated custom '{0}' trustLevel policy file. {1}", new object[2] { trustLevelName, ex2.Message });
						base.Log.ErrorTag(2467158u, output2);
					}
					if (flag)
					{
						try
						{
							AccessControlSections includeSections = AccessControlSections.Access;
							FileSecurity accessControl = File.GetAccessControl(text, includeSections);
							byte[] securityDescriptorBinaryForm = accessControl.GetSecurityDescriptorBinaryForm();
							FileSecurity fileSecurity = new FileSecurity();
							fileSecurity.SetSecurityDescriptorBinaryForm(securityDescriptorBinaryForm, includeSections);
							File.SetAccessControl(text2, fileSecurity);
						}
						catch (Exception ex3)
						{
							string output3 = string.Format(CultureInfo.InvariantCulture, "Failed to set DACL information on custom '{0}' trustLevel policy file. {1}", new object[2] { trustLevelName, ex3.Message });
							base.Log.WarningTag(2467159u, output3);
						}
						xmlAttribute.Value = text2;
						result = true;
					}
				}
				else
				{
					string output4 = string.Format(CultureInfo.InvariantCulture, "Error saving updated custom '{0}' trustLevel policy file. Failed to create a unique file name.", new object[1] { trustLevelName });
					base.Log.ErrorTag(2467160u, output4);
				}
			}
		}
		return result;
	}

	private bool UpgradePolicyFileXml(XmlDocument policyFileXml)
	{
		bool result = true;
		XmlNodeList xmlNodeList = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/CodeGroup");
		if (xmlNodeList != null && 1 == xmlNodeList.Count)
		{
			XmlNode xmlNode = policyFileXml.SelectSingleNode("configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class='FirstMatchCodeGroup'][@PermissionSetName='Nothing']");
			if (xmlNode != null && !CodeGroupsHaveAppBin(xmlNodeList))
			{
				XmlElement xmlElement = policyFileXml.CreateElement("CodeGroup");
				XmlAttribute xmlAttribute = policyFileXml.CreateAttribute(null, "class", null);
				xmlAttribute.Value = "UnionCodeGroup";
				xmlElement.Attributes.Append(xmlAttribute);
				xmlAttribute = policyFileXml.CreateAttribute(null, "version", null);
				xmlAttribute.Value = "1";
				xmlElement.Attributes.Append(xmlAttribute);
				xmlAttribute = policyFileXml.CreateAttribute(null, "PermissionSetName", null);
				xmlAttribute.Value = "FullTrust";
				xmlElement.Attributes.Append(xmlAttribute);
				xmlElement.InnerXml = "<IMembershipCondition class=\"UrlMembershipCondition\"  version=\"1\" Url=\"$AppDirUrl$/_app_bin/*\"/>";
				xmlNode.PrependChild(xmlElement);
				result = true;
			}
		}
		if (xmlNodeList != null)
		{
			XmlNodeList xmlNodeList2 = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets/PermissionSet[@Name='SPRestricted']");
			if (xmlNodeList2 == null || xmlNodeList2.Count == 0)
			{
				XmlNodeList xmlNodeList3 = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets/PermissionSet[@Name='ASP.Net']");
				if (xmlNodeList3 != null && xmlNodeList3.Count == 1 && 1 == GetNamedPermissionSetCount("ASP.Net", xmlNodeList, out var appliesToBin) && appliesToBin)
				{
					XmlAttribute xmlAttribute2 = null;
					XmlNode xmlNode2 = xmlNodeList3[0];
					xmlAttribute2 = xmlNode2.Attributes["Name"];
					if (xmlAttribute2 != null)
					{
						xmlAttribute2.Value = "SPRestricted";
						ReplaceCodeGroupsPermissionSetName(xmlNodeList, "ASP.Net", "SPRestricted");
						result = true;
					}
				}
			}
		}
		return result;
	}

	private bool CodeGroupsHaveAppBin(XmlNodeList codeGroups)
	{
		bool flag = false;
		foreach (XmlNode codeGroup in codeGroups)
		{
			XmlNodeList xmlNodeList = codeGroup.SelectNodes("IMembershipCondition[@class='UrlMembershipCondition']");
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item.Attributes["Url"];
					if (xmlAttribute != null)
					{
						string value = xmlAttribute.Value;
						if (value.StartsWith("$AppDirUrl$/") && string.Compare(value, "$AppDirUrl$/_app_bin/*", StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				XmlNodeList xmlNodeList2 = codeGroup.SelectNodes("CodeGroup");
				if (xmlNodeList2 != null && xmlNodeList2.Count > 0 && CodeGroupsHaveAppBin(xmlNodeList2))
				{
					flag = true;
				}
				continue;
			}
			break;
		}
		return flag;
	}

	private int GetNamedPermissionSetCount(string permissionSetName, XmlNodeList codeGroups, out bool appliesToBin)
	{
		int num = 0;
		appliesToBin = true;
		foreach (XmlNode codeGroup in codeGroups)
		{
			XmlAttribute xmlAttribute = codeGroup.Attributes["PermissionSetName"];
			if (xmlAttribute != null && xmlAttribute.Value == permissionSetName)
			{
				num++;
				XmlNodeList xmlNodeList = codeGroup.SelectNodes("IMembershipCondition[@class='UrlMembershipCondition']");
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					foreach (XmlNode item in xmlNodeList)
					{
						XmlAttribute xmlAttribute2 = item.Attributes["Url"];
						if (xmlAttribute2 != null)
						{
							string value = xmlAttribute2.Value;
							if (!string.IsNullOrEmpty(value) && value.StartsWith("$AppDirUrl$/") && (string.Compare(value, "$AppDirUrl$/*", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "$AppDirUrl$/bin/*", StringComparison.OrdinalIgnoreCase) == 0))
							{
								appliesToBin = true;
							}
						}
					}
				}
			}
			XmlNodeList xmlNodeList2 = codeGroup.SelectNodes("CodeGroup");
			if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
			{
				num += GetNamedPermissionSetCount(permissionSetName, xmlNodeList2, out var appliesToBin2);
				if (appliesToBin2)
				{
					appliesToBin = true;
				}
			}
		}
		return num;
	}

	private void ReplaceCodeGroupsPermissionSetName(XmlNodeList codeGroups, string originalPermissionSetName, string newPermissionSetName)
	{
		foreach (XmlNode codeGroup in codeGroups)
		{
			XmlAttribute xmlAttribute = codeGroup.Attributes["PermissionSetName"];
			if (xmlAttribute != null && xmlAttribute.Value == originalPermissionSetName)
			{
				xmlAttribute.Value = newPermissionSetName;
			}
			XmlNodeList xmlNodeList = codeGroup.SelectNodes("CodeGroup");
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				ReplaceCodeGroupsPermissionSetName(xmlNodeList, originalPermissionSetName, newPermissionSetName);
			}
		}
	}

	private string GenerateNewPolicyFileName(string strConfigPath, string originalPolicyFileFullPath)
	{
		string text = strConfigPath + "\\" + Path.GetFileName(originalPolicyFileFullPath);
		if (File.Exists(text))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalPolicyFileFullPath);
			string extension = Path.GetExtension(originalPolicyFileFullPath);
			for (int i = 1; i < 500; i++)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}_{2}{3}", strConfigPath, fileNameWithoutExtension, i, extension);
				if (!File.Exists(text2))
				{
					text = text2;
					break;
				}
			}
		}
		return text;
	}

	private bool EnsureTrustLevelNode(XmlNode xmlSecurityPolicy, string strConfigPath, string trustLevelName, string fileName)
	{
		bool result = false;
		XmlNode xmlNode = xmlSecurityPolicy.SelectSingleNode("trustLevel[@name='" + trustLevelName + "']");
		if (xmlNode == null)
		{
			xmlNode = xmlSecurityPolicy.OwnerDocument.CreateNode(XmlNodeType.Element, "trustLevel", null);
			XmlAttribute xmlAttribute = xmlSecurityPolicy.OwnerDocument.CreateAttribute(null, "name", null);
			xmlAttribute.Value = trustLevelName;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlSecurityPolicy.AppendChild(xmlNode);
			result = true;
		}
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute2 = xmlNode.Attributes["policyFile"];
			if (xmlAttribute2 == null)
			{
				xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute(null, "policyFile", null);
				xmlNode.Attributes.Append(xmlAttribute2);
			}
			if (xmlAttribute2 != null)
			{
				string strB = strConfigPath + "\\" + fileName;
				if (string.IsNullOrEmpty(xmlAttribute2.Value) || string.Compare(xmlAttribute2.Value, strB, StringComparison.Ordinal) != 0)
				{
					xmlAttribute2.Value = strConfigPath + "\\" + fileName;
					result = true;
				}
			}
		}
		return result;
	}

	internal static bool EnsureAssemblyQualify(XmlDocument webConfig)
	{
		bool result = false;
		Queue queue = new Queue();
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime");
		if (xmlNode == null)
		{
			XmlNode xmlNode2 = webConfig.SelectSingleNode("configuration");
			XmlNode refChild = webConfig.SelectSingleNode("configuration/system.web");
			xmlNode = webConfig.CreateNode(XmlNodeType.Element, "runtime", null);
			xmlNode2.InsertAfter(xmlNode, refChild);
			result = true;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xmlNode3 = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
		if (xmlNode3 == null)
		{
			queue.Clear();
			queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
			xmlNode3 = SPActionUtility.FillInXmlNode(webConfig, "assemblyBinding", queue);
			xmlNode.AppendChild(xmlNode3);
			result = true;
		}
		string[][] qualifyAssemblies = SPConstant.QualifyAssemblies;
		foreach (string[] array in qualifyAssemblies)
		{
			string text = array[0];
			string value = array[1];
			XmlNode xmlNode4 = xmlNode.SelectSingleNode("//msasm:qualifyAssembly[@partialName='" + text + "']", xmlNamespaceManager);
			if (xmlNode4 == null)
			{
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
				queue.Enqueue(new DictionaryEntry("partialName", text));
				queue.Enqueue(new DictionaryEntry("fullName", value));
				xmlNode4 = SPActionUtility.FillInXmlNode(webConfig, "qualifyAssembly", queue);
				xmlNode3.AppendChild(xmlNode4);
				result = true;
			}
		}
		return result;
	}
}
