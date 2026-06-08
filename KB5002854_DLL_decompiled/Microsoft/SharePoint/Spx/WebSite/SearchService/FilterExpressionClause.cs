using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "FilterExpressionClause", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class FilterExpressionClause : FilterExpressionBase
{
	[OptionalField]
	private FilterExpressionBase[] ExpressionsField;

	[OptionalField]
	private LogicalOperator LogicalOperatorField;

	[DataMember]
	public FilterExpressionBase[] Expressions
	{
		get
		{
			return ExpressionsField;
		}
		set
		{
			if (!object.ReferenceEquals(ExpressionsField, value))
			{
				ExpressionsField = value;
				RaisePropertyChanged("Expressions");
			}
		}
	}

	[DataMember]
	public LogicalOperator LogicalOperator
	{
		get
		{
			return LogicalOperatorField;
		}
		set
		{
			if (!LogicalOperatorField.Equals(value))
			{
				LogicalOperatorField = value;
				RaisePropertyChanged("LogicalOperator");
			}
		}
	}
}
