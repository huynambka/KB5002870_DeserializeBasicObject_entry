using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstRangeNode : AstNode
{
	private const string GE = "GE";

	private const string GT = "GT";

	private const string LE = "LE";

	private const string LT = "LT";

	private const bool DefaultStartInclusive = true;

	private const bool DefaultEndInclusive = false;

	public AstNode Start { get; private set; }

	public AstNode End { get; private set; }

	public bool? StartInclusive { get; private set; }

	public bool? EndInclusive { get; private set; }

	public Type RangeType { get; private set; }

	public AstRangeNode(int pos, AstArgumentsNode args)
		: base(pos, "range")
	{
		StartInclusive = true;
		EndInclusive = false;
		if (args == null)
		{
			return;
		}
		List<AstNode> list = new List<AstNode>();
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				list.Add(argument);
				continue;
			}
			if (astParameterNode.Name.Equals("from"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter from");
				}
				string text = astStringNode.TextValue.ToUpperInvariant();
				if (text.Equals("GE"))
				{
					StartInclusive = true;
					continue;
				}
				if (text.Equals("GT"))
				{
					StartInclusive = false;
					continue;
				}
				throw new ParseException(astStringNode.Position, "the value of from must be either GE or GT");
			}
			if (astParameterNode.Name.Equals("to"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter to");
				}
				string text2 = astStringNode2.TextValue.ToUpperInvariant();
				if (text2.Equals("LE"))
				{
					EndInclusive = true;
					continue;
				}
				if (text2.Equals("LT"))
				{
					EndInclusive = false;
					continue;
				}
				throw new ParseException(astStringNode2.Position, "the value of to must be either LE or LT");
			}
			throw new ParseException(astParameterNode.Key.Position, "illegal parameter for range: " + astParameterNode.Name);
		}
		if (list.Count != 2)
		{
			throw new ParseException(base.Position, "range requires exactly two operands");
		}
		Start = list[0];
		End = list[1];
		bool flag = true;
		if (Start is AstIntegerNode)
		{
			RangeType = typeof(AstIntegerNode);
			if (End is AstFloatNode || End is AstDateTimeNode || End is AstDecimalNode)
			{
				flag = false;
			}
		}
		else if (Start is AstFloatNode)
		{
			RangeType = typeof(AstFloatNode);
			if (End is AstIntegerNode || End is AstDateTimeNode || End is AstDecimalNode)
			{
				flag = false;
			}
		}
		else if (Start is AstDecimalNode)
		{
			RangeType = typeof(AstDecimalNode);
			if (End is AstIntegerNode || End is AstDateTimeNode || End is AstFloatNode)
			{
				flag = false;
			}
		}
		else if (Start is AstDateTimeNode)
		{
			RangeType = typeof(AstDateTimeNode);
			if (End is AstIntegerNode || End is AstFloatNode || End is AstDecimalNode)
			{
				flag = false;
			}
		}
		else if (!(End is AstRangeMinNode) && !(End is AstRangeMaxNode))
		{
			RangeType = End.GetType();
		}
		else
		{
			RangeType = typeof(AstIntegerNode);
		}
		if (!flag)
		{
			throw new ParseException(base.Position, "range requires two operands of the same type");
		}
		if (Start is AstRangeMaxNode)
		{
			throw new ParseException(Start.Position, "The value max cannot be used as the first operand");
		}
		if (!(End is AstRangeMinNode))
		{
			return;
		}
		throw new ParseException(End.Position, "The value min cannot be used as the second operand");
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}
