using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ItemResponseShapeType
{
	private DefaultShapeNamesType baseShapeField;

	private bool includeMimeContentField;

	private bool includeMimeContentFieldSpecified;

	private BodyTypeResponseType bodyTypeField;

	private bool bodyTypeFieldSpecified;

	private BasePathToElementType[] additionalPropertiesField;

	[XmlElement(Order = 0)]
	public DefaultShapeNamesType BaseShape
	{
		get
		{
			return baseShapeField;
		}
		set
		{
			baseShapeField = value;
		}
	}

	[XmlElement(Order = 1)]
	public bool IncludeMimeContent
	{
		get
		{
			return includeMimeContentField;
		}
		set
		{
			includeMimeContentField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeMimeContentSpecified
	{
		get
		{
			return includeMimeContentFieldSpecified;
		}
		set
		{
			includeMimeContentFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public BodyTypeResponseType BodyType
	{
		get
		{
			return bodyTypeField;
		}
		set
		{
			bodyTypeField = value;
		}
	}

	[XmlIgnore]
	public bool BodyTypeSpecified
	{
		get
		{
			return bodyTypeFieldSpecified;
		}
		set
		{
			bodyTypeFieldSpecified = value;
		}
	}

	[XmlArray(Order = 3)]
	[XmlArrayItem("ExtendedFieldURI", typeof(PathToExtendedFieldType), IsNullable = false)]
	[XmlArrayItem("FieldURI", typeof(PathToUnindexedFieldType), IsNullable = false)]
	[XmlArrayItem("IndexedFieldURI", typeof(PathToIndexedFieldType), IsNullable = false)]
	[XmlArrayItem("Path", IsNullable = false)]
	public BasePathToElementType[] AdditionalProperties
	{
		get
		{
			return additionalPropertiesField;
		}
		set
		{
			additionalPropertiesField = value;
		}
	}
}
