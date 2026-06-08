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
public class TFunctionImportParameter
{
	private TDocumentation documentationField;

	private XmlElement[] anyField;

	private string nameField;

	private string typeField;

	private TParameterMode modeField;

	private bool modeFieldSpecified;

	private string maxLengthField;

	private string precisionField;

	private string scaleField;

	private XmlAttribute[] anyAttrField;

	private XmlAttribute[] anyAttr1Field;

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
	public TParameterMode Mode
	{
		get
		{
			return modeField;
		}
		set
		{
			modeField = value;
		}
	}

	[XmlIgnore]
	public bool ModeSpecified
	{
		get
		{
			return modeFieldSpecified;
		}
		set
		{
			modeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string MaxLength
	{
		get
		{
			return maxLengthField;
		}
		set
		{
			maxLengthField = value;
		}
	}

	[XmlAttribute(DataType = "nonNegativeInteger")]
	public string Precision
	{
		get
		{
			return precisionField;
		}
		set
		{
			precisionField = value;
		}
	}

	[XmlAttribute(DataType = "nonNegativeInteger")]
	public string Scale
	{
		get
		{
			return scaleField;
		}
		set
		{
			scaleField = value;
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

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr1
	{
		get
		{
			return anyAttr1Field;
		}
		set
		{
			anyAttr1Field = value;
		}
	}
}
