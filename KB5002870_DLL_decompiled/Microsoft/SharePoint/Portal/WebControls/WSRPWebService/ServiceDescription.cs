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
public class ServiceDescription
{
	private bool requiresRegistrationField;

	private PortletDescription[] offeredPortletsField;

	private ItemDescription[] userCategoryDescriptionsField;

	private ItemDescription[] customUserProfileItemDescriptionsField;

	private ItemDescription[] customWindowStateDescriptionsField;

	private ItemDescription[] customModeDescriptionsField;

	private CookieProtocol requiresInitCookieField;

	private ModelDescription registrationPropertyDescriptionField;

	private string[] localesField;

	private ResourceList resourceListField;

	private XmlElement[] extensionsField;

	public bool requiresRegistration
	{
		get
		{
			return requiresRegistrationField;
		}
		set
		{
			requiresRegistrationField = value;
		}
	}

	[XmlElement("offeredPortlets")]
	public PortletDescription[] offeredPortlets
	{
		get
		{
			return offeredPortletsField;
		}
		set
		{
			offeredPortletsField = value;
		}
	}

	[XmlElement("userCategoryDescriptions")]
	public ItemDescription[] userCategoryDescriptions
	{
		get
		{
			return userCategoryDescriptionsField;
		}
		set
		{
			userCategoryDescriptionsField = value;
		}
	}

	[XmlElement("customUserProfileItemDescriptions")]
	public ItemDescription[] customUserProfileItemDescriptions
	{
		get
		{
			return customUserProfileItemDescriptionsField;
		}
		set
		{
			customUserProfileItemDescriptionsField = value;
		}
	}

	[XmlElement("customWindowStateDescriptions")]
	public ItemDescription[] customWindowStateDescriptions
	{
		get
		{
			return customWindowStateDescriptionsField;
		}
		set
		{
			customWindowStateDescriptionsField = value;
		}
	}

	[XmlElement("customModeDescriptions")]
	public ItemDescription[] customModeDescriptions
	{
		get
		{
			return customModeDescriptionsField;
		}
		set
		{
			customModeDescriptionsField = value;
		}
	}

	[DefaultValue(CookieProtocol.none)]
	public CookieProtocol requiresInitCookie
	{
		get
		{
			return requiresInitCookieField;
		}
		set
		{
			requiresInitCookieField = value;
		}
	}

	public ModelDescription registrationPropertyDescription
	{
		get
		{
			return registrationPropertyDescriptionField;
		}
		set
		{
			registrationPropertyDescriptionField = value;
		}
	}

	[XmlElement("locales")]
	public string[] locales
	{
		get
		{
			return localesField;
		}
		set
		{
			localesField = value;
		}
	}

	public ResourceList resourceList
	{
		get
		{
			return resourceListField;
		}
		set
		{
			resourceListField = value;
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

	public ServiceDescription()
	{
		requiresInitCookieField = CookieProtocol.none;
	}
}
