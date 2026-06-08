using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstWordsNode : AstOperatorNode
{
	public AstWordsNode(int pos, AstArgumentsNode operands)
		: base(pos, "WORDS", operands)
	{
		base.Operands = new AstArgumentsNode(operands.Position);
		for (int i = 0; i < operands.Count; i++)
		{
			AstStringNode astStringNode = operands[i] as AstStringNode;
			if (astStringNode == null)
			{
				throw new ParseException("Illegal argument for WORDS: " + operands[i].TextValue);
			}
			string[] array = ((!astStringNode.Quoted) ? astStringNode.TextValue.Split(',') : new string[1] { astStringNode.TextValue });
			for (int j = 0; j < array.Length; j++)
			{
				string text = array[j];
				if (text.Length > 0)
				{
					char c = text[0];
					if (c == '+' || c == '-')
					{
						text = text.Substring(1);
					}
				}
				if (text.EndsWith("*", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (!string.IsNullOrEmpty(text))
				{
					astStringNode = new AstStringNode(astStringNode.Position, text, astStringNode.Quoted, QualifiedMode.None);
					base.Operands.Add(astStringNode);
				}
			}
		}
		if (base.Operands.Count == 0)
		{
			throw new ParseException(pos, "Illegal empty WORDS expression");
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}
