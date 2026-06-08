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
public class RuntimeContext
{
	private string userAuthenticationField;

	private string portletInstanceKeyField;

	private string namespacePrefixField;

	private Templates templatesField;

	private string sessionIDField;

	private XmlElement[] extensionsField;

	public string userAuthentication
	{
		get
		{
			return userAuthenticationField;
		}
		set
		{
			userAuthenticationField = value;
		}
	}

	public string portletInstanceKey
	{
		get
		{
			return portletInstanceKeyField;
		}
		set
		{
			portletInstanceKeyField = value;
		}
	}

	public string namespacePrefix
	{
		get
		{
			return namespacePrefixField;
		}
		set
		{
			namespacePrefixField = value;
		}
	}

	public Templates templates
	{
		get
		{
			return templatesField;
		}
		set
		{
			templatesField = value;
		}
	}

	public string sessionID
	{
		get
		{
			return sessionIDField;
		}
		set
		{
			sessionIDField = value;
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
