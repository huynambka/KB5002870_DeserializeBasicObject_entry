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
public class TelephoneNum
{
	private string intcodeField;

	private string loccodeField;

	private string numberField;

	private string extField;

	private string commentField;

	private XmlElement[] extensionsField;

	public string intcode
	{
		get
		{
			return intcodeField;
		}
		set
		{
			intcodeField = value;
		}
	}

	public string loccode
	{
		get
		{
			return loccodeField;
		}
		set
		{
			loccodeField = value;
		}
	}

	public string number
	{
		get
		{
			return numberField;
		}
		set
		{
			numberField = value;
		}
	}

	public string ext
	{
		get
		{
			return extField;
		}
		set
		{
			extField = value;
		}
	}

	public string comment
	{
		get
		{
			return commentField;
		}
		set
		{
			commentField = value;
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
