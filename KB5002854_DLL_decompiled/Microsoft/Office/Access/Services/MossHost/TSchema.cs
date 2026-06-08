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
[XmlRoot("Schema", Namespace = "http://schemas.microsoft.com/ado/2008/09/edm", IsNullable = false)]
[XmlType(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class TSchema
{
	private TUsing[] usingField;

	private TAssociation[] associationField;

	private TComplexType[] complexTypeField;

	private TEntityType[] entityTypeField;

	private TFunction[] functionField;

	private EntityContainer[] entityContainerField;

	private XmlElement[] anyField;

	private string namespaceField;

	private string aliasField;

	private XmlAttribute[] anyAttrField;

	[XmlElement("Using")]
	public TUsing[] Using
	{
		get
		{
			return usingField;
		}
		set
		{
			usingField = value;
		}
	}

	[XmlElement("Association")]
	public TAssociation[] Association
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

	[XmlElement("ComplexType")]
	public TComplexType[] ComplexType
	{
		get
		{
			return complexTypeField;
		}
		set
		{
			complexTypeField = value;
		}
	}

	[XmlElement("EntityType")]
	public TEntityType[] EntityType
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

	[XmlElement("Function")]
	public TFunction[] Function
	{
		get
		{
			return functionField;
		}
		set
		{
			functionField = value;
		}
	}

	[XmlElement("EntityContainer")]
	public EntityContainer[] EntityContainer
	{
		get
		{
			return entityContainerField;
		}
		set
		{
			entityContainerField = value;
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
	public string Namespace
	{
		get
		{
			return namespaceField;
		}
		set
		{
			namespaceField = value;
		}
	}

	[XmlAttribute]
	public string Alias
	{
		get
		{
			return aliasField;
		}
		set
		{
			aliasField = value;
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
