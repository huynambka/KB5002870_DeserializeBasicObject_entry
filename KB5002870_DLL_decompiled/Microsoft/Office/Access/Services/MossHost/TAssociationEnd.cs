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
[XmlType(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class TAssociationEnd
{
	private TDocumentation documentationField;

	private TOnAction[] onDeleteField;

	private XmlElement[] anyField;

	private string typeField;

	private string roleField;

	private TMultiplicity multiplicityField;

	private bool multiplicityFieldSpecified;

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

	[XmlElement("OnDelete")]
	public TOnAction[] OnDelete
	{
		get
		{
			return onDeleteField;
		}
		set
		{
			onDeleteField = value;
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
	public string Role
	{
		get
		{
			return roleField;
		}
		set
		{
			roleField = value;
		}
	}

	[XmlAttribute]
	public TMultiplicity Multiplicity
	{
		get
		{
			return multiplicityField;
		}
		set
		{
			multiplicityField = value;
		}
	}

	[XmlIgnore]
	public bool MultiplicitySpecified
	{
		get
		{
			return multiplicityFieldSpecified;
		}
		set
		{
			multiplicityFieldSpecified = value;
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
