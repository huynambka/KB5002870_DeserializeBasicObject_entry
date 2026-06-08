namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ModifiedDeptEntities
{
	private DeptEntities _addedDeptEntities;

	private DeptEntities _deletedDeptEntities;

	public DeptEntities AddedDeptEntities => _addedDeptEntities;

	public DeptEntities DeletedDeptEntities => _deletedDeptEntities;

	public ModifiedDeptEntities(DeptEntities addedDeptEntities, DeptEntities deletedDeptEntities)
	{
		_addedDeptEntities = addedDeptEntities;
		_deletedDeptEntities = deletedDeptEntities;
	}
}
