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
public class ContainsExpressionType : SearchExpressionType
{
	private BasePathToElementType itemField;

	private ConstantValueType constantField;

	private ContainmentModeType containmentModeField;

	private bool containmentModeFieldSpecified;

	private ContainmentComparisonType containmentComparisonField;

	private bool containmentComparisonFieldSpecified;

	[XmlElement("AttachmentField", typeof(AttachmentFieldType))]
	[XmlElement("ExceptionFieldURI", typeof(PathToExceptionFieldType))]
	[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType))]
	[XmlElement("FieldURI", typeof(PathToUnindexedFieldType))]
	[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType))]
	public BasePathToElementType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	public ConstantValueType Constant
	{
		get
		{
			return constantField;
		}
		set
		{
			constantField = value;
		}
	}

	[XmlAttribute]
	public ContainmentModeType ContainmentMode
	{
		get
		{
			return containmentModeField;
		}
		set
		{
			containmentModeField = value;
		}
	}

	[XmlIgnore]
	public bool ContainmentModeSpecified
	{
		get
		{
			return containmentModeFieldSpecified;
		}
		set
		{
			containmentModeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public ContainmentComparisonType ContainmentComparison
	{
		get
		{
			return containmentComparisonField;
		}
		set
		{
			containmentComparisonField = value;
		}
	}

	[XmlIgnore]
	public bool ContainmentComparisonSpecified
	{
		get
		{
			return containmentComparisonFieldSpecified;
		}
		set
		{
			containmentComparisonFieldSpecified = value;
		}
	}
}
