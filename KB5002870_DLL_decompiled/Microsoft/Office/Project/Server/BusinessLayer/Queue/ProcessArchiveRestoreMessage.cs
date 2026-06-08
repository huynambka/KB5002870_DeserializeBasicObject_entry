using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ArchiveCategories, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ArchiveCustomFields, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ArchiveGlobalProject, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ArchiveResources, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ArchiveViews, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RestoreCategories, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RestoreCustomFields, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RestoreGlobalProject, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RestoreResources, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RestoreViews, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessArchiveRestoreMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private QLSArchiveRestore _qlsArchiveRestore;

	public ProcessArchiveRestoreMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ArchiveResources:
				if (msg.MessageBody is ArchiveResourceTablesMessage)
				{
					flag = ProcessArchiveResourceTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139428u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ArchiveResources Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526377u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.ArchiveResourcesFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.RestoreResources:
				if (msg.MessageBody is RestoreResourceTablesMessage)
				{
					flag = ProcessRestoreResourceTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ReportRefreshMessage)
				{
					flag = SpawnRDSRefresh(msg, jobTicket.TrackingId, jobTicket.JobInfoUID, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139429u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid RestoreResourceTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526379u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.RestoreResourcesFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ArchiveCustomFields:
				if (msg.MessageBody is ArchiveCustomFieldsTablesMessage)
				{
					flag = ProcessArchiveCustomFieldsTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139430u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ArchiveCustomFieldsTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526381u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.ArchiveCustomFieldsFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.RestoreCustomFields:
				if (msg.MessageBody is RestoreCustomFieldsTablesMessage)
				{
					flag = ProcessRestoreCustomFieldsTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ReportRefreshMessage)
				{
					flag = SpawnRDSRefresh(msg, jobTicket.TrackingId, jobTicket.JobInfoUID, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139431u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid RestoreCustomFieldsTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526383u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.RestoreCustomFieldsFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ArchiveCategories:
				if (msg.MessageBody is ArchiveCategoriesTablesMessage)
				{
					flag = ProcessArchiveCategoriesTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139434u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ArchiveCategoriesTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526389u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.ArchiveCategoriesFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.RestoreCategories:
				if (msg.MessageBody is RestoreCategoriesTablesMessage)
				{
					flag = ProcessRestoreCategoriesTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139435u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid RestoreCategoriesTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526391u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.RestoreCategoriesFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ArchiveViews:
				if (msg.MessageBody is ArchiveViewsTablesMessage)
				{
					flag = ProcessArchiveViewsTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139436u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ArchiveViewsTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526393u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.ArchiveViewsFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.RestoreViews:
				if (msg.MessageBody is RestoreViewsTablesMessage)
				{
					flag = ProcessRestoreViewsTablesMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139437u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid RestoreViewsTablesMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526576u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.RestoreViewsFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ArchiveGlobalProject:
				if (msg.MessageBody is ArchiveGlobalProjectMessage)
				{
					flag = ProcessArchiveGlobalProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139438u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ArchiveGlobalProjectMessageMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526578u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.ArchiveGlobalProjectFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.RestoreGlobalProject:
				if (msg.MessageBody is RestoreGlobalProjectMessage)
				{
					flag = ProcessRestoreGlobalProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetRevCounterValuesForRestoreEGlobalMessage)
				{
					flag = ProcessGetRevCounterValuesForRestoreEGlobalMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ValidateGlobalProjectArchiveMessage)
				{
					flag = ProcessValidateGlobalProjectArchiveMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947139439u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid RestoreGlobalProjectMessageMessage Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929526580u, ULSCat.msoulscat_PS_ProjectArchiveRestore, "", PSErrorID.RestoreGlobalProjectFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			default:
				_context.Error.SendTraceTag(947139440u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139441u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.ArchiveCategories:
		case QueueConstants.QueueMsgType.ArchiveCustomFields:
		case QueueConstants.QueueMsgType.ArchiveGlobalProject:
		case QueueConstants.QueueMsgType.ArchiveResources:
		case QueueConstants.QueueMsgType.ArchiveViews:
		case QueueConstants.QueueMsgType.RestoreCategories:
		case QueueConstants.QueueMsgType.RestoreCustomFields:
		case QueueConstants.QueueMsgType.RestoreGlobalProject:
		case QueueConstants.QueueMsgType.RestoreResources:
		case QueueConstants.QueueMsgType.RestoreViews:
			_qlsArchiveRestore = new QLSArchiveRestore(mContext.GetQueueLocalStorage());
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947139442u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Skipping duplicate " + messageGroup.MessageType.ToString() + "  message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
			break;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		_ = messageGroup.MessageType;
	}

	private bool ProcessArchiveResourceTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveResourceTablesMessage archiveResourceTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			archiveResourceTablesMessage = msg.MessageBody as ArchiveResourceTablesMessage;
			int value = 0;
			int num = _context.Dal.Versions.Admin.ArchiveResources(archiveResourceTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139443u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveResourceTablesMessage:  Stage " + archiveResourceTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139444u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex.ToString());
			_context.Error.SendTraceTag(947139445u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveResourceTablesMessage:  Stage " + archiveResourceTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessRestoreResourceTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		RestoreResourceTablesMessage restoreResourceTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			restoreResourceTablesMessage = msg.MessageBody as RestoreResourceTablesMessage;
			int value = 0;
			int num = _context.Dal.Operational.Admin.RestoreResources(restoreResourceTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139446u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "RestoreResourceTablesMessage:  Stage " + restoreResourceTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139447u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139448u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: RestoreResourceTablesMessage:  Stage " + restoreResourceTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessArchiveCustomFieldsTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveCustomFieldsTablesMessage archiveCustomFieldsTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			archiveCustomFieldsTablesMessage = msg.MessageBody as ArchiveCustomFieldsTablesMessage;
			int value = 0;
			int num = _context.Dal.Versions.Admin.ArchiveCustomFields(archiveCustomFieldsTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139449u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveCustomFieldsTablesMessage:  Stage " + archiveCustomFieldsTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139450u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139632u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveCustomFieldsTablesMessage:  Stage " + archiveCustomFieldsTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessRestoreCustomFieldsTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		RestoreCustomFieldsTablesMessage restoreCustomFieldsTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			restoreCustomFieldsTablesMessage = msg.MessageBody as RestoreCustomFieldsTablesMessage;
			int value = 0;
			int num = _context.Dal.Operational.Admin.RestoreCustomFields(restoreCustomFieldsTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139633u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "RestoreCustomFieldsTablesMessage:  Stage " + restoreCustomFieldsTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139634u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139635u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: RestoreCustomFieldsTablesMessage:  Stage " + restoreCustomFieldsTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessArchiveCategoriesTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveCategoriesTablesMessage archiveCategoriesTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			archiveCategoriesTablesMessage = msg.MessageBody as ArchiveCategoriesTablesMessage;
			int value = 0;
			int num = _context.Dal.Versions.Admin.ArchiveCategories(archiveCategoriesTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139681u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveCategoriesTablesMessage:  Stage " + archiveCategoriesTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139682u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139683u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveCategoriesTablesMessage:  Stage " + archiveCategoriesTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessRestoreCategoriesTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		RestoreCategoriesTablesMessage restoreCategoriesTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			restoreCategoriesTablesMessage = msg.MessageBody as RestoreCategoriesTablesMessage;
			int value = 0;
			int num = _context.Dal.Operational.Admin.RestoreCategories(restoreCategoriesTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139684u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "RestoreCategoriesTablesMessage:  Stage " + restoreCategoriesTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139685u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139686u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: RestoreCategoriesTablesMessage:  Stage " + restoreCategoriesTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessArchiveViewsTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveViewsTablesMessage archiveViewsTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			archiveViewsTablesMessage = msg.MessageBody as ArchiveViewsTablesMessage;
			int value = 0;
			int num = _context.Dal.Versions.Admin.ArchiveViews(archiveViewsTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139687u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveViewsTablesMessage:  Stage " + archiveViewsTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139688u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139689u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveViewsTablesMessage:  Stage " + archiveViewsTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessRestoreViewsTablesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		RestoreViewsTablesMessage restoreViewsTablesMessage = null;
		try
		{
			string stageName = string.Empty;
			restoreViewsTablesMessage = msg.MessageBody as RestoreViewsTablesMessage;
			int value = 0;
			int num = _context.Dal.Operational.Admin.RestoreViews(restoreViewsTablesMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947139690u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "RestoreViewsTablesMessage:  Stage " + restoreViewsTablesMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139691u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139692u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: RestoreViewsTablesMessage:  Stage " + restoreViewsTablesMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessArchiveGlobalProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			int num = _context.Dal.Versions.Admin.ArchiveGlobalProject();
			flag = num == 0;
			_context.Error.SendTraceTag(947139693u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveGlobalProjectMessage: ");
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139694u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139695u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveGlobalProjectMessage: ");
		}
		return flag;
	}

	private bool ProcessRestoreGlobalProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			int num = _context.Dal.Operational.Admin.RestoreGlobalProject(_qlsArchiveRestore.EGlobalCounter, _qlsArchiveRestore.EGlobalRank);
			flag = num == 0;
			_context.Error.SendTraceTag(947139696u, ULSCat.msoulscat_PS_ProjectArchiveRestore, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "RestoreGlobalProjectMessage: ");
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139697u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139698u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: RestoreGlobalProjectMessage: ");
		}
		return flag;
	}

	private bool ProcessGetRevCounterValuesForRestoreEGlobalMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947139699u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetRevCounterValuesForRestoreEGlobalMessage");
			_context.Dal.Operational.WinProj.RolloverEGlobalRevisionCounter();
			_context.Dal.Operational.WinProj.AcquireNextEGlobalRevisionCounter(out var revRank, out var revCount);
			_qlsArchiveRestore.EGlobalRank = revRank;
			_qlsArchiveRestore.EGlobalCounter = revCount;
			mContext.SetQueueLocalStorage(_qlsArchiveRestore.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139700u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139701u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "GetRevCounterValuesForRestoreEGlobalMessage failed");
		}
		return result;
	}

	private bool ProcessValidateGlobalProjectArchiveMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947139702u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Medium, "[QUEUE] {0}", "ValidateGlobalProjectArchiveMessage");
			if (!_context.Dal.Versions.Admin.ValidateGlobalProjectArchive())
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(947139703u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Cannot restore EGlobal because no valid archive exists");
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139704u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139705u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "ValidateGlobalProjectArchiveMessage failed");
		}
		return result;
	}

	private bool SpawnRDSRefresh(Message msg, Guid jobTicketTrackingId, Guid jobTicketJobInfoUID, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ReportRefreshMessage reportRefreshMessage = null;
		try
		{
			reportRefreshMessage = msg.MessageBody as ReportRefreshMessage;
			JobTicket jobTicket = new JobTicket(PSUtility.NewSequentialUid(), jobTicketTrackingId, jobTicketJobInfoUID);
			QueueSystem.SendReportingRefresh(reportRefreshMessage.MessageArea, reportRefreshMessage.ErrorMode, reportRefreshMessage.LockReportingDatabaseOnErrors, _context, reportRefreshMessage.SleepTimeSpan, jobTicket);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959472697u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Monitorable, "[QUEUE] Unable to queue a RDSRefresh message during a restore. Error: {0}", ex);
		}
		return result;
	}
}
