using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEnumMemberExpression : CsdlSemanticsExpression, IEdmEnumMemberExpression, IEdmExpression, IEdmElement, IEdmCheckable
{
	private readonly CsdlEnumMemberExpression expression;

	private readonly IEdmEntityType bindingContext;

	private readonly Cache<CsdlSemanticsEnumMemberExpression, IEnumerable<IEdmEnumMember>> referencedCache = new Cache<CsdlSemanticsEnumMemberExpression, IEnumerable<IEdmEnumMember>>();

	private static readonly Func<CsdlSemanticsEnumMemberExpression, IEnumerable<IEdmEnumMember>> ComputeReferencedFunc = (CsdlSemanticsEnumMemberExpression me) => me.ComputeReferenced();

	private readonly Cache<CsdlSemanticsEnumMemberExpression, IEnumerable<EdmError>> errorsCache = new Cache<CsdlSemanticsEnumMemberExpression, IEnumerable<EdmError>>();

	private static readonly Func<CsdlSemanticsEnumMemberExpression, IEnumerable<EdmError>> ComputeErrorsFunc = (CsdlSemanticsEnumMemberExpression me) => me.ComputeErrors();

	public override CsdlElement Element => expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.EnumMember;

	public IEnumerable<IEdmEnumMember> EnumMembers => referencedCache.GetValue(this, ComputeReferencedFunc, null);

	public IEnumerable<EdmError> Errors => errorsCache.GetValue(this, ComputeErrorsFunc, null);

	public CsdlSemanticsEnumMemberExpression(CsdlEnumMemberExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		this.expression = expression;
		this.bindingContext = bindingContext;
	}

	private IEnumerable<IEdmEnumMember> ComputeReferenced()
	{
		if (!EdmEnumValueParser.TryParseEnumMember(expression.EnumMemberPath, base.Schema.Model, base.Location, out var result))
		{
			return null;
		}
		return result;
	}

	private IEnumerable<EdmError> ComputeErrors()
	{
		if (!EdmEnumValueParser.TryParseEnumMember(expression.EnumMemberPath, base.Schema.Model, base.Location, out var _))
		{
			return new EdmError[1]
			{
				new EdmError(base.Location, EdmErrorCode.InvalidEnumMemberPath, Strings.CsdlParser_InvalidEnumMemberPath(expression.EnumMemberPath))
			};
		}
		return Enumerable.Empty<EdmError>();
	}
}
