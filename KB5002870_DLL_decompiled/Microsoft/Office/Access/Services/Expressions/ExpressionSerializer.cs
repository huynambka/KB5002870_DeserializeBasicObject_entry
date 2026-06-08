using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Expressions;

internal class ExpressionSerializer
{
	public static string SerializeExpression(XElement expressionElement, string functionName, out string originalExpression)
	{
		string text = "";
		bool flag = functionName.EndsWith("_groupby", StringComparison.OrdinalIgnoreCase);
		Expression expression = ExpressionService.ReadAxl(expressionElement, flag ? ExpressionContexts.Sql : ExpressionContexts.JavaScript, null);
		originalExpression = expression.AccessExpression;
		if (flag)
		{
			return text + CreateFunction(functionName, string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { GetGroupByExpression(expressionElement) }));
		}
		text += CreateFunction(functionName, expression.GetScriptExpression());
		string text2 = "[";
		bool flag2 = true;
		foreach (string dependency in expression.Dependencies)
		{
			if (!flag2)
			{
				text2 += ", ";
			}
			text2 = text2 + "\"" + dependency + "\"";
			flag2 = false;
		}
		text2 += "]";
		return text + CreateFunction(functionName + "_inputs", text2);
	}

	public static string GetGroupByExpression(XElement expressionElement)
	{
		XElement xElement = expressionElement.Element(ExpressionAxlReader.AxlNames.FunctionCall);
		if (xElement != null)
		{
			xElement.SetAttributeValue(ExpressionAxlReader.AxlNames.Index, "0");
			return xElement.ToString(SaveOptions.DisableFormatting);
		}
		return "";
	}

	private static string CreateFunction(string functionName, string contents)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} = function(){{return {1};}};\n", new object[2] { functionName, contents });
	}
}
