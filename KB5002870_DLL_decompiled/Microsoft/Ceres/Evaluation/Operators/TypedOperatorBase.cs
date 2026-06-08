using System;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public abstract class TypedOperatorBase<TOperator> : OperatorBase where TOperator : OperatorBase
{
	private static readonly Action<OperatorBase, OperatorStatus> ValidateMethod = OperatorMethodGenerator.CreateValidateInputOutput(typeof(TOperator));

	private static readonly Func<NamedPlugIn, string> ToArgsStringMethod = OperatorMethodGenerator.CreateToParameterString(typeof(TOperator));

	private static readonly Func<OperatorBase, OperatorBase> DuplicateMethod = OperatorMethodGenerator.CreateMakeDuplicate<OperatorBase>(typeof(TOperator));

	protected TypedOperatorBase()
	{
		if (GetType() != typeof(TOperator))
		{
			throw new ArgumentException(string.Concat("Wrong generic type argument, expected ", GetType(), ", but got", typeof(TOperator)));
		}
	}

	protected sealed override string ToArgumentString()
	{
		return ToArgsStringMethod(this);
	}

	protected sealed override OperatorBase MakeDuplicate()
	{
		return DuplicateMethod(this);
	}

	protected sealed override void ValidateInputAndOutput(OperatorStatus status)
	{
		ValidateMethod(this, status);
	}
}
