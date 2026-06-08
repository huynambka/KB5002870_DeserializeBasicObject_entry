using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstXrankNode : AstOperatorNode
{
	public string PercentageBoost { get; protected set; }

	public string RangeBoost { get; protected set; }

	public string ConstantBoost { get; protected set; }

	public string AverageBoost { get; protected set; }

	public string StandardDeviationBoost { get; protected set; }

	public string NormalizedBoost { get; protected set; }

	public string N { get; protected set; }

	public AstXrankNode(int pos, string parameters, params AstNode[] operands)
		: base(pos, "XRANK", operands)
	{
		ParseParameters(parameters);
		if (PercentageBoost == null && RangeBoost == null && ConstantBoost == null && AverageBoost == null && StandardDeviationBoost == null && NormalizedBoost == null)
		{
			throw new ParseException(pos, "At least one of the following parameters needs to be specified for XRANK: avgb, cb, nb, pb, rb, stdb");
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}

	private void ParseParameters(string parameters)
	{
		string text = parameters;
		while (text.Length > 0)
		{
			if (text.StartsWith(",", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
				continue;
			}
			if (text.StartsWith(" ", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
				continue;
			}
			if (text.EndsWith(",", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 1);
				continue;
			}
			int num = text.IndexOf('=');
			if (num == -1)
			{
				throw new ParseException(base.Position, "Illegal parameter assignment, missing =");
			}
			string text2 = text.Substring(0, num).ToLowerInvariant().Trim();
			if (text2.Length == 0)
			{
				throw new ParseException(base.Position, "Illegal parameter assignment, missing parameter name");
			}
			int num2 = num + 1;
			int i;
			for (i = num + 1; i < text.Length && (' ' == text[i] || '\t' == text[i]); i++)
			{
			}
			while (i < text.Length)
			{
				switch (text[i])
				{
				default:
					i++;
					continue;
				case ',':
					if (i + 1 >= text.Length || char.IsDigit(text[i + 1]))
					{
						i++;
						continue;
					}
					break;
				case ' ':
					break;
				}
				break;
			}
			string text3 = text.Substring(num2, i - num2).Trim();
			if (text2.Equals("pb"))
			{
				if (PercentageBoost != null)
				{
					throw new ParseException(base.Position, "Parameter pb is assigned more than once");
				}
				PercentageBoost = text3;
			}
			else if (text2.Equals("rb"))
			{
				if (RangeBoost != null)
				{
					throw new ParseException(base.Position, "Parameter rb is assigned more than once");
				}
				RangeBoost = text3;
			}
			else if (text2.Equals("cb"))
			{
				if (ConstantBoost != null)
				{
					throw new ParseException(base.Position, "Parameter cb is assigned more than once");
				}
				ConstantBoost = text3;
			}
			else if (text2.Equals("avgb"))
			{
				if (AverageBoost != null)
				{
					throw new ParseException(base.Position, "Parameter avgb is assigned more than once");
				}
				AverageBoost = text3;
			}
			else if (text2.Equals("stdb"))
			{
				if (StandardDeviationBoost != null)
				{
					throw new ParseException(base.Position, "Parameter stdb is assigned more than once");
				}
				StandardDeviationBoost = text3;
			}
			else if (text2.Equals("nb"))
			{
				if (NormalizedBoost != null)
				{
					throw new ParseException(base.Position, "Parameter nb is assigned more than once");
				}
				NormalizedBoost = text3;
			}
			else
			{
				if (!text2.Equals("n"))
				{
					throw new ParseException(base.Position, "Unknown parameter: '" + text2 + "'");
				}
				if (N != null)
				{
					throw new ParseException(base.Position, "Parameter n is assigned more than once");
				}
				N = text3;
			}
			if (text3.Length == 0)
			{
				throw new ParseException(base.Position, "Missing value for parameter: " + text2);
			}
			text = text.Substring(i);
		}
	}
}
