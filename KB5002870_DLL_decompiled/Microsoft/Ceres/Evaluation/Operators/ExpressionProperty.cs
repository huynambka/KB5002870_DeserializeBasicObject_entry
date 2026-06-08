using System;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class ExpressionProperty
{
	public string Expression { get; private set; }

	public ExpressionProperty(string expression)
	{
		Expression = expression;
	}

	public override string ToString()
	{
		return "\"" + Expression + "\"";
	}

	public bool Equals(ExpressionProperty value)
	{
		if (object.ReferenceEquals(null, value))
		{
			return false;
		}
		if (object.ReferenceEquals(this, value))
		{
			return true;
		}
		return object.Equals(value.Expression, Expression);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(ExpressionProperty))
		{
			return false;
		}
		return Equals((ExpressionProperty)obj);
	}

	public override int GetHashCode()
	{
		if (Expression == null)
		{
			return 0;
		}
		return Expression.GetHashCode();
	}
}
