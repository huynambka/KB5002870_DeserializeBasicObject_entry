using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class EntityArchiver : EntityOperation
{
	public delegate void RetentionCleanupMethodDelegate(ISqlBatchRequest batch, Guid projUid, Action callback = null);

	public delegate void ArchiveMethodDelegate(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null);

	public RetentionCleanupMethodDelegate DeleteOldVersionsMethod { get; private set; }

	public ArchiveMethodDelegate ArchiveMethod { get; private set; }

	public EntityArchiver(ProjectDatabaseEntity entity, ArchiveMethodDelegate archiveMethod, RetentionCleanupMethodDelegate retentionCleanupMethod)
		: base(entity)
	{
		DeleteOldVersionsMethod = retentionCleanupMethod;
		ArchiveMethod = archiveMethod;
	}
}
