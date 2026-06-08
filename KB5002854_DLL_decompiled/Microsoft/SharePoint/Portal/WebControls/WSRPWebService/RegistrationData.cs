using System;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class RegistrationData
{
	private string consumerNameField;

	private string consumerAgentField;

	private bool methodGetSupportedField;

	private string[] consumerModesField;

	private string[] consumerWindowStatesField;

	private string[] consumerUserScopesField;

	private string[] customUserProfileDataField;

	private Property[] registrationPropertiesField;

	private XmlElement[] extensionsField;

	public string consumerName
	{
		get
		{
			return consumerNameField;
		}
		set
		{
			consumerNameField = value;
		}
	}

	public string consumerAgent
	{
		get
		{
			return consumerAgentField;
		}
		set
		{
			consumerAgentField = value;
		}
	}

	public bool methodGetSupported
	{
		get
		{
			return methodGetSupportedField;
		}
		set
		{
			methodGetSupportedField = value;
		}
	}

	[XmlElement("consumerModes")]
	public string[] consumerModes
	{
		get
		{
			return consumerModesField;
		}
		set
		{
			consumerModesField = value;
		}
	}

	[XmlElement("consumerWindowStates")]
	public string[] consumerWindowStates
	{
		get
		{
			return consumerWindowStatesField;
		}
		set
		{
			consumerWindowStatesField = value;
		}
	}

	[XmlElement("consumerUserScopes")]
	public string[] consumerUserScopes
	{
		get
		{
			return consumerUserScopesField;
		}
		set
		{
			consumerUserScopesField = value;
		}
	}

	[XmlElement("customUserProfileData")]
	public string[] customUserProfileData
	{
		get
		{
			return customUserProfileDataField;
		}
		set
		{
			customUserProfileDataField = value;
		}
	}

	[XmlElement("registrationProperties")]
	public Property[] registrationProperties
	{
		get
		{
			return registrationPropertiesField;
		}
		set
		{
			registrationPropertiesField = value;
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
}
