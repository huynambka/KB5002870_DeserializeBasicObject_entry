using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class initCookie
{
	private RegistrationContext registrationContextField;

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
}
