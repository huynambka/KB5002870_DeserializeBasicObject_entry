using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class Expression<TResultType> : ExpressionBaseCompatibleRec<TResultType>
{
	private Func<IFieldTuple, TResultType> _func;

	private string _expression;

	public Expression()
	{
		_func = null;
	}

	protected Expression(Expression<TResultType> master)
		: base((ExpressionBaseCompatibleRec<TResultType>)master)
	{
		_func = master._func;
		_expression = master._expression;
	}

	internal void Compile(string expression, IRecordTypeDescriptor compatibleDescriptor)
	{
		_func = ExpressionCompiler<TResultType>.Compile(expression, compatibleDescriptor);
		_expression = expression;
		base.CompatibleRecDescr = compatibleDescriptor;
	}

	internal void Compile(string expression, ExpressionCompiler<TResultType>.GetFieldType gettype)
	{
		IRecordTypeDescriptor compatibleDescriptor = ExpressionCompiler<TResultType>.BuildDescriptor(expression, gettype);
		Compile(expression, compatibleDescriptor);
	}

	protected override IExpression<TResultType> CreateWorkerImpl()
	{
		return new Expression<TResultType>(this);
	}

	protected override TResultType Execute()
	{
		try
		{
			return _func((IFieldTuple)(object)base.CompatibleRec);
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			ULS.SendTraceTag(922530u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Expression: There was an error executing the expression. Expression: {0}. Exception: {1}", _expression, message);
			throw new SearchObjectExpressionException(LocStringId.SearchObjectExpressionExecuteException);
		}
	}
}
