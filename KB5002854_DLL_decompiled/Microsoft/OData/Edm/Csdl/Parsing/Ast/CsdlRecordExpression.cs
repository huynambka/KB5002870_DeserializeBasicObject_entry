using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlRecordExpression : CsdlExpressionBase
{
	private readonly CsdlTypeReference type;

	private readonly List<CsdlPropertyValue> propertyValues;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Record;

	public CsdlTypeReference Type => type;

	public IEnumerable<CsdlPropertyValue> PropertyValues => propertyValues;

	public CsdlRecordExpression(CsdlTypeReference type, IEnumerable<CsdlPropertyValue> propertyValues, CsdlLocation location)
		: base(location)
	{
		this.type = type;
		this.propertyValues = new List<CsdlPropertyValue>(propertyValues);
	}
}
