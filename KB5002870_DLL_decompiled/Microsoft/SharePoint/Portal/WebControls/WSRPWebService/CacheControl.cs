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
public class CacheControl
{
	private int expiresField;

	private string userScopeField;

	private string validateTagField;

	private XmlElement[] extensionsField;

	public int expires
	{
		get
		{
			return expiresField;
		}
		set
		{
			expiresField = value;
		}
	}

	public string userScope
	{
		get
		{
			return userScopeField;
		}
		set
		{
			userScopeField = value;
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
