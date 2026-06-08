using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstRangeMaxNode : AstNode
{
	public AstRangeMaxNode(int pos)
		: base(pos, "max")
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		throw new NotImplementedException();
	}
}
