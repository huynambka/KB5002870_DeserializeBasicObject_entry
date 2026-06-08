using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal sealed class ProjectProcessMessageMultiplexer : ProcessMessageMultiplexer
{
	private static readonly Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage> _projectMessagesMap = ProcessMessageMultiplexer.CreateMessagesMapForQueue(ProcessMessageMultiplexer._allMessageTypes.Values);

	private ProjectProcessMessageMultiplexer(IPlatformContext context)
		: base(context, _projectMessagesMap)
	{
	}

	public static ProjectProcessMessageMultiplexer GetProjectProcessMessageMultiplexer(MessageProcessorContext mpContext, out IPlatformContext platformContext)
	{
		bool needsReportingSchemaAccess = ProcessMessageMultiplexer._allMessageTypes[mpContext.MessageGroup.MessageType].MessageAttributes.NeedsReportingSchemaAccess;
		platformContext = ContextFactory.CreatePlatformContextForQueueMessages(mpContext.MessageGroup.ContextInfo, needsReportingSchemaAccess);
		platformContext.SqlCommandTimeout = mpContext.Settings.SqlCommandTimeout;
		platformContext.Error.ErrorRouter = new QErrorRouter(mpContext);
		return new ProjectProcessMessageMultiplexer(platformContext);
	}
}
