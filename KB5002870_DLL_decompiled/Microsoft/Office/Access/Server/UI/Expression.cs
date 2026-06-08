using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class Expression
{
	[DataMember(EmitDefaultValue = false)]
	public string ExpressionTree { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string[] References { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public object[] Properties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool ServerExpression { get; set; }

	public Expression()
	{
	}

	public Expression(string expressionTree, string[] references)
	{
		ExpressionTree = expressionTree;
		References = references;
	}

	public Expression(string expressionTree, string[] references, bool serverExpression)
		: this(expressionTree, references)
	{
		ServerExpression = serverExpression;
	}
}
