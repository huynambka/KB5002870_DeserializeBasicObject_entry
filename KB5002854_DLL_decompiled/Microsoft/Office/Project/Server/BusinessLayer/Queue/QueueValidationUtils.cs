using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QueueValidationUtils
{
	public static bool ValidateQueueMsgType(IPlatformContext context, QueueConstants.QueueMsgType msgType, bool throwException)
	{
		bool flag = msgType >= QueueConstants.QueueMsgType.Unknown && msgType <= QueueConstants.MaxValueQueueMsgType;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576047u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidMessageType);
			if (throwException)
			{
				throw new QueueException("Invalid QueueMsgType");
			}
		}
		return flag;
	}

	public static bool ValidateJobState(IPlatformContext context, QueueConstants.JobState jobState, bool throwException)
	{
		bool flag = jobState >= QueueConstants.JobState.Unknown && jobState < QueueConstants.JobState.LastState;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576048u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobState);
			if (throwException)
			{
				throw new QueueException("Invalid JobState");
			}
		}
		return flag;
	}

	public static bool ValidateGroupState(IPlatformContext context, QueueConstants.GroupState groupState, bool throwException)
	{
		bool flag = groupState >= QueueConstants.GroupState.Unknown && groupState < QueueConstants.GroupState.LastState;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576049u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidGroupState);
			if (throwException)
			{
				throw new QueueException("Invalid GroupState");
			}
		}
		return flag;
	}

	public static bool ValidateGroupPriority(IPlatformContext context, QueueConstants.QueueMsgPriority groupPriority, bool throwException)
	{
		bool flag = groupPriority >= QueueConstants.QueueMsgPriority.Unknown && groupPriority < QueueConstants.QueueMsgPriority.LastPriority;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576050u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidGroupPriority);
			if (throwException)
			{
				throw new QueueException("Invalid GroupPriority");
			}
		}
		return flag;
	}

	public static bool ValidateCorrelationPriority(IPlatformContext context, QueueConstants.CorrelationPriority correlationPriority, bool throwException)
	{
		bool flag = correlationPriority >= QueueConstants.CorrelationPriority.Unknown && correlationPriority < QueueConstants.CorrelationPriority.LastPriority;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576051u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidCorrelationPriority);
			if (throwException)
			{
				throw new QueueException("Invalid CorrelationPriority");
			}
		}
		return flag;
	}

	public static bool ValidateQueueID(IPlatformContext context, QueueConstants.QueueID queueId, bool throwException)
	{
		bool flag = queueId >= QueueConstants.QueueID.UnknownQ && queueId < QueueConstants.QueueID.EndQList;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576052u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidQueueID);
			if (throwException)
			{
				throw new QueueException("Invalid QueueID");
			}
		}
		return flag;
	}

	public static bool ValidateAdminAction(IPlatformContext context, QueueConstants.AdminAction adminAction, bool throwException)
	{
		bool flag = adminAction >= QueueConstants.AdminAction.None && adminAction < QueueConstants.AdminAction.LastAction;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576053u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidAdminAction);
			if (throwException)
			{
				throw new QueueException("Invalid AdminAction");
			}
		}
		return flag;
	}

	public static bool ValidateStatType(IPlatformContext context, QueueConstants.StatType statType, bool throwException)
	{
		bool flag = statType >= QueueConstants.StatType.None && statType < QueueConstants.StatType.LastStat;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576054u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidStatType);
			if (throwException)
			{
				throw new QueueException("Invalid StatType");
			}
		}
		return flag;
	}

	public static bool ValidateBlockPolicy(IPlatformContext context, QueueConstants.BlockPolicy blockPolicy, bool throwException)
	{
		bool flag = blockPolicy >= QueueConstants.BlockPolicy.Undefined && blockPolicy < QueueConstants.BlockPolicy.LastPolicy;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(929576055u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidBlockPolicy);
			if (throwException)
			{
				throw new QueueException("Invalid BlockPolicy");
			}
		}
		return flag;
	}

	public static bool ValidateFromToDate(IPlatformContext context, DateTime fromDate, DateTime endDate, bool throwException)
	{
		DateTime dateTime = new DateTime(1753, 1, 1);
		bool flag = fromDate < endDate && fromDate >= dateTime;
		if (!flag)
		{
			context.Error.AddGeneralErrorTag(959788659u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralStartDateGTorEQFinishDate);
			if (throwException)
			{
				throw new QueueException("Invalid Date Range");
			}
		}
		return flag;
	}
}
