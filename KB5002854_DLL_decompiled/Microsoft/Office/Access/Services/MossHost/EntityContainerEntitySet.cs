using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.MossHost;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class EntityContainerEntitySet
{
	private TDocumentation documentationField;

	private XmlElement[] anyField;

	private string nameField;

	private string entityTypeField;

	private TAccess getterAccessField;

	private bool getterAccessFieldSpecified;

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
	public string EntityType
	{
		get
		{
			return entityTypeField;
		}
		set
		{
			entityTypeField = value;
		}
	}

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2006/04/codegeneration")]
	public TAccess GetterAccess
	{
		get
		{
			return getterAccessField;
		}
		set
		{
			getterAccessField = value;
		}
	}

	[XmlIgnore]
	public bool GetterAccessSpecified
	{
		get
		{
			return getterAccessFieldSpecified;
		}
		set
		{
			getterAccessFieldSpecified = value;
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
