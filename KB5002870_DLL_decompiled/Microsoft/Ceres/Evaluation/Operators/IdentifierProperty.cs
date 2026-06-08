using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class IdentifierProperty : ExpressionProperty
{
	[NonSerialized]
	private IEnumerable<string> namespacedIdentifier;

	public IEnumerable<string> NameSpacedIdentifier
	{
		get
		{
			if (namespacedIdentifier == null)
			{
				namespacedIdentifier = (IEnumerable<string>)base.Expression.Split('.').GetEnumerator();
			}
			return namespacedIdentifier;
		}
	}

	public IdentifierProperty(string identifier)
		: base(identifier)
	{
	}

	public override string ToString()
	{
		return base.Expression;
	}

	public bool Equals(IdentifierProperty value)
	{
		return Equals((ExpressionProperty)value);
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
		return Equals(obj as IdentifierProperty);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
