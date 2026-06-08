using System.Collections.Generic;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstArgumentsNode : AstNode
{
	public List<AstNode> arguments = new List<AstNode>();

	public int Count => arguments.Count;

	public AstNode this[int idx] => arguments[idx];

	public AstArgumentsNode(int pos, params AstNode[] nodes)
		: base(pos, "")
	{
		arguments.AddRange(nodes);
	}

	public AstArgumentsNode Add(AstNode node)
	{
		arguments.Add(node);
		return this;
	}

	public void RemoveAt(int idx)
	{
		arguments.RemoveAt(idx);
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}
