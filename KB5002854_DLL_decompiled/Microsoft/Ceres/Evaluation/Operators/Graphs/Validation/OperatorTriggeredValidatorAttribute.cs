using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[AttributeUsage(AttributeTargets.Class)]
public sealed class OperatorTriggeredValidatorAttribute : Attribute
{
	public IEnumerable<Type> OperatorTypes { get; private set; }

	public Type OperatorType => OperatorTypes.First();

	public OperatorTriggeredValidatorAttribute(Type operatorType)
	{
		OperatorTypes = new Type[1] { operatorType };
	}

	public OperatorTriggeredValidatorAttribute(params Type[] operatorTypes)
	{
		OperatorTypes = operatorTypes;
	}

	internal bool IsTriggered(OperatorGraph graph)
	{
		return OperatorTypes.All((Type t) => graph.Operators.Select((OperatorBase op) => op.GetType()).Contains(t));
	}
}
