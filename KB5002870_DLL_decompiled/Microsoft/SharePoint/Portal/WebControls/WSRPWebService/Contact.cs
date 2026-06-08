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
public class Contact
{
	private Postal postalField;

	private Telecom telecomField;

	private Online onlineField;

	private XmlElement[] extensionsField;

	public Postal postal
	{
		get
		{
			return postalField;
		}
		set
		{
			postalField = value;
		}
	}

	public Telecom telecom
	{
		get
		{
			return telecomField;
		}
		set
		{
			telecomField = value;
		}
	}

	public Online online
	{
		get
		{
			return onlineField;
		}
		set
		{
			onlineField = value;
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
