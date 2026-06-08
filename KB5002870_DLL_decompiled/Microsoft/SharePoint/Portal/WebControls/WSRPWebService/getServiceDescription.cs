using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class getServiceDescription
{
	private RegistrationContext registrationContextField;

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
