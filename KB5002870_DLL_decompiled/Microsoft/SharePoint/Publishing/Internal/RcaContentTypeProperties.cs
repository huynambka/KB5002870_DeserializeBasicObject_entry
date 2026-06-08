using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class RcaContentTypeProperties
{
	internal enum SupportedRcaProperties
	{
		InheritParentSettings,
		SelectedPageLayout,
		SelectedPageField,
		SelectedStylesField,
		CreatePageWithSourceDocument,
		ConfiguredPageLocation,
		AllowChangeLocationConfig,
		CreateSynchronously,
		AllowChangeProcessingConfig,
		ConverterSpecificSettings
	}

	internal const string RcaPropertiesNamespacePrefix = "rca";

	internal const string RcaPropertiesNamespaceUri = "urn:sharePointPublishingRcaProperties";

	internal const string ListGuid = "List";

	internal const string ContentTypeName = "ctype";

	internal const string ConverterGuid = "Converter";

	internal const string RcaPropertiesTopLevelNode = "RCAuthoringProperties";

	internal const string RcaProperty = "property";

	internal const string RcaTypeAttribute = "type";

	internal const string RcaConverterType = "Converter";

	internal const string RcaConverterGuidAttribute = "guid";

	internal const string OriginalSource = "OriginalSource";

	internal const string OutOfBoxLayout = "PageFromDocLayout.aspx";

	private XmlDocument myXmlDocument;

	private XmlNamespaceManager myNsmgr;

	private SPContentType myContentType;

	private bool inheritSettingsFromParent = true;

	private string selectedPageLayout = string.Empty;

	private string selectedPageField = string.Empty;

	private string selectedStylesField = string.Empty;

	private bool createInSiteWithSourceDocument = true;

	private bool allowChangeCreationLocation = true;

	private string pageCreationCustomPath = string.Empty;

	private bool createPagesSynchronously = true;

	private bool allowChangeProcessingSetting = true;

	private string converterGuid = string.Empty;

	private string converterSpecificSettings = string.Empty;

	private bool canUpdate;

	internal bool InheritSettingsFromParent
	{
		get
		{
			return inheritSettingsFromParent;
		}
		set
		{
			inheritSettingsFromParent = value;
		}
	}

	internal string SelectedPageLayout
	{
		get
		{
			if (string.IsNullOrEmpty(selectedPageLayout))
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(myContentType.Parent.ResourceFolder.ParentWeb);
				PageLayout[] availablePageLayouts = publishingWeb.GetAvailablePageLayouts();
				PageLayout[] array = availablePageLayouts;
				foreach (PageLayout pageLayout in array)
				{
					if (pageLayout.ServerRelativeUrl.EndsWith("PageFromDocLayout.aspx", StringComparison.OrdinalIgnoreCase))
					{
						selectedPageLayout = ((SPItem)pageLayout.baseListItem).ID.ToString(CultureInfo.InvariantCulture);
						break;
					}
				}
				if (string.IsNullOrEmpty(selectedPageLayout))
				{
					ULS.SendTraceTag(913322606u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to retrieve default page layout in RcaContentTypeProperties");
				}
			}
			return selectedPageLayout;
		}
		set
		{
			selectedPageLayout = value;
		}
	}

	internal string SelectedPageField
	{
		get
		{
			if (string.IsNullOrEmpty(selectedPageField))
			{
				selectedPageField = FieldId.PublishingPageContent.ToString();
			}
			return selectedPageField;
		}
		set
		{
			selectedPageField = value;
		}
	}

	internal string SelectedStylesField
	{
		get
		{
			if (string.IsNullOrEmpty(selectedStylesField))
			{
				selectedStylesField = FieldId.HeaderStylesDefinitions.ToString();
			}
			return selectedStylesField;
		}
		set
		{
			selectedStylesField = value;
		}
	}

	internal bool CreateInSiteWithSourceDocument
	{
		get
		{
			return createInSiteWithSourceDocument;
		}
		set
		{
			createInSiteWithSourceDocument = value;
		}
	}

	internal bool AllowChangeCreationLocation
	{
		get
		{
			return allowChangeCreationLocation;
		}
		set
		{
			allowChangeCreationLocation = value;
		}
	}

	internal string PageCreationCustomPath
	{
		get
		{
			return pageCreationCustomPath;
		}
		set
		{
			pageCreationCustomPath = value;
		}
	}

	internal bool CreatePagesSynchronously
	{
		get
		{
			return createPagesSynchronously;
		}
		set
		{
			createPagesSynchronously = value;
		}
	}

	internal bool AllowChangeProcessingSetting
	{
		get
		{
			return allowChangeProcessingSetting;
		}
		set
		{
			allowChangeProcessingSetting = value;
		}
	}

	internal string ConverterSpecificSettings
	{
		get
		{
			return converterSpecificSettings;
		}
		set
		{
			converterSpecificSettings = value;
		}
	}

	private RcaContentTypeProperties()
	{
	}

	private void DoCommonConstruction(SPContentType myContentType, string converterGuid)
	{
		this.converterGuid = converterGuid;
		this.myContentType = myContentType;
		myXmlDocument = new XmlDocument();
		myNsmgr = new XmlNamespaceManager(myXmlDocument.NameTable);
		myNsmgr.AddNamespace("rca", "urn:sharePointPublishingRcaProperties");
	}

	internal RcaContentTypeProperties(SPContentType myContentType, string converterGuid)
	{
		DoCommonConstruction(myContentType, converterGuid);
		string text = this.myContentType.XmlDocuments["urn:sharePointPublishingRcaProperties"];
		if (text == null)
		{
			text = "<rca:RCAuthoringProperties xmlns:rca=\"urn:sharePointPublishingRcaProperties\"></rca:RCAuthoringProperties>";
		}
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			myXmlDocument.Load(xmlTextReader);
		}
		InitializeAllProperties();
		canUpdate = true;
	}

	internal RcaContentTypeProperties(SPContentType myContentType, string converterGuid, string settingsXml)
	{
		DoCommonConstruction(myContentType, converterGuid);
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(settingsXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			myXmlDocument.Load(xmlTextReader);
		}
		InitializeAllProperties();
	}

	internal void Update()
	{
		if (canUpdate)
		{
			SetRcaXmlProperty(SupportedRcaProperties.InheritParentSettings, InheritSettingsFromParent.ToString());
			SetRcaXmlProperty(SupportedRcaProperties.SelectedPageLayout, SelectedPageLayout);
			SetRcaXmlProperty(SupportedRcaProperties.SelectedPageField, SelectedPageField);
			SetRcaXmlProperty(SupportedRcaProperties.SelectedStylesField, SelectedStylesField);
			SetRcaXmlProperty(SupportedRcaProperties.CreatePageWithSourceDocument, CreateInSiteWithSourceDocument.ToString());
			SetRcaXmlProperty(SupportedRcaProperties.AllowChangeLocationConfig, AllowChangeCreationLocation.ToString());
			SetRcaXmlProperty(SupportedRcaProperties.ConfiguredPageLocation, PageCreationCustomPath);
			SetRcaXmlProperty(SupportedRcaProperties.CreateSynchronously, CreatePagesSynchronously.ToString());
			SetRcaXmlProperty(SupportedRcaProperties.AllowChangeProcessingConfig, AllowChangeProcessingSetting.ToString());
			SetRcaXmlProperty(SupportedRcaProperties.ConverterSpecificSettings, ConverterSpecificSettings);
			myContentType.XmlDocuments.Delete("urn:sharePointPublishingRcaProperties");
			myContentType.XmlDocuments.Add(myXmlDocument);
			myContentType.Update();
		}
		else
		{
			ULS.SendTraceTag(913322607u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Call to RcaProperties.Update(), but the object was not created from an updatable object");
		}
	}

	private void InitializeAllProperties()
	{
		inheritSettingsFromParent = ParsedBoolean(GetRcaXmlProperty(SupportedRcaProperties.InheritParentSettings), inheritSettingsFromParent);
		selectedPageLayout = GetRcaXmlProperty(SupportedRcaProperties.SelectedPageLayout);
		selectedPageField = GetRcaXmlProperty(SupportedRcaProperties.SelectedPageField);
		selectedStylesField = GetRcaXmlProperty(SupportedRcaProperties.SelectedStylesField);
		createInSiteWithSourceDocument = ParsedBoolean(GetRcaXmlProperty(SupportedRcaProperties.CreatePageWithSourceDocument), createInSiteWithSourceDocument);
		allowChangeCreationLocation = ParsedBoolean(GetRcaXmlProperty(SupportedRcaProperties.AllowChangeLocationConfig), allowChangeCreationLocation);
		pageCreationCustomPath = GetRcaXmlProperty(SupportedRcaProperties.ConfiguredPageLocation);
		createPagesSynchronously = ParsedBoolean(GetRcaXmlProperty(SupportedRcaProperties.CreateSynchronously), createPagesSynchronously);
		allowChangeProcessingSetting = ParsedBoolean(GetRcaXmlProperty(SupportedRcaProperties.AllowChangeProcessingConfig), allowChangeProcessingSetting);
		converterSpecificSettings = GetRcaXmlProperty(SupportedRcaProperties.ConverterSpecificSettings);
	}

	private static bool ParsedBoolean(string booleanString, bool defaultValue)
	{
		if (booleanString.Length != 0)
		{
			try
			{
				return bool.Parse(booleanString);
			}
			catch (FormatException)
			{
				return defaultValue;
			}
		}
		return defaultValue;
	}

	private static string GetPropertyXPathQuery(SupportedRcaProperties configProperty, string converterGuid)
	{
		return GetConverterSpecificXPathQuery(converterGuid) + "/rca:property[@rca:type='" + configProperty.ToString() + "']";
	}

	private static string GetConverterSpecificXPathQuery(string converterGuid)
	{
		return GetConvertersXPathQuery() + "/rca:Converter[@rca:guid='" + converterGuid.Replace("'", "") + "']";
	}

	private static string GetConvertersXPathQuery()
	{
		return "/rca:RCAuthoringProperties";
	}

	private XmlNode ConverterSettingsInXmlDocument()
	{
		string converterSpecificXPathQuery = GetConverterSpecificXPathQuery(converterGuid);
		return myXmlDocument.SelectSingleNode(converterSpecificXPathQuery, myNsmgr);
	}

	private void SetRcaXmlProperty(SupportedRcaProperties configProperty, string propertyText)
	{
		string propertyXPathQuery = GetPropertyXPathQuery(configProperty, converterGuid);
		XmlNode xmlNode = myXmlDocument.DocumentElement.SelectSingleNode(propertyXPathQuery, myNsmgr);
		XmlNode xmlNode2 = myXmlDocument.CreateNode(XmlNodeType.Element, "rca", "property", "urn:sharePointPublishingRcaProperties");
		XmlNode xmlNode3 = myXmlDocument.CreateNode(XmlNodeType.Attribute, string.Empty, "type", "urn:sharePointPublishingRcaProperties");
		xmlNode3.Value = configProperty.ToString();
		xmlNode2.Attributes.SetNamedItem(xmlNode3);
		xmlNode2.InnerText = propertyText;
		XmlNode xmlNode4 = ConverterSettingsInXmlDocument();
		if (xmlNode4 == null)
		{
			xmlNode4 = myXmlDocument.CreateNode(XmlNodeType.Element, "rca", "Converter", "urn:sharePointPublishingRcaProperties");
			XmlNode xmlNode5 = myXmlDocument.CreateNode(XmlNodeType.Attribute, string.Empty, "guid", "urn:sharePointPublishingRcaProperties");
			xmlNode5.Value = converterGuid;
			xmlNode4.Attributes.SetNamedItem(xmlNode5);
			myXmlDocument.DocumentElement.AppendChild(xmlNode4);
		}
		if (xmlNode != null)
		{
			xmlNode4.ReplaceChild(xmlNode2, xmlNode);
		}
		else
		{
			xmlNode4.AppendChild(xmlNode2);
		}
	}

	private string GetRcaXmlProperty(SupportedRcaProperties configProperty)
	{
		string propertyXPathQuery = GetPropertyXPathQuery(configProperty, converterGuid);
		XmlNode xmlNode = myXmlDocument.DocumentElement.SelectSingleNode(propertyXPathQuery, myNsmgr);
		if (xmlNode != null)
		{
			return xmlNode.InnerText;
		}
		return string.Empty;
	}
}
