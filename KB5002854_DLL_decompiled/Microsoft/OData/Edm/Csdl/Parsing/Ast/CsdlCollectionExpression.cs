using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlCollectionExpression : CsdlExpressionBase
{
	private readonly CsdlTypeReference type;

	private readonly List<CsdlExpressionBase> elementValues;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Collection;

	public CsdlTypeReference Type => type;

	public IEnumerable<CsdlExpressionBase> ElementValues => elementValues;

	public CsdlCollectionExpression(CsdlTypeReference type, IEnumerable<CsdlExpressionBase> elementValues, CsdlLocation location)
		: base(location)
	{
		this.type = type;
		this.elementValues = new List<CsdlExpressionBase>(elementValues);
	}
}
