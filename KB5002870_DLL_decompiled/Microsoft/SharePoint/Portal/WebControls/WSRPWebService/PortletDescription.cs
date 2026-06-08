using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class PortletDescription
{
	private string portletHandleField;

	private MarkupType[] markupTypesField;

	private string groupIDField;

	private LocalizedString descriptionField;

	private LocalizedString shortTitleField;

	private LocalizedString titleField;

	private LocalizedString displayNameField;

	private LocalizedString[] keywordsField;

	private string[] userCategoriesField;

	private string[] userProfileItemsField;

	private bool usesMethodGetField;

	private bool defaultMarkupSecureField;

	private bool onlySecureField;

	private bool userContextStoredInSessionField;

	private bool templatesStoredInSessionField;

	private bool hasUserSpecificStateField;

	private bool doesUrlTemplateProcessingField;

	private XmlElement[] extensionsField;

	public string portletHandle
	{
		get
		{
			return portletHandleField;
		}
		set
		{
			portletHandleField = value;
		}
	}

	[XmlElement("markupTypes")]
	public MarkupType[] markupTypes
	{
		get
		{
			return markupTypesField;
		}
		set
		{
			markupTypesField = value;
		}
	}

	public string groupID
	{
		get
		{
			return groupIDField;
		}
		set
		{
			groupIDField = value;
		}
	}

	public LocalizedString description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	public LocalizedString shortTitle
	{
		get
		{
			return shortTitleField;
		}
		set
		{
			shortTitleField = value;
		}
	}

	public LocalizedString title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public LocalizedString displayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	[XmlElement("keywords")]
	public LocalizedString[] keywords
	{
		get
		{
			return keywordsField;
		}
		set
		{
			keywordsField = value;
		}
	}

	[XmlElement("userCategories")]
	public string[] userCategories
	{
		get
		{
			return userCategoriesField;
		}
		set
		{
			userCategoriesField = value;
		}
	}

	[XmlElement("userProfileItems")]
	public string[] userProfileItems
	{
		get
		{
			return userProfileItemsField;
		}
		set
		{
			userProfileItemsField = value;
		}
	}

	[DefaultValue(false)]
	public bool usesMethodGet
	{
		get
		{
			return usesMethodGetField;
		}
		set
		{
			usesMethodGetField = value;
		}
	}

	[DefaultValue(false)]
	public bool defaultMarkupSecure
	{
		get
		{
			return defaultMarkupSecureField;
		}
		set
		{
			defaultMarkupSecureField = value;
		}
	}

	[DefaultValue(false)]
	public bool onlySecure
	{
		get
		{
			return onlySecureField;
		}
		set
		{
			onlySecureField = value;
		}
	}

	[DefaultValue(false)]
	public bool userContextStoredInSession
	{
		get
		{
			return userContextStoredInSessionField;
		}
		set
		{
			userContextStoredInSessionField = value;
		}
	}

	[DefaultValue(false)]
	public bool templatesStoredInSession
	{
		get
		{
			return templatesStoredInSessionField;
		}
		set
		{
			templatesStoredInSessionField = value;
		}
	}

	[DefaultValue(false)]
	public bool hasUserSpecificState
	{
		get
		{
			return hasUserSpecificStateField;
		}
		set
		{
			hasUserSpecificStateField = value;
		}
	}

	[DefaultValue(false)]
	public bool doesUrlTemplateProcessing
	{
		get
		{
			return doesUrlTemplateProcessingField;
		}
		set
		{
			doesUrlTemplateProcessingField = value;
		}
	}

	[XmlElement("extensions")]
	public XmlElement[] extensions
	{
		get
		{
			return extensionsField;
		}
		set
		{
			extensionsField = value;
		}
	}

	public PortletDescription()
	{
		usesMethodGetField = false;
		defaultMarkupSecureField = false;
		onlySecureField = false;
		userContextStoredInSessionField = false;
		templatesStoredInSessionField = false;
		hasUserSpecificStateField = false;
		doesUrlTemplateProcessingField = false;
	}
}
