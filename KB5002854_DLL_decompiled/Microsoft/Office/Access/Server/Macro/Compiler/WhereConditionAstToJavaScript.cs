using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class WhereConditionAstToJavaScript : AbstractSyntaxTreeToExpression
{
	private bool m_hasFormReferences;

	private bool m_forUIMacros;

	internal bool HasFormReferences => m_hasFormReferences;

	internal WhereConditionAstToJavaScript(bool uiMacro)
	{
		m_forUIMacros = uiMacro;
	}

	protected override void PreBuildExpression(StringBuilder expressionSB)
	{
		expressionSB.Append("'=");
	}

	protected override void PostBuildExpression(StringBuilder expressionSB)
	{
		expressionSB.Append("'");
	}

	protected override void GetExpression(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		switch (node.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Value:
			if (node.Value is string)
			{
				expressionSB.Append("\\\"");
				expressionSB.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(node.Value.ToString()));
				expressionSB.Append("\\\"");
			}
			else
			{
				expressionSB.Append(node.Value.ToString());
			}
			break;
		case AbstractSyntaxTreeNode.AstOperation.Property:
		{
			string text = node.Value as string;
			if (text.StartsWith("Forms!", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ReturnVars!", StringComparison.OrdinalIgnoreCase) || text.StartsWith("LocalVars!", StringComparison.OrdinalIgnoreCase) || text.StartsWith("TempVars!", StringComparison.OrdinalIgnoreCase))
			{
				expressionSB.Append("' + Access.Actions.GetFormItemValue('");
				expressionSB.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
				expressionSB.AppendFormat(CultureInfo.InvariantCulture, "',{0}) + '", new object[1] { m_forUIMacros ? "true" : "false" });
				m_hasFormReferences = true;
			}
			else
			{
				base.GetExpression(node, expressionSB);
			}
			break;
		}
		default:
			base.GetExpression(node, expressionSB);
			break;
		}
	}
}
