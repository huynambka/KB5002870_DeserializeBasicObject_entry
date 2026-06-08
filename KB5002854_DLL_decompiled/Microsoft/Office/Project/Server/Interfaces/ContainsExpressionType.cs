using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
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

	[XmlElement("ExceptionFieldURI", typeof(PathToExceptionFieldType), Order = 0)]
	[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
	[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
	[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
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

	[XmlElement(Order = 1)]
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
