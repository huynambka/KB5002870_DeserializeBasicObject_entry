using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstArgumentsNode : AstNode, IEnumerable<AstNode>, IEnumerable
{
	private readonly List<AstNode> arguments = new List<AstNode>();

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

	public void Insert(int index, AstNode node)
	{
		arguments.Insert(index, node);
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}

	public IEnumerator<AstNode> GetEnumerator()
	{
		return arguments.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
