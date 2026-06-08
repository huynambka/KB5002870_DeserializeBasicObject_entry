using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsBooleanConstantExpression : CsdlSemanticsExpression, IEdmBooleanConstantExpression, IEdmExpression, IEdmBooleanValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsBooleanConstantExpression, bool> valueCache = new Cache<CsdlSemanticsBooleanConstantExpression, bool>();

	private static readonly Func<CsdlSemanticsBooleanConstantExpression, bool> ComputeValueFunc = (CsdlSemanticsBooleanConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsBooleanConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsBooleanConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsBooleanConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsBooleanConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public bool Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.BooleanConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEdmTypeReference Type => null;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsBooleanConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private bool ComputeValue()
	{
		if (!EdmValueParser.TryParseBool(expression.Value, out var result))
		{
			return false;
		}
		return result.Value;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseBool(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidBoolean, Strings.ValueParser_InvalidBoolean(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
