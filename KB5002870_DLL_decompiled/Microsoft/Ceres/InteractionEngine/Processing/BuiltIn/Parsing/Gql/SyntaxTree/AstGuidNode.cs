using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstGuidNode : AstNode
{
	public Guid Value { get; private set; }

	public AstGuidNode(int pos, string text)
		: base(pos, text)
	{
		if (text == null)
		{
			throw new ParseException(base.Position, "value cannot be null." + text);
		}
		if (Guid.TryParse(text, out var result))
		{
			Value = result;
			return;
		}
		throw new ParseException(base.Position, "unable to parse value as a guid: " + text);
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}
