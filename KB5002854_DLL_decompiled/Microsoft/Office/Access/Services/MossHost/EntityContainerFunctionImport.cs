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
public class EntityContainerFunctionImport
{
	private TDocumentation documentationField;

	private TFunctionImportParameter[] parameterField;

	private XmlElement[] anyField;

	private string nameField;

	private string returnTypeField;

	private string entitySetField;

	private TAccess methodAccessField;

	private bool methodAccessFieldSpecified;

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

	[XmlElement("Parameter")]
	public TFunctionImportParameter[] Parameter
	{
		get
		{
			return parameterField;
		}
		set
		{
			parameterField = value;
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
	public string ReturnType
	{
		get
		{
			return returnTypeField;
		}
		set
		{
			returnTypeField = value;
		}
	}

	[XmlAttribute]
	public string EntitySet
	{
		get
		{
			return entitySetField;
		}
		set
		{
			entitySetField = value;
		}
	}

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2006/04/codegeneration")]
	public TAccess MethodAccess
	{
		get
		{
			return methodAccessField;
		}
		set
		{
			methodAccessField = value;
		}
	}

	[XmlIgnore]
	public bool MethodAccessSpecified
	{
		get
		{
			return methodAccessFieldSpecified;
		}
		set
		{
			methodAccessFieldSpecified = value;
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
