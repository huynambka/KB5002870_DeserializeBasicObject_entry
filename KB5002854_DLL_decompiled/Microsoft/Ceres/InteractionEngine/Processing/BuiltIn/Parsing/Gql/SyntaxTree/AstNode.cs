using System.Text;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public abstract class AstNode
{
	public int Position { get; private set; }

	public string TextValue { get; set; }

	internal int Level { get; set; }

	protected AstNode(int pos, string textValue)
	{
		Position = pos;
		TextValue = textValue;
	}

	public virtual string ToArgsString()
	{
		return TextValue;
	}

	public abstract void Accept(IAstNodeVisitor visitor);

	public sealed override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(GetType().Name);
		stringBuilder.Append('(').Append(ToArgsString()).Append(')');
		return stringBuilder.ToString();
	}
}
