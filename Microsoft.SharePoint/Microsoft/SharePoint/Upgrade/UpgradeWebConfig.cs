using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F0 RID: 12784
	[TargetSchemaVersion("4.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.2121.1000")]
	internal class UpgradeWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D72 RID: 40306
		// (get) Token: 0x0601E798 RID: 124824 RVA: 0x00A7DEEA File Offset: 0x00A7C0EA
		public override string Description
		{
			get
			{
				return "Upgrade various components in application web.config so that they point to the latest version of Microsoft.SharePoint.dll.";
			}
		}

		// Token: 0x0601E799 RID: 124825 RVA: 0x00A7DEF4 File Offset: 0x00A7C0F4
		public override void Upgrade()
		{
			base.Log.InfoTag(2467147U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			base.Log.InfoTag(2467148U, string.Format(CultureInfo.InvariantCulture, "Adding entries to safe control list.", new object[0]));
			if (this.EnsureSafeControlEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
			base.Log.InfoTag(2467149U, string.Format(CultureInfo.InvariantCulture, "Adding and fixing assembly redirection entries.", new object[0]));
			if (UpgradeWebConfig.EnsureAssemblyRedirection(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
			base.Log.InfoTag(2467150U, string.Format(CultureInfo.InvariantCulture, "Fixing security policy file paths.", new object[0]));
			if (this.EnsureSecurityPolicyLevels(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
			base.Log.InfoTag(2467151U, string.Format(CultureInfo.InvariantCulture, "Fixing assembly versions.", new object[0]));
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/httpHandlers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/httpModules/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/compilation/assemblies/add", "assembly", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/compilation/expressionBuilders/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/configSections/sectionGroup/section", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/siteMap/providers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			if (this.FixAssemblyVersion(base.AppWebConfig, "configuration/system.web/webParts/transformers/add", "type", "Microsoft.SharePoint", "12.0.0.0", SPConstant.WSSCurrentStartBuildVersion.ToString()))
			{
				base.AppWebConfigModified = true;
			}
			base.Log.InfoTag(2467152U, string.Format(CultureInfo.InvariantCulture, "Adding and fixing qualify assembly entries.", new object[0]));
			if (UpgradeWebConfig.EnsureAssemblyQualify(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E79A RID: 124826 RVA: 0x00A7E1A4 File Offset: 0x00A7C3A4
		private static bool EnsureAssemblyRedirection(XmlDocument webConfig)
		{
			bool flag = false;
			Queue queue = new Queue();
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime");
			if (xmlNode == null)
			{
				XmlNode xmlNode2 = webConfig.SelectSingleNode("configuration");
				XmlNode xmlNode3 = webConfig.SelectSingleNode("configuration/system.web");
				xmlNode = webConfig.CreateNode(XmlNodeType.Element, "runtime", null);
				xmlNode2.InsertAfter(xmlNode, xmlNode3);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode4 = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
			if (xmlNode4 == null)
			{
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
				xmlNode4 = SPActionUtility.FillInXmlNode(webConfig, "assemblyBinding", queue);
				xmlNode.AppendChild(xmlNode4);
			}
			string text = "//msasm:dependentAssembly";
			string text2 = "msasm:bindingRedirect";
			foreach (string text3 in SPConstant.WSSAssemblies)
			{
				bool flag2 = true;
				string text4 = SPConstant.WSSCurrentStartBuildVersion.ToString();
				XmlNodeList xmlNodeList = xmlNode.SelectNodes(text, xmlNamespaceManager);
				string text5 = "msasm:assemblyIdentity[@name='" + text3 + "']";
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode5 = (XmlNode)obj;
					XmlNode xmlNode6 = xmlNode5.SelectSingleNode(text5, xmlNamespaceManager);
					if (xmlNode6 != null && xmlNode6.ParentNode != null)
					{
						XmlNode xmlNode7 = xmlNode6.ParentNode.SelectSingleNode(text2, xmlNamespaceManager);
						if (xmlNode7 != null)
						{
							XmlAttribute xmlAttribute = xmlNode7.Attributes["newVersion"];
							XmlAttribute xmlAttribute2 = xmlNode7.Attributes["oldVersion"];
							if (xmlAttribute2 != null && xmlAttribute2.Value == "12.0.0.0" && xmlAttribute != null && xmlAttribute.Value == "14.0.0.0")
							{
								xmlAttribute.Value = text4;
								flag = true;
							}
							if (xmlAttribute2 != null && xmlAttribute2.Value == "14.0.0.0" && xmlAttribute != null && xmlAttribute.Value == text4)
							{
								flag2 = false;
							}
						}
					}
				}
				if (flag2)
				{
					queue.Clear();
					queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
					XmlNode xmlNode8 = SPActionUtility.FillInXmlNode(webConfig, "dependentAssembly", queue);
					queue.Clear();
					queue.Enqueue(new DictionaryEntry("name", text3));
					queue.Enqueue(new DictionaryEntry("publicKeyToken", "71e9bce111e9429c"));
					queue.Enqueue(new DictionaryEntry("culture", "neutral"));
					XmlNode xmlNode9 = SPActionUtility.FillInXmlNode(webConfig, "assemblyIdentity", queue);
					queue.Clear();
					queue.Enqueue(new DictionaryEntry("oldVersion", "14.0.0.0"));
					queue.Enqueue(new DictionaryEntry("newVersion", SPConstant.WSSCurrentStartBuildVersion.ToString()));
					XmlNode xmlNode10 = SPActionUtility.FillInXmlNode(webConfig, "bindingRedirect", queue);
					xmlNode8.AppendChild(xmlNode9);
					xmlNode8.AppendChild(xmlNode10);
					xmlNode4.AppendChild(xmlNode8);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601E79B RID: 124827 RVA: 0x00A7E4E4 File Offset: 0x00A7C6E4
		private bool FixAssemblyVersion(XmlDocument xmlDoc, string sxElement, string sxAttribute, string assembly, string oldVersion, string newVersion)
		{
			bool flag = false;
			XmlNodeList xmlNodeList = xmlDoc.SelectNodes(sxElement);
			string text = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[] { assembly, oldVersion, "71e9bce111e9429c" });
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}, Version={1}, Culture=neutral, PublicKeyToken={2}", new object[] { assembly, newVersion, "71e9bce111e9429c" });
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes[sxAttribute];
				if (xmlAttribute != null && xmlAttribute.Value.IndexOf(text, StringComparison.InvariantCulture) != -1)
				{
					base.Log.InfoTag(2467153U, string.Format(CultureInfo.InvariantCulture, "Updating Assembly {0}, {1}, {2}, Version {3} -> {4}", new object[] { sxElement, sxAttribute, assembly, oldVersion, newVersion }));
					xmlAttribute.Value = xmlAttribute.Value.Replace(text, text2);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601E79C RID: 124828 RVA: 0x00A7E628 File Offset: 0x00A7C828
		private string BuildSafeControlEntryKey(string assemblyAttrib, string namespaceAttrib, string typeAttrib)
		{
			string text = SPAssemblyLoader.AssemblyNameFromString(assemblyAttrib).ToString();
			string text2 = namespaceAttrib.Trim();
			string text3 = typeAttrib.Trim();
			return string.Concat(new string[] { text, "|", text2, "|", text3 });
		}

		// Token: 0x0601E79D RID: 124829 RVA: 0x00A7E678 File Offset: 0x00A7C878
		private void EnsureSafeControlEntry(XmlNode xnSafeControls, Hashtable safeEntries, string assemblyAttrib, string namespaceAttrib, string typeAttrib, bool safeDefaultvalue, ref bool bConfigChanged)
		{
			string text = this.BuildSafeControlEntryKey(assemblyAttrib, namespaceAttrib, typeAttrib);
			if (!(safeEntries[text] is XmlNode))
			{
				Queue queue = new Queue();
				queue.Enqueue(new DictionaryEntry("Assembly", assemblyAttrib));
				queue.Enqueue(new DictionaryEntry("Namespace", namespaceAttrib));
				queue.Enqueue(new DictionaryEntry("TypeName", typeAttrib));
				queue.Enqueue(new DictionaryEntry("Safe", safeDefaultvalue.ToString()));
				queue.Enqueue(new DictionaryEntry("AllowRemoteDesigner", safeDefaultvalue.ToString()));
				queue.Enqueue(new DictionaryEntry("SafeAgainstScript", safeDefaultvalue.ToString()));
				XmlNode xmlNode = SPActionUtility.FillInXmlNode(xnSafeControls.OwnerDocument, "SafeControl", queue);
				xnSafeControls.AppendChild(xmlNode);
				safeEntries[text] = xmlNode;
				bConfigChanged = true;
			}
		}

		// Token: 0x0601E79E RID: 124830 RVA: 0x00A7E768 File Offset: 0x00A7C968
		private bool EnsureSafeControlEntries(XmlDocument xmlDoc)
		{
			bool flag = false;
			try
			{
				XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/SharePoint/SafeControls");
				if (xmlNode != null)
				{
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("SafeControl");
					Hashtable hashtable = new Hashtable();
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						XmlAttribute xmlAttribute = xmlNode2.Attributes["Assembly"];
						XmlAttribute xmlAttribute2 = xmlNode2.Attributes["Namespace"];
						XmlAttribute xmlAttribute3 = xmlNode2.Attributes["TypeName"];
						if (xmlAttribute != null && xmlAttribute2 != null && xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !string.IsNullOrEmpty(xmlAttribute2.Value) && !string.IsNullOrEmpty(xmlAttribute3.Value))
						{
							hashtable[this.BuildSafeControlEntryKey(xmlAttribute.Value, xmlAttribute2.Value, xmlAttribute3.Value)] = xmlNode2;
						}
					}
					string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Search, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSCurrentStartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
					string text2 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSCurrentStartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
					string text3 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSv3StartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
					string text4 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[] { "11.0.0.0", "71e9bce111e9429c" });
					foreach (string text5 in UpgradeWebConfig.m_WssNameSpaces)
					{
						this.EnsureSafeControlEntry(xmlNode, hashtable, text2, text5, "*", true, ref flag);
					}
					foreach (string text6 in UpgradeWebConfig.m_SearchNameSpaces)
					{
						this.EnsureSafeControlEntry(xmlNode, hashtable, text, text6, "*", true, ref flag);
					}
					foreach (string text7 in UpgradeWebConfig.s_WssTypeNames)
					{
						this.EnsureSafeControlEntry(xmlNode, hashtable, text2, "Microsoft.SharePoint.WebPartPages", text7, true, ref flag);
					}
					foreach (string text8 in UpgradeWebConfig.s_WssOldTypeNames)
					{
						this.EnsureSafeControlEntry(xmlNode, hashtable, text3, "Microsoft.SharePoint.WebPartPages", text8, true, ref flag);
						this.EnsureSafeControlEntry(xmlNode, hashtable, text4, "Microsoft.SharePoint.WebPartPages", text8, true, ref flag);
					}
					this.EnsureSafeControlEntry(xmlNode, hashtable, "System.Web, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "Xml", false, ref flag);
				}
			}
			catch (Exception ex)
			{
				string text9 = string.Format(CultureInfo.InvariantCulture, "Unexpected error updating SafeControl entries. {0}", new object[] { ex.Message });
				base.Log.ErrorTag(2467154U, text9);
			}
			return flag;
		}

		// Token: 0x0601E79F RID: 124831 RVA: 0x00A7EAA4 File Offset: 0x00A7CCA4
		private bool EnsureSecurityPolicyLevels(XmlDocument xmlDoc)
		{
			bool flag = false;
			XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/system.web");
			XmlNode xmlNode2 = null;
			if (xmlNode != null)
			{
				xmlNode2 = xmlNode.SelectSingleNode("securityPolicy");
				if (xmlNode2 == null)
				{
					xmlNode2 = xmlDoc.CreateNode(XmlNodeType.Element, "securityPolicy", null);
					xmlNode.AppendChild(xmlNode2);
					flag = true;
				}
			}
			if (xmlNode2 == null)
			{
				string text = "Failed to create <securityPolicy> web.config element.";
				base.Log.WarningTag(2467155U, text);
			}
			XmlNode xmlNode3 = xmlDoc.SelectSingleNode("configuration/system.web/trust");
			if (xmlNode3 != null)
			{
				XmlAttribute xmlAttribute = xmlNode3.Attributes["level"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
				}
			}
			else if (xmlNode != null)
			{
				xmlNode3 = xmlDoc.CreateNode(XmlNodeType.Element, "trust", null);
				XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute(null, "level", null);
				xmlAttribute2.Value = "WSS_Minimal";
				xmlNode3.Attributes.Append(xmlAttribute2);
				xmlAttribute2 = xmlDoc.CreateAttribute(null, "originUrl", null);
				xmlAttribute2.Value = "";
				xmlNode3.Attributes.Append(xmlAttribute2);
				xmlNode.AppendChild(xmlNode3);
				flag = true;
			}
			if (xmlNode3 == null)
			{
				string text2 = "Failed to create <trust> web.config element.";
				base.Log.WarningTag(2467156U, text2);
			}
			if (xmlNode2 != null && xmlNode3 != null)
			{
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
				if (this.EnsureTrustLevelNode(xmlNode2, currentGenericSetupPath, "WSS_Medium", "wss_mediumtrust.config"))
				{
					flag = true;
				}
				if (this.EnsureTrustLevelNode(xmlNode2, currentGenericSetupPath, "WSS_Minimal", "wss_minimaltrust.config"))
				{
					flag = true;
				}
				XmlNodeList xmlNodeList = xmlNode2.SelectNodes("trustLevel");
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode4 = (XmlNode)obj;
						XmlAttribute xmlAttribute3 = xmlNode4.Attributes["name"];
						if (xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute3.Value))
						{
							string value2 = xmlAttribute3.Value;
							if (string.Compare(value2, "WSS_Medium", StringComparison.Ordinal) != 0 && string.Compare(value2, "WSS_Minimal", StringComparison.Ordinal) != 0 && this.EnsureCustomTrustLevelUpgraded(value2, xmlNode4, currentGenericSetupPath))
							{
								flag = true;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E7A0 RID: 124832 RVA: 0x00A7ECC8 File Offset: 0x00A7CEC8
		private bool EnsureCustomTrustLevelUpgraded(string trustLevelName, XmlNode xnTrustLevel, string strConfigPath)
		{
			bool flag = false;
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
					string text2 = string.Format(CultureInfo.InvariantCulture, "Error openning '{0}' trustLevel policy file. {1}", new object[] { trustLevelName, ex.Message });
					base.Log.WarningTag(2467157U, text2);
				}
				if (xmlDocument != null && this.UpgradePolicyFileXml(xmlDocument))
				{
					string text3 = this.GenerateNewPolicyFileName(strConfigPath, text);
					if (text3 != null)
					{
						bool flag2 = false;
						try
						{
							xmlDocument.Save(text3);
							flag2 = true;
						}
						catch (Exception ex2)
						{
							string text4 = string.Format(CultureInfo.InvariantCulture, "Error saving updated custom '{0}' trustLevel policy file. {1}", new object[] { trustLevelName, ex2.Message });
							base.Log.ErrorTag(2467158U, text4);
						}
						if (flag2)
						{
							try
							{
								AccessControlSections accessControlSections = AccessControlSections.Access;
								FileSecurity accessControl = File.GetAccessControl(text, accessControlSections);
								byte[] securityDescriptorBinaryForm = accessControl.GetSecurityDescriptorBinaryForm();
								FileSecurity fileSecurity = new FileSecurity();
								fileSecurity.SetSecurityDescriptorBinaryForm(securityDescriptorBinaryForm, accessControlSections);
								File.SetAccessControl(text3, fileSecurity);
							}
							catch (Exception ex3)
							{
								string text5 = string.Format(CultureInfo.InvariantCulture, "Failed to set DACL information on custom '{0}' trustLevel policy file. {1}", new object[] { trustLevelName, ex3.Message });
								base.Log.WarningTag(2467159U, text5);
							}
							xmlAttribute.Value = text3;
							flag = true;
						}
					}
					else
					{
						string text6 = string.Format(CultureInfo.InvariantCulture, "Error saving updated custom '{0}' trustLevel policy file. Failed to create a unique file name.", new object[] { trustLevelName });
						base.Log.ErrorTag(2467160U, text6);
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E7A1 RID: 124833 RVA: 0x00A7EEC0 File Offset: 0x00A7D0C0
		private bool UpgradePolicyFileXml(XmlDocument policyFileXml)
		{
			bool flag = true;
			XmlNodeList xmlNodeList = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/CodeGroup");
			if (xmlNodeList != null && 1 == xmlNodeList.Count)
			{
				XmlNode xmlNode = policyFileXml.SelectSingleNode("configuration/mscorlib/security/policy/PolicyLevel/CodeGroup[@class='FirstMatchCodeGroup'][@PermissionSetName='Nothing']");
				if (xmlNode != null && !this.CodeGroupsHaveAppBin(xmlNodeList))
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
					flag = true;
				}
			}
			if (xmlNodeList != null)
			{
				XmlNodeList xmlNodeList2 = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets/PermissionSet[@Name='SPRestricted']");
				if (xmlNodeList2 == null || xmlNodeList2.Count == 0)
				{
					XmlNodeList xmlNodeList3 = policyFileXml.SelectNodes("configuration/mscorlib/security/policy/PolicyLevel/NamedPermissionSets/PermissionSet[@Name='ASP.Net']");
					bool flag2;
					if (xmlNodeList3 != null && xmlNodeList3.Count == 1 && 1 == this.GetNamedPermissionSetCount("ASP.Net", xmlNodeList, out flag2) && flag2)
					{
						XmlNode xmlNode2 = xmlNodeList3[0];
						XmlAttribute xmlAttribute2 = xmlNode2.Attributes["Name"];
						if (xmlAttribute2 != null)
						{
							xmlAttribute2.Value = "SPRestricted";
							this.ReplaceCodeGroupsPermissionSetName(xmlNodeList, "ASP.Net", "SPRestricted");
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E7A2 RID: 124834 RVA: 0x00A7F03C File Offset: 0x00A7D23C
		private bool CodeGroupsHaveAppBin(XmlNodeList codeGroups)
		{
			bool flag = false;
			foreach (object obj in codeGroups)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("IMembershipCondition[@class='UrlMembershipCondition']");
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					foreach (object obj2 in xmlNodeList)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						XmlAttribute xmlAttribute = xmlNode2.Attributes["Url"];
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
				if (flag)
				{
					break;
				}
				XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("CodeGroup");
				if (xmlNodeList2 != null && xmlNodeList2.Count > 0 && this.CodeGroupsHaveAppBin(xmlNodeList2))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601E7A3 RID: 124835 RVA: 0x00A7F164 File Offset: 0x00A7D364
		private int GetNamedPermissionSetCount(string permissionSetName, XmlNodeList codeGroups, out bool appliesToBin)
		{
			int num = 0;
			appliesToBin = true;
			foreach (object obj in codeGroups)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["PermissionSetName"];
				if (xmlAttribute != null && xmlAttribute.Value == permissionSetName)
				{
					num++;
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("IMembershipCondition[@class='UrlMembershipCondition']");
					if (xmlNodeList != null && xmlNodeList.Count > 0)
					{
						foreach (object obj2 in xmlNodeList)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							XmlAttribute xmlAttribute2 = xmlNode2.Attributes["Url"];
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
				XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("CodeGroup");
				if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
				{
					bool flag;
					num += this.GetNamedPermissionSetCount(permissionSetName, xmlNodeList2, out flag);
					if (flag)
					{
						appliesToBin = true;
					}
				}
			}
			return num;
		}

		// Token: 0x0601E7A4 RID: 124836 RVA: 0x00A7F2F4 File Offset: 0x00A7D4F4
		private void ReplaceCodeGroupsPermissionSetName(XmlNodeList codeGroups, string originalPermissionSetName, string newPermissionSetName)
		{
			foreach (object obj in codeGroups)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["PermissionSetName"];
				if (xmlAttribute != null && xmlAttribute.Value == originalPermissionSetName)
				{
					xmlAttribute.Value = newPermissionSetName;
				}
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("CodeGroup");
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					this.ReplaceCodeGroupsPermissionSetName(xmlNodeList, originalPermissionSetName, newPermissionSetName);
				}
			}
		}

		// Token: 0x0601E7A5 RID: 124837 RVA: 0x00A7F390 File Offset: 0x00A7D590
		private string GenerateNewPolicyFileName(string strConfigPath, string originalPolicyFileFullPath)
		{
			string text = strConfigPath + "\\" + Path.GetFileName(originalPolicyFileFullPath);
			if (File.Exists(text))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalPolicyFileFullPath);
				string extension = Path.GetExtension(originalPolicyFileFullPath);
				for (int i = 1; i < 500; i++)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}_{2}{3}", new object[] { strConfigPath, fileNameWithoutExtension, i, extension });
					if (!File.Exists(text2))
					{
						text = text2;
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x0601E7A6 RID: 124838 RVA: 0x00A7F418 File Offset: 0x00A7D618
		private bool EnsureTrustLevelNode(XmlNode xmlSecurityPolicy, string strConfigPath, string trustLevelName, string fileName)
		{
			bool flag = false;
			XmlNode xmlNode = xmlSecurityPolicy.SelectSingleNode("trustLevel[@name='" + trustLevelName + "']");
			if (xmlNode == null)
			{
				xmlNode = xmlSecurityPolicy.OwnerDocument.CreateNode(XmlNodeType.Element, "trustLevel", null);
				XmlAttribute xmlAttribute = xmlSecurityPolicy.OwnerDocument.CreateAttribute(null, "name", null);
				xmlAttribute.Value = trustLevelName;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlSecurityPolicy.AppendChild(xmlNode);
				flag = true;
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
					string text = strConfigPath + "\\" + fileName;
					if (string.IsNullOrEmpty(xmlAttribute2.Value) || string.Compare(xmlAttribute2.Value, text, StringComparison.Ordinal) != 0)
					{
						xmlAttribute2.Value = strConfigPath + "\\" + fileName;
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E7A7 RID: 124839 RVA: 0x00A7F504 File Offset: 0x00A7D704
		internal static bool EnsureAssemblyQualify(XmlDocument webConfig)
		{
			bool flag = false;
			Queue queue = new Queue();
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/runtime");
			if (xmlNode == null)
			{
				XmlNode xmlNode2 = webConfig.SelectSingleNode("configuration");
				XmlNode xmlNode3 = webConfig.SelectSingleNode("configuration/system.web");
				xmlNode = webConfig.CreateNode(XmlNodeType.Element, "runtime", null);
				xmlNode2.InsertAfter(xmlNode, xmlNode3);
				flag = true;
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode4 = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
			if (xmlNode4 == null)
			{
				queue.Clear();
				queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
				xmlNode4 = SPActionUtility.FillInXmlNode(webConfig, "assemblyBinding", queue);
				xmlNode.AppendChild(xmlNode4);
				flag = true;
			}
			foreach (string[] array in SPConstant.QualifyAssemblies)
			{
				string text = array[0];
				string text2 = array[1];
				if (xmlNode.SelectSingleNode("//msasm:qualifyAssembly[@partialName='" + text + "']", xmlNamespaceManager) == null)
				{
					queue.Clear();
					queue.Enqueue(new DictionaryEntry("xmlns", "urn:schemas-microsoft-com:asm.v1"));
					queue.Enqueue(new DictionaryEntry("partialName", text));
					queue.Enqueue(new DictionaryEntry("fullName", text2));
					XmlNode xmlNode5 = SPActionUtility.FillInXmlNode(webConfig, "qualifyAssembly", queue);
					xmlNode4.AppendChild(xmlNode5);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0401931A RID: 103194
		private static string[] m_WssNameSpaces = new string[] { "Microsoft.SharePoint", "Microsoft.SharePoint.WebPartPages", "Microsoft.SharePoint.WebControls", "Microsoft.SharePoint.ApplicationPages", "Microsoft.SharePoint.ApplicationPages.WebControls", "Microsoft.SharePoint.SoapServer", "Microsoft.SharePoint.Meetings", "Microsoft.SharePoint.Workflow", "Microsoft.SharePoint.Applications.GroupBoard.WebControls", "Microsoft.SharePoint.Applications.GroupBoard.WebPartPages" };

		// Token: 0x0401931B RID: 103195
		private static string[] m_SearchNameSpaces = new string[] { "Microsoft.SharePoint.Search.WebControls", "Microsoft.SharePoint.Search.Internal.WebControls" };

		// Token: 0x0401931C RID: 103196
		private static string[] s_WssTypeNames = new string[] { "ListViewWebPart", "ImageWebPart", "XsltListViewWebPart", "PageViewerWebPart", "TitleBarWebPart", "MembersWebPart", "PageViewerWebPart", "PictureLibrarySlideshowWebPart", "SPUserCodeWebPart", "ClientWebPart" };

		// Token: 0x0401931D RID: 103197
		private static string[] s_WssOldTypeNames = new string[] { "ListViewWebPart", "ImageWebPart", "PageViewerWebPart", "TitleBarWebPart", "MembersWebPart" };
	}
}
