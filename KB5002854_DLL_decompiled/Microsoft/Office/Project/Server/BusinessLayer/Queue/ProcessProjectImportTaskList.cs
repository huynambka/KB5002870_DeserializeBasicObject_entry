using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectImportTaskList, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectImportTaskList : ProcessMessageBase
{
	private readonly IPlatformContext _context;

	public ProcessProjectImportTaskList(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (!(msg.MessageBody is ProjectImportTaskListMessage projectImportTaskListMessage))
		{
			ULS.SendTraceTag(1361742u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "HandleMessage received a message body it couldn't understand: {0}", (msg.MessageBody != null) ? msg.MessageBody.GetType() : null);
			return;
		}
		ProjectModeVisibility projectModeVisibility = new ProjectModeVisibility(_context, ignoreErrorsNotFatalToSynchronizer: false);
		try
		{
			projectModeVisibility.CreateNewProjectFromTaskList(projectImportTaskListMessage.WebUniqueId, projectImportTaskListMessage.ListUniqueId, projectImportTaskListMessage.ProjectUniqueId, projectImportTaskListMessage.ProjectName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(2406034u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Import of project {0} failed. Exception {1}", projectImportTaskListMessage.ProjectUniqueId, ex);
			_context.Error.AddGeneralErrorTag(2406035u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "ProcessProjectImportTaskList", PSErrorID.GeneralUnhandledException);
		}
		if (_context.Error.HasErrors)
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		else
		{
			mContext.ReturnValue = QueueProcReturnType.Success;
		}
	}
}
