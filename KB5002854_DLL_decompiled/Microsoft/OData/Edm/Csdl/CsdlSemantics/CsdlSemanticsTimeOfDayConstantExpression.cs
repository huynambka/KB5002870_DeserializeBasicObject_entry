using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsTimeOfDayConstantExpression : CsdlSemanticsExpression, IEdmTimeOfDayConstantExpression, IEdmExpression, IEdmTimeOfDayValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsTimeOfDayConstantExpression, TimeOfDay> valueCache = new Cache<CsdlSemanticsTimeOfDayConstantExpression, TimeOfDay>();

	private static readonly Func<CsdlSemanticsTimeOfDayConstantExpression, TimeOfDay> ComputeValueFunc = (CsdlSemanticsTimeOfDayConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsTimeOfDayConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsTimeOfDayConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsTimeOfDayConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsTimeOfDayConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public TimeOfDay Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public IEdmTypeReference Type => null;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.TimeOfDayConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsTimeOfDayConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private TimeOfDay ComputeValue()
	{
		if (!EdmValueParser.TryParseTimeOfDay(expression.Value, out var result))
		{
			return TimeOfDay.MinValue;
		}
		return result.Value;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseTimeOfDay(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidTimeOfDay, Strings.ValueParser_InvalidTimeOfDay(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
