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
public class TConstraint
{
	private TDocumentation documentationField;

	private TReferentialConstraintRoleElement principalField;

	private TReferentialConstraintRoleElement dependentField;

	private XmlElement[] anyField;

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

	public TReferentialConstraintRoleElement Principal
	{
		get
		{
			return principalField;
		}
		set
		{
			principalField = value;
		}
	}

	public TReferentialConstraintRoleElement Dependent
	{
		get
		{
			return dependentField;
		}
		set
		{
			dependentField = value;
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
