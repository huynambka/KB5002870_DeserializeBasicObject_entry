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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPClientWebPartElement : SPElementDefinition
{
	internal enum ClientWebPartPropertyType : byte
	{
		None,
		String,
		Int,
		Boolean,
		Enum
	}

	internal class ClientWebPartPropertyMetadata
	{
		private SPClientWebPartElement m_clientWebPartElement;

		private XmlNode m_propertyNode;

		private XmlNamespaceManager m_elementDefinitionNamespaceManager;

		private Dictionary<string, string> m_enumItems;

		internal string Name => SPUtility.XmlGetAttrVal(m_propertyNode, "Name");

		internal string DefaultValue => SPUtility.XmlGetAttrVal(m_propertyNode, "DefaultValue");

		internal PersonalizationScope PersonalizationScope
		{
			get
			{
				bool flag = true;
				PersonalizationScope result = PersonalizationScope.Shared;
				string text = SPUtility.XmlGetAttrVal(m_propertyNode, "PersonalizationScope");
				if (text != null)
				{
					switch (text)
					{
					case "shared":
						result = PersonalizationScope.Shared;
						break;
					case "user":
						result = PersonalizationScope.User;
						break;
					default:
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					throw new SPException(WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", m_clientWebPartElement.Name, text, "PersonalizationScope", m_propertyNode.Name));
				}
				return result;
			}
		}

		internal bool PersonalizableIsSensitive => GetBoolProperty("PersonalizableIsSensitive", defaultValue: false);

		internal bool RequiresDesignerPermission => GetBoolProperty("RequiresDesignerPermission", defaultValue: true);

		internal bool ManagedLinkFixup => GetBoolProperty("ManagedLinkFixup", defaultValue: false);

		internal bool ManagedLinkConvertServerLinksToRelative => GetBoolProperty("ManagedLinkConvertServerLinksToRelative", defaultValue: false);

		internal bool Multilingual => GetBoolProperty("Multilingual", defaultValue: false);

		internal string WebCategory => SPUtility.XmlGetAttrVal(m_propertyNode, "WebCategory");

		internal string WebDescription => SPUtility.XmlGetAttrVal(m_propertyNode, "WebDescription");

		internal bool WebBrowsable => GetBoolProperty("WebBrowsable", defaultValue: true);

		internal string WebDisplayName => SPUtility.XmlGetAttrVal(m_propertyNode, "WebDisplayName");

		internal ClientWebPartPropertyType PropertyType
		{
			get
			{
				ClientWebPartPropertyType clientWebPartPropertyType = ClientWebPartPropertyType.None;
				string text = SPUtility.XmlGetAttrVal(m_propertyNode, "Type");
				if (text != null)
				{
					switch (text)
					{
					case "string":
						return ClientWebPartPropertyType.String;
					case "int":
						return ClientWebPartPropertyType.Int;
					case "boolean":
						return ClientWebPartPropertyType.Boolean;
					case "enum":
						return ClientWebPartPropertyType.Enum;
					default:
					{
						string strMessage = WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", m_clientWebPartElement.Name, text, "Type", m_propertyNode.Name);
						throw new SPException(strMessage);
					}
					}
				}
				return ClientWebPartPropertyType.String;
			}
		}

		internal ClientWebPartPropertyMetadata(SPClientWebPartElement clientWebPartElement, XmlNode propertyNode, XmlNamespaceManager elementDefinitionNamespaceManager)
		{
			m_clientWebPartElement = clientWebPartElement;
			m_propertyNode = propertyNode;
			m_elementDefinitionNamespaceManager = elementDefinitionNamespaceManager;
			if (!TestIfPropertyValueValid(DefaultValue))
			{
				throw new SPException((!string.IsNullOrEmpty(DefaultValue)) ? WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", m_clientWebPartElement.Name, DefaultValue, Name, propertyNode.Name) : WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", m_clientWebPartElement.Name, Name, propertyNode.Name));
			}
		}

		internal bool TestIfPropertyValueValid(string value)
		{
			bool result = false;
			switch (PropertyType)
			{
			case ClientWebPartPropertyType.String:
				result = true;
				break;
			case ClientWebPartPropertyType.Int:
			{
				result = int.TryParse(value, out var _);
				break;
			}
			case ClientWebPartPropertyType.Boolean:
			{
				result = bool.TryParse(value, out var _);
				break;
			}
			case ClientWebPartPropertyType.Enum:
				if (!string.IsNullOrEmpty(value))
				{
					Dictionary<string, string> clientPropertyEnumItems = GetClientPropertyEnumItems();
					result = clientPropertyEnumItems.TryGetValue(value, out var _);
				}
				break;
			}
			return result;
		}

		internal Dictionary<string, string> GetClientPropertyEnumItems()
		{
			if (m_enumItems == null)
			{
				m_enumItems = new Dictionary<string, string>(StringComparer.Ordinal);
				XmlNodeList xmlNodeList = m_propertyNode.SelectNodes("wss:EnumItems/wss:EnumItem", m_elementDefinitionNamespaceManager);
				if (xmlNodeList != null)
				{
					foreach (XmlNode item in xmlNodeList)
					{
						string text = SPUtility.XmlGetAttrVal(item, "Value");
						string value = SPUtility.XmlGetAttrVal(item, "WebDisplayName");
						try
						{
							m_enumItems.Add(text, value);
						}
						catch (ArgumentNullException innerEx)
						{
							throw new SPException(WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", m_clientWebPartElement.Name, "Value", "EnumItem"), innerEx);
						}
						catch (ArgumentException innerEx2)
						{
							throw new SPException(WebPartPageResource.GetString("ClientWebPart_ElementsHaveSameAttributeValue", m_clientWebPartElement.Name, "EnumItem", text, "Value"), innerEx2);
						}
					}
				}
			}
			return m_enumItems;
		}

		private bool GetBoolProperty(string atributeName, bool defaultValue)
		{
			string text = SPUtility.XmlGetAttrVal(m_propertyNode, atributeName);
			if (text == null)
			{
				return defaultValue;
			}
			if (!bool.TryParse(text, out var result))
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_UnsupportedAttributeValue", m_clientWebPartElement.Name, text, atributeName, m_propertyNode.Name));
			}
			return result;
		}
	}

	private Dictionary<string, ClientWebPartPropertyMetadata> m_propertiesMetadata;

	private Unit? m_defaultHeight;

	private Unit? m_defaultWidth;

	public static string RootTag => "ClientWebPart";

	public string Name => GetRootAttrVal("Name");

	public string Title => GetRootAttrVal("Title");

	public string Description => GetRootAttrVal("Description");

	internal Dictionary<string, ClientWebPartPropertyMetadata> PropertiesMetadata
	{
		get
		{
			EnsureClientPropertyMetadata();
			return m_propertiesMetadata;
		}
	}

	private string ContentLocation
	{
		get
		{
			string result = null;
			if (base.XmlDefinition.SelectSingleNode("wss:Content/@Location", base.NamespaceManager) is XmlAttribute xmlAttribute)
			{
				result = xmlAttribute.Value;
			}
			return result;
		}
	}

	internal Unit DefaultWidth
	{
		get
		{
			if (!m_defaultWidth.HasValue)
			{
				string text = GetRootAttrVal("DefaultWidth");
				if (text == null)
				{
					text = string.Empty;
				}
				m_defaultWidth = Microsoft.SharePoint.WebPartPages.WebPart.ConvertStringToUnit(text);
			}
			return m_defaultWidth.Value;
		}
	}

	internal Unit DefaultHeight
	{
		get
		{
			if (!m_defaultHeight.HasValue)
			{
				string text = GetRootAttrVal("DefaultHeight");
				if (text == null)
				{
					text = string.Empty;
				}
				m_defaultHeight = Microsoft.SharePoint.WebPartPages.WebPart.ConvertStringToUnit(text);
			}
			return m_defaultHeight.Value;
		}
	}

	internal string SourcePageUrl
	{
		get
		{
			string result = null;
			if (base.XmlDefinition.SelectSingleNode("wss:Content/@Src", base.NamespaceManager) is XmlAttribute xmlAttribute)
			{
				result = xmlAttribute.Value;
			}
			return result;
		}
	}

	internal override void Validate()
	{
		if (ContentLocation != null && SourcePageUrl != null)
		{
			throw new SPException(WebPartPageResource.GetString("ClientWebPart_CannotSetBothSrcAndLocationProperty", Name));
		}
		if (ContentLocation == null && SourcePageUrl == null)
		{
			throw new SPException(WebPartPageResource.GetString("ClientWebPart_SrcOrLocationPropertyNotSet", Name));
		}
		if (ContentLocation != null)
		{
			GetHtmlContent(CultureInfo.InvariantCulture);
		}
		EnsureClientPropertyMetadata();
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(ClientWebPart));
		foreach (ClientWebPartPropertyMetadata value in PropertiesMetadata.Values)
		{
			if (value.WebBrowsable && string.IsNullOrEmpty(value.WebDisplayName))
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_NoWebDisplayName", Name, value.Name));
			}
			if (ContainsInValidLanguageIndependentIdentifier(value.Name, out var invalidCharPosition))
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_InvalidPropertyName", Name, value.Name, value.Name[invalidCharPosition], invalidCharPosition + 1));
			}
			if (personalizableProperties.ContainsKey(value.Name))
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_PropertyDeclaredOnBaseClass", Name, value.Name));
			}
		}
	}

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
	}

	internal string GetHtmlContent(CultureInfo ciFeatureCulture)
	{
		string empty = string.Empty;
		string text = string.Empty;
		try
		{
			text = ContentLocation;
			XmlDocument xmlDocument = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(base.FeatureDefinition, text, ciFeatureCulture);
			return xmlDocument.OuterXml;
		}
		catch (Exception innerEx)
		{
			string text2 = null;
			try
			{
				if (!base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, text))
				{
					text2 = WebPartPageResource.GetString("ClientWebPart_ContentHtmlFileNotFound", Name, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(143395u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Exception occured determining if contentHtml file exist {0}.", ex.ToString());
			}
			if (text2 == null)
			{
				text2 = WebPartPageResource.GetString("ClientWebPart_FailedToLoadContentHtml", Name);
			}
			throw new SPException(text2, innerEx);
		}
	}

	private void EnsureClientPropertyMetadata()
	{
		if (m_propertiesMetadata != null)
		{
			return;
		}
		m_propertiesMetadata = new Dictionary<string, ClientWebPartPropertyMetadata>(StringComparer.Ordinal);
		XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes("wss:Properties/wss:Property", base.NamespaceManager);
		if (xmlNodeList == null)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			ClientWebPartPropertyMetadata clientWebPartPropertyMetadata = new ClientWebPartPropertyMetadata(this, item, base.NamespaceManager);
			if (string.IsNullOrEmpty(clientWebPartPropertyMetadata.Name))
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_AttributeValueCannotBeEmpty", Name, "Name", "Property"));
			}
			try
			{
				m_propertiesMetadata.Add(clientWebPartPropertyMetadata.Name, clientWebPartPropertyMetadata);
			}
			catch (ArgumentException innerEx)
			{
				throw new SPException(WebPartPageResource.GetString("ClientWebPart_ElementsHaveSameAttributeValue", Name, "Property", clientWebPartPropertyMetadata.Name, "Name"), innerEx);
			}
		}
	}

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
		for (int i = 0; i < value.Length; i++)
		{
			switch (char.GetUnicodeCategory(value[i]))
			{
			case UnicodeCategory.UppercaseLetter:
			case UnicodeCategory.LowercaseLetter:
			case UnicodeCategory.TitlecaseLetter:
			case UnicodeCategory.ModifierLetter:
			case UnicodeCategory.OtherLetter:
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.SpacingCombiningMark:
			case UnicodeCategory.DecimalDigitNumber:
			case UnicodeCategory.ConnectorPunctuation:
				continue;
			}
			invalidCharPosition = i;
			return true;
		}
		return false;
	}
}
