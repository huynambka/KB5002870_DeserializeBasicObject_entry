using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class EntityCleaner : EntityOperation
{
	public delegate void DeleteMethodDelegate(ISqlBatchRequest batch, Guid projUid, Action callback = null);

	public DeleteMethodDelegate DeleteShadowMethod { get; private set; }

	public DeleteMethodDelegate DeleteMethod { get; private set; }

	public EntityCleaner(ProjectDatabaseEntity entity, DeleteMethodDelegate deleteFromShadowMethod, DeleteMethodDelegate deleteMethod)
		: base(entity)
	{
		DeleteShadowMethod = deleteFromShadowMethod;
		DeleteMethod = deleteMethod;
	}
}
