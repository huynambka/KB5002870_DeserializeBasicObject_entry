using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsGuidConstantExpression : CsdlSemanticsExpression, IEdmGuidConstantExpression, IEdmExpression, IEdmGuidValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsGuidConstantExpression, Guid> valueCache = new Cache<CsdlSemanticsGuidConstantExpression, Guid>();

	private static readonly Func<CsdlSemanticsGuidConstantExpression, Guid> ComputeValueFunc = (CsdlSemanticsGuidConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsGuidConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsGuidConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsGuidConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsGuidConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public Guid Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public IEdmTypeReference Type => null;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.GuidConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsGuidConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private Guid ComputeValue()
	{
		if (!EdmValueParser.TryParseGuid(expression.Value, out var result))
		{
			return Guid.Empty;
		}
		return result.Value;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseGuid(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidGuid, Strings.ValueParser_InvalidGuid(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
