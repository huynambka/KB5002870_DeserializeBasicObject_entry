using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal sealed class ExpressionContext
{
	private readonly Dictionary<Guid, object> contexts = new Dictionary<Guid, object>();

	private IEvaluatorExpressionContext evaluatorExpressionContext;

	public IEvaluatorExpressionContext EvaluatorExpressionContext
	{
		get
		{
			return evaluatorExpressionContext;
		}
		internal set
		{
			evaluatorExpressionContext = value;
		}
	}

	internal ExpressionContext(IEvaluatorExpressionContext evaluatorExpressionContext)
	{
		this.evaluatorExpressionContext = evaluatorExpressionContext;
	}

	internal ExpressionContext()
		: this(null)
	{
	}

	public object GetFunctionContext(Guid index, Type type)
	{
		if (contexts.TryGetValue(index, out var value))
		{
			return value;
		}
		value = type.GetConstructor(new Type[0]).Invoke(new object[0]);
		contexts[index] = value;
		return value;
	}
}
