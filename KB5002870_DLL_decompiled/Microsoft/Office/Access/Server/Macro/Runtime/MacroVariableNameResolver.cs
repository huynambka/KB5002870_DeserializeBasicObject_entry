using System.Text;
using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal class MacroVariableNameResolver : AbstractSyntaxTreeToExpression
{
	private ExpressionContext m_expressionContext;

	private string m_alias;

	public MacroVariableNameResolver(ExpressionContext expressionContext, string alias)
	{
		m_expressionContext = expressionContext;
		m_alias = alias;
	}

	protected override void GetExpression(AbstractSyntaxTreeNode node, StringBuilder expressionStringBuilder)
	{
		string text = node.Value as string;
		switch (node.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Variable:
		{
			object result2 = null;
			if (m_expressionContext.TryGetParamOrVariableValue(text, out result2))
			{
				AppendValue(result2, expressionStringBuilder);
			}
			else
			{
				base.GetExpression(node, expressionStringBuilder);
			}
			break;
		}
		case AbstractSyntaxTreeNode.AstOperation.Property:
		{
			if (m_expressionContext.TryGetPropertyValue(text, out var result))
			{
				AppendValue(result, expressionStringBuilder);
			}
			else if (!string.IsNullOrEmpty(m_alias))
			{
				string[] array = ExpressionContext.SplitVariableName(text, ExpressionContext.DotSeparator);
				string strB = StringUtilities.Unbracket(m_alias.Trim());
				if (array.Length == 2 && string.Compare(array[0], strB, ignoreCase: true, m_expressionContext.Web.Locale) == 0)
				{
					expressionStringBuilder.Append(StringUtilities.Bracket(array[1]));
				}
				else
				{
					base.GetExpression(node, expressionStringBuilder);
				}
			}
			else
			{
				base.GetExpression(node, expressionStringBuilder);
			}
			break;
		}
		default:
			base.GetExpression(node, expressionStringBuilder);
			break;
		}
	}

	private void AppendValue(object value, StringBuilder expressionStringBuilder)
	{
		string value2 = ExpressionContext.ValueToStringForExpression(value, m_expressionContext.ExpressionLocale);
		expressionStringBuilder.Append(value2);
	}
}
