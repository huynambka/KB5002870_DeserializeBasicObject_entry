using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F3 RID: 4851
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPClientWebPartElement : SPElementDefinition
	{
		// Token: 0x17003991 RID: 14737
		// (get) Token: 0x0600BFCB RID: 49099 RVA: 0x004D948B File Offset: 0x004D768B
		public static string RootTag
		{
			get
			{
				return "ClientWebPart";
			}
		}

		// Token: 0x17003992 RID: 14738
		// (get) Token: 0x0600BFCC RID: 49100 RVA: 0x004D9492 File Offset: 0x004D7692
		public string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17003993 RID: 14739
		// (get) Token: 0x0600BFCD RID: 49101 RVA: 0x004D949F File Offset: 0x004D769F
		public string Title
		{
			get
			{
				return base.GetRootAttrVal("Title");
			}
		}

		// Token: 0x17003994 RID: 14740
		// (get) Token: 0x0600BFCE RID: 49102 RVA: 0x004D94AC File Offset: 0x004D76AC
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x0600BFCF RID: 49103 RVA: 0x004D94BC File Offset: 0x004D76BC
		internal override void Validate()
		{
			if (this.ContentLocation != null && this.SourcePageUrl != null)
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_CannotSetBothSrcAndLocationProperty", new object[] { this.Name }));
			}
			if (this.ContentLocation == null && this.SourcePageUrl == null)
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_SrcOrLocationPropertyNotSet", new object[] { this.Name }));
			}
			if (this.ContentLocation != null)
			{
				this.GetHtmlContent(CultureInfo.InvariantCulture);
			}
			this.EnsureClientPropertyMetadata();
			Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(ClientWebPart));
			foreach (SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata in this.PropertiesMetadata.Values)
			{
				if (clientWebPartPropertyMetadata.WebBrowsable && string.IsNullOrEmpty(clientWebPartPropertyMetadata.WebDisplayName))
				{
					throw new SPException(WebPartPageResource.GetString("ClientWebPart_NoWebDisplayName", new object[] { this.Name, clientWebPartPropertyMetadata.Name }));
				}
				int num;
				if (SPClientWebPartElement.ContainsInValidLanguageIndependentIdentifier(clientWebPartPropertyMetadata.Name, out num))
				{
					throw new SPException(WebPartPageResource.GetString("ClientWebPart_InvalidPropertyName", new object[]
					{
						this.Name,
						clientWebPartPropertyMetadata.Name,
						clientWebPartPropertyMetadata.Name[num],
						num + 1
					}));
				}
				if (personalizableProperties.ContainsKey(clientWebPartPropertyMetadata.Name))
				{
					throw new SPException(WebPartPageResource.GetString("ClientWebPart_PropertyDeclaredOnBaseClass", new object[] { this.Name, clientWebPartPropertyMetadata.Name }));
				}
			}
		}

		// Token: 0x0600BFD0 RID: 49104 RVA: 0x004D9680 File Offset: 0x004D7880
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
		}

		// Token: 0x0600BFD1 RID: 49105 RVA: 0x004D9684 File Offset: 0x004D7884
		internal string GetHtmlContent(CultureInfo ciFeatureCulture)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				text2 = this.ContentLocation;
				XmlDocument xmlDocument = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(base.FeatureDefinition, text2, ciFeatureCulture);
				text = xmlDocument.OuterXml;
			}
			catch (Exception ex)
			{
				string text3 = null;
				try
				{
					if (!base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, text2))
					{
						text3 = WebPartPageResource.GetString("ClientWebPart_ContentHtmlFileNotFound", new object[] { this.Name, text2 });
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(143395U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Exception occured determining if contentHtml file exist {0}.", new object[] { ex2.ToString() });
				}
				if (text3 == null)
				{
					text3 = WebPartPageResource.GetString("ClientWebPart_FailedToLoadContentHtml", new object[] { this.Name });
				}
				throw new SPException(text3, ex);
			}
			return text;
		}

		// Token: 0x17003995 RID: 14741
		// (get) Token: 0x0600BFD2 RID: 49106 RVA: 0x004D9788 File Offset: 0x004D7988
		internal Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> PropertiesMetadata
		{
			get
			{
				this.EnsureClientPropertyMetadata();
				return this.m_propertiesMetadata;
			}
		}

		// Token: 0x17003996 RID: 14742
		// (get) Token: 0x0600BFD3 RID: 49107 RVA: 0x004D9798 File Offset: 0x004D7998
		private string ContentLocation
		{
			get
			{
				string text = null;
				XmlAttribute xmlAttribute = base.XmlDefinition.SelectSingleNode("wss:Content/@Location", base.NamespaceManager) as XmlAttribute;
				if (xmlAttribute != null)
				{
					text = xmlAttribute.Value;
				}
				return text;
			}
		}

		// Token: 0x17003997 RID: 14743
		// (get) Token: 0x0600BFD4 RID: 49108 RVA: 0x004D97D0 File Offset: 0x004D79D0
		internal Unit DefaultWidth
		{
			get
			{
				if (this.m_defaultWidth == null)
				{
					string text = base.GetRootAttrVal("DefaultWidth");
					if (text == null)
					{
						text = string.Empty;
					}
					this.m_defaultWidth = new Unit?(Microsoft.SharePoint.WebPartPages.WebPart.ConvertStringToUnit(text));
				}
				return this.m_defaultWidth.Value;
			}
		}

		// Token: 0x17003998 RID: 14744
		// (get) Token: 0x0600BFD5 RID: 49109 RVA: 0x004D981C File Offset: 0x004D7A1C
		internal Unit DefaultHeight
		{
			get
			{
				if (this.m_defaultHeight == null)
				{
					string text = base.GetRootAttrVal("DefaultHeight");
					if (text == null)
					{
						text = string.Empty;
					}
					this.m_defaultHeight = new Unit?(Microsoft.SharePoint.WebPartPages.WebPart.ConvertStringToUnit(text));
				}
				return this.m_defaultHeight.Value;
			}
		}

		// Token: 0x17003999 RID: 14745
		// (get) Token: 0x0600BFD6 RID: 49110 RVA: 0x004D9868 File Offset: 0x004D7A68
		internal string SourcePageUrl
		{
			get
			{
				string text = null;
				XmlAttribute xmlAttribute = base.XmlDefinition.SelectSingleNode("wss:Content/@Src", base.NamespaceManager) as XmlAttribute;
				if (xmlAttribute != null)
				{
					text = xmlAttribute.Value;
				}
				return text;
			}
		}

		// Token: 0x0600BFD7 RID: 49111 RVA: 0x004D98A0 File Offset: 0x004D7AA0
		private void EnsureClientPropertyMetadata()
		{
			if (this.m_propertiesMetadata == null)
			{
				this.m_propertiesMetadata = new Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata>(StringComparer.Ordinal);
				XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes("wss:Properties/wss:Property", base.NamespaceManager);
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata = new SPClientWebPartElement.ClientWebPartPropertyMetadata(this, xmlNode, base.NamespaceManager);
						if (string.IsNullOrEmpty(clientWebPartPropertyMetadata.Name))
						{
							throw new SPException(WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", new object[] { this.Name, "Name", "Property" }));
						}
						try
						{
							this.m_propertiesMetadata.Add(clientWebPartPropertyMetadata.Name, clientWebPartPropertyMetadata);
						}
						catch (ArgumentException ex)
						{
							throw new SPException(WebPartPageResource.GetString("ClientWebPart_ElementsHaveSameAttributeValue", new object[] { this.Name, "Property", clientWebPartPropertyMetadata.Name, "Name" }), ex);
						}
					}
				}
			}
		}

		// Token: 0x0600BFD8 RID: 49112 RVA: 0x004D99E8 File Offset: 0x004D7BE8
		private static bool ContainsInValidLanguageIndependentIdentifier(string value, out int invalidCharPosition)
		{
			invalidCharPosition = -1;
			if (value.Length == 0)
			{
				return false;
			}
			if (char.GetUnicodeCategory(value[0]) == UnicodeCategory.DecimalDigitNumber)
			{
				invalidCharPosition = 0;
				return true;
			}
			int i = 0;
			while (i < value.Length)
			{
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(value[i]);
				UnicodeCategory unicodeCategory2 = unicodeCategory;
				switch (unicodeCategory2)
				{
				case UnicodeCategory.UppercaseLetter:
				case UnicodeCategory.LowercaseLetter:
				case UnicodeCategory.TitlecaseLetter:
				case UnicodeCategory.ModifierLetter:
				case UnicodeCategory.OtherLetter:
				case UnicodeCategory.NonSpacingMark:
				case UnicodeCategory.SpacingCombiningMark:
				case UnicodeCategory.DecimalDigitNumber:
					break;
				case UnicodeCategory.EnclosingMark:
					goto IL_0063;
				default:
					if (unicodeCategory2 != UnicodeCategory.ConnectorPunctuation)
					{
						goto IL_0063;
					}
					break;
				}
				i++;
				continue;
				IL_0063:
				invalidCharPosition = i;
				return true;
			}
			return false;
		}

		// Token: 0x04007116 RID: 28950
		private Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> m_propertiesMetadata;

		// Token: 0x04007117 RID: 28951
		private Unit? m_defaultHeight;

		// Token: 0x04007118 RID: 28952
		private Unit? m_defaultWidth;

		// Token: 0x020012F4 RID: 4852
		internal enum ClientWebPartPropertyType : byte
		{
			// Token: 0x0400711A RID: 28954
			None,
			// Token: 0x0400711B RID: 28955
			String,
			// Token: 0x0400711C RID: 28956
			Int,
			// Token: 0x0400711D RID: 28957
			Boolean,
			// Token: 0x0400711E RID: 28958
			Enum
		}

		// Token: 0x020012F5 RID: 4853
		internal class ClientWebPartPropertyMetadata
		{
			// Token: 0x0600BFD9 RID: 49113 RVA: 0x004D9A6C File Offset: 0x004D7C6C
			internal ClientWebPartPropertyMetadata(SPClientWebPartElement clientWebPartElement, XmlNode propertyNode, XmlNamespaceManager elementDefinitionNamespaceManager)
			{
				this.m_clientWebPartElement = clientWebPartElement;
				this.m_propertyNode = propertyNode;
				this.m_elementDefinitionNamespaceManager = elementDefinitionNamespaceManager;
				if (!this.TestIfPropertyValueValid(this.DefaultValue))
				{
					string text;
					if (string.IsNullOrEmpty(this.DefaultValue))
					{
						text = WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", new object[]
						{
							this.m_clientWebPartElement.Name,
							this.Name,
							propertyNode.Name
						});
					}
					else
					{
						text = WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", new object[]
						{
							this.m_clientWebPartElement.Name,
							this.DefaultValue,
							this.Name,
							propertyNode.Name
						});
					}
					throw new SPException(text);
				}
			}

			// Token: 0x1700399A RID: 14746
			// (get) Token: 0x0600BFDA RID: 49114 RVA: 0x004D9B2A File Offset: 0x004D7D2A
			internal string Name
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_propertyNode, "Name");
				}
			}

			// Token: 0x1700399B RID: 14747
			// (get) Token: 0x0600BFDB RID: 49115 RVA: 0x004D9B3C File Offset: 0x004D7D3C
			internal string DefaultValue
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_propertyNode, "DefaultValue");
				}
			}

			// Token: 0x1700399C RID: 14748
			// (get) Token: 0x0600BFDC RID: 49116 RVA: 0x004D9B50 File Offset: 0x004D7D50
			internal PersonalizationScope PersonalizationScope
			{
				get
				{
					bool flag = true;
					PersonalizationScope personalizationScope = PersonalizationScope.Shared;
					string text = SPUtility.XmlGetAttrVal(this.m_propertyNode, "PersonalizationScope");
					if (text != null)
					{
						string text2;
						if ((text2 = text) != null)
						{
							if (text2 == "shared")
							{
								personalizationScope = PersonalizationScope.Shared;
								goto IL_0043;
							}
							if (text2 == "user")
							{
								personalizationScope = PersonalizationScope.User;
								goto IL_0043;
							}
						}
						flag = false;
					}
					IL_0043:
					if (!flag)
					{
						throw new SPException(WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", new object[]
						{
							this.m_clientWebPartElement.Name,
							text,
							"PersonalizationScope",
							this.m_propertyNode.Name
						}));
					}
					return personalizationScope;
				}
			}

			// Token: 0x1700399D RID: 14749
			// (get) Token: 0x0600BFDD RID: 49117 RVA: 0x004D9BEA File Offset: 0x004D7DEA
			internal bool PersonalizableIsSensitive
			{
				get
				{
					return this.GetBoolProperty("PersonalizableIsSensitive", false);
				}
			}

			// Token: 0x1700399E RID: 14750
			// (get) Token: 0x0600BFDE RID: 49118 RVA: 0x004D9BF8 File Offset: 0x004D7DF8
			internal bool RequiresDesignerPermission
			{
				get
				{
					return this.GetBoolProperty("RequiresDesignerPermission", true);
				}
			}

			// Token: 0x1700399F RID: 14751
			// (get) Token: 0x0600BFDF RID: 49119 RVA: 0x004D9C06 File Offset: 0x004D7E06
			internal bool ManagedLinkFixup
			{
				get
				{
					return this.GetBoolProperty("ManagedLinkFixup", false);
				}
			}

			// Token: 0x170039A0 RID: 14752
			// (get) Token: 0x0600BFE0 RID: 49120 RVA: 0x004D9C14 File Offset: 0x004D7E14
			internal bool ManagedLinkConvertServerLinksToRelative
			{
				get
				{
					return this.GetBoolProperty("ManagedLinkConvertServerLinksToRelative", false);
				}
			}

			// Token: 0x170039A1 RID: 14753
			// (get) Token: 0x0600BFE1 RID: 49121 RVA: 0x004D9C22 File Offset: 0x004D7E22
			internal bool Multilingual
			{
				get
				{
					return this.GetBoolProperty("Multilingual", false);
				}
			}

			// Token: 0x170039A2 RID: 14754
			// (get) Token: 0x0600BFE2 RID: 49122 RVA: 0x004D9C30 File Offset: 0x004D7E30
			internal string WebCategory
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_propertyNode, "WebCategory");
				}
			}

			// Token: 0x170039A3 RID: 14755
			// (get) Token: 0x0600BFE3 RID: 49123 RVA: 0x004D9C42 File Offset: 0x004D7E42
			internal string WebDescription
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_propertyNode, "WebDescription");
				}
			}

			// Token: 0x170039A4 RID: 14756
			// (get) Token: 0x0600BFE4 RID: 49124 RVA: 0x004D9C54 File Offset: 0x004D7E54
			internal bool WebBrowsable
			{
				get
				{
					return this.GetBoolProperty("WebBrowsable", true);
				}
			}

			// Token: 0x170039A5 RID: 14757
			// (get) Token: 0x0600BFE5 RID: 49125 RVA: 0x004D9C62 File Offset: 0x004D7E62
			internal string WebDisplayName
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_propertyNode, "WebDisplayName");
				}
			}

			// Token: 0x0600BFE6 RID: 49126 RVA: 0x004D9C74 File Offset: 0x004D7E74
			internal bool TestIfPropertyValueValid(string value)
			{
				bool flag = false;
				switch (this.PropertyType)
				{
				case SPClientWebPartElement.ClientWebPartPropertyType.String:
					flag = true;
					break;
				case SPClientWebPartElement.ClientWebPartPropertyType.Int:
				{
					int num;
					flag = int.TryParse(value, out num);
					break;
				}
				case SPClientWebPartElement.ClientWebPartPropertyType.Boolean:
				{
					bool flag2;
					flag = bool.TryParse(value, out flag2);
					break;
				}
				case SPClientWebPartElement.ClientWebPartPropertyType.Enum:
					if (!string.IsNullOrEmpty(value))
					{
						Dictionary<string, string> clientPropertyEnumItems = this.GetClientPropertyEnumItems();
						string text;
						flag = clientPropertyEnumItems.TryGetValue(value, out text);
					}
					break;
				}
				return flag;
			}

			// Token: 0x170039A6 RID: 14758
			// (get) Token: 0x0600BFE7 RID: 49127 RVA: 0x004D9CDC File Offset: 0x004D7EDC
			internal SPClientWebPartElement.ClientWebPartPropertyType PropertyType
			{
				get
				{
					string text = SPUtility.XmlGetAttrVal(this.m_propertyNode, "Type");
					if (text != null)
					{
						string text2;
						if ((text2 = text) != null)
						{
							if (text2 == "string")
							{
								return SPClientWebPartElement.ClientWebPartPropertyType.String;
							}
							if (text2 == "int")
							{
								return SPClientWebPartElement.ClientWebPartPropertyType.Int;
							}
							if (text2 == "boolean")
							{
								return SPClientWebPartElement.ClientWebPartPropertyType.Boolean;
							}
							if (text2 == "enum")
							{
								return SPClientWebPartElement.ClientWebPartPropertyType.Enum;
							}
						}
						string @string = WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", new object[]
						{
							this.m_clientWebPartElement.Name,
							text,
							"Type",
							this.m_propertyNode.Name
						});
						throw new SPException(@string);
					}
					return SPClientWebPartElement.ClientWebPartPropertyType.String;
				}
			}

			// Token: 0x0600BFE8 RID: 49128 RVA: 0x004D9D98 File Offset: 0x004D7F98
			internal Dictionary<string, string> GetClientPropertyEnumItems()
			{
				if (this.m_enumItems == null)
				{
					this.m_enumItems = new Dictionary<string, string>(StringComparer.Ordinal);
					XmlNodeList xmlNodeList = this.m_propertyNode.SelectNodes("wss:EnumItems/wss:EnumItem", this.m_elementDefinitionNamespaceManager);
					if (xmlNodeList != null)
					{
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							string text = SPUtility.XmlGetAttrVal(xmlNode, "Value");
							string text2 = SPUtility.XmlGetAttrVal(xmlNode, "WebDisplayName");
							try
							{
								this.m_enumItems.Add(text, text2);
							}
							catch (ArgumentNullException ex)
							{
								throw new SPException(WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", new object[]
								{
									this.m_clientWebPartElement.Name,
									"Value",
									"EnumItem"
								}), ex);
							}
							catch (ArgumentException ex2)
							{
								throw new SPException(WebPartPageResource.GetString("ClientWebPart_ElementsHaveSameAttributeValue", new object[]
								{
									this.m_clientWebPartElement.Name,
									"EnumItem",
									text,
									"Value"
								}), ex2);
							}
						}
					}
				}
				return this.m_enumItems;
			}

			// Token: 0x0600BFE9 RID: 49129 RVA: 0x004D9EF8 File Offset: 0x004D80F8
			private bool GetBoolProperty(string atributeName, bool defaultValue)
			{
				string text = SPUtility.XmlGetAttrVal(this.m_propertyNode, atributeName);
				bool flag;
				if (text == null)
				{
					flag = defaultValue;
				}
				else if (!bool.TryParse(text, out flag))
				{
					throw new SPException(WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", new object[]
					{
						this.m_clientWebPartElement.Name,
						text,
						atributeName,
						this.m_propertyNode.Name
					}));
				}
				return flag;
			}

			// Token: 0x0400711F RID: 28959
			private SPClientWebPartElement m_clientWebPartElement;

			// Token: 0x04007120 RID: 28960
			private XmlNode m_propertyNode;

			// Token: 0x04007121 RID: 28961
			private XmlNamespaceManager m_elementDefinitionNamespaceManager;

			// Token: 0x04007122 RID: 28962
			private Dictionary<string, string> m_enumItems;
		}
	}
}
