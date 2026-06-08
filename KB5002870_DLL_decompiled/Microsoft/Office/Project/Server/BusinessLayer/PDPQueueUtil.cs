using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class PDPQueueUtil
{
	private static readonly ISet<QueueConstants.JobState> statesThatIndicateCanceling = new HashSet<QueueConstants.JobState>(new QueueConstants.JobState[3]
	{
		QueueConstants.JobState.Canceled,
		QueueConstants.JobState.FailedNotBlocking,
		QueueConstants.JobState.Success
	});

	private static readonly ISet<QueueConstants.JobState> statesThatIndicateSaving = new HashSet<QueueConstants.JobState>(new QueueConstants.JobState[3]
	{
		QueueConstants.JobState.ReadyForProcessing,
		QueueConstants.JobState.Processing,
		QueueConstants.JobState.Failed
	});

	private static readonly ISet<QueueConstants.JobState> statesThatIndicatePDPStatus = new HashSet<QueueConstants.JobState>(new QueueConstants.JobState[9]
	{
		QueueConstants.JobState.CorrelationBlocked,
		QueueConstants.JobState.Failed,
		QueueConstants.JobState.OnHold,
		QueueConstants.JobState.Processing,
		QueueConstants.JobState.ProcessingDeferred,
		QueueConstants.JobState.ReadyForLaunch,
		QueueConstants.JobState.ReadyForProcessing,
		QueueConstants.JobState.SendIncomplete,
		QueueConstants.JobState.Sleeping
	});

	private static readonly ISet<QueueConstants.QueueMsgType> messagesUsedInPDPStatus = new HashSet<QueueConstants.QueueMsgType>(new QueueConstants.QueueMsgType[2]
	{
		QueueConstants.QueueMsgType.ProjectCheckIn,
		QueueConstants.QueueMsgType.ProjectUpdate
	});

	private static readonly ISet<QueueConstants.QueueMsgType> messagesUsedInSaving = new HashSet<QueueConstants.QueueMsgType>(new QueueConstants.QueueMsgType[5]
	{
		QueueConstants.QueueMsgType.ProjectCheckIn,
		QueueConstants.QueueMsgType.ProjectCreate,
		QueueConstants.QueueMsgType.ProjectUpdate,
		QueueConstants.QueueMsgType.ProjectPublish,
		QueueConstants.QueueMsgType.ProjectPublishSummary
	});

	public static ISet<QueueConstants.JobState> StatesThatIndicateCanceling => statesThatIndicateCanceling;

	public static ISet<QueueConstants.JobState> StatesThatIndicateSaving => statesThatIndicateSaving;

	public static ISet<QueueConstants.JobState> StatesThatIndicatePDPStatus => statesThatIndicatePDPStatus;

	public static ISet<QueueConstants.QueueMsgType> MessagesUsedInPDPStatus => messagesUsedInPDPStatus;

	public static ISet<QueueConstants.QueueMsgType> MessagesUsedInSaving => messagesUsedInSaving;

	public static IEnumerable<QueueConstants.QueueMsgType> MessageTypesForPDPSavedAndCheckinStatus(bool includePDPStatus)
	{
		if (includePDPStatus)
		{
			return MessagesUsedInPDPStatus.Union(MessagesUsedInSaving);
		}
		return MessagesUsedInSaving;
	}

	public static IEnumerable<QueueConstants.JobState> JobStatesForPDPSavedAndCheckinStatus(bool includePDPStatus)
	{
		if (includePDPStatus)
		{
			return StatesThatIndicatePDPStatus.Union(StatesThatIndicateSaving).Union(StatesThatIndicateCanceling);
		}
		return StatesThatIndicateSaving.Union(StatesThatIndicateCanceling);
	}
}
