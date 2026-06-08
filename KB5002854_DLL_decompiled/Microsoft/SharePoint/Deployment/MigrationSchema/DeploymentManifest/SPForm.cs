using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPForm
{
	private XmlElement[] anyField;

	private string nameField;

	private string typeField;

	private string urlField;

	private string webPartIdPropertyField;

	private XmlAttribute[] anyAttrField;

	[XmlAnyElement]
	public XmlElement[] Any
	{
		get
		{
			return anyField;
		}
		set
		{
			anyField = value;
		}
	}

	[XmlAttribute]
	public string Name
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
	public string Type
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

	[XmlAttribute]
	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	[XmlAttribute]
	public string WebPartIdProperty
	{
		get
		{
			return webPartIdPropertyField;
		}
		set
		{
			webPartIdPropertyField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
