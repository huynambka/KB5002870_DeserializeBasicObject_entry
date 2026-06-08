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
public class PropertyDescription
{
	private LocalizedString labelField;

	private LocalizedString hintField;

	private XmlElement[] extensionsField;

	private string nameField;

	private XmlQualifiedName typeField;

	public LocalizedString label
	{
		get
		{
			return labelField;
		}
		set
		{
			labelField = value;
		}
	}

	public LocalizedString hint
	{
		get
		{
			return hintField;
		}
		set
		{
			hintField = value;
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

	[XmlAttribute]
	public XmlQualifiedName type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}
}
