using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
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

	[XmlArrayItem("AttachmentField", typeof(AttachmentFieldType), IsNullable = false)]
	[XmlArrayItem("ExceptionFieldURI", typeof(PathToExceptionFieldType), IsNullable = false)]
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
