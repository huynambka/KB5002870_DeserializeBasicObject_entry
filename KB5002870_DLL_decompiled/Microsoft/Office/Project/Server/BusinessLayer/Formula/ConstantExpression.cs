using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ConstantExpression : Expression
{
	private readonly object constant;

	public override string Name
	{
		get
		{
			if (constant == null)
			{
				return "#ERROR";
			}
			if (constant is DateTime)
			{
				return ExpressionParser.PrintDateConstant(CultureInfo.InvariantCulture, (DateTime)constant);
			}
			if (!(constant is string))
			{
				return constant.ToString();
			}
			return "\"" + constant.ToString() + "\"";
		}
	}

	public object Value => constant;

	public string GIName
	{
		get
		{
			if (constant == null)
			{
				return "#ERROR";
			}
			if (constant is DateTime)
			{
				DateTime dateTime = (DateTime)constant;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}-{1}-{2}T{3:D2}:{4:D2}:{5:D2}", dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
				return stringBuilder.ToString();
			}
			if (!(constant is string))
			{
				return constant.ToString();
			}
			return "\"" + constant.ToString() + "\"";
		}
	}

	public ConstantExpression(object constant)
		: base(ExpressionType.ConstantExpression)
	{
		this.constant = constant;
	}

	public bool IsDate()
	{
		return constant is DateTime;
	}

	public DateTime GetDate()
	{
		return (DateTime)constant;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return constant;
	}
}
