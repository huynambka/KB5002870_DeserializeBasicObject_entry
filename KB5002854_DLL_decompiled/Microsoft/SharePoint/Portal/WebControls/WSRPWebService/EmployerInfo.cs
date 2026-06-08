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
public class EmployerInfo
{
	private string employerField;

	private string departmentField;

	private string jobtitleField;

	private XmlElement[] extensionsField;

	public string employer
	{
		get
		{
			return employerField;
		}
		set
		{
			employerField = value;
		}
	}

	public string department
	{
		get
		{
			return departmentField;
		}
		set
		{
			departmentField = value;
		}
	}

	public string jobtitle
	{
		get
		{
			return jobtitleField;
		}
		set
		{
			jobtitleField = value;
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
