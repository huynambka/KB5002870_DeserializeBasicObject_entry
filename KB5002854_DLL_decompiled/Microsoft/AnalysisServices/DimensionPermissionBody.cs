namespace Microsoft.AnalysisServices;

internal class DimensionPermissionBody : PermissionBody
{
	public AttributePermissionCollection attributePermissions;

	public string allowedRowsExpression;

	public DimensionPermissionBody(DimensionPermission parent)
		: base(parent)
	{
		attributePermissions = new AttributePermissionCollection(parent);
		read = ReadAccess.Allowed;
	}
}
