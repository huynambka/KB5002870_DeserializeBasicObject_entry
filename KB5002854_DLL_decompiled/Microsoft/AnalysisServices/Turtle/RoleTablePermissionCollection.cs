namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleTablePermissionCollection : NamedObjectCollection<Role, TablePermission>
{
	internal RoleTablePermissionCollection(Role parent)
		: base(parent)
	{
	}
}
