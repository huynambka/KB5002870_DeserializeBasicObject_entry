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
[XmlRoot(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm", IsNullable = false)]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class EntityContainer
{
	private TDocumentation documentationField;

	private object[] itemsField;

	private XmlElement[] anyField;

	private string nameField;

	private string extendsField;

	private TPublicOrInternalAccess typeAccessField;

	private bool typeAccessFieldSpecified;

	private bool lazyLoadingEnabledField;

	private bool lazyLoadingEnabledFieldSpecified;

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

	[XmlElement("AssociationSet", typeof(EntityContainerAssociationSet))]
	[XmlElement("EntitySet", typeof(EntityContainerEntitySet))]
	[XmlElement("FunctionImport", typeof(EntityContainerFunctionImport))]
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
	public string Extends
	{
		get
		{
			return extendsField;
		}
		set
		{
			extendsField = value;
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

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2009/02/edm/annotation")]
	public bool LazyLoadingEnabled
	{
		get
		{
			return lazyLoadingEnabledField;
		}
		set
		{
			lazyLoadingEnabledField = value;
		}
	}

	[XmlIgnore]
	public bool LazyLoadingEnabledSpecified
	{
		get
		{
			return lazyLoadingEnabledFieldSpecified;
		}
		set
		{
			lazyLoadingEnabledFieldSpecified = value;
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
