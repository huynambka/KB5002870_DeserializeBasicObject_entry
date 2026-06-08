using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class getPortletPropertyDescription
{
	private RegistrationContext registrationContextField;

	private PortletContext portletContextField;

	private UserContext userContextField;

	private string[] desiredLocalesField;

	[XmlElement(IsNullable = true)]
	public RegistrationContext registrationContext
	{
		get
		{
			return registrationContextField;
		}
		set
		{
			registrationContextField = value;
		}
	}

	public PortletContext portletContext
	{
		get
		{
			return portletContextField;
		}
		set
		{
			portletContextField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public UserContext userContext
	{
		get
		{
			return userContextField;
		}
		set
		{
			userContextField = value;
		}
	}

	[XmlElement("desiredLocales")]
	public string[] desiredLocales
	{
		get
		{
			return desiredLocalesField;
		}
		set
		{
			desiredLocalesField = value;
		}
	}
}
