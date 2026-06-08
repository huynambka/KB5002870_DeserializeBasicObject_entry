using System;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class SafeModeConfigurationHandler : IConfigurationSectionHandler
{
	public object Create(object parent, object configContext, XmlNode section)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		SafeModeConfiguration safeModeConfiguration = new SafeModeConfiguration();
		foreach (XmlAttribute attribute in section.Attributes)
		{
			switch (attribute.Name)
			{
			case "AllowPageLevelTrace":
				safeModeConfiguration.AllowPageLevelTrace = ParseBoolean(section.Name, attribute.Name, attribute.Value);
				break;
			case "CallStack":
				safeModeConfiguration.CallStack = ParseBoolean(section.Name, attribute.Name, attribute.Value);
				break;
			case "DirectFileDependencies":
				safeModeConfiguration.DirectFileDependencies = ParseUnsignedInt(section.Name, attribute.Name, attribute.Value);
				break;
			case "MaxControls":
				safeModeConfiguration.MaxControls = ParseUnsignedInt(section.Name, attribute.Name, attribute.Value);
				break;
			case "TotalFileDependencies":
				safeModeConfiguration.TotalFileDependencies = ParseUnsignedInt(section.Name, attribute.Name, attribute.Value);
				break;
			case "ControlCompatMode":
				safeModeConfiguration.ControlCompatMode = ParseBoolean(section.Name, attribute.Name, attribute.Value);
				break;
			default:
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", section.Name, attribute.Name));
			}
		}
		foreach (XmlNode childNode in section.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Comment && childNode.NodeType != XmlNodeType.Whitespace)
			{
				bool flag6 = string.Compare(childNode.Name, "PageParserPaths", ignoreCase: false, CultureInfo.InvariantCulture) == 0;
				bool flag7 = string.Compare(childNode.Name, "AllowConvertTypes", ignoreCase: false, CultureInfo.InvariantCulture) == 0;
				bool flag8 = string.Compare(childNode.Name, "AllowedWPProperties", ignoreCase: false, CultureInfo.InvariantCulture) == 0;
				bool flag9 = string.Compare(childNode.Name, "AllowAccessSensitivePropertiesAssemblies", ignoreCase: false, CultureInfo.InvariantCulture) == 0;
				bool flag10 = string.Compare(childNode.Name, "AllowedListItems", ignoreCase: false, CultureInfo.InvariantCulture) == 0;
				if (childNode.NodeType != XmlNodeType.Element || (!flag6 && !flag7 && !flag8 && !flag9 && !flag10))
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", section.Name, childNode.Name));
				}
				if (flag && flag2 && flag3 && flag4 && flag5)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigDuplicateChildElement", section.Name, childNode.Name));
				}
				if (flag6)
				{
					flag = true;
					AddPageParserPaths(safeModeConfiguration, childNode);
				}
				if (flag7)
				{
					flag2 = true;
					AddAllowConvertTypes(safeModeConfiguration, childNode);
				}
				if (flag8)
				{
					flag3 = true;
					AddAllowedWPProperties(safeModeConfiguration, childNode);
				}
				if (flag9)
				{
					flag4 = true;
					AddAllowedAccessSensitivePropertiesAssemblies(safeModeConfiguration, childNode);
				}
				if (flag10)
				{
					flag5 = true;
					AddAllowedListItems(safeModeConfiguration, childNode);
				}
			}
		}
		return safeModeConfiguration;
	}

	private static void AddAllowedListItems(SafeModeConfiguration safeModeConfiguration, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Comment || childNode.NodeType == XmlNodeType.Whitespace)
			{
				continue;
			}
			if (childNode.NodeType != XmlNodeType.Element || string.Compare(childNode.Name, "AllowedItem", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", node.Name, childNode.Name));
			}
			if (childNode.HasChildNodes)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", childNode.Name));
			}
			string text = string.Empty;
			string allowedItemType = string.Empty;
			string allowedItemAssembly = string.Empty;
			foreach (XmlAttribute attribute in childNode.Attributes)
			{
				switch (attribute.Name)
				{
				case "Name":
					text = attribute.Value;
					break;
				case "Type":
					allowedItemType = attribute.Value;
					break;
				case "Assembly":
					allowedItemAssembly = attribute.Value;
					break;
				default:
					throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", childNode.Name, attribute.Name));
				}
			}
			if (!SafeModeSettings.SupportedAllowedItemNames.Contains(text))
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", "Name", text));
			}
			safeModeConfiguration.AddAllowedItem(text, allowedItemType, allowedItemAssembly);
		}
	}

	private static void AddAllowedWPProperties(SafeModeConfiguration safeModeConfiguration, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Comment || childNode.NodeType == XmlNodeType.Whitespace)
			{
				continue;
			}
			if (childNode.NodeType != XmlNodeType.Element || string.Compare(childNode.Name, "AllowedWPProperty", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", node.Name, childNode.Name));
			}
			if (childNode.ChildNodes.Count > 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", childNode.Name));
			}
			string text = "";
			string text2 = "";
			foreach (XmlAttribute attribute in childNode.Attributes)
			{
				switch (attribute.Name)
				{
				case "type":
					text = attribute.Value;
					break;
				case "propertyName":
					text2 = attribute.Value;
					break;
				default:
					throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", childNode.Name, attribute.Name));
				}
			}
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigMissingRequiredAttribute", node.Name, string.IsNullOrEmpty(text) ? "type" : "propertyName"));
			}
			safeModeConfiguration.AddAllowedWPProperty(new AllowedWPPropertyNode(text, text2));
		}
	}

	private static void AddAllowConvertTypes(SafeModeConfiguration safeModeConfiguration, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Comment || childNode.NodeType == XmlNodeType.Whitespace)
			{
				continue;
			}
			if (childNode.NodeType != XmlNodeType.Element || string.Compare(childNode.Name, "AllowConvertType", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", node.Name, childNode.Name));
			}
			if (childNode.ChildNodes.Count > 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", childNode.Name));
			}
			foreach (XmlAttribute attribute in childNode.Attributes)
			{
				string name;
				if ((name = attribute.Name) != null && name == "type")
				{
					safeModeConfiguration.AddAllowConvertType(attribute.Value);
					continue;
				}
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", childNode.Name, attribute.Name));
			}
		}
	}

	private static void AddAllowedAccessSensitivePropertiesAssemblies(SafeModeConfiguration safeModeConfiguration, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Comment || childNode.NodeType == XmlNodeType.Whitespace)
			{
				continue;
			}
			if (childNode.NodeType != XmlNodeType.Element || string.Compare(childNode.Name, "AllowAccessSensitivePropertiesAssembly", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", node.Name, childNode.Name));
			}
			if (childNode.ChildNodes.Count > 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", childNode.Name));
			}
			foreach (XmlAttribute attribute in childNode.Attributes)
			{
				string name;
				if ((name = attribute.Name) != null && name == "Assembly")
				{
					safeModeConfiguration.AddAllowedAccessSensitivePropertiesAssembly(attribute.Value);
					continue;
				}
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", childNode.Name, attribute.Name));
			}
		}
	}

	private static void AddPageParserPaths(SafeModeConfiguration safeModeConfiguration, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Comment && childNode.NodeType != XmlNodeType.Whitespace)
			{
				if (childNode.NodeType != XmlNodeType.Element || string.Compare(childNode.Name, "PageParserPath", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownChildElement", node.Name, childNode.Name));
				}
				PageParserPathNode pageParserPathNode = ParsePageParserPathNode(childNode);
				safeModeConfiguration.AddPageParserPathNode(pageParserPathNode);
			}
		}
	}

	private static PageParserPathNode ParsePageParserPathNode(XmlNode xmlNode)
	{
		PageParserPathNode pageParserPathNode = null;
		string text = null;
		string text2 = null;
		CompilationMode compilationMode = CompilationMode.Never;
		bool flag = false;
		bool allowUnsafeControls = false;
		bool includeSubFolders = false;
		bool includeSubFoldersAttributeSet = false;
		if (xmlNode.ChildNodes.Count > 0)
		{
			throw new WebPartPageUserException(SPResource.GetString("WebConfigChildElementsNotAllowed", xmlNode.Name));
		}
		foreach (XmlAttribute attribute in xmlNode.Attributes)
		{
			switch (attribute.Name)
			{
			case "VirtualPath":
				text = attribute.Value;
				break;
			case "PhysicalPath":
				text2 = attribute.Value;
				break;
			case "CompilationMode":
				try
				{
					compilationMode = (CompilationMode)Enum.Parse(typeof(CompilationMode), attribute.Value);
				}
				catch
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeCompilationMode", xmlNode.Name, attribute.Name, attribute.Value));
				}
				break;
			case "AllowServerSideScript":
				flag = ParseBoolean(xmlNode.Name, attribute.Name, attribute.Value);
				break;
			case "AllowUnsafeControls":
				allowUnsafeControls = ParseBoolean(xmlNode.Name, attribute.Name, attribute.Value);
				break;
			case "IncludeSubFolders":
				includeSubFolders = ParseBoolean(xmlNode.Name, attribute.Name, attribute.Value);
				includeSubFoldersAttributeSet = true;
				break;
			default:
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", xmlNode.Name, attribute.Name));
			}
		}
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			text2 = null;
			ULS.SendTraceTag(578336033u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "VirtualPath and PhysicalPath cannot in one PageParserPathNode");
		}
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			throw new WebPartPageUserException(SPResource.GetString("WebConfigMissingRequiredAttribute", xmlNode.Name, "VirtualPath" + '|' + "PhysicalPath"));
		}
		if (flag && compilationMode == CompilationMode.Never)
		{
			throw new WebPartPageUserException(SPResource.GetString("PageParserPathInvalidAllowScriptCompilationModeCombo", xmlNode.Name));
		}
		return new PageParserPathNode(text, text2, compilationMode, flag, allowUnsafeControls, includeSubFolders, includeSubFoldersAttributeSet);
	}

	private static bool ParseBoolean(string elementName, string attributeName, string value)
	{
		try
		{
			return bool.Parse(value);
		}
		catch
		{
			throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", elementName, attributeName, value));
		}
	}

	private static int ParseUnsignedInt(string elementName, string attributeName, string value)
	{
		int num;
		try
		{
			num = int.Parse(value, CultureInfo.InvariantCulture);
		}
		catch
		{
			throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeUnsignedInt", elementName, attributeName, value));
		}
		if (num < 0)
		{
			throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeUnsignedInt", elementName, attributeName, value));
		}
		return num;
	}
}
