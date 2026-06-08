using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
public class Expression
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ExpressionScript { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ReferencesFunction { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public object[] Properties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool ServerExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string OriginalExpression { get; set; }

	public Expression()
	{
	}

	public Expression(string expressionScript, string references)
	{
		ExpressionScript = expressionScript;
		ReferencesFunction = references;
	}

	public Expression(string expressionScript, string references, bool serverExpression)
		: this(expressionScript, references)
	{
		ServerExpression = serverExpression;
	}
}
