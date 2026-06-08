using System;

namespace Microsoft.Office.Access.Server.Data;

public class AggregateExpression : IEquatable<AggregateExpression>
{
	private string m_expression;

	public string Expression
	{
		get
		{
			return m_expression;
		}
		set
		{
			m_expression = value;
		}
	}

	public AggregateExpression()
	{
	}

	public AggregateExpression(string expression)
	{
		m_expression = expression;
	}

	public override bool Equals(object other)
	{
		if (other is AggregateExpression otherExpression)
		{
			return Equals(otherExpression);
		}
		return false;
	}

	public bool Equals(AggregateExpression otherExpression)
	{
		if (otherExpression != null)
		{
			return Expression.Equals(otherExpression.Expression);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_expression.GetHashCode();
	}
}
