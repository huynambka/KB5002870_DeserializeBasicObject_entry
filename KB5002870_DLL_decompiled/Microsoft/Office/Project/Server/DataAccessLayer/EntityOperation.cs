namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class EntityOperation
{
	private uint _topoOrder;

	public uint TopologicalOrder => _topoOrder;

	public EntityOperation(ProjectDatabaseEntity entity)
	{
		_topoOrder = (uint)entity;
	}
}
