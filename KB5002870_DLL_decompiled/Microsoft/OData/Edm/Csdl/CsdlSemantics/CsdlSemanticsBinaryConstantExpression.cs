using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsBinaryConstantExpression : CsdlSemanticsExpression, IEdmBinaryConstantExpression, IEdmExpression, IEdmBinaryValue, IEdmPrimitiveValue, IEdmValue, IEdmElement, IEdmCheckable
{
	private readonly CsdlConstantExpression expression;

	private readonly Cache<CsdlSemanticsBinaryConstantExpression, byte[]> valueCache = new Cache<CsdlSemanticsBinaryConstantExpression, byte[]>();

	private static readonly Func<CsdlSemanticsBinaryConstantExpression, byte[]> ComputeValueFunc = (CsdlSemanticsBinaryConstantExpression me) => me.ComputeValue();

	private readonly Cache<CsdlSemanticsBinaryConstantExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsBinaryConstantExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsBinaryConstantExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsBinaryConstantExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public byte[] Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.BinaryConstant;

	public EdmValueKind ValueKind => expression.ValueKind;

	public IEdmTypeReference Type => null;

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsBinaryConstantExpression(CsdlConstantExpression expression, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
	}

	private byte[] ComputeValue()
	{
		if (!EdmValueParser.TryParseBinary(expression.Value, out var result))
		{
			return new byte[0];
		}
		return result;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmValueParser.TryParseBinary(expression.Value, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidBinary, Strings.ValueParser_InvalidBinary(expression.Value))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
