using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ACProjectSave, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ScheduleWebPartSave, QueueConstants.QueueID.ProjectQ)]
internal class ProcessACMessage : ProcessMessageBase
{
	private WinProjTraceContext _wpTraceContext;

	public ProcessACMessage(IPlatformContext context)
	{
		_wpTraceContext = new WinProjTraceContext(context, ULSCat.msoulscat_PS_ActiveCacheSave, Guid.Empty, null, Guid.Empty, Guid.Empty);
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Concat("ProcessSaveMessage::HandleMessage - Group ", messageGroup.GroupId, " - MessageId ", msg.MessageId), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			_wpTraceContext.Error.ClearAllErrors();
			bool flag = false;
			try
			{
				if (msg.MessageBytes == null)
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_wpTraceContext.Context.Error.AddGeneralErrorTag(959788151u, _wpTraceContext.TraceCategory, PSErrorID.ActiveCacheNullQueuedMessage.ToString(), PSErrorID.ActiveCacheNullQueuedMessage, msg.MessageId);
					throw new WinProjException(_wpTraceContext, PSErrorID.ActiveCacheNullQueuedMessage.ToString(), PSErrorID.ActiveCacheNullQueuedMessage, msg.MessageId);
				}
				if (QueueConstants.QueueMsgType.ACProjectSave != messageGroup.MessageType && QueueConstants.QueueMsgType.ScheduleWebPartSave != messageGroup.MessageType)
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_wpTraceContext.Context.Error.AddGeneralErrorTag(959788152u, _wpTraceContext.TraceCategory, PSErrorID.GeneralQueueInvalidMessageType.ToString(), PSErrorID.GeneralQueueInvalidMessageType, msg.MessageId, messageGroup.MessageType.ToString());
					throw new WinProjException(_wpTraceContext, PSErrorID.GeneralQueueInvalidMessageType.ToString(), PSErrorID.GeneralQueueInvalidMessageType, msg.MessageId, messageGroup.MessageType.ToString());
				}
				if (SaveProjectChunkMessageBase.IsSaveProjectChunkMessage(msg))
				{
					DispatchSaveProjectChunkMessage(msg, mContext);
					flag = true;
				}
				else
				{
					SPMonitoredScope val2 = new SPMonitoredScope("ProcessSaveMessage::HandleMessage - AC - DeserializeQueueMessage", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					ACMessage aCMessage;
					try
					{
						aCMessage = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.DeserializeQueueMessage(_wpTraceContext, msg.MessageId, msg.MessageBytes);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					SPMonitoredScope val3 = new SPMonitoredScope("ProcessSaveMessage::HandleMessage - AC - Dispatch - " + aCMessage.Type, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						_wpTraceContext.SessionGuid = aCMessage.SessionGuid;
						_wpTraceContext.SessionDescription = aCMessage.SessionDescription;
						WinProjQueueMessageDispatcher winProjQueueMessageDispatcher = new WinProjQueueMessageDispatcher(_wpTraceContext);
						flag = winProjQueueMessageDispatcher.DispatchMessage(aCMessage, msg, messageGroup, jobTicket, mContext);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
			}
			catch (WinProjDal.WinProjDalException ex)
			{
				if (_wpTraceContext.ShouldTraceHigh)
				{
					_wpTraceContext.Context.Error.SendTraceTag(880424039u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					ULS.FlushTrace();
				}
				flag = false;
				_wpTraceContext.Context.Error.AddGeneralErrorTag(959788153u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex);
			}
			catch (WinProjException ex2)
			{
				if (_wpTraceContext.ShouldTraceHigh)
				{
					_wpTraceContext.Context.Error.SendTraceTag(880424040u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage(ex2.GetStringForULS()));
					ULS.FlushTrace();
				}
				flag = false;
				_wpTraceContext.Context.Error.AddGeneralErrorTag(959788154u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex2);
			}
			catch (Exception ex3)
			{
				if (_wpTraceContext.ShouldTraceHigh)
				{
					_wpTraceContext.Context.Error.SendTraceTag(880424041u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage(ex3.GetStringForULS()));
					ULS.FlushTrace();
				}
				flag = false;
				_wpTraceContext.Context.Error.AddGeneralErrorTag(880424042u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex3);
			}
			if (_wpTraceContext.ShouldTraceVerbose)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959788385u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage(string.Concat("Processed message group : ", messageGroup.GroupId, " message: ", msg.MessageId, " result: ", flag)));
			}
			if (flag && mContext.ReturnValue == QueueProcReturnType.Retry)
			{
				mContext.ReturnValue = QueueProcReturnType.Success;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DispatchSaveProjectChunkMessage(Message msg, MessageContext mContext)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProcessSaveMessage::HandleMessage - SPC - DeserializeQueueMessage", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		SaveProjectChunkMessageBase saveProjectChunkMessageBase;
		try
		{
			saveProjectChunkMessageBase = SaveProjectChunkMessageBase.Deserialize(msg.MessageBytes);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("ProcessSaveMessage::HandleMessage - SPC - Dispatch - " + saveProjectChunkMessageBase.GetType().FullName, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			saveProjectChunkMessageBase.Dispatch(_wpTraceContext);
		}
		catch (Exception ex)
		{
			_wpTraceContext.Context.Error.SendTraceTag(6911379u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, "Exception dispatching SaveProjectChunk: {0}", ex);
			if (mContext.MessageRetryCount >= mContext.MessageRetryLimitOverride)
			{
				Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.FireProjectSaveFailedEvent(_wpTraceContext, saveProjectChunkMessageBase.ProjectGuid, saveProjectChunkMessageBase.ProjectName);
			}
			throw;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_wpTraceContext.JobGuid = jobTicket.JobUID;
		_wpTraceContext.ProjectGuid = messageGroup.CorrelationId;
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959788386u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage(string.Concat("Beginning group: ", messageGroup.GroupId, " messages: ", messageGroup.LastMessageId)));
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959788387u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage(string.Concat("Ending group: ", messageGroup.GroupId, " processed messages: ", mContext.LastMessageProcessed, " last message succeeded: ", mContext.LastMessageSucceeded)));
		}
		QLSActiveCacheSave qLSActiveCacheSave = new QLSActiveCacheSave(mContext.GetQueueLocalStorage());
		if (qLSActiveCacheSave.WriteLockAcquired)
		{
			Project project = new Project(_wpTraceContext.Context);
			project.ReleaseWriteLock(qLSActiveCacheSave.ProjectGuid, qLSActiveCacheSave.UserGuid, qLSActiveCacheSave.SessionGuid, qLSActiveCacheSave.Store, qLSActiveCacheSave.IgnoreCheckOutSession);
		}
		mContext.SetQueueLocalStorage(null);
		QueueDal queue = _wpTraceContext.Context.Dal.Queue;
		queue.CleanupBookkeeping(messageGroup.GroupId);
		if (!complete && QueueConstants.QueueMsgType.ACProjectSave == messageGroup.MessageType)
		{
			_wpTraceContext.Context.Dal.Working.WinProj.RollbackProjectHierarchyChanges(messageGroup.CorrelationId);
		}
	}
}
