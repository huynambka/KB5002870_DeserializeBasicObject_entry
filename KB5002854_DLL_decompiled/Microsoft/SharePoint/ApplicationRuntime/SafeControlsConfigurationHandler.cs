using System;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class SafeControlsConfigurationHandler : IConfigurationSectionHandler
{
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static SafeControlsContainer CreateSafeControlLists(XmlNode section, SafeControlsContainer parentContainer, bool includeUserControlEntries)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SafeControlsContainer safeControlsContainer;
		if (parentContainer != null)
		{
			safeControlsContainer = parentContainer.Clone(includeUserControlEntries);
			stringBuilder.Append(parentContainer.SafeControlsHash);
			stringBuilder.Append("|");
		}
		else
		{
			safeControlsContainer = new SafeControlsContainer();
		}
		foreach (XmlNode childNode in section.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Comment && childNode.NodeType != XmlNodeType.Whitespace)
			{
				SafeControlConfigEntry safeControlConfigEntry = ParseConfigNode(childNode);
				if (includeUserControlEntries || !(safeControlConfigEntry is SafeControlConfigUserControlEntry))
				{
					safeControlConfigEntry.AppendConfigEntryHash(stringBuilder);
					safeControlsContainer.AddConfigEntry(safeControlConfigEntry);
				}
			}
		}
		safeControlsContainer.SafeControlsHash = stringBuilder.ToString().GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
		return safeControlsContainer;
	}

	private static SafeControlConfigEntry ParseConfigNode(XmlNode child)
	{
		SafeControlConfigEntry safeControlConfigEntry = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		bool includeSubFolders = false;
		bool flag = false;
		bool isSafe = true;
		bool flag2 = true;
		bool allowRemoteDesigner = true;
		bool safeAgainstScript = false;
		bool allowPropertiesTraversal = false;
		if (child.NodeType != XmlNodeType.Element || string.Compare(child.Name, "SafeControl", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			throw new WebPartPageUserException(SPResource.GetString("ExpectSafeControl"));
		}
		foreach (XmlAttribute attribute in child.Attributes)
		{
			switch (attribute.Name)
			{
			case "Assembly":
				text2 = attribute.Value;
				break;
			case "Namespace":
				text = attribute.Value;
				break;
			case "TypeName":
				text3 = attribute.Value;
				break;
			case "UnsafeErrorMessage":
				text4 = attribute.Value;
				break;
			case "Src":
				text5 = attribute.Value;
				break;
			case "IncludeSubFolders":
				try
				{
					includeSubFolders = bool.Parse(attribute.Value);
					flag = true;
				}
				catch
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			case "Safe":
				try
				{
					isSafe = bool.Parse(attribute.Value);
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			case "SafeForAppWeb":
				try
				{
					flag2 = bool.Parse(attribute.Value);
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			case "AllowRemoteDesigner":
				try
				{
					allowRemoteDesigner = bool.Parse(attribute.Value);
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			case "SafeAgainstScript":
				try
				{
					safeAgainstScript = bool.Parse(attribute.Value);
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			case "AllowPropertiesTraversal":
				try
				{
					allowPropertiesTraversal = bool.Parse(attribute.Value);
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", child.Name, attribute.Name, attribute.Value));
				}
				break;
			default:
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", child.Name, attribute.Name));
			}
		}
		if ((text5 != null || flag) && (text2 != null || text != null || text3 != null))
		{
			throw new WebPartPageUserException(SPResource.GetString("SafeControlInvalidSrcTypeNameCombo", child.Name));
		}
		if (text5 == null && (text2 == null || text == null || text3 == null))
		{
			throw new WebPartPageUserException(SPResource.GetString("SafeControlMissingRequiredAttributes", child.Name));
		}
		if (text5 != null)
		{
			if (text4 != null)
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeControlsAttributeNotSupportForUserControl", child.Name, "UnsafeErrorMessage"));
			}
			return new SafeControlConfigUserControlEntry(text5, includeSubFolders, isSafe, flag2, flag, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal);
		}
		return new SafeControlConfigTypeEntry(text2, text, text3, text4, isSafe, flag2, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal);
	}

	public object Create(object parent, object configContext, XmlNode section)
	{
		SafeControlsContainer parentContainer = parent as SafeControlsContainer;
		return CreateSafeControlLists(section, parentContainer, includeUserControlEntries: true);
	}
}
