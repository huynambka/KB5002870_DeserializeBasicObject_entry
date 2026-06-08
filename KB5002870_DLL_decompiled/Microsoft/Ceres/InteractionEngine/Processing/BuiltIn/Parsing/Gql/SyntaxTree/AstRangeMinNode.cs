using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstRangeMinNode : AstNode
{
	public AstRangeMinNode(int pos)
		: base(pos, "min")
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		throw new NotImplementedException();
	}
}
