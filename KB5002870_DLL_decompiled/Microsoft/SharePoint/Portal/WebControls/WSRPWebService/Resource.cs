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
public class Resource
{
	private ResourceValue[] valuesField;

	private XmlElement[] extensionsField;

	private string resourceNameField;

	[XmlElement("values")]
	public ResourceValue[] values
	{
		get
		{
			return valuesField;
		}
		set
		{
			valuesField = value;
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

	[XmlAttribute]
	public string resourceName
	{
		get
		{
			return resourceNameField;
		}
		set
		{
			resourceNameField = value;
		}
	}
}
