namespace Microsoft.OData.Edm;

public class EdmEntityReferenceType : EdmType, IEdmEntityReferenceType, IEdmType, IEdmElement
{
	private readonly IEdmEntityType entityType;

	public override EdmTypeKind TypeKind => EdmTypeKind.EntityReference;

	public IEdmEntityType EntityType => entityType;

	public EdmEntityReferenceType(IEdmEntityType entityType)
	{
		EdmUtil.CheckArgumentNull(entityType, "entityType");
		this.entityType = entityType;
	}
}
