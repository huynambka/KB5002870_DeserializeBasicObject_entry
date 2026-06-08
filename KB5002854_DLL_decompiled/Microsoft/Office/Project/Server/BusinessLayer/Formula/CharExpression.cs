using System;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CharExpression : UnaryExpression
{
	private static Encoding encoding;

	public override string Name => "Chr";

	private static Encoding EnsureEncoding()
	{
		if (encoding == null)
		{
			encoding = Encoding.GetEncoding(1252);
		}
		return encoding;
	}

	public CharExpression(Expression textExpression)
		: base(textExpression, ExpressionType.CharExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			object obj = FormulaConvert.ToByte(context.TextConverter, value);
			if (obj != null)
			{
				char[] chars = EnsureEncoding().GetChars(new byte[1] { (byte)obj });
				if (chars != null && chars.Length == 1)
				{
					return new string(chars);
				}
			}
		}
		return null;
	}
}
