using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library.FilterSchema;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd")]
public class FieldOperator
{
	private object itemField;

	private object[] operandField;

	private FieldOperationType fieldOperationTypeField;

	private MatchType matchTypeField;

	private bool matchTypeFieldSpecified;

	[XmlElement("CustomField", typeof(CustomField))]
	[XmlElement("Field", typeof(Field))]
	public object Item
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

	[XmlElement("Operand")]
	public object[] Operand
	{
		get
		{
			return operandField;
		}
		set
		{
			operandField = value;
		}
	}

	[XmlAttribute]
	public FieldOperationType fieldOperationType
	{
		get
		{
			return fieldOperationTypeField;
		}
		set
		{
			fieldOperationTypeField = value;
		}
	}

	[XmlAttribute]
	public MatchType matchType
	{
		get
		{
			return matchTypeField;
		}
		set
		{
			matchTypeField = value;
		}
	}

	[XmlIgnore]
	public bool matchTypeSpecified
	{
		get
		{
			return matchTypeFieldSpecified;
		}
		set
		{
			matchTypeFieldSpecified = value;
		}
	}
}
