using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class PropertyBasedExpressionCalculator<TExpressionResultType> : ExpressionBaseCompatibleRec<TExpressionResultType>
{
	protected class ExpressionRecord
	{
		internal Guid id;

		internal Func<IFieldTuple, TExpressionResultType> function;

		internal bool IsUnsafeInSpo;

		internal ExpressionRecord(Guid id, Func<IFieldTuple, TExpressionResultType> function, bool isUnsafeInSpo)
		{
			this.id = id;
			this.function = function;
			IsUnsafeInSpo = isUnsafeInSpo;
		}
	}

	protected List<Tuple<ExpressionRecord, bool>> _Expressions;

	protected PropertyBasedExpressionCalculator()
	{
	}

	protected PropertyBasedExpressionCalculator(PropertyBasedExpressionCalculator<TExpressionResultType> master)
		: base((ExpressionBaseCompatibleRec<TExpressionResultType>)master)
	{
		_Expressions = master._Expressions;
	}

	protected override IExpression<TExpressionResultType> CreateWorkerImpl()
	{
		return (IExpression<TExpressionResultType>)(object)new PropertyBasedExpressionCalculator<TExpressionResultType>(this);
	}

	protected override TExpressionResultType Execute()
	{
		throw new NotImplementedException();
	}
}
