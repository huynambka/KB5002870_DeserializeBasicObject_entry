namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstXrankNode : AstOperatorNode
{
	private const string YES = "YES";

	private const string NO = "NO";

	public bool UsesOldSyntax { get; private set; }

	public long? Boost { get; private set; }

	public bool? BoostAll { get; private set; }

	public double? ConstantBoost { get; private set; }

	public double? RangeBoost { get; private set; }

	public double? PercentageBoost { get; private set; }

	public double? AverageBoost { get; private set; }

	public double? StandardDevBoost { get; private set; }

	public double? NormalizedBoost { get; private set; }

	public long? N { get; private set; }

	public AstXrankNode(int pos, AstArgumentsNode args)
		: base(pos, "xrank", args)
	{
		bool flag = false;
		bool flag2 = false;
		AstArgumentsNode astArgumentsNode = new AstArgumentsNode(args.Position);
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				astArgumentsNode.Add(argument);
			}
			else if (astParameterNode.Name.Equals("boost"))
			{
				if (Boost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter boost is assigned more than once");
				}
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter boost");
				}
				Boost = astIntegerNode.Value;
				flag = true;
			}
			else if (astParameterNode.Name.Equals("boostall"))
			{
				if (BoostAll.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter boostall is assigned more than once");
				}
				if (!(astParameterNode.Value is AstStringNode astStringNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter boostall");
				}
				string text = astStringNode.TextValue.ToUpperInvariant();
				if (text.Equals("YES"))
				{
					BoostAll = true;
				}
				else
				{
					if (!text.Equals("NO"))
					{
						throw new ParseException(astStringNode.Position, "the value of boostall must be either YES or NO");
					}
					BoostAll = false;
				}
				flag = true;
			}
			else if (astParameterNode.Name.Equals("cb"))
			{
				if (ConstantBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter cb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter cb");
				}
				ConstantBoost = astNumericNode.ToDouble();
				flag2 = true;
			}
			else if (astParameterNode.Name.Equals("rb"))
			{
				if (RangeBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter rb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter rb");
				}
				RangeBoost = astNumericNode2.ToDouble();
				flag2 = true;
			}
			else if (astParameterNode.Name.Equals("pb"))
			{
				if (PercentageBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter pb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode3))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter pb");
				}
				PercentageBoost = astNumericNode3.ToDouble();
				flag2 = true;
			}
			else if (astParameterNode.Name.Equals("avgb"))
			{
				if (AverageBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter avgb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode4))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter avgb");
				}
				AverageBoost = astNumericNode4.ToDouble();
				flag2 = true;
			}
			else if (astParameterNode.Name.Equals("stdb"))
			{
				if (StandardDevBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter stdb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode5))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter stdb");
				}
				StandardDevBoost = astNumericNode5.ToDouble();
				flag2 = true;
			}
			else if (astParameterNode.Name.Equals("nb"))
			{
				if (NormalizedBoost.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter nb is assigned more than once");
				}
				if (!(astParameterNode.Value is IAstNumericNode astNumericNode6))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected float value for parameter nb");
				}
				NormalizedBoost = astNumericNode6.ToDouble();
				flag2 = true;
			}
			else
			{
				if (!astParameterNode.Name.Equals("n"))
				{
					throw new ParseException(astParameterNode.Key.Position, "invalid parameter for xrank: " + astParameterNode.Name);
				}
				if (N.HasValue)
				{
					throw new ParseException(astParameterNode.Position, "Parameter n is assigned more than once");
				}
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter n");
				}
				N = astIntegerNode2.Value;
				flag2 = true;
			}
		}
		if (astArgumentsNode.Count < 1)
		{
			throw new ParseException(base.Position, "xrank requires at least one operand");
		}
		if (flag && flag2)
		{
			throw new ParseException(base.Position, "xrank-expression uses both old (boost, boostall) and new (avgb, cb, n, nb, rb, pb, stdb) parameters");
		}
		if (flag2)
		{
			if (!PercentageBoost.HasValue && !RangeBoost.HasValue && !ConstantBoost.HasValue && !AverageBoost.HasValue && !StandardDevBoost.HasValue && !NormalizedBoost.HasValue)
			{
				throw new ParseException(pos, "At least one of the following parameters needs to be specified for xrank: avgb, cb, nb, pb, rb, stdb");
			}
			UsesOldSyntax = false;
		}
		else
		{
			UsesOldSyntax = true;
		}
		base.Arguments = astArgumentsNode;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}
