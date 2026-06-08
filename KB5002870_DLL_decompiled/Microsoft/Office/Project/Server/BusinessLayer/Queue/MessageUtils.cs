using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class MessageUtils
{
	private IPlatformContext _context;

	public MessageUtils(IPlatformContext context)
	{
		_context = context;
	}

	public bool FailIfNotCheckedOut(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext, Guid projectUid, Guid userUid, Guid sessionUid, bool ignoreUser, bool ignoreSession)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947139380u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Processing FailIfNotCheckedOutMessage");
			ProjectMain.VerifyProjectCheckedOut(_context, userUid, projectUid, sessionUid, DataStoreEnum.WorkingStore, ignoreUser, ignoreSession);
			flag = !_context.Error.HasErrors;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139381u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139382u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "FailIfNotCheckedOut message failed");
		}
		finally
		{
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		return flag;
	}
}
