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
public class UserContext
{
	private string userContextKeyField;

	private string[] userCategoriesField;

	private UserProfile profileField;

	private XmlElement[] extensionsField;

	public string userContextKey
	{
		get
		{
			return userContextKeyField;
		}
		set
		{
			userContextKeyField = value;
		}
	}

	[XmlElement("userCategories")]
	public string[] userCategories
	{
		get
		{
			return userCategoriesField;
		}
		set
		{
			userCategoriesField = value;
		}
	}

	public UserProfile profile
	{
		get
		{
			return profileField;
		}
		set
		{
			profileField = value;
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
