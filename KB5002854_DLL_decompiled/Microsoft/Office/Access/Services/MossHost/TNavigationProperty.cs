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
public class TNavigationProperty
{
	private TDocumentation documentationField;

	private XmlElement[] anyField;

	private string nameField;

	private string relationshipField;

	private string toRoleField;

	private string fromRoleField;

	private TAccess getterAccessField;

	private bool getterAccessFieldSpecified;

	private TAccess setterAccessField;

	private bool setterAccessFieldSpecified;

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
	public string Relationship
	{
		get
		{
			return relationshipField;
		}
		set
		{
			relationshipField = value;
		}
	}

	[XmlAttribute]
	public string ToRole
	{
		get
		{
			return toRoleField;
		}
		set
		{
			toRoleField = value;
		}
	}

	[XmlAttribute]
	public string FromRole
	{
		get
		{
			return fromRoleField;
		}
		set
		{
			fromRoleField = value;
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

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2006/04/codegeneration")]
	public TAccess SetterAccess
	{
		get
		{
			return setterAccessField;
		}
		set
		{
			setterAccessField = value;
		}
	}

	[XmlIgnore]
	public bool SetterAccessSpecified
	{
		get
		{
			return setterAccessFieldSpecified;
		}
		set
		{
			setterAccessFieldSpecified = value;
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
