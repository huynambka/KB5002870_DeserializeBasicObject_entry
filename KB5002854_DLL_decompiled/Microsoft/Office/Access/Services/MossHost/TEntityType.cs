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
[XmlType(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class TEntityType
{
	private TDocumentation documentationField;

	private TEntityKeyElement keyField;

	private object[] itemsField;

	private XmlElement[] anyField;

	private string baseTypeField;

	private bool abstractField;

	private TPublicOrInternalAccess typeAccessField;

	private bool typeAccessFieldSpecified;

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

	public TEntityKeyElement Key
	{
		get
		{
			return keyField;
		}
		set
		{
			keyField = value;
		}
	}

	[XmlElement("NavigationProperty", typeof(TNavigationProperty))]
	[XmlElement("Property", typeof(TEntityProperty))]
	public object[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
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
	public string BaseType
	{
		get
		{
			return baseTypeField;
		}
		set
		{
			baseTypeField = value;
		}
	}

	[DefaultValue(false)]
	[XmlAttribute]
	public bool Abstract
	{
		get
		{
			return abstractField;
		}
		set
		{
			abstractField = value;
		}
	}

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2006/04/codegeneration")]
	public TPublicOrInternalAccess TypeAccess
	{
		get
		{
			return typeAccessField;
		}
		set
		{
			typeAccessField = value;
		}
	}

	[XmlIgnore]
	public bool TypeAccessSpecified
	{
		get
		{
			return typeAccessFieldSpecified;
		}
		set
		{
			typeAccessFieldSpecified = value;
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

	public TEntityType()
	{
		abstractField = false;
	}
}
