namespace Microsoft.OData.Edm.Vocabularies;

public class EdmBinaryConstant : EdmValue, IEdmBinaryConstantExpression, IEdmExpression, IEdmBinaryValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly byte[] value;

	public byte[] Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.BinaryConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Binary;

	public EdmBinaryConstant(byte[] value)
		: this(null, value)
	{
	}

	public EdmBinaryConstant(IEdmBinaryTypeReference type, byte[] value)
		: base(type)
	{
		EdmUtil.CheckArgumentNull(value, "value");
		this.value = value;
	}
}
