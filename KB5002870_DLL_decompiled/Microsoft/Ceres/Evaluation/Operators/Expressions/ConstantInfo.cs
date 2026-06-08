using System;
using System.Linq.Expressions;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal class ConstantInfo
{
	public Expression Value { get; private set; }

	public Type DefiningType { get; private set; }

	public Type ValueType { get; private set; }

	public string Name { get; private set; }

	internal ConstantInfo(string name, object value, Type definingType, Type valueType)
	{
		DefiningType = definingType;
		ValueType = valueType;
		Value = Expression.Constant(value, valueType);
		Name = name;
	}
}
