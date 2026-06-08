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
public class PortletPropertyDescriptionResponse
{
	private ModelDescription modelDescriptionField;

	private ResourceList resourceListField;

	private XmlElement[] extensionsField;

	public ModelDescription modelDescription
	{
		get
		{
			return modelDescriptionField;
		}
		set
		{
			modelDescriptionField = value;
		}
	}

	public ResourceList resourceList
	{
		get
		{
			return resourceListField;
		}
		set
		{
			resourceListField = value;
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
