using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstParameterNode : AstNode
{
	public AstStringNode Key { get; private set; }

	public AstNode Value { get; private set; }

	public string Name => Key.TextValue;

	public AstParameterNode(int pos, AstStringNode key, AstNode value)
		: base(pos, key.TextValue)
	{
		key.TextValue = key.TextValue.ToLowerInvariant();
		Key = key;
		Value = value;
	}

	public override string ToArgsString()
	{
		return Name + "=" + Value.TextValue;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		throw new NotImplementedException();
	}
}
