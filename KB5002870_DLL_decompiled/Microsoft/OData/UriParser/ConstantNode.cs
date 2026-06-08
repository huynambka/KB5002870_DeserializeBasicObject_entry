using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

public sealed class ConstantNode : SingleValueNode
{
	private readonly object constantValue;

	private readonly IEdmTypeReference typeReference;

	public object Value => constantValue;

	public string LiteralText { get; private set; }

	public override IEdmTypeReference TypeReference => typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.Constant;

	public ConstantNode(object constantValue, string literalText)
		: this(constantValue)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(literalText, "literalText");
		LiteralText = literalText;
	}

	public ConstantNode(object constantValue, string literalText, IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(literalText, "literalText");
		this.constantValue = constantValue;
		LiteralText = literalText;
		this.typeReference = typeReference;
	}

	public ConstantNode(object constantValue)
	{
		this.constantValue = constantValue;
		typeReference = (IEdmTypeReference)(object)((constantValue == null) ? null : EdmLibraryExtensions.GetPrimitiveTypeReference(constantValue.GetType()));
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
