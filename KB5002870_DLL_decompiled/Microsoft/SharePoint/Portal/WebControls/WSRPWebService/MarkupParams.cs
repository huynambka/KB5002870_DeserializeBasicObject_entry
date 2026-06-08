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
public class MarkupParams
{
	private bool secureClientCommunicationField;

	private string[] localesField;

	private string[] mimeTypesField;

	private string modeField;

	private string windowStateField;

	private ClientData clientDataField;

	private string navigationalStateField;

	private string[] markupCharacterSetsField;

	private string validateTagField;

	private string[] validNewModesField;

	private string[] validNewWindowStatesField;

	private XmlElement[] extensionsField;

	public bool secureClientCommunication
	{
		get
		{
			return secureClientCommunicationField;
		}
		set
		{
			secureClientCommunicationField = value;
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

	[XmlElement("mimeTypes")]
	public string[] mimeTypes
	{
		get
		{
			return mimeTypesField;
		}
		set
		{
			mimeTypesField = value;
		}
	}

	public string mode
	{
		get
		{
			return modeField;
		}
		set
		{
			modeField = value;
		}
	}

	public string windowState
	{
		get
		{
			return windowStateField;
		}
		set
		{
			windowStateField = value;
		}
	}

	public ClientData clientData
	{
		get
		{
			return clientDataField;
		}
		set
		{
			clientDataField = value;
		}
	}

	public string navigationalState
	{
		get
		{
			return navigationalStateField;
		}
		set
		{
			navigationalStateField = value;
		}
	}

	[XmlElement("markupCharacterSets")]
	public string[] markupCharacterSets
	{
		get
		{
			return markupCharacterSetsField;
		}
		set
		{
			markupCharacterSetsField = value;
		}
	}

	public string validateTag
	{
		get
		{
			return validateTagField;
		}
		set
		{
			validateTagField = value;
		}
	}

	[XmlElement("validNewModes")]
	public string[] validNewModes
	{
		get
		{
			return validNewModesField;
		}
		set
		{
			validNewModesField = value;
		}
	}

	[XmlElement("validNewWindowStates")]
	public string[] validNewWindowStates
	{
		get
		{
			return validNewWindowStatesField;
		}
		set
		{
			validNewWindowStatesField = value;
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
