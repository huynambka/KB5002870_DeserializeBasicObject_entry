using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class EntityRestorer : EntityOperation
{
	public delegate void RestoreMethodDelegate(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null);

	public RestoreMethodDelegate RestoreMethod { get; private set; }

	public EntityRestorer(ProjectDatabaseEntity entity, RestoreMethodDelegate restoreMethod)
		: base(entity)
	{
		RestoreMethod = restoreMethod;
	}
}
