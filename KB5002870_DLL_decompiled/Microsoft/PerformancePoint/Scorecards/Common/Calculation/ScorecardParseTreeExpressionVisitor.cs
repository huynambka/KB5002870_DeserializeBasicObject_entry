using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.Text;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

public class ScorecardParseTreeExpressionVisitor : ParseTreeNodeVisitor
{
	private class RTFFormat
	{
		public Color Color { get; set; }

		public bool Underline { get; set; }

		public bool Bold { get; set; }

		public RTFFormat(Color color, bool underline, bool bold)
		{
			Color = color;
			Underline = underline;
			Bold = bold;
		}
	}

	private RTFFormat functionFormat;

	private RTFFormat operatorFormat;

	private RTFFormat knownVariableFormat;

	private RTFFormat unknownVariableFormat;

	private RTFFormat defaultFormat;

	private CultureInfo parseTreeCulture;

	private CultureInfo outputCulture;

	private Color functionColor = Color.Goldenrod;

	private Color knownVariableColor = Color.DarkBlue;

	private Color unknownVariableColor = Color.Crimson;

	private Color numberColor = Color.Green;

	private Color defaultColor = Color.Black;

	private int currentEndPos = -1;

	private List<FormulaFormat> resultsCollection = new List<FormulaFormat>();

	private string expression;

	private IVariableResolver variableResolver;

	public CultureInfo OutputCulture
	{
		get
		{
			return outputCulture;
		}
		set
		{
			outputCulture = value;
		}
	}

	public CultureInfo ParseTreeCulture
	{
		get
		{
			return parseTreeCulture;
		}
		set
		{
			parseTreeCulture = value;
		}
	}

	public virtual string Results
	{
		get
		{
			SetExtraCharacters(currentEndPos, expression.Length);
			currentEndPos = expression.Length - 1;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (FormulaFormat item in resultsCollection)
			{
				stringBuilder.Append(item.Text);
			}
			return stringBuilder.ToString();
		}
	}

	public virtual List<FormulaFormat> FormulaResults
	{
		get
		{
			SetExtraCharacters(currentEndPos, expression.Length);
			currentEndPos = expression.Length - 1;
			return resultsCollection;
		}
	}

	public ScorecardParseTreeExpressionVisitor(string expression, IVariableResolver variableResolver)
	{
		this.expression = expression;
		this.variableResolver = variableResolver;
		functionFormat = new RTFFormat(Color.Green, underline: false, bold: true);
		operatorFormat = new RTFFormat(Color.Green, underline: false, bold: false);
		knownVariableFormat = new RTFFormat(Color.Blue, underline: true, bold: false);
		unknownVariableFormat = new RTFFormat(Color.Red, underline: true, bold: false);
		defaultFormat = new RTFFormat(Color.Black, underline: false, bold: false);
	}

	private void SetExtraCharacters(int endPosition, int startPosition)
	{
		string text = expression.Substring(endPosition + 1, startPosition - (endPosition + 1));
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Contains(ParseTreeCulture.TextInfo.ListSeparator))
			{
				text = text.Replace(ParseTreeCulture.TextInfo.ListSeparator, OutputCulture.TextInfo.ListSeparator);
			}
			SetResult(defaultFormat, text);
		}
	}

	private void SetResult(ParseTreeNode node)
	{
		node.Accept((ParseTreeNodeVisitor)(object)this);
	}

	private void SetResult(Token token, RTFFormat format)
	{
		SetResult(token.StartPosition, token.EndPosition, token.Value, format);
	}

	private void SetResult(int startPosition, int endPosition, string value, RTFFormat format)
	{
		SetExtraCharacters(currentEndPos, startPosition);
		currentEndPos = endPosition;
		SetResult(format, value);
	}

	private void SetResult(RTFFormat format, string value)
	{
		resultsCollection.Add(new FormulaFormat(value, format.Color, format.Underline, format.Bold));
	}

	private void SetBinaryMathNode(BinaryNode node)
	{
		SetResult(node.FirstOperand);
		SetResult(((ParseTreeNode)node).SourceToken, operatorFormat);
		SetResult(node.SecondOperand);
	}

	private void SetUnaryNode(UnaryNode node)
	{
		SetResult(((ParseTreeNode)node).SourceToken, operatorFormat);
		SetResult(node.Operand);
	}

	private void SetComplexExpressionNode(ComplexExpressionNode node)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		int num = 0;
		StringEnumerator enumerator = node.SourceExpression.Terms.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (current == "<expression>")
				{
					SetResult(node.SubExpressions[num++]);
					continue;
				}
				if (string.Compare(current, ((ParseTreeNode)node).SourceToken.Value, StringComparison.OrdinalIgnoreCase) == 0)
				{
					SetResult(((ParseTreeNode)node).SourceToken, functionFormat);
					continue;
				}
				int num2 = expression.IndexOf(current, currentEndPos + 1, StringComparison.OrdinalIgnoreCase);
				Token token = new Token(expression.Substring(num2, current.Length), num2);
				SetResult(token, functionFormat);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public override void Visit(AddNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(SubtractNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(MultiplyNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(DivideNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(FunctionNode node)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (node == null)
		{
			return;
		}
		string value = Helper.GetString(node.SourceFunction.Name, OutputCulture);
		SetResult(((ParseTreeNode)node).SourceToken.StartPosition, ((ParseTreeNode)node).SourceToken.EndPosition, value, functionFormat);
		foreach (ParseTreeNode item in (CollectionBase)(object)node.Parameters)
		{
			ParseTreeNode val = item;
			val.Accept((ParseTreeNodeVisitor)(object)this);
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(NegateNode node)
	{
		SetUnaryNode((UnaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(AffirmNode node)
	{
		SetUnaryNode((UnaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(VariableNode node)
	{
		if (IsKnownVariable(node))
		{
			SetResult(((ParseTreeNode)node).SourceToken, knownVariableFormat);
		}
		else
		{
			SetResult(((ParseTreeNode)node).SourceToken, unknownVariableFormat);
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(NumberNode node)
	{
		if (node == null)
		{
			return;
		}
		double result;
		if (string.Compare(node.Value, Helper.GetString("CalculationNull", ParseTreeCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			SetResult(((ParseTreeNode)node).SourceToken.StartPosition, ((ParseTreeNode)node).SourceToken.EndPosition, Helper.GetString("CalculationNull", OutputCulture), defaultFormat);
		}
		else if (double.TryParse(node.Value, NumberStyles.Any, ParseTreeCulture, out result))
		{
			string value = node.Value;
			if (OutputCulture != ParseTreeCulture)
			{
				value = result.ToString(OutputCulture);
			}
			SetResult(((ParseTreeNode)node).SourceToken.StartPosition, ((ParseTreeNode)node).SourceToken.EndPosition, value, defaultFormat);
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(IfThenExpressionNode node)
	{
		SetComplexExpressionNode((ComplexExpressionNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(ComparisonNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(AndNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(OrNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(EqualNode node)
	{
		SetBinaryMathNode((BinaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(NotNode node)
	{
		SetUnaryNode((UnaryNode)(object)node);
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Initialize(IParserEnvironment parserEnvironment)
	{
		((ParseTreeNodeVisitor)this).Initialize(parserEnvironment);
	}

	private bool IsKnownVariable(VariableNode node)
	{
		if (variableResolver == null)
		{
			return false;
		}
		try
		{
			object obj = variableResolver.Resolve(((ParseTreeNode)node).SourceToken.Value);
			if (obj == null)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}
}
