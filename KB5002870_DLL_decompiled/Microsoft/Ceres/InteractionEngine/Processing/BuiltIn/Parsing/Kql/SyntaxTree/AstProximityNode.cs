namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public abstract class AstProximityNode : AstOperatorNode
{
	public int ParameterPosition { get; protected set; }

	public string MaxTokenDistance { get; set; }

	protected AstProximityNode(int pos, string opName, AstArgumentsNode operands, AstArgumentsNode param)
		: base(pos, opName, operands)
	{
		if (param == null || param.Count == 0)
		{
			return;
		}
		string text;
		if (!(param[0] is AstStringNode astStringNode))
		{
			if (!(param[0] is AstPropertyNode astPropertyNode))
			{
				throw new ParseException(param[0].Position, "Unexpected argument type: " + param[0].GetType());
			}
			text = astPropertyNode.TextValue;
			ParameterPosition = astPropertyNode.Position;
		}
		else
		{
			text = astStringNode.TextValue;
			ParameterPosition = astStringNode.Position;
		}
		int num = text.IndexOf('=');
		if (num > 0)
		{
			string text2 = text.Substring(0, num).Trim();
			if (!text2.ToLowerInvariant().Equals("n"))
			{
				throw new ParseException(param[0].Position, "Illegal parameter name: " + text2);
			}
			text = text.Substring(num + 1).Trim();
		}
		MaxTokenDistance = text;
	}
}
