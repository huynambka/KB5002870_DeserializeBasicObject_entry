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
public class MarkupResponse
{
	private MarkupContext markupContextField;

	private SessionContext sessionContextField;

	private XmlElement[] extensionsField;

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
