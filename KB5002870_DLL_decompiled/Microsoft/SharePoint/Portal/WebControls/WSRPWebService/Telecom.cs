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
public class Telecom
{
	private TelephoneNum telephoneField;

	private TelephoneNum faxField;

	private TelephoneNum mobileField;

	private TelephoneNum pagerField;

	private XmlElement[] extensionsField;

	public TelephoneNum telephone
	{
		get
		{
			return telephoneField;
		}
		set
		{
			telephoneField = value;
		}
	}

	public TelephoneNum fax
	{
		get
		{
			return faxField;
		}
		set
		{
			faxField = value;
		}
	}

	public TelephoneNum mobile
	{
		get
		{
			return mobileField;
		}
		set
		{
			mobileField = value;
		}
	}

	public TelephoneNum pager
	{
		get
		{
			return pagerField;
		}
		set
		{
			pagerField = value;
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
