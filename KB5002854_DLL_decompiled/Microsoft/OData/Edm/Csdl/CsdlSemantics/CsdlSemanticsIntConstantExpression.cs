using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsIntConstantExpression : CsdlSemanticsExpression, IEdmIntegerConstantExpression, IEdmExpression, IEdmIntegerValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsIntConstantExpression, long> valueCache = new Cache<CsdlSemanticsIntConstantExpression, long>();

	private static readonly Func<CsdlSemanticsIntConstantExpression, long> ComputeValueFunc = (CsdlSemanticsIntConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsIntConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsIntConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsIntConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsIntConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public long Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.IntegerConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEdmTypeReference Type => null;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsIntConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private long ComputeValue()
	{
		if (!EdmValueParser.TryParseLong(expression.Value, out var result))
		{
			return 0L;
		}
		return result.Value;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseLong(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidInteger, Strings.ValueParser_InvalidInteger(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
