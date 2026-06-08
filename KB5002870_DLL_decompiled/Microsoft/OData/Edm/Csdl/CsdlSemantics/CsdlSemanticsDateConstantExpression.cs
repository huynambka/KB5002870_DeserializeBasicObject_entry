using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsDateConstantExpression : CsdlSemanticsExpression, IEdmDateConstantExpression, IEdmExpression, IEdmDateValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsDateConstantExpression, Date> valueCache = new Cache<CsdlSemanticsDateConstantExpression, Date>();

	private static readonly Func<CsdlSemanticsDateConstantExpression, Date> ComputeValueFunc = (CsdlSemanticsDateConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsDateConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsDateConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsDateConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsDateConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public Date Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public IEdmTypeReference Type => null;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.DateConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsDateConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private Date ComputeValue()
	{
		if (!EdmValueParser.TryParseDate(expression.Value, out var result))
		{
			return Date.MinValue;
		}
		return result.Value;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseDate(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidDate, Strings.ValueParser_InvalidDate(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
