using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.MossHost;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class EntityContainerAssociationSet
{
	private TDocumentation documentationField;

	private EntityContainerAssociationSetEnd[] endField;

	private XmlElement[] anyField;

	private string nameField;

	private string associationField;

	private XmlAttribute[] anyAttrField;

	public TDocumentation Documentation
	{
		get
		{
			return documentationField;
		}
		set
		{
			documentationField = value;
		}
	}

	[XmlElement("End")]
	public EntityContainerAssociationSetEnd[] End
	{
		get
		{
			return endField;
		}
		set
		{
			endField = value;
		}
	}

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
	public string Association
	{
		get
		{
			return associationField;
		}
		set
		{
			associationField = value;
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
