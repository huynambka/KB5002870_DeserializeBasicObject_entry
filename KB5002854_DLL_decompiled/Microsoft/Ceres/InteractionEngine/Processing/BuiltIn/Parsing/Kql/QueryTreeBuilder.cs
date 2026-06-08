using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class QueryTreeBuilder : IAstNodeVisitor
{
	private sealed class RangeNodeValues
	{
		public string Start { get; set; }

		public string End { get; set; }

		public bool StartInclusive { get; set; }

		public bool EndInclusive { get; set; }

		public Type NodeType { get; set; }

		public bool UseLowerLimit { get; set; }
	}

	internal const int MaxTreeDepth = 100;

	private const string RangeOperator = "..";

	public const int DefaultTokenDistance = 8;

	private const string TrueValue = "1";

	private const string FalseValue = "0";

	private readonly StringBuilder searchTermsBuilder = new StringBuilder();

	private readonly ParsingContext context;

	private readonly DateTime nowUtc;

	private readonly bool implicitAnd;

	private bool InScopeNode;

	public TreeNode Value { get; private set; }

	public string SearchTerms => searchTermsBuilder.ToString().Trim();

	public QueryTreeBuilder(ParsingContext context, bool gotImplicitAffectingOperator)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		this.context = context;
		implicitAnd = context.ImplicitAndBehavior || gotImplicitAffectingOperator;
		nowUtc = DateTime.UtcNow;
	}

	public void Visit(AstAllNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNode val = new AndNode();
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstAndNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNode val = new AndNode();
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstImplicitNode astNode)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
		}
		StringOperatorMode mode = (StringOperatorMode)(implicitAnd ? 1 : 2);
		List<AstNode> operandsCheckForExistingProperties = GetOperandsCheckForExistingProperties(astNode);
		GetCollapsedAndSortedOperands(operandsCheckForExistingProperties, mode, out var unqualifiedStringNodes, out var inclusiveStringNodes, out var exclusiveStringNodes, out var propertyNodes, out var excludedPropertyNodes, out var nonPropertyNodes);
		TreeNode val;
		if (implicitAnd)
		{
			val = CreateTreeFromNonPropertyNodes(nonPropertyNodes);
		}
		else
		{
			val = CreateTreeFromStringNodesImplicitOr(unqualifiedStringNodes, inclusiveStringNodes, exclusiveStringNodes);
			foreach (AstNode item in nonPropertyNodes)
			{
				item.Accept(this);
				val = CreateAnd(val, Value);
			}
		}
		val = CreateTreeFromPropertyNodes(val, propertyNodes);
		val = CreateTreeFromExcludedPropertyNodes(val, excludedPropertyNodes);
		Value = val;
	}

	public void Visit(AstAnyNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstArgumentsNode node)
	{
	}

	public void Visit(AstNoneNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		NotNode val = new NotNode();
		OrNode val2 = new OrNode();
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			((GroupNode)val2).AddNode(Value);
		}
		((UnaryNode)val).Node = (TreeNode)(object)val2;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstNearNode astNode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		int num = 8;
		if (astNode.MaxTokenDistance != null)
		{
			num = ParseInteger(astNode.MaxTokenDistance, "max token distance", astNode.ParameterPosition);
		}
		if (num < 0)
		{
			throw new ParseException(astNode.ParameterPosition, "Illegal negative value for max token distance: " + astNode.MaxTokenDistance);
		}
		NearNode val = new NearNode();
		val.ExtraTermsAllowed = num;
		NearNode val2 = val;
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			if (!IsLegalNearOperand(Value))
			{
				throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-/AND-expressions may be used as operands for NEAR");
			}
			((GroupNode)val2).AddNode(Value);
		}
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstOnearNode astNode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		int num = 8;
		if (astNode.MaxTokenDistance != null)
		{
			num = ParseInteger(astNode.MaxTokenDistance, "max token distance", astNode.ParameterPosition);
		}
		if (num < 0)
		{
			throw new ParseException(astNode.ParameterPosition, "Illegal negative value for max token distance: " + astNode.MaxTokenDistance);
		}
		OnearNode val = new OnearNode();
		val.ExtraTermsAllowed = num;
		OnearNode val2 = val;
		SetTreeLevel(astNode.Operands[0], astNode.Level + 1);
		astNode.Operands[0].Accept(this);
		if (!IsLegalOnearOperand(Value))
		{
			throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-/ONEAR-expressions may be used as operands for ONEAR");
		}
		((OrderedGroupNode)val2).PrimaryNode = Value;
		for (int i = 1; i < astNode.Operands.Count; i++)
		{
			AstNode astNode2 = astNode.Operands[i];
			SetTreeLevel(astNode2, astNode.Level + 1);
			astNode2.Accept(this);
			if (!IsLegalOnearOperand(Value))
			{
				throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-/ONEAR-expressions may be used as operands for ONEAR");
			}
			((OrderedGroupNode)val2).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstOrNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (AstNode operand in astNode.Operands)
		{
			SetTreeLevel(operand, astNode.Level + 1);
			operand.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstNotNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		AstNode astNode2 = astNode.Operands[0];
		SetTreeLevel(astNode2, astNode.Level + 1);
		astNode2.Accept(this);
		((UnaryNode)val).Node = Value;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstPropertyNode astNode)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Expected O, but got Unknown
		if (!astNode.Checked)
		{
			CheckPropertyNode(astNode);
		}
		if (astNode.TreeForSpecialProperty != null)
		{
			Value = astNode.TreeForSpecialProperty;
			return;
		}
		if (astNode.PropertyInfo == null)
		{
			Visit(CreateStringNodeFromPropertyNode(astNode));
			return;
		}
		Type type = astNode.PropertyInfo.Type;
		string name = astNode.PropertyInfo.Name;
		ScopeNode val = new ScopeNode(name);
		RangeNodeValues rangeNodeValues2;
		switch (astNode.OperatorType)
		{
		case PropertyOperator.Colon:
		case PropertyOperator.Equal:
		case PropertyOperator.NotEqual:
		{
			TreeNode val2 = ((astNode.NodeValue == null) ? CreateLeafNode(astNode.Name, type, astNode.Value, astNode.ValueQuoted, astNode.Wildcard, astNode.Position, astNode.Excluded, astNode.OperatorType) : CreateLeafNode(astNode.NodeValue));
			if (astNode.OperatorType != PropertyOperator.Colon && val2 is StringNode && type != typeof(bool))
			{
				StringNode val3 = (StringNode)val2;
				BoundaryOperatorMode boundaryMode;
				if (val3.Text.Length > 1 && val3.Text.EndsWith("*", StringComparison.Ordinal))
				{
					val3.Text = val3.Text.Substring(0, val3.Text.Length - 1);
					boundaryMode = (BoundaryOperatorMode)0;
				}
				else
				{
					boundaryMode = (BoundaryOperatorMode)2;
				}
				BoundaryNode val4 = new BoundaryNode();
				val4.BoundaryMode = boundaryMode;
				((UnaryNode)val4).Node = val2;
				val2 = (TreeNode)(object)val4;
			}
			bool flag = type != typeof(bool) && ((astNode.OperatorType == PropertyOperator.NotEqual && !astNode.Excluded) || (astNode.OperatorType != PropertyOperator.NotEqual && astNode.Excluded));
			((UnaryNode)val).Node = val2;
			object obj;
			if (!flag)
			{
				obj = val;
			}
			else
			{
				NotNode val5 = new NotNode();
				((UnaryNode)val5).Node = (TreeNode)(object)val;
				obj = val5;
			}
			TreeNode val6 = (TreeNode)obj;
			if (val.IsUpdateGroup())
			{
				TreeNode firstChild = val6.FirstChild;
				StringNode val7 = (StringNode)(object)((firstChild is StringNode) ? firstChild : null);
				if (val7 != null)
				{
					val7.Linguistics = true;
				}
				Value = val6;
			}
			else
			{
				FilterNode val8 = new FilterNode();
				((UnaryNode)val8).Node = val6;
				Value = (TreeNode)(object)val8;
			}
			return;
		}
		case PropertyOperator.Greater:
		{
			RangeNodeValues rangeNodeValues4 = new RangeNodeValues();
			rangeNodeValues4.StartInclusive = astNode.Excluded;
			rangeNodeValues4.EndInclusive = true;
			rangeNodeValues4.Start = ((!astNode.Excluded) ? astNode.Value : null);
			rangeNodeValues4.End = ((!astNode.Excluded) ? null : astNode.Value);
			rangeNodeValues4.NodeType = type;
			rangeNodeValues4.UseLowerLimit = false;
			rangeNodeValues2 = rangeNodeValues4;
			if (type == typeof(DateTime))
			{
				rangeNodeValues2.StartInclusive = true;
				rangeNodeValues2.EndInclusive = !astNode.Excluded;
			}
			break;
		}
		case PropertyOperator.GreaterOrEqual:
		{
			RangeNodeValues rangeNodeValues5 = new RangeNodeValues();
			rangeNodeValues5.StartInclusive = true;
			rangeNodeValues5.EndInclusive = !astNode.Excluded;
			rangeNodeValues5.Start = ((!astNode.Excluded) ? astNode.Value : null);
			rangeNodeValues5.End = ((!astNode.Excluded) ? null : astNode.Value);
			rangeNodeValues5.NodeType = type;
			rangeNodeValues5.UseLowerLimit = true;
			rangeNodeValues2 = rangeNodeValues5;
			break;
		}
		case PropertyOperator.Less:
		{
			RangeNodeValues rangeNodeValues3 = new RangeNodeValues();
			rangeNodeValues3.StartInclusive = true;
			rangeNodeValues3.EndInclusive = astNode.Excluded;
			rangeNodeValues3.Start = (astNode.Excluded ? astNode.Value : null);
			rangeNodeValues3.End = (astNode.Excluded ? null : astNode.Value);
			rangeNodeValues3.NodeType = type;
			rangeNodeValues3.UseLowerLimit = true;
			rangeNodeValues2 = rangeNodeValues3;
			break;
		}
		case PropertyOperator.LessOrEqual:
		{
			RangeNodeValues rangeNodeValues = new RangeNodeValues();
			rangeNodeValues.StartInclusive = !astNode.Excluded;
			rangeNodeValues.EndInclusive = true;
			rangeNodeValues.Start = (astNode.Excluded ? astNode.Value : null);
			rangeNodeValues.End = (astNode.Excluded ? null : astNode.Value);
			rangeNodeValues.NodeType = type;
			rangeNodeValues.UseLowerLimit = false;
			rangeNodeValues2 = rangeNodeValues;
			if (type == typeof(DateTime))
			{
				rangeNodeValues2.StartInclusive = true;
				rangeNodeValues2.EndInclusive = astNode.Excluded;
			}
			break;
		}
		default:
			throw new ParseException(astNode.Position, "Unexpected operation for property expression: " + astNode.TextValue);
		}
		TreeNode val9 = null;
		if (rangeNodeValues2.NodeType == typeof(int))
		{
			string value = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			TreeNode val10 = ParseIntegerOrRange(value, name, astNode.Position);
			if (val10 is NumericNode<int> val11)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? int.MinValue : val11.Value, (rangeNodeValues2.End == null) ? int.MaxValue : val11.Value, rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else if (val10 is RangeNode<int> val12)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? int.MinValue : (rangeNodeValues2.UseLowerLimit ? val12.Start : val12.End), (rangeNodeValues2.End == null) ? int.MaxValue : (rangeNodeValues2.UseLowerLimit ? val12.Start : val12.End), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
		}
		else if (rangeNodeValues2.NodeType == typeof(long))
		{
			string value2 = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			TreeNode val13 = ParseLongOrRange(value2, name, astNode.Position);
			if (val13 is NumericNode<long> val14)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? long.MinValue : val14.Value, (rangeNodeValues2.End == null) ? long.MaxValue : val14.Value, rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else if (val13 is RangeNode<long> val15)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? long.MinValue : (rangeNodeValues2.UseLowerLimit ? val15.Start : val15.End), (rangeNodeValues2.End == null) ? long.MaxValue : (rangeNodeValues2.UseLowerLimit ? val15.Start : val15.End), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
		}
		else if (rangeNodeValues2.NodeType == typeof(float))
		{
			string value3 = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			TreeNode val16 = ParseFloatOrRange(value3, name, astNode.Position);
			if (val16 is NumericNode<float> val17)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? float.MinValue : val17.Value, (rangeNodeValues2.End == null) ? float.MaxValue : val17.Value, rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else if (val16 is RangeNode<float> val18)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? float.MinValue : (rangeNodeValues2.UseLowerLimit ? val18.Start : val18.End), (rangeNodeValues2.End == null) ? float.MaxValue : (rangeNodeValues2.UseLowerLimit ? val18.Start : val18.End), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
		}
		else if (rangeNodeValues2.NodeType == typeof(double))
		{
			string value4 = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			TreeNode val19 = ParseDoubleOrRange(value4, name, astNode.Position);
			if (val19 is NumericNode<double> val20)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? double.MinValue : val20.Value, (rangeNodeValues2.End == null) ? double.MaxValue : val20.Value, rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else if (val19 is RangeNode<double> val21)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? double.MinValue : (rangeNodeValues2.UseLowerLimit ? val21.Start : val21.End), (rangeNodeValues2.End == null) ? double.MaxValue : (rangeNodeValues2.UseLowerLimit ? val21.Start : val21.End), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
		}
		else if (rangeNodeValues2.NodeType == typeof(decimal))
		{
			string value5 = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			TreeNode val22 = ParseDecimalOrRange(value5, name, astNode.Position);
			if (val22 is NumericNode<decimal> val23)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? decimal.MinValue : val23.Value, (rangeNodeValues2.End == null) ? decimal.MaxValue : val23.Value, rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else if (val22 is RangeNode<decimal> val24)
			{
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? decimal.MinValue : (rangeNodeValues2.UseLowerLimit ? val24.Start : val24.End), (rangeNodeValues2.End == null) ? decimal.MaxValue : (rangeNodeValues2.UseLowerLimit ? val24.Start : val24.End), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
		}
		else
		{
			if (!(rangeNodeValues2.NodeType == typeof(DateTime)))
			{
				throw new ParseException(astNode.Position, "The operation is illegal for the given property, property expression: " + astNode.TextValue);
			}
			string text = rangeNodeValues2.Start ?? rangeNodeValues2.End;
			DateTime[] array = DateUtils.TryParseRelativeDate(text, nowUtc, context.CultureInfo, context.FallbackCultureInfo, context.TimeZoneConverter, astNode.Position);
			if (array != null)
			{
				DateTime[] array2 = array;
				val9 = CreateRangeNode((rangeNodeValues2.Start == null) ? DateTime.MinValue : (rangeNodeValues2.UseLowerLimit ? array2[0] : array2[1]), (rangeNodeValues2.End == null) ? DateTime.MaxValue : (rangeNodeValues2.UseLowerLimit ? array2[0] : array2[1]), rangeNodeValues2.StartInclusive, rangeNodeValues2.EndInclusive);
			}
			else
			{
				val9 = CreateDateTimeRangeForBoundOperator(astNode, text, rangeNodeValues2);
			}
		}
		if (val9 == null)
		{
			throw new ParseException(astNode.Position, "Unexpected value for property expression: " + astNode.TextValue);
		}
		((UnaryNode)val).Node = val9;
		FilterNode val25 = new FilterNode();
		((UnaryNode)val25).Node = (TreeNode)(object)val;
		Value = (TreeNode)(object)val25;
	}

	private TreeNode CreateDateTimeRangeForBoundOperator(AstPropertyNode astNode, string valueStr, RangeNodeValues rangeNodeValues)
	{
		int num = valueStr.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			return CreateDateTimeRangeForBoundOperatorWithRange(astNode, valueStr, rangeNodeValues, valueStr.Substring(0, num).Trim(), valueStr.Substring(num + "..".Length).Trim());
		}
		bool timeOfDayPresent;
		DateTime dateTime = DateUtils.ParseAbsoluteDate(valueStr, context.CultureInfo, context.FallbackCultureInfo, context.TimeZoneConverter, astNode.Position, out timeOfDayPresent);
		DateTime start;
		DateTime end;
		bool startInclusive;
		bool endInclusive;
		if (timeOfDayPresent)
		{
			if (rangeNodeValues.Start == null)
			{
				start = DateTime.MinValue;
				end = dateTime;
				startInclusive = true;
				endInclusive = !rangeNodeValues.UseLowerLimit;
			}
			else
			{
				start = dateTime;
				end = DateTime.MaxValue;
				startInclusive = rangeNodeValues.UseLowerLimit;
				endInclusive = true;
			}
		}
		else
		{
			if (rangeNodeValues.Start == null)
			{
				start = DateTime.MinValue;
				end = (rangeNodeValues.UseLowerLimit ? dateTime : dateTime.AddDays(1.0));
			}
			else
			{
				start = (rangeNodeValues.UseLowerLimit ? dateTime : dateTime.AddDays(1.0));
				end = DateTime.MaxValue;
			}
			startInclusive = rangeNodeValues.StartInclusive;
			endInclusive = rangeNodeValues.EndInclusive;
		}
		return CreateRangeNode(start, end, startInclusive, endInclusive);
	}

	private TreeNode CreateDateTimeRangeForBoundOperatorWithRange(AstPropertyNode astNode, string valueStr, RangeNodeValues rangeNodeValues, string lowerBoundStr, string upperBoundStr)
	{
		bool timeOfDayPresentUpperBound;
		DateTime[] array = DateUtils.ParseRange(valueStr, context.CultureInfo, context.FallbackCultureInfo, context.TimeZoneConverter, astNode.Position, lowerBoundStr, upperBoundStr, out timeOfDayPresentUpperBound);
		PropertyOperator propertyOperator = ((!astNode.Excluded) ? astNode.OperatorType : (astNode.OperatorType switch
		{
			PropertyOperator.GreaterOrEqual => PropertyOperator.Less, 
			PropertyOperator.Greater => PropertyOperator.LessOrEqual, 
			PropertyOperator.Less => PropertyOperator.GreaterOrEqual, 
			PropertyOperator.LessOrEqual => PropertyOperator.Greater, 
			_ => throw new ArgumentException(string.Concat("Operator ", astNode.OperatorType, " is not a bound operator")), 
		}));
		bool startInclusive = true;
		bool endInclusive = true;
		DateTime start;
		DateTime end;
		switch (propertyOperator)
		{
		case PropertyOperator.GreaterOrEqual:
			start = array[0];
			end = DateTime.MaxValue;
			break;
		case PropertyOperator.Greater:
			startInclusive = !timeOfDayPresentUpperBound;
			start = array[1];
			end = DateTime.MaxValue;
			break;
		case PropertyOperator.Less:
			endInclusive = false;
			start = DateTime.MinValue;
			end = array[0];
			break;
		case PropertyOperator.LessOrEqual:
			endInclusive = timeOfDayPresentUpperBound;
			start = DateTime.MinValue;
			end = array[1];
			break;
		default:
			throw new ArgumentException(string.Concat("Operator ", astNode.OperatorType, " is not a bound operator"));
		}
		return CreateRangeNode(start, end, startInclusive, endInclusive);
	}

	public void Visit(AstStringNode astNode)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		string text = astNode.TextValue;
		if (astNode.Wildcard)
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (!InScopeNode)
		{
			searchTermsBuilder.Append(text).Append(' ');
		}
		StringOperatorMode val = astNode.StringMode;
		if ((int)val == 0 && !astNode.Quoted)
		{
			val = (StringOperatorMode)(implicitAnd ? 1 : 2);
		}
		StringNode val2 = new StringNode(astNode.TextValue);
		val2.Mode = val;
		val2.Wildcard = astNode.Wildcard;
		val2.Linguistics = true;
		StringNode val3 = val2;
		if (astNode.Qualified == QualifiedMode.Minus)
		{
			NotNode val4 = new NotNode();
			((UnaryNode)val4).Node = (TreeNode)(object)val3;
			NotNode value = val4;
			Value = (TreeNode)(object)value;
		}
		else
		{
			Value = (TreeNode)(object)val3;
		}
	}

	public void Visit(AstWordsNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		WordsNode val = new WordsNode();
		SetTreeLevel(astNode.Operands[0], astNode.Level + 1);
		astNode.Operands[0].Accept(this);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 1; i < astNode.Operands.Count; i++)
		{
			AstNode astNode2 = astNode.Operands[i];
			SetTreeLevel(astNode2, astNode.Level + 1);
			astNode2.Accept(this);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstXrankNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		XRankNode val = new XRankNode();
		if (astNode.PercentageBoost != null)
		{
			val.Pb = ParseDouble(astNode.PercentageBoost, "pb", astNode.Position);
		}
		if (astNode.RangeBoost != null)
		{
			val.Rb = ParseDouble(astNode.RangeBoost, "rb", astNode.Position);
		}
		if (astNode.ConstantBoost != null)
		{
			val.Cb = ParseDouble(astNode.ConstantBoost, "cb", astNode.Position);
		}
		if (astNode.AverageBoost != null)
		{
			val.Avgb = ParseDouble(astNode.AverageBoost, "avgb", astNode.Position);
		}
		if (astNode.StandardDeviationBoost != null)
		{
			val.Stdb = ParseDouble(astNode.StandardDeviationBoost, "stdb", astNode.Position);
		}
		if (astNode.NormalizedBoost != null)
		{
			val.Nb = ParseDouble(astNode.NormalizedBoost, "nb", astNode.Position);
		}
		if (astNode.N != null)
		{
			val.N = ParseLong(astNode.N, "n", astNode.Position);
		}
		SetTreeLevel(astNode.Operands[0], astNode.Level + 1);
		astNode.Operands[0].Accept(this);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 1; i < astNode.Operands.Count; i++)
		{
			AstNode astNode2 = astNode.Operands[i];
			SetTreeLevel(astNode2, astNode.Level + 1);
			astNode2.Accept(this);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	private TreeNode CreateLeafNode(AstNode nodeValue)
	{
		InScopeNode = true;
		nodeValue.Accept(this);
		return Value;
	}

	private TreeNode CreateLeafNode(string name, Type type, string value, bool quoted, bool wildcard, int pos, bool excluded, PropertyOperator operatorType)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		if (type.Equals(typeof(float)))
		{
			return ParseFloatOrRange(value, name, pos);
		}
		if (type.Equals(typeof(double)))
		{
			return ParseDoubleOrRange(value, name, pos);
		}
		if (type.Equals(typeof(decimal)))
		{
			return ParseDecimalOrRange(value, name, pos);
		}
		if (type.Equals(typeof(bool)))
		{
			bool flag = value.Equals("1") || (!value.Equals("0") && ParseBool(value, name, pos));
			if (excluded)
			{
				flag = !flag;
			}
			if (operatorType == PropertyOperator.NotEqual)
			{
				flag = !flag;
			}
			StringNode val = new StringNode(flag ? "1" : "0");
			val.Linguistics = false;
			val.Wildcard = false;
			val.Mode = (StringOperatorMode)1;
			return (TreeNode)(object)val;
		}
		if (type.Equals(typeof(int)))
		{
			return ParseIntegerOrRange(value, name, pos);
		}
		if (type.Equals(typeof(long)))
		{
			return ParseLongOrRange(value, name, pos);
		}
		if (type.Equals(typeof(DateTime)))
		{
			return CreateDateTimeRangeForMatchOperator(value, pos, operatorType);
		}
		StringOperatorMode mode = (StringOperatorMode)(!quoted);
		StringNode val2 = new StringNode(value);
		val2.Linguistics = false;
		val2.Wildcard = wildcard;
		val2.Mode = mode;
		return (TreeNode)(object)val2;
	}

	private TreeNode CreateDateTimeRangeForMatchOperator(string value, int parserPosition, PropertyOperator operatorType)
	{
		CultureInfo cultureInfo = context.CultureInfo;
		CultureInfo fallbackCultureInfo = context.FallbackCultureInfo;
		ITimeZoneConverter timeZoneConverter = context.TimeZoneConverter;
		DateTime[] array = DateUtils.TryParseRelativeDate(value, nowUtc, cultureInfo, fallbackCultureInfo, timeZoneConverter, parserPosition);
		if (array != null)
		{
			return CreateRangeNode(array[0], array[1], startInclusive: true, endInclusive: false);
		}
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			bool timeOfDayPresent;
			DateTime dateTime = DateUtils.ParseAbsoluteDate(value, cultureInfo, fallbackCultureInfo, timeZoneConverter, parserPosition, out timeOfDayPresent);
			DateTime end;
			if (!timeOfDayPresent)
			{
				end = dateTime.AddDays(1.0);
			}
			else
			{
				switch (operatorType)
				{
				case PropertyOperator.Colon:
					end = DateUtils.NextWholeHour(dateTime);
					break;
				case PropertyOperator.Equal:
				case PropertyOperator.NotEqual:
					end = DateUtils.NextWholeMinute(dateTime);
					break;
				default:
					throw new Exception("Expected colon, equal, not equal, got " + operatorType);
				}
			}
			return CreateRangeNode(dateTime, end, startInclusive: true, endInclusive: false);
		}
		bool timeOfDayPresentUpperBound;
		DateTime[] array2 = DateUtils.ParseRange(value, cultureInfo, fallbackCultureInfo, timeZoneConverter, parserPosition, value.Substring(0, num).Trim(), value.Substring(num + "..".Length).Trim(), out timeOfDayPresentUpperBound);
		return CreateRangeNode(array2[0], array2[1], startInclusive: true, timeOfDayPresentUpperBound);
	}

	private static TreeNode CreateRangeNode(int start, int end, bool startInclusive, bool endInclusive)
	{
		RangeNode<int> val = new RangeNode<int>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateRangeNode(long start, long end, bool startInclusive, bool endInclusive)
	{
		RangeNode<long> val = new RangeNode<long>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateRangeNode(float start, float end, bool startInclusive, bool endInclusive)
	{
		RangeNode<float> val = new RangeNode<float>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateRangeNode(double start, double end, bool startInclusive, bool endInclusive)
	{
		RangeNode<double> val = new RangeNode<double>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateRangeNode(decimal start, decimal end, bool startInclusive, bool endInclusive)
	{
		RangeNode<decimal> val = new RangeNode<decimal>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateRangeNode(DateTime start, DateTime end, bool startInclusive, bool endInclusive)
	{
		RangeNode<DateTime> val = new RangeNode<DateTime>();
		val.Start = start;
		val.End = end;
		val.StartInclusive = startInclusive;
		val.EndInclusive = endInclusive;
		return (TreeNode)(object)val;
	}

	private bool ParseBool(string value, string name, int pos)
	{
		if (!bool.TryParse(value, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as a boolean for " + name);
		}
		return result;
	}

	private int ParseInteger(string value, string name, int pos)
	{
		if (!int.TryParse(value, NumberStyles.Integer, context.CultureInfo, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as an integer for " + name);
		}
		return result;
	}

	private TreeNode ParseIntegerOrRange(string value, string name, int pos)
	{
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			int value2 = ParseInteger(value, name, pos);
			NumericNode<int> val = new NumericNode<int>();
			val.Value = value2;
			return (TreeNode)(object)val;
		}
		string value3 = value.Substring(0, num).Trim();
		string value4 = value.Substring(num + "..".Length).Trim();
		int num2 = ParseInteger(value3, name, pos);
		int num3 = ParseInteger(value4, name, pos);
		if (num3 < num2)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		RangeNode<int> val2 = new RangeNode<int>();
		val2.Start = num2;
		val2.End = num3;
		val2.StartInclusive = true;
		val2.EndInclusive = true;
		return (TreeNode)(object)val2;
	}

	private long ParseLong(string value, string name, int pos)
	{
		if (!long.TryParse(value, NumberStyles.Integer, context.CultureInfo, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as a long for " + name);
		}
		return result;
	}

	private TreeNode ParseLongOrRange(string value, string name, int pos)
	{
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			long value2 = ParseLong(value, name, pos);
			NumericNode<long> val = new NumericNode<long>();
			val.Value = value2;
			return (TreeNode)(object)val;
		}
		string value3 = value.Substring(0, num).Trim();
		string value4 = value.Substring(num + "..".Length).Trim();
		long num2 = ParseLong(value3, name, pos);
		long num3 = ParseLong(value4, name, pos);
		if (num3 < num2)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		RangeNode<long> val2 = new RangeNode<long>();
		val2.Start = num2;
		val2.End = num3;
		val2.StartInclusive = true;
		val2.EndInclusive = true;
		return (TreeNode)(object)val2;
	}

	private float ParseFloat(string value, string name, int pos)
	{
		if (!float.TryParse(value, NumberStyles.Float, context.CultureInfo, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as a float for " + name);
		}
		return result;
	}

	private TreeNode ParseFloatOrRange(string value, string name, int pos)
	{
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			float value2 = ParseFloat(value, name, pos);
			NumericNode<float> val = new NumericNode<float>();
			val.Value = value2;
			return (TreeNode)(object)val;
		}
		string value3 = value.Substring(0, num).Trim();
		string value4 = value.Substring(num + "..".Length).Trim();
		float num2 = ParseFloat(value3, name, pos);
		float num3 = ParseFloat(value4, name, pos);
		if (num3 < num2)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		RangeNode<float> val2 = new RangeNode<float>();
		val2.Start = num2;
		val2.End = num3;
		val2.StartInclusive = true;
		val2.EndInclusive = true;
		return (TreeNode)(object)val2;
	}

	private double ParseDouble(string value, string name, int pos)
	{
		if (!double.TryParse(value, NumberStyles.Float, context.CultureInfo, out var result) && !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			throw new ParseException(pos, string.Concat("Unable to parse '", value, "' as a double for '", name, "' using cultures '", context.CultureInfo, "' and '", CultureInfo.InvariantCulture, "'."));
		}
		return result;
	}

	private TreeNode ParseDoubleOrRange(string value, string name, int pos)
	{
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			double value2 = ParseDouble(value, name, pos);
			NumericNode<double> val = new NumericNode<double>();
			val.Value = value2;
			return (TreeNode)(object)val;
		}
		string value3 = value.Substring(0, num).Trim();
		string value4 = value.Substring(num + "..".Length).Trim();
		double num2 = ParseDouble(value3, name, pos);
		double num3 = ParseDouble(value4, name, pos);
		if (num3 < num2)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		RangeNode<double> val2 = new RangeNode<double>();
		val2.Start = num2;
		val2.End = num3;
		val2.StartInclusive = true;
		val2.EndInclusive = true;
		return (TreeNode)(object)val2;
	}

	private decimal ParseDecimal(string value, string name, int pos)
	{
		if (!decimal.TryParse(value, NumberStyles.Float, context.CultureInfo, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as a decimal for " + name);
		}
		return result;
	}

	private TreeNode ParseDecimalOrRange(string value, string name, int pos)
	{
		int num = value.IndexOf("..", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			decimal value2 = ParseDecimal(value, name, pos);
			NumericNode<decimal> val = new NumericNode<decimal>();
			val.Value = value2;
			return (TreeNode)(object)val;
		}
		string value3 = value.Substring(0, num).Trim();
		string value4 = value.Substring(num + "..".Length).Trim();
		decimal num2 = ParseDecimal(value3, name, pos);
		decimal num3 = ParseDecimal(value4, name, pos);
		if (num3 < num2)
		{
			throw new ParseException(pos, "Illegal range: upper bound less than lower bound in expression '" + value + "'");
		}
		RangeNode<decimal> val2 = new RangeNode<decimal>();
		val2.Start = num2;
		val2.End = num3;
		val2.StartInclusive = true;
		val2.EndInclusive = true;
		return (TreeNode)(object)val2;
	}

	private static TreeNode CreateAnd(TreeNode first, TreeNode second)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		AndNode val = (AndNode)(object)((first is AndNode) ? first : null);
		if (val == null)
		{
			val = new AndNode();
			((GroupNode)val).AddNode(first);
		}
		((GroupNode)val).AddNode(second);
		return (TreeNode)(object)val;
	}

	private static TreeNode CreateOr(TreeNode first, TreeNode second)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		OrNode val = (OrNode)(object)((first is OrNode) ? first : null);
		if (val == null)
		{
			val = new OrNode();
			((GroupNode)val).AddNode(first);
		}
		((GroupNode)val).AddNode(second);
		return (TreeNode)(object)val;
	}

	private static bool IsLegalNearOperand(TreeNode node)
	{
		if (!(node is StringNode) && !(node is NearNode) && !(node is OrNode) && !(node is WordsNode))
		{
			return node is AndNode;
		}
		return true;
	}

	private static bool IsLegalOnearOperand(TreeNode node)
	{
		if (!(node is StringNode) && !(node is NearNode) && !(node is OrNode) && !(node is WordsNode))
		{
			return node is OnearNode;
		}
		return true;
	}

	private bool UseAndOperator(AstNode first, AstNode second)
	{
		bool flag = implicitAnd;
		if (!flag)
		{
			AstStringNode astStringNode = first as AstStringNode;
			AstStringNode astStringNode2 = second as AstStringNode;
			if ((astStringNode != null && astStringNode.Qualified == QualifiedMode.Plus) || (astStringNode2 != null && astStringNode2.Qualified == QualifiedMode.Plus))
			{
				flag = true;
			}
		}
		return flag;
	}

	private void GetCollapsedAndSortedOperands(List<AstNode> operands, StringOperatorMode mode, out List<AstStringNode> unqualifiedStringNodes, out List<AstStringNode> inclusiveStringNodes, out List<AstStringNode> exclusiveStringNodes, out List<AstPropertyNode> propertyNodes, out List<AstPropertyNode> excludedPropertyNodes, out List<AstNode> nonPropertyNodes)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		unqualifiedStringNodes = new List<AstStringNode>();
		inclusiveStringNodes = new List<AstStringNode>();
		exclusiveStringNodes = new List<AstStringNode>();
		propertyNodes = new List<AstPropertyNode>();
		excludedPropertyNodes = new List<AstPropertyNode>();
		nonPropertyNodes = new List<AstNode>();
		List<AstNode> operandsStringCollapsed = GetOperandsStringCollapsed(operands, mode);
		foreach (AstNode item in operandsStringCollapsed)
		{
			if (!(item is AstPropertyNode astPropertyNode))
			{
				if (implicitAnd)
				{
					nonPropertyNodes.Add(item);
					continue;
				}
				if (!(item is AstStringNode astStringNode))
				{
					nonPropertyNodes.Add(item);
					continue;
				}
				switch (astStringNode.Qualified)
				{
				case QualifiedMode.Plus:
					inclusiveStringNodes.Add(astStringNode);
					break;
				case QualifiedMode.Minus:
					exclusiveStringNodes.Add(astStringNode);
					break;
				default:
					unqualifiedStringNodes.Add(astStringNode);
					break;
				}
				continue;
			}
			if (astPropertyNode.Excluded)
			{
				excludedPropertyNodes.Add(astPropertyNode);
				continue;
			}
			int i;
			for (i = 0; i < propertyNodes.Count; i++)
			{
				AstPropertyNode astPropertyNode2 = propertyNodes[i];
				if (string.Compare(astPropertyNode.Name, astPropertyNode2.Name, StringComparison.OrdinalIgnoreCase) < 0)
				{
					break;
				}
			}
			propertyNodes.Insert(i, astPropertyNode);
		}
	}

	private List<AstNode> GetOperandsCheckForExistingProperties(AstImplicitNode node)
	{
		List<AstNode> list = new List<AstNode>();
		foreach (AstNode operand in node.Operands)
		{
			if (!(operand is AstPropertyNode astPropertyNode))
			{
				list.Add(operand);
				continue;
			}
			CheckPropertyNode(astPropertyNode);
			if (astPropertyNode.PropertyInfo == null && astPropertyNode.TreeForSpecialProperty == null)
			{
				list.Add(CreateStringNodeFromPropertyNode(astPropertyNode));
			}
			else
			{
				list.Add(astPropertyNode);
			}
		}
		return list;
	}

	private AstStringNode CreateStringNodeFromPropertyNode(AstPropertyNode propertyNode)
	{
		string text = propertyNode.Name + propertyNode.OperatorAsString + propertyNode.Value;
		QualifiedMode mode = QualifiedMode.None;
		if (propertyNode.TextValue.Length > 1)
		{
			switch (propertyNode.TextValue[0])
			{
			case '-':
				mode = QualifiedMode.Minus;
				break;
			case '+':
				mode = QualifiedMode.Plus;
				break;
			}
		}
		return new AstStringNode(propertyNode.Position, text, propertyNode.NameQuoted || propertyNode.ValueQuoted, mode);
	}

	private void CheckPropertyNode(AstPropertyNode propertyNode)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		string name = propertyNode.Name;
		if (context.PropertyLookup != null)
		{
			PropertyInformation propertyInformation = context.PropertyLookup.GetPropertyInformation(name) ?? new PropertyInformation(name, typeof(string));
			name = propertyInformation.Name;
			propertyNode.PropertyInfo = propertyInformation;
		}
		if (context.SpecialPropertyHandler != null)
		{
			TreeNode val = context.SpecialPropertyHandler.CheckForSpecialProperty(name, propertyNode.Value, propertyNode.OperatorType, propertyNode.Excluded);
			if (val != null)
			{
				FilterNode val2 = new FilterNode();
				((UnaryNode)val2).Node = val;
				propertyNode.TreeForSpecialProperty = (TreeNode)(object)val2;
			}
		}
		propertyNode.Checked = true;
	}

	private List<AstNode> GetOperandsStringCollapsed(List<AstNode> operands, StringOperatorMode mode)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		List<AstNode> list = new List<AstNode>();
		AstStringNode astStringNode = null;
		foreach (AstNode operand in operands)
		{
			AstStringNode candidateForCollapsing = GetCandidateForCollapsing(operand);
			if (candidateForCollapsing == null)
			{
				if (astStringNode != null)
				{
					list.Add(astStringNode);
					astStringNode = null;
				}
				list.Add(operand);
			}
			else if (astStringNode == null)
			{
				astStringNode = candidateForCollapsing;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(astStringNode.TextValue);
				stringBuilder.Append(' ').Append(candidateForCollapsing.TextValue);
				AstStringNode astStringNode2 = new AstStringNode(astStringNode.Position, stringBuilder.ToString(), quoted: false, QualifiedMode.None);
				astStringNode2.StringMode = mode;
				astStringNode = astStringNode2;
			}
		}
		if (astStringNode != null)
		{
			list.Add(astStringNode);
		}
		return list;
	}

	private static AstStringNode GetCandidateForCollapsing(AstNode node)
	{
		if (node is AstStringNode { Quoted: false, Wildcard: false, Qualified: QualifiedMode.None } astStringNode)
		{
			return astStringNode;
		}
		return null;
	}

	private TreeNode CreateTreeFromNonPropertyNodes(List<AstNode> operands)
	{
		if (operands.Count == 0)
		{
			return null;
		}
		AstNode astNode = operands[0];
		astNode.Accept(this);
		TreeNode val = Value;
		for (int i = 1; i < operands.Count; i++)
		{
			AstNode astNode2 = operands[i];
			bool flag = UseAndOperator(astNode, astNode2);
			astNode2.Accept(this);
			val = (flag ? CreateAnd(val, Value) : CreateOr(val, Value));
			astNode = astNode2;
		}
		return val;
	}

	private TreeNode CreateTreeFromStringNodesImplicitOr(List<AstStringNode> unqualified, List<AstStringNode> inclusions, List<AstStringNode> exclusions)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		TreeNode val = null;
		foreach (AstStringNode exclusion in exclusions)
		{
			exclusion.Accept(this);
			val = CreateAnd(val, Value);
		}
		TreeNode val2 = null;
		foreach (AstStringNode item in unqualified)
		{
			item.Accept(this);
			val2 = CreateOr(val2, Value);
		}
		if (inclusions.Count == 0)
		{
			return CreateAnd(val, val2);
		}
		if (unqualified.Count == 0)
		{
			foreach (AstStringNode inclusion in inclusions)
			{
				inclusion.Accept(this);
				val = CreateAnd(val, Value);
			}
			return val;
		}
		TreeNode val3 = null;
		foreach (AstStringNode inclusion2 in inclusions)
		{
			inclusion2.Accept(this);
			val3 = CreateAnd(val3, Value);
		}
		TreeNode node = ((val3 != null) ? val3.DeepCopy() : null);
		FilterNode val4 = new FilterNode();
		((UnaryNode)val4).Node = node;
		FilterNode first = val4;
		TreeNode second = CreateAnd(val3, val2);
		TreeNode second2 = CreateOr((TreeNode)(object)first, second);
		return CreateAnd(val, second2);
	}

	private TreeNode CreateTreeFromExcludedPropertyNodes(TreeNode inputTree, IEnumerable<AstPropertyNode> operands)
	{
		TreeNode val = inputTree;
		foreach (AstPropertyNode operand in operands)
		{
			operand.Accept(this);
			TreeNode value = Value;
			val = CreateAnd(val, value);
		}
		return val;
	}

	private TreeNode CreateTreeFromPropertyNodes(TreeNode inputTree, List<AstPropertyNode> operands)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		TreeNode val = inputTree;
		for (int i = 0; i < operands.Count; i++)
		{
			AstPropertyNode astPropertyNode = operands[i];
			astPropertyNode.Accept(this);
			TreeNode value = Value;
			if (i == operands.Count - 1)
			{
				val = CreateAnd(val, value);
				break;
			}
			string name = astPropertyNode.Name;
			if (!operands[i + 1].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				val = CreateAnd(val, value);
				continue;
			}
			OrNode val2 = new OrNode();
			((GroupNode)val2).AddNode(value);
			do
			{
				i++;
				astPropertyNode = operands[i];
				astPropertyNode.Accept(this);
				((GroupNode)val2).AddNode(Value);
			}
			while (i != operands.Count - 1 && operands[i + 1].Name.Equals(name));
			val = CreateAnd(val, (TreeNode)(object)val2);
		}
		return val;
	}

	private static void SetTreeLevel(AstNode node, int level)
	{
		if (level >= 100)
		{
			throw new ParseException(0, "Maximum tree depth exceeded: " + level);
		}
		node.Level = level;
	}
}
