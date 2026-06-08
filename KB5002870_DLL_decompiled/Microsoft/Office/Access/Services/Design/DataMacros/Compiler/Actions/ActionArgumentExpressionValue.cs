using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;

internal class ActionArgumentExpressionValue : ActionArgumentValue
{
	public XElement Value { get; private set; }

	public ActionArgumentExpressionValue(XElement value)
	{
		Value = value;
	}

	public override SqlString GetSqlString(AxlToTSqlContext context)
	{
		return context.ProcessExpression(Value).GetSqlExpression();
	}

	public override SqlString GetSqlStringForTraceTable()
	{
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(Value, ExpressionAxlReader.AxlNames.Original.LocalName);
		if (singleChildByName != null)
		{
			return SqlString.Value(singleChildByName.Value);
		}
		return null;
	}
}
