namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstActorNode : AstOperatorNode
{
	private const int DefaultImportance = 1;

	public long? Importance { get; private set; }

	public AstActorNode(int pos, AstArgumentsNode args)
		: base(pos, "actor", args)
	{
		if (args == null)
		{
			throw new ParseException(base.Position, "AstArgumentsNode is null");
		}
		AstArgumentsNode astArgumentsNode = new AstArgumentsNode(args.Position);
		Importance = null;
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				if (astArgumentsNode.Count == 2)
				{
					throw new ParseException(base.Position, "Too many parameters to actor node");
				}
				astArgumentsNode.Add(argument);
				continue;
			}
			if (astParameterNode.Name.Equals("importance"))
			{
				if (Importance.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter importance is assigned more than once");
				}
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter importance");
				}
				Importance = astIntegerNode.Value;
				continue;
			}
			throw new ParseException(astParameterNode.Key.Position, "invalid parameter for actor: " + astParameterNode.Name);
		}
		if (!Importance.HasValue)
		{
			Importance = 1L;
		}
		if (astArgumentsNode.Count < 1)
		{
			throw new ParseException(base.Position, "actor requires at least one operand");
		}
		base.Arguments = astArgumentsNode;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}
