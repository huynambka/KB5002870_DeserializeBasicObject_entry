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
public class Postal
{
	private string nameField;

	private string streetField;

	private string cityField;

	private string stateprovField;

	private string postalcodeField;

	private string countryField;

	private string organizationField;

	private XmlElement[] extensionsField;

	public string name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	public string street
	{
		get
		{
			return streetField;
		}
		set
		{
			streetField = value;
		}
	}

	public string city
	{
		get
		{
			return cityField;
		}
		set
		{
			cityField = value;
		}
	}

	public string stateprov
	{
		get
		{
			return stateprovField;
		}
		set
		{
			stateprovField = value;
		}
	}

	public string postalcode
	{
		get
		{
			return postalcodeField;
		}
		set
		{
			postalcodeField = value;
		}
	}

	public string country
	{
		get
		{
			return countryField;
		}
		set
		{
			countryField = value;
		}
	}

	public string organization
	{
		get
		{
			return organizationField;
		}
		set
		{
			organizationField = value;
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
