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
public class PersonName
{
	private string prefixField;

	private string givenField;

	private string familyField;

	private string middleField;

	private string suffixField;

	private string nicknameField;

	private XmlElement[] extensionsField;

	public string prefix
	{
		get
		{
			return prefixField;
		}
		set
		{
			prefixField = value;
		}
	}

	public string given
	{
		get
		{
			return givenField;
		}
		set
		{
			givenField = value;
		}
	}

	public string family
	{
		get
		{
			return familyField;
		}
		set
		{
			familyField = value;
		}
	}

	public string middle
	{
		get
		{
			return middleField;
		}
		set
		{
			middleField = value;
		}
	}

	public string suffix
	{
		get
		{
			return suffixField;
		}
		set
		{
			suffixField = value;
		}
	}

	public string nickname
	{
		get
		{
			return nicknameField;
		}
		set
		{
			nicknameField = value;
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
