using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FBC RID: 4028
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SafeControlsConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x0600A396 RID: 41878 RVA: 0x00420CF0 File Offset: 0x0041EEF0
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
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment && xmlNode.NodeType != XmlNodeType.Whitespace)
				{
					SafeControlConfigEntry safeControlConfigEntry = SafeControlsConfigurationHandler.ParseConfigNode(xmlNode);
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

		// Token: 0x0600A397 RID: 41879 RVA: 0x00420DD0 File Offset: 0x0041EFD0
		private static SafeControlConfigEntry ParseConfigNode(XmlNode child)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = false;
			bool flag7 = false;
			if (child.NodeType != XmlNodeType.Element || string.Compare(child.Name, "SafeControl", true, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(SPResource.GetString("ExpectSafeControl", new object[0]));
			}
			foreach (object obj in child.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string name;
				if ((name = xmlAttribute.Name) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a182-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a182-1 = new Dictionary<string, int>(11)
						{
							{ "Assembly", 0 },
							{ "Namespace", 1 },
							{ "TypeName", 2 },
							{ "UnsafeErrorMessage", 3 },
							{ "Src", 4 },
							{ "IncludeSubFolders", 5 },
							{ "Safe", 6 },
							{ "SafeForAppWeb", 7 },
							{ "AllowRemoteDesigner", 8 },
							{ "SafeAgainstScript", 9 },
							{ "AllowPropertiesTraversal", 10 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a182-1.TryGetValue(name, out num))
					{
						switch (num)
						{
						case 0:
							text2 = xmlAttribute.Value;
							continue;
						case 1:
							text = xmlAttribute.Value;
							continue;
						case 2:
							text3 = xmlAttribute.Value;
							continue;
						case 3:
							text4 = xmlAttribute.Value;
							continue;
						case 4:
							text5 = xmlAttribute.Value;
							continue;
						case 5:
							try
							{
								flag = bool.Parse(xmlAttribute.Value);
								flag2 = true;
								continue;
							}
							catch
							{
								throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
							}
							break;
						case 6:
							break;
						case 7:
							goto IL_0258;
						case 8:
							goto IL_02A6;
						case 9:
							goto IL_02F4;
						case 10:
							goto IL_0342;
						default:
							goto IL_038D;
						}
						try
						{
							flag3 = bool.Parse(xmlAttribute.Value);
							continue;
						}
						catch (Exception)
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
						}
						try
						{
							IL_0258:
							flag4 = bool.Parse(xmlAttribute.Value);
							continue;
						}
						catch (Exception)
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
						}
						try
						{
							IL_02A6:
							flag5 = bool.Parse(xmlAttribute.Value);
							continue;
						}
						catch (Exception)
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
						}
						try
						{
							IL_02F4:
							flag6 = bool.Parse(xmlAttribute.Value);
							continue;
						}
						catch (Exception)
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
						}
						try
						{
							IL_0342:
							flag7 = bool.Parse(xmlAttribute.Value);
							continue;
						}
						catch (Exception)
						{
							throw new WebPartPageUserException(SPResource.GetString("WebConfigBadAttributeBoolean", new object[] { child.Name, xmlAttribute.Name, xmlAttribute.Value }));
						}
					}
				}
				IL_038D:
				throw new WebPartPageUserException(SPResource.GetString("WebConfigUnknownAttribute", new object[] { child.Name, xmlAttribute.Name }));
			}
			if ((text5 != null || flag2) && (text2 != null || text != null || text3 != null))
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeControlInvalidSrcTypeNameCombo", new object[] { child.Name }));
			}
			if (text5 == null && (text2 == null || text == null || text3 == null))
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeControlMissingRequiredAttributes", new object[] { child.Name }));
			}
			SafeControlConfigEntry safeControlConfigEntry;
			if (text5 != null)
			{
				if (text4 != null)
				{
					throw new WebPartPageUserException(SPResource.GetString("SafeControlsAttributeNotSupportForUserControl", new object[] { child.Name, "UnsafeErrorMessage" }));
				}
				safeControlConfigEntry = new SafeControlConfigUserControlEntry(text5, flag, flag3, flag4, flag2, flag5, flag6, flag7);
			}
			else
			{
				safeControlConfigEntry = new SafeControlConfigTypeEntry(text2, text, text3, text4, flag3, flag4, flag5, flag6, flag7);
			}
			return safeControlConfigEntry;
		}

		// Token: 0x0600A398 RID: 41880 RVA: 0x00421334 File Offset: 0x0041F534
		public object Create(object parent, object configContext, XmlNode section)
		{
			SafeControlsContainer safeControlsContainer = parent as SafeControlsContainer;
			return SafeControlsConfigurationHandler.CreateSafeControlLists(section, safeControlsContainer, true);
		}
	}
}
