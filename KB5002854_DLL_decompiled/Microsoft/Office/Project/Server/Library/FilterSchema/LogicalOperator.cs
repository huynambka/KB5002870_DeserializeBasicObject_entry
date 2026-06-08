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
public class LogicalOperator
{
	private object[] itemsField;

	private LogicalOperationType logicalOperationTypeField;

	[XmlElement("FieldOperator", typeof(FieldOperator))]
	[XmlElement("LogicalOperator", typeof(LogicalOperator))]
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
	public LogicalOperationType logicalOperationType
	{
		get
		{
			return logicalOperationTypeField;
		}
		set
		{
			logicalOperationTypeField = value;
		}
	}
}
