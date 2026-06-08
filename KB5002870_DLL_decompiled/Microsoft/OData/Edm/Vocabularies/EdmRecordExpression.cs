using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmRecordExpression : EdmElement, IEdmRecordExpression, IEdmExpression, IEdmElement
{
	private readonly IEdmStructuredTypeReference declaredType;

	private readonly IEnumerable<IEdmPropertyConstructor> properties;

	public IEdmStructuredTypeReference DeclaredType => declaredType;

	public IEnumerable<IEdmPropertyConstructor> Properties => properties;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Record;

	public EdmRecordExpression(params IEdmPropertyConstructor[] properties)
		: this((IEnumerable<IEdmPropertyConstructor>)properties)
	{
	}

	public EdmRecordExpression(IEdmStructuredTypeReference declaredType, params IEdmPropertyConstructor[] properties)
		: this(declaredType, (IEnumerable<IEdmPropertyConstructor>)properties)
	{
	}

	public EdmRecordExpression(IEnumerable<IEdmPropertyConstructor> properties)
		: this(null, properties)
	{
	}

	public EdmRecordExpression(IEdmStructuredTypeReference declaredType, IEnumerable<IEdmPropertyConstructor> properties)
	{
		EdmUtil.CheckArgumentNull(properties, "properties");
		this.declaredType = declaredType;
		this.properties = properties;
	}
}
