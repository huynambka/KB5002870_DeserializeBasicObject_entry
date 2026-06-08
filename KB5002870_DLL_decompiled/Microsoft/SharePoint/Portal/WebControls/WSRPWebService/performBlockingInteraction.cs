using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class performBlockingInteraction
{
	private RegistrationContext registrationContextField;

	private PortletContext portletContextField;

	private RuntimeContext runtimeContextField;

	private UserContext userContextField;

	private MarkupParams markupParamsField;

	private InteractionParams interactionParamsField;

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

	public RuntimeContext runtimeContext
	{
		get
		{
			return runtimeContextField;
		}
		set
		{
			runtimeContextField = value;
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

	public MarkupParams markupParams
	{
		get
		{
			return markupParamsField;
		}
		set
		{
			markupParamsField = value;
		}
	}

	public InteractionParams interactionParams
	{
		get
		{
			return interactionParamsField;
		}
		set
		{
			interactionParamsField = value;
		}
	}
}
