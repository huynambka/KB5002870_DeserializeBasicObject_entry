using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC5 RID: 4037
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class SafeModeConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x0600A3CF RID: 41935 RVA: 0x00421CD8 File Offset: 0x0041FED8
		public object Create(object parent, object configContext, XmlNode section)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			SafeModeConfiguration safeModeConfiguration = new SafeModeConfiguration();
			foreach (object obj in section.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string name;
				switch (name = xmlAttribute.Name)
				{
				case "AllowPageLevelTrace":
					safeModeConfiguration.AllowPageLevelTrace = SafeModeConfigurationHandler.ParseBoolean(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				case "CallStack":
					safeModeConfiguration.CallStack = SafeModeConfigurationHandler.ParseBoolean(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				case "DirectFileDependencies":
					safeModeConfiguration.DirectFileDependencies = SafeModeConfigurationHandler.ParseUnsignedInt(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				case "MaxControls":
					safeModeConfiguration.MaxControls = SafeModeConfigurationHandler.ParseUnsignedInt(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				case "TotalFileDependencies":
					safeModeConfiguration.TotalFileDependencies = SafeModeConfigurationHandler.ParseUnsignedInt(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				case "ControlCompatMode":
					safeModeConfiguration.ControlCompatMode = SafeModeConfigurationHandler.ParseBoolean(section.Name, xmlAttribute.Name, xmlAttribute.Value);
					continue;
				}
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { section.Name, xmlAttribute.Name }));
			}
			foreach (object obj2 in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					bool flag6 = string.Compare(xmlNode.Name, "PageParserPaths", false, CultureInfo.InvariantCulture) == 0;
					bool flag7 = string.Compare(xmlNode.Name, "AllowConvertTypes", false, CultureInfo.InvariantCulture) == 0;
					bool flag8 = string.Compare(xmlNode.Name, "AllowedWPProperties", false, CultureInfo.InvariantCulture) == 0;
					bool flag9 = string.Compare(xmlNode.Name, "AllowAccessSensitivePropertiesAssemblies", false, CultureInfo.InvariantCulture) == 0;
					bool flag10 = string.Compare(xmlNode.Name, "AllowedListItems", false, CultureInfo.InvariantCulture) == 0;
					if (xmlNode.NodeType != XmlNodeType.Element || (!flag6 && !flag7 && !flag8 && !flag9 && !flag10))
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { section.Name, xmlNode.Name }));
					}
					if (flag && flag2 && flag3 && flag4 && flag5)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigDuplicateChildElement", new object[] { section.Name, xmlNode.Name }));
					}
					if (flag6)
					{
						flag = true;
						SafeModeConfigurationHandler.AddPageParserPaths(safeModeConfiguration, xmlNode);
					}
					if (flag7)
					{
						flag2 = true;
						SafeModeConfigurationHandler.AddAllowConvertTypes(safeModeConfiguration, xmlNode);
					}
					if (flag8)
					{
						flag3 = true;
						SafeModeConfigurationHandler.AddAllowedWPProperties(safeModeConfiguration, xmlNode);
					}
					if (flag9)
					{
						flag4 = true;
						SafeModeConfigurationHandler.AddAllowedAccessSensitivePropertiesAssemblies(safeModeConfiguration, xmlNode);
					}
					if (flag10)
					{
						flag5 = true;
						SafeModeConfigurationHandler.AddAllowedListItems(safeModeConfiguration, xmlNode);
					}
				}
			}
			return safeModeConfiguration;
		}

		// Token: 0x0600A3D0 RID: 41936 RVA: 0x004220DC File Offset: 0x004202DC
		private static void AddAllowedListItems(SafeModeConfiguration safeModeConfiguration, XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					if (xmlNode.NodeType != XmlNodeType.Element || string.Compare(xmlNode.Name, "AllowedItem", false, CultureInfo.InvariantCulture) != 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { node.Name, xmlNode.Name }));
					}
					if (xmlNode.HasChildNodes)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", new object[] { xmlNode.Name }));
					}
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						string name;
						if ((name = xmlAttribute.Name) != null)
						{
							if (name == "Name")
							{
								text = xmlAttribute.Value;
								continue;
							}
							if (name == "Type")
							{
								text2 = xmlAttribute.Value;
								continue;
							}
							if (name == "Assembly")
							{
								text3 = xmlAttribute.Value;
								continue;
							}
						}
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { xmlNode.Name, xmlAttribute.Name }));
					}
					if (!SafeModeSettings.SupportedAllowedItemNames.Contains(text))
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { "Name", text }));
					}
					safeModeConfiguration.AddAllowedItem(text, text2, text3);
				}
			}
		}

		// Token: 0x0600A3D1 RID: 41937 RVA: 0x0042230C File Offset: 0x0042050C
		private static void AddAllowedWPProperties(SafeModeConfiguration safeModeConfiguration, XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					if (xmlNode.NodeType != XmlNodeType.Element || string.Compare(xmlNode.Name, "AllowedWPProperty", false, CultureInfo.InvariantCulture) != 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { node.Name, xmlNode.Name }));
					}
					if (xmlNode.ChildNodes.Count > 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", new object[] { xmlNode.Name }));
					}
					string text = "";
					string text2 = "";
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						string name;
						if ((name = xmlAttribute.Name) != null)
						{
							if (name == "type")
							{
								text = xmlAttribute.Value;
								continue;
							}
							if (name == "propertyName")
							{
								text2 = xmlAttribute.Value;
								continue;
							}
						}
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { xmlNode.Name, xmlAttribute.Name }));
					}
					if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigMissingRequiredAttribute", new object[]
						{
							node.Name,
							string.IsNullOrEmpty(text) ? "type" : "propertyName"
						}));
					}
					safeModeConfiguration.AddAllowedWPProperty(new AllowedWPPropertyNode(text, text2));
				}
			}
		}

		// Token: 0x0600A3D2 RID: 41938 RVA: 0x00422534 File Offset: 0x00420734
		private static void AddAllowConvertTypes(SafeModeConfiguration safeModeConfiguration, XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					if (xmlNode.NodeType != XmlNodeType.Element || string.Compare(xmlNode.Name, "AllowConvertType", false, CultureInfo.InvariantCulture) != 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { node.Name, xmlNode.Name }));
					}
					if (xmlNode.ChildNodes.Count > 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", new object[] { xmlNode.Name }));
					}
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						string name;
						if ((name = xmlAttribute.Name) == null || !(name == "type"))
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { xmlNode.Name, xmlAttribute.Name }));
						}
						safeModeConfiguration.AddAllowConvertType(xmlAttribute.Value);
					}
				}
			}
		}

		// Token: 0x0600A3D3 RID: 41939 RVA: 0x004226DC File Offset: 0x004208DC
		private static void AddAllowedAccessSensitivePropertiesAssemblies(SafeModeConfiguration safeModeConfiguration, XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					if (xmlNode.NodeType != XmlNodeType.Element || string.Compare(xmlNode.Name, "AllowAccessSensitivePropertiesAssembly", false, CultureInfo.InvariantCulture) != 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { node.Name, xmlNode.Name }));
					}
					if (xmlNode.ChildNodes.Count > 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", new object[] { xmlNode.Name }));
					}
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						string name;
						if ((name = xmlAttribute.Name) == null || !(name == "Assembly"))
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { xmlNode.Name, xmlAttribute.Name }));
						}
						safeModeConfiguration.AddAllowedAccessSensitivePropertiesAssembly(xmlAttribute.Value);
					}
				}
			}
		}

		// Token: 0x0600A3D4 RID: 41940 RVA: 0x00422884 File Offset: 0x00420A84
		private static void AddPageParserPaths(SafeModeConfiguration safeModeConfiguration, XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					if (xmlNode.NodeType != XmlNodeType.Element || string.Compare(xmlNode.Name, "PageParserPath", false, CultureInfo.InvariantCulture) != 0)
					{
						throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", new object[] { node.Name, xmlNode.Name }));
					}
					PageParserPathNode pageParserPathNode = SafeModeConfigurationHandler.ParsePageParserPathNode(xmlNode);
					safeModeConfiguration.AddPageParserPathNode(pageParserPathNode);
				}
			}
		}

		// Token: 0x0600A3D5 RID: 41941 RVA: 0x00422948 File Offset: 0x00420B48
		private static PageParserPathNode ParsePageParserPathNode(XmlNode xmlNode)
		{
			string text = null;
			string text2 = null;
			CompilationMode compilationMode = CompilationMode.Never;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (xmlNode.ChildNodes.Count > 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", new object[] { xmlNode.Name }));
			}
			foreach (object obj in xmlNode.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string name;
				if ((name = xmlAttribute.Name) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a1be-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a1be-1 = new Dictionary<string, int>(6)
						{
							{ "VirtualPath", 0 },
							{ "PhysicalPath", 1 },
							{ "CompilationMode", 2 },
							{ "AllowServerSideScript", 3 },
							{ "AllowUnsafeControls", 4 },
							{ "IncludeSubFolders", 5 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a1be-1.TryGetValue(name, out num))
					{
						switch (num)
						{
						case 0:
							text = xmlAttribute.Value;
							continue;
						case 1:
							text2 = xmlAttribute.Value;
							continue;
						case 2:
							try
							{
								compilationMode = (CompilationMode)Enum.Parse(typeof(CompilationMode), xmlAttribute.Value);
								continue;
							}
							catch
							{
								throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeCompilationMode", new object[] { xmlNode.Name, xmlAttribute.Name, xmlAttribute.Value }));
							}
							break;
						case 3:
							break;
						case 4:
							flag2 = SafeModeConfigurationHandler.ParseBoolean(xmlNode.Name, xmlAttribute.Name, xmlAttribute.Value);
							continue;
						case 5:
							flag3 = SafeModeConfigurationHandler.ParseBoolean(xmlNode.Name, xmlAttribute.Name, xmlAttribute.Value);
							flag4 = true;
							continue;
						default:
							goto IL_01DC;
						}
						flag = SafeModeConfigurationHandler.ParseBoolean(xmlNode.Name, xmlAttribute.Name, xmlAttribute.Value);
						continue;
					}
				}
				IL_01DC:
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { xmlNode.Name, xmlAttribute.Name }));
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text2 = null;
				ULS.SendTraceTag(578336033U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "VirtualPath and PhysicalPath cannot in one PageParserPathNode");
			}
			if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigMissingRequiredAttribute", new object[]
				{
					xmlNode.Name,
					"VirtualPath" + '|' + "PhysicalPath"
				}));
			}
			if (flag && compilationMode == CompilationMode.Never)
			{
				throw new WebPartPageUserException(SPResource.GetString("PageParserPathInvalidAllowScriptCompilationModeCombo", new object[] { xmlNode.Name }));
			}
			return new PageParserPathNode(text, text2, compilationMode, flag, flag2, flag3, flag4);
		}

		// Token: 0x0600A3D6 RID: 41942 RVA: 0x00422C6C File Offset: 0x00420E6C
		private static bool ParseBoolean(string elementName, string attributeName, string value)
		{
			bool flag;
			try
			{
				flag = bool.Parse(value);
			}
			catch
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { elementName, attributeName, value }));
			}
			return flag;
		}

		// Token: 0x0600A3D7 RID: 41943 RVA: 0x00422CB8 File Offset: 0x00420EB8
		private static int ParseUnsignedInt(string elementName, string attributeName, string value)
		{
			int num;
			try
			{
				num = int.Parse(value, CultureInfo.InvariantCulture);
			}
			catch
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeUnsignedInt", new object[] { elementName, attributeName, value }));
			}
			if (num < 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeUnsignedInt", new object[] { elementName, attributeName, value }));
			}
			return num;
		}
	}
}
