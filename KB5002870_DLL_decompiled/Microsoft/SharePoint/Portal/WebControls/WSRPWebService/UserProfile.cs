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
public class UserProfile
{
	private PersonName nameField;

	private DateTime bdateField;

	private bool bdateFieldSpecified;

	private string genderField;

	private EmployerInfo employerInfoField;

	private Contact homeInfoField;

	private Contact businessInfoField;

	private XmlElement[] extensionsField;

	public PersonName name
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

	public DateTime bdate
	{
		get
		{
			return bdateField;
		}
		set
		{
			bdateField = value;
		}
	}

	[XmlIgnore]
	public bool bdateSpecified
	{
		get
		{
			return bdateFieldSpecified;
		}
		set
		{
			bdateFieldSpecified = value;
		}
	}

	public string gender
	{
		get
		{
			return genderField;
		}
		set
		{
			genderField = value;
		}
	}

	public EmployerInfo employerInfo
	{
		get
		{
			return employerInfoField;
		}
		set
		{
			employerInfoField = value;
		}
	}

	public Contact homeInfo
	{
		get
		{
			return homeInfoField;
		}
		set
		{
			homeInfoField = value;
		}
	}

	public Contact businessInfo
	{
		get
		{
			return businessInfoField;
		}
		set
		{
			businessInfoField = value;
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
