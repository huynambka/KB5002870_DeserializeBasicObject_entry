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
public class TEntityProperty
{
	private TDocumentation documentationField;

	private XmlElement[] anyField;

	private string nameField;

	private string typeField;

	private bool nullableField;

	private string defaultValueField;

	private string maxLengthField;

	private bool fixedLengthField;

	private bool fixedLengthFieldSpecified;

	private string precisionField;

	private string scaleField;

	private bool unicodeField;

	private bool unicodeFieldSpecified;

	private string collationField;

	private TConcurrencyMode concurrencyModeField;

	private bool concurrencyModeFieldSpecified;

	private TAccess setterAccessField;

	private bool setterAccessFieldSpecified;

	private TAccess getterAccessField;

	private bool getterAccessFieldSpecified;

	private TStoreGeneratedPattern storeGeneratedPatternField;

	private bool storeGeneratedPatternFieldSpecified;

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

	[DefaultValue(true)]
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

	[XmlAttribute]
	public TConcurrencyMode ConcurrencyMode
	{
		get
		{
			return concurrencyModeField;
		}
		set
		{
			concurrencyModeField = value;
		}
	}

	[XmlIgnore]
	public bool ConcurrencyModeSpecified
	{
		get
		{
			return concurrencyModeFieldSpecified;
		}
		set
		{
			concurrencyModeFieldSpecified = value;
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

	[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/ado/2009/02/edm/annotation")]
	public TStoreGeneratedPattern StoreGeneratedPattern
	{
		get
		{
			return storeGeneratedPatternField;
		}
		set
		{
			storeGeneratedPatternField = value;
		}
	}

	[XmlIgnore]
	public bool StoreGeneratedPatternSpecified
	{
		get
		{
			return storeGeneratedPatternFieldSpecified;
		}
		set
		{
			storeGeneratedPatternFieldSpecified = value;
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

	public TEntityProperty()
	{
		nullableField = true;
	}
}
