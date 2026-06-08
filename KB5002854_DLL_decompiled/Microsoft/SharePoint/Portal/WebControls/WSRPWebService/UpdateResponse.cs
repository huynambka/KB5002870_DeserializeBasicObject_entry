using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class UpdateResponse
{
	private SessionContext sessionContextField;

	private PortletContext portletContextField;

	private MarkupContext markupContextField;

	private string navigationalStateField;

	private string newWindowStateField;

	private string newModeField;

	public SessionContext sessionContext
	{
		get
		{
			return sessionContextField;
		}
		set
		{
			sessionContextField = value;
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

	public MarkupContext markupContext
	{
		get
		{
			return markupContextField;
		}
		set
		{
			markupContextField = value;
		}
	}

	[XmlElement(IsNullable = true)]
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

	public string newWindowState
	{
		get
		{
			return newWindowStateField;
		}
		set
		{
			newWindowStateField = value;
		}
	}

	public string newMode
	{
		get
		{
			return newModeField;
		}
		set
		{
			newModeField = value;
		}
	}
}
