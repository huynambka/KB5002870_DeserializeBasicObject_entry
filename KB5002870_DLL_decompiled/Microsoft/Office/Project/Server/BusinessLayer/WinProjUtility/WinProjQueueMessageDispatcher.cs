using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjQueueMessageDispatcher
{
	private WinProjTraceContext _wpTraceContext;

	internal WinProjQueueMessageDispatcher(WinProjTraceContext wpTraceContext)
	{
		_wpTraceContext = wpTraceContext;
	}

	internal bool DispatchMessage(ACMessage acMessage, Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected O, but got Unknown
		DateTime utcNow = DateTime.UtcNow;
		_wpTraceContext.Context.Error.SendTraceTag(1635087482u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, "[QUEUE] {0}", _wpTraceContext.GetTraceMessage(acMessage.Type.ToString()));
		_wpTraceContext.Context.Error.ClearAllErrors();
		bool flag = false;
		bool flag2 = false;
		DataStoreEnum store = (DataStoreEnum)acMessage.Store;
		QueueDal queueDal = WinProjUtility.GetQueueDal(_wpTraceContext);
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = (Microsoft.Office.Project.Server.Library.Project.ProjectType)acMessage.ProjectType;
		try
		{
			if (acMessage.NeedsBookeeping && queueDal.MessageHasBeenProcessed(msg.MessageId, messageGroup.GroupId))
			{
				flag = true;
			}
			else
			{
				if (acMessage.IsTransactional)
				{
					_wpTraceContext.Context.Dal.BeginTransaction();
					flag2 = true;
				}
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
				SPMonitoredScope val = new SPMonitoredScope("QueuedSave - " + acMessage.Type);
				try
				{
					switch (acMessage.Type)
					{
					case WinProjConsts.QueueMessageType.AcquireWriteLock:
					{
						ProjectAcquireWriteLockMessage projectAcquireWriteLockMessage = (ProjectAcquireWriteLockMessage)acMessage;
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor32 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor32.AcquireWriteLock(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, projectAcquireWriteLockMessage.GetPendingLock);
						if (_wpTraceContext.Context.Error.HasErrors && _wpTraceContext.Context.Error.HasGeneralError(PSErrorID.ProjectHasReadLock.ToString()))
						{
							mContext.WakeupTime = new TimeSpan(0, 0, 2);
						}
						if (!_wpTraceContext.Context.Error.HasErrors)
						{
							QLSActiveCacheSave qLSActiveCacheSave2 = new QLSActiveCacheSave(mContext.GetQueueLocalStorage());
							qLSActiveCacheSave2.WriteLockAcquired = true;
							qLSActiveCacheSave2.IgnoreCheckOutSession = false;
							qLSActiveCacheSave2.ProjectGuid = acMessage.ProjectGuid;
							qLSActiveCacheSave2.UserGuid = acMessage.UserGuid;
							qLSActiveCacheSave2.SessionGuid = acMessage.SessionGuid;
							mContext.SetQueueLocalStorage(qLSActiveCacheSave2.QLSBlob);
						}
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.WPFailIfNotCheckedOut:
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						ProjectMain.VerifyProjectCheckedOut(_wpTraceContext.Context, acMessage.UserGuid, acMessage.ProjectGuid, acMessage.SessionGuid, store, ignoreUser: false, ignoreSession: false);
						if (_wpTraceContext.Context.Error.HasErrors)
						{
							mContext.ReturnValue = QueueProcReturnType.AbortGroup;
						}
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					case WinProjConsts.QueueMessageType.SaveChunk:
					{
						SaveChunkMessage saveChunkMessage = (SaveChunkMessage)acMessage;
						Metadata.initialize(_wpTraceContext.Context);
						saveChunkMessage.Data.RunBatch(_wpTraceContext, store, _wpTraceContext.ProjectGuid);
						List<byte[]> customFieldContainers = saveChunkMessage.Data.CustomFieldContainers;
						if (customFieldContainers != null && customFieldContainers.Count > 0)
						{
							SPMonitoredScope val2 = new SPMonitoredScope("processing Custom Field Values from saveChunk");
							try
							{
								CustomFieldValues customFieldValues = new CustomFieldValues(_wpTraceContext);
								foreach (byte[] item in customFieldContainers)
								{
									customFieldValues.ProcessCustomFieldValues(saveChunkMessage.ProjectGuid, saveChunkMessage.ProjectName, store, saveChunkMessage.JobGuid, saveChunkMessage.ModDate, saveChunkMessage.RevRank, saveChunkMessage.ModRevCounter, item, (Microsoft.Office.Project.Server.Library.Project.ProjectType)saveChunkMessage.ProjectType, saveChunkMessage.SessionGuid, saveChunkMessage.UserGuid, saveChunkMessage.SessionDescription, saveChunkMessage.IsNewProject, saveChunkMessage.ProjectOwnerGuid, saveChunkMessage.Data.DataFormatVersion, saveChunkMessage.Data.WinprojBuildNumber);
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FireProjectCreatedEvent:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor30 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor30.FireProjectCreatedEvent(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FireProjectSavedEvent:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor34 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor34.FireProjectSavedEvent(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FireSwpProjectSaveFinish:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor31 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor31.FireSwpProjectSaveFinish(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.UpdateWriteLock:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor33 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						if (mContext.MessageRetryCount == 0)
						{
							winProjSynchronousSaveProcessor33.UpdateWriteLock(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
							if (_wpTraceContext.Context.Error.HasErrors)
							{
								_wpTraceContext.Context.Error.SendTraceTag(1635087714u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage("Update write lock failed with: " + _wpTraceContext.Context.Error.GetAllErrorsXmlString()));
							}
						}
						else
						{
							winProjSynchronousSaveProcessor33.AcquireWriteLock(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, getPendingLock: true);
							if (_wpTraceContext.Context.Error.HasErrors && _wpTraceContext.Context.Error.HasGeneralError(PSErrorID.ProjectHasReadLock.ToString()))
							{
								mContext.WakeupTime = new TimeSpan(0, 0, 2);
							}
						}
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.ReleaseWriteLock:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor29 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor29.ReleaseWriteLock(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						if (_wpTraceContext.Context.Error.HasErrors && _wpTraceContext.ShouldTraceMonitorable)
						{
							_wpTraceContext.Context.Error.SendTraceTag(1635087715u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage("Release write lock failed with: " + _wpTraceContext.Context.Error.GetAllErrorsXmlString()));
						}
						if (!_wpTraceContext.Context.Error.HasErrors)
						{
							QLSActiveCacheSave qLSActiveCacheSave = new QLSActiveCacheSave(mContext.GetQueueLocalStorage());
							qLSActiveCacheSave.WriteLockAcquired = false;
							mContext.SetQueueLocalStorage(qLSActiveCacheSave.QLSBlob);
						}
						_wpTraceContext.Context.Error.ClearAllErrors();
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FinishProjectSave:
					{
						FinishProjectSaveMessage finishProjectSaveMessage2 = (FinishProjectSaveMessage)acMessage;
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor28 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor28.FinishProjectSave(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, finishProjectSaveMessage2.ProjectFlags, WinProjUtility.GetWinprojProjectVersion(12));
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FinishProjectSave2:
					{
						FinishProjectSaveMessage2 finishProjectSaveMessage = (FinishProjectSaveMessage2)acMessage;
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor27 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor27.FinishProjectSave(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, finishProjectSaveMessage.ProjectFlags, finishProjectSaveMessage.WinprojProjectVersion);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.StartProjectSave:
					{
						_wpTraceContext.Context.Error.SendTraceTag(859337329u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Found StartProjectSave message"));
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor26 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor26.StartProjectSave(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, WinProjUtility.GetWinprojProjectVersion(12));
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.StartProjectSave2:
					{
						StartProjectSaveMessage2 startProjectSaveMessage = (StartProjectSaveMessage2)acMessage;
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor25 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor25.StartProjectSave(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid, startProjectSaveMessage.WinprojProjectVersion);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FixupAssignmentTrackingMode:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor24 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor24.FixupAssignmentTrackingMode(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectLookupTableStructures:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor23 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor23.DeleteOldProjectLookupTableStructures(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectLookupTableMasks:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor22 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor22.DeleteOldProjectLookupTableMasks(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectProjectCustomFieldValues:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor21 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor21.DeleteOldProjectProjectCustomFieldValues(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldTaskCustomFieldValues:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor20 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor20.DeleteOldTaskCustomFieldValues(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectLookupTables:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor19 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor19.DeleteOldProjectLookupTables(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldAssignmentCustomFieldValues:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor18 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor18.DeleteOldAssignmentCustomFieldValues(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectResourceCustomFieldValues:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor17 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor17.DeleteOldProjectResourceCustomFieldValues(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectCustomFields:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor16 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor16.DeleteOldProjectCustomFields(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectAssignmentBaselines:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor15 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor15.DeleteOldProjectAssignmentBaselines(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectTaskBaselines:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor14 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor14.DeleteOldProjectTaskBaselines(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectResourceBaselines:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor13 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor13.DeleteOldProjectResourceBaselines(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectAssignments:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor12 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor12.DeleteOldProjectAssignments(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectLinks:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor11 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor11.DeleteOldProjectLinks(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectResources:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor10 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor10.DeleteOldProjectResources(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectTasks:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor9 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor9.DeleteOldProjectTasks(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectCalendars:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor8 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor8.DeleteOldProjectCalendars(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.DeleteOldProjectFrontEnds:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor7 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor7.DeleteOldProjectFrontEnds(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FixupProjectHierarchies:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor6 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor6.FixupProjectHierarchies(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.FixupInsertedProjectTypes:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor5 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor5.FixupInsertedProjectTypes(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.RollupStaleFlagsToMaster:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor4 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor4.RollupStaleFlagsToMaster(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.UpdateGhostTasksStaleFlags:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor3 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor3.UpdateGhostTasksStaleFlags(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.ValidateProjectData:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor2 = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor2.ValidateProjectData(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					case WinProjConsts.QueueMessageType.BreakLinkFromTaskListToDocLibMpp:
					{
						WinProjSynchronousSaveProcessor winProjSynchronousSaveProcessor = new WinProjSynchronousSaveProcessor(_wpTraceContext);
						winProjSynchronousSaveProcessor.BreakLinkFromTaskListToDocLibMpp(acMessage.ProjectGuid, acMessage.ProjectName, store, acMessage.UserGuid, acMessage.SessionGuid, acMessage.SessionDescription, acMessage.JobGuid, projectType, acMessage.ModDate, acMessage.RevRank, acMessage.ModRevCounter, acMessage.IsOverwriteSave, acMessage.IsNewProject, acMessage.ProjectOwnerGuid);
						flag = !_wpTraceContext.Context.Error.HasErrors;
						break;
					}
					default:
						_wpTraceContext.Error.AddGeneralErrorTag(1635087716u, _wpTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidQueuedMessageType.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageType, msg.MessageId, acMessage.Type.ToString());
						throw new WinProjException(_wpTraceContext, PSErrorID.ActiveCacheInvalidQueuedMessageType.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageType, msg.MessageId, acMessage.Type.ToString());
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (flag && acMessage.NeedsBookeeping)
				{
					queueDal.RecordMessage(msg.MessageId, messageGroup.GroupId);
				}
			}
		}
		catch (WinProjDal.WinProjDalException ex)
		{
			if (_wpTraceContext.ShouldTraceMonitorable)
			{
				_wpTraceContext.Context.Error.SendTraceTag(880436077u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			flag = false;
			_wpTraceContext.Context.Error.AddGeneralErrorTag(1635087717u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex.GetStringForULS());
		}
		catch (WinProjException ex2)
		{
			if (_wpTraceContext.ShouldTraceMonitorable)
			{
				_wpTraceContext.Context.Error.SendTraceTag(1635087718u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(ex2.GetStringForULS()));
				ULS.FlushTrace();
			}
			flag = false;
			_wpTraceContext.Context.Error.AddGeneralErrorTag(880436080u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex2.GetStringForULS());
		}
		catch (Exception ex3)
		{
			if (_wpTraceContext.ShouldTraceMonitorable)
			{
				_wpTraceContext.Context.Error.SendTraceTag(880436079u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(ex3.GetStringForULS()));
				ULS.FlushTrace();
			}
			flag = false;
			_wpTraceContext.Context.Error.AddGeneralErrorTag(1635087719u, ULSCat.msoulscat_PS_ActiveCacheSave, PSErrorID.ActiveCacheQueuedMessageExecutionError.ToString(), PSErrorID.ActiveCacheQueuedMessageExecutionError, msg.MessageId, ex3.GetStringForULS());
		}
		finally
		{
			if (flag2)
			{
				try
				{
					if (flag)
					{
						_wpTraceContext.Context.Dal.CommitTransaction();
					}
					else
					{
						_wpTraceContext.Context.Dal.RollbackTransaction();
					}
				}
				catch (Exception ex4)
				{
					if (_wpTraceContext.ShouldTraceMonitorable)
					{
						_wpTraceContext.Context.Error.SendTraceTag(880436081u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(ex4.GetStringForULS()));
						ULS.FlushTrace();
					}
				}
			}
		}
		if (!flag && acMessage.FireProjectSaveFailedEventOnFailure && mContext.MessageRetryCount >= mContext.MessageRetryLimitOverride)
		{
			WinProjUtility.FireProjectSaveFailedEvent(_wpTraceContext, acMessage.ProjectGuid, acMessage.ProjectName);
		}
		if (_wpTraceContext.ShouldTraceVerbose)
		{
			_wpTraceContext.Context.Error.SendTraceTag(1635087720u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage(string.Concat(DateTime.Now, ": Processed message Type: ", acMessage.Type, " with status: ", flag)));
		}
		DateTime utcNow2 = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow2 - utcNow;
		if (_wpTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
		{
			_wpTraceContext.Context.Error.SendTraceTag(1635087721u, _wpTraceContext.TraceCategory, _wpTraceContext.PerfTraceLevel, _wpTraceContext.GetTraceMessage(string.Concat("ActiveCache PERF: \t DispatchMessage ", acMessage.Type, " : \t ", acMessage.Type.ToString(), " \t ", timeSpan)));
		}
		return flag;
	}
}
