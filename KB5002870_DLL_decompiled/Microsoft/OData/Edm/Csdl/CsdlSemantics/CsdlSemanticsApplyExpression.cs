using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsApplyExpression : CsdlSemanticsExpression, IEdmApplyExpression, IEdmExpression, IEdmElement, IEdmCheckable
{
	private readonly CsdlApplyExpression expression;

	private readonly CsdlSemanticsSchema schema;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsApplyExpression, IEdmFunction> appliedFunctionCache = new Cache<CsdlSemanticsApplyExpression, IEdmFunction>();

	private static readonly Func<CsdlSemanticsApplyExpression, IEdmFunction> ComputeAppliedFunctionFunc = (CsdlSemanticsApplyExpression me) => me.ComputeAppliedFunction();

	private readonly Cache<CsdlSemanticsApplyExpression, IEnumerable<IEdmExpression>> argumentsCache = new Cache<CsdlSemanticsApplyExpression, IEnumerable<IEdmExpression>>();

	private static readonly Func<CsdlSemanticsApplyExpression, IEnumerable<IEdmExpression>> ComputeArgumentsFunc = (CsdlSemanticsApplyExpression me) => me.ComputeArguments();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.FunctionApplication;

	public IEdmFunction AppliedFunction => appliedFunctionCache.GetValue(this, ComputeAppliedFunctionFunc, null);

	public IEnumerable<IEdmExpression> Arguments => argumentsCache.GetValue(this, ComputeArgumentsFunc, null);

	public IEnumerable<EdmError> Errors
	{
		get
		{
			if (AppliedFunction is IUnresolvedElement)
			{
				return AppliedFunction.Errors();
			}
			return Enumerable.Empty<EdmError>();
		}
	}

	public CsdlSemanticsApplyExpression(CsdlApplyExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
		this.schema = schema;
	}

	private IEdmFunction ComputeAppliedFunction()
	{
		if (expression.Function == null)
		{
			return null;
		}
		IEnumerable<IEdmFunction> source = schema.FindOperations(expression.Function).OfType<IEdmFunction>();
		if (source.Count() == 0)
		{
			return new UnresolvedFunction(expression.Function, Strings.Bad_UnresolvedOperation(expression.Function), base.Location);
		}
		source = source.Where(IsMatchingFunction);
		int num = source.Count();
		if (num > 1)
		{
			source = source.Where(IsExactMatch);
			num = source.Count();
			if (num != 1)
			{
				return new UnresolvedFunction(expression.Function, Strings.Bad_AmbiguousOperation(expression.Function), base.Location);
			}
			return source.Single();
		}
		if (num == 0)
		{
			return new UnresolvedFunction(expression.Function, Strings.Bad_OperationParametersDontMatch(expression.Function), base.Location);
		}
		return source.Single();
	}

	private IEnumerable<IEdmExpression> ComputeArguments()
	{
		bool flag = expression.Function == null;
		List<IEdmExpression> list = new List<IEdmExpression>();
		foreach (CsdlExpressionBase argument in expression.Arguments)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				list.Add(CsdlSemanticsModel.WrapExpression(argument, bindingContext, schema));
			}
		}
		return list;
	}

	private bool IsMatchingFunction(IEdmOperation operation)
	{
		if (operation.Parameters.Count() != Arguments.Count())
		{
			return false;
		}
		IEnumerator<IEdmExpression> enumerator = Arguments.GetEnumerator();
		foreach (IEdmOperationParameter parameter in operation.Parameters)
		{
			enumerator.MoveNext();
			if (!enumerator.Current.TryCast(parameter.Type, bindingContext, matchExactly: false, out var _))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsExactMatch(IEdmOperation operation)
	{
		IEnumerator<IEdmExpression> enumerator = Arguments.GetEnumerator();
		foreach (IEdmOperationParameter parameter in operation.Parameters)
		{
			enumerator.MoveNext();
			if (!enumerator.Current.TryCast(parameter.Type, bindingContext, matchExactly: true, out var _))
			{
				return false;
			}
		}
		return true;
	}
}
