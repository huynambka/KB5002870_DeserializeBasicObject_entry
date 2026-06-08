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
public class ModelDescription
{
	private PropertyDescription[] propertyDescriptionsField;

	private XmlElement modelTypesField;

	private XmlElement[] extensionsField;

	[XmlElement("propertyDescriptions")]
	public PropertyDescription[] propertyDescriptions
	{
		get
		{
			return propertyDescriptionsField;
		}
		set
		{
			propertyDescriptionsField = value;
		}
	}

	public XmlElement modelTypes
	{
		get
		{
			return modelTypesField;
		}
		set
		{
			modelTypesField = value;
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
