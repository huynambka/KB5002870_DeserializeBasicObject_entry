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
public class TFunction
{
	private TDocumentation documentationField;

	private object[] itemsField;

	private string nameField;

	private string returnTypeField;

	private bool nullableField;

	private bool nullableFieldSpecified;

	private string defaultValueField;

	private string maxLengthField;

	private bool fixedLengthField;

	private bool fixedLengthFieldSpecified;

	private string precisionField;

	private string scaleField;

	private bool unicodeField;

	private bool unicodeFieldSpecified;

	private string collationField;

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
	[XmlElement("DefiningExpression", typeof(string))]
	[XmlElement("Parameter", typeof(TFunctionParameter))]
	[XmlElement("ReturnType", typeof(TFunctionReturnType))]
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
	public bool Nullable
	{
		get
		{
			return nullableField;
		}
		set
		{
			nullableField = value;
		}
	}

	[XmlIgnore]
	public bool NullableSpecified
	{
		get
		{
			return nullableFieldSpecified;
		}
		set
		{
			nullableFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string DefaultValue
	{
		get
		{
			return defaultValueField;
		}
		set
		{
			defaultValueField = value;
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

	[XmlAttribute]
	public bool FixedLength
	{
		get
		{
			return fixedLengthField;
		}
		set
		{
			fixedLengthField = value;
		}
	}

	[XmlIgnore]
	public bool FixedLengthSpecified
	{
		get
		{
			return fixedLengthFieldSpecified;
		}
		set
		{
			fixedLengthFieldSpecified = value;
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

	[XmlAttribute]
	public bool Unicode
	{
		get
		{
			return unicodeField;
		}
		set
		{
			unicodeField = value;
		}
	}

	[XmlIgnore]
	public bool UnicodeSpecified
	{
		get
		{
			return unicodeFieldSpecified;
		}
		set
		{
			unicodeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Collation
	{
		get
		{
			return collationField;
		}
		set
		{
			collationField = value;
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
