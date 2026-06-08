using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class EntityPublisher : EntityOperation
{
	public delegate void PublishMethodDelegate(ISqlBatchRequest batch, Guid projUid, int lastRevisionCounter, Action callback = null);

	public PublishMethodDelegate PublishShadowMethod { get; private set; }

	public PublishMethodDelegate PublishInsertMethod { get; private set; }

	public PublishMethodDelegate PublishUpdateMethod { get; private set; }

	public PublishMethodDelegate PublishDeleteMethod { get; private set; }

	public bool ParticipatesInSummaryPublish { get; private set; }

	public EntityPublisher(ProjectDatabaseEntity entity, PublishMethodDelegate publishShadowMethod, PublishMethodDelegate publishInsertMethod, PublishMethodDelegate publishUpdateMethod, PublishMethodDelegate publishDeleteMethod, bool participatesInSummaryPublish = false)
		: base(entity)
	{
		PublishShadowMethod = publishShadowMethod;
		PublishInsertMethod = publishInsertMethod;
		PublishUpdateMethod = publishUpdateMethod;
		PublishDeleteMethod = publishDeleteMethod;
		ParticipatesInSummaryPublish = participatesInSummaryPublish;
	}
}
