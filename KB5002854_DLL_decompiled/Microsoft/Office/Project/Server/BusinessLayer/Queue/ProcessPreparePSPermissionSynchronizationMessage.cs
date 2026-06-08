using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.PSPermissionSynchronizePWASite, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.PSPermissionSynchronizeProjectSite, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.PreparePSPermissionSynchronization, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization, QueueConstants.QueueID.ProjectQ)]
internal class ProcessPreparePSPermissionSynchronizationMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private SharePointSecurityHelper _sharepointHelper;

	public ProcessPreparePSPermissionSynchronizationMessage(IPlatformContext context)
	{
		_context = context;
		_sharepointHelper = new SharePointSecurityHelper(_context);
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		ULS.ShipAssertTag(833681u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, messageGroup.MessageType == QueueConstants.QueueMsgType.PreparePSPermissionSynchronization || messageGroup.MessageType == QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization || messageGroup.MessageType == QueueConstants.QueueMsgType.PSPermissionSynchronizePWASite || messageGroup.MessageType == QueueConstants.QueueMsgType.PSPermissionSynchronizeProjectSite, "[QUEUE] HandleMessage: Invalid message type ({0})", messageGroup.MessageType);
		try
		{
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.PreparePSPermissionSynchronization:
				HandlePreparePSPermissionSynchronizationMessage(msg.MessageBody as PreparePSPermissionSynchronizationMessage, mContext);
				break;
			case QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization:
				if (messageGroup.DuplicatesExist && msg.MessageBody is PreparePSProjectPublishPermissionSynchronizationMessage preparePSProjectPublishPermissionSynchronizationMessage)
				{
					_context.Error.SendTraceTag(22074309u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate PreparePSProjectPermissionSynchronization message");
					_context.Dal.Security.PSPermSyncDeletePermissionState(preparePSProjectPublishPermissionSynchronizationMessage.CategoryPermissionBaselineStateUid, preparePSProjectPublishPermissionSynchronizationMessage.ProjectUid);
					mContext.ReturnValue = QueueProcReturnType.SkipGroup;
				}
				else
				{
					HandlePreparePSProjectPermissionSynchronizationMessage(msg.MessageBody, mContext);
				}
				break;
			case QueueConstants.QueueMsgType.PSPermissionSynchronizePWASite:
				HandlePSPermissionSynchronizePWASiteMessage(msg.MessageBody as PSPermissionSynchronizePWASiteMessage, mContext);
				break;
			case QueueConstants.QueueMsgType.PSPermissionSynchronizeProjectSite:
				HandlePSPermissionSynchronizeProjectSiteMessage(msg.MessageBody as PSPermissionSynchronizeProjectSiteMessage, mContext);
				break;
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[QUEUE] HandleMessage: Invalid message type ({0})", new object[1] { messageGroup.MessageType }));
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1115745u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "An unexpected exception occured while processing queue messages of type {0}", messageGroup.MessageType);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
	}

	private void HandlePreparePSPermissionSynchronizationMessage(PreparePSPermissionSynchronizationMessage msg, MessageContext mContext)
	{
		try
		{
			_context.Error.SendTraceTag(833683u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePreparePSPermissionSynchronizationMessage: Processing sync preparation job");
			PSPermissionSynchronizer pSPermissionSynchronizer;
			if (msg.GlobalPermissionBaselineStateUid == Guid.Empty && msg.CategoryPermissionBaselineStateUid == Guid.Empty)
			{
				_context.Error.SendTraceTag(1115746u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePreparePSPermissionSynchronizationMessage: Both baseline state is empty, performing full sync");
				pSPermissionSynchronizer = new PSPermissionSynchronizer(_context, msg.ShouldSyncPWA, msg.ShouldSyncProjectSites, clearExistingPermissions: true);
				pSPermissionSynchronizer.InPermissionSyncQueueHandler = true;
			}
			else
			{
				pSPermissionSynchronizer = new PSPermissionSynchronizer(_context, msg.ShouldSyncPWA, msg.ShouldSyncProjectSites, new PSPermissionSyncState(_context, msg.GlobalPermissionBaselineStateUid), new PSPermissionSyncState(_context, msg.CategoryPermissionBaselineStateUid));
			}
			pSPermissionSynchronizer.QueueSynchronizeUsers();
			mContext.ReturnValue = QueueProcReturnType.Success;
			_context.Error.SendTraceTag(833684u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePreparePSPermissionSynchronizationMessage: Sync preparation job processed");
		}
		catch
		{
			_context.Error.SendTraceTag(833685u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] HandlePreparePSPermissionSynchronizationMessage: Unexpected error occurred while preparing synchronization");
			throw;
		}
	}

	private void HandlePreparePSProjectPermissionSynchronizationMessage(object msg, MessageContext mContext)
	{
		try
		{
			_context.Error.SendTraceTag(906312u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePreparePSProjectPermissionSynchronizationMessage: Processing sync preparation job for projects");
			PSProjectPermissionSynchronizer pSProjectPermissionSynchronizer;
			if (msg is PreparePSProjectPublishPermissionSynchronizationMessage preparePSProjectPublishPermissionSynchronizationMessage)
			{
				pSProjectPermissionSynchronizer = new PSProjectPublishPermissionSynchronizer(_context, new PSPermissionSyncState(_context, preparePSProjectPublishPermissionSynchronizationMessage.CategoryPermissionBaselineStateUid), preparePSProjectPublishPermissionSynchronizationMessage.ProjectUid, preparePSProjectPublishPermissionSynchronizationMessage.RevisionCounter);
			}
			else
			{
				PreparePSProjectPermissionSynchronizationMessage preparePSProjectPermissionSynchronizationMessage = msg as PreparePSProjectPermissionSynchronizationMessage;
				pSProjectPermissionSynchronizer = new PSProjectPermissionSynchronizer(_context, preparePSProjectPermissionSynchronizationMessage.ShouldSyncProjectSites, new PSPermissionSyncState(_context, preparePSProjectPermissionSynchronizationMessage.CategoryPermissionBaselineStateUid), new HashSet<Guid>(preparePSProjectPermissionSynchronizationMessage.ProjectFilter));
			}
			pSProjectPermissionSynchronizer.QueueSynchronizeUsers();
			mContext.ReturnValue = QueueProcReturnType.Success;
			_context.Error.SendTraceTag(906313u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePreparePSProjectPermissionSynchronizationMessage: Sync preparation job processed");
		}
		catch
		{
			_context.Error.SendTraceTag(906314u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] HandlePreparePSProjectPermissionSynchronizationMessage: Unexpected error occurred while preparing synchronization");
			throw;
		}
	}

	private void HandlePSPermissionSynchronizePWASiteMessage(PSPermissionSynchronizePWASiteMessage msg, MessageContext mContext)
	{
		PSPermissionSyncState pSPermissionSyncState = new PSPermissionSyncState(_context, msg.DeltaStateUid);
		try
		{
			_context.Error.SendTraceTag(833686u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePSPermissionSynchronizePWASiteMessage: Processing PWA site sync job");
			PSPermissionSynchronizer.ApplyGlobalPermissionState(_context, _sharepointHelper, pSPermissionSyncState, msg.DeltaIsCompleteNewState);
			mContext.ReturnValue = QueueProcReturnType.Success;
		}
		catch
		{
			_context.Error.SendTraceTag(833687u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] HandlePSPermissionSynchronizePWASiteMessag: Unexpected error occurred while applying global permission states to PWA site");
			throw;
		}
		finally
		{
			if (mContext.ReturnValue == QueueProcReturnType.Success)
			{
				pSPermissionSyncState.DeletePermissionState(Guid.Empty);
			}
			_context.Error.SendTraceTag(833688u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePSPermissionSynchronizePWASiteMessage: PWA site sync job processed");
		}
	}

	private void HandlePSPermissionSynchronizeProjectSiteMessage(PSPermissionSynchronizeProjectSiteMessage msg, MessageContext mContext)
	{
		PSPermissionSyncState pSPermissionSyncState = new PSPermissionSyncState(_context, msg.DeltaStateUid);
		try
		{
			_context.Error.SendTraceTag(833689u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePSPermissionSynchronizeProjectSiteMessage: Processing project site sync job for project ({0})", msg.ProjUid);
			PSPermissionSynchronizer.ApplyCategoryPermissionState(_context, _sharepointHelper, pSPermissionSyncState, msg.ProjUid, msg.DeltaIsCompleteNewState);
			mContext.ReturnValue = QueueProcReturnType.Success;
		}
		catch (WSSUserSyncException ex)
		{
			_context.Error.SendTraceTag(6350617u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] HandlePSPermissionSynchronizeProjectSiteMessage: WSS User Sync Exception encountered: {0}", ex);
			mContext.CancellationMessage = ex.Message;
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		catch
		{
			_context.Error.SendTraceTag(833690u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] HandlePSPermissionSynchronizeProjectSiteMessage: Unexpected error occurred while applying category permission states to project site ({0})", msg.ProjUid);
			throw;
		}
		finally
		{
			if (mContext.ReturnValue == QueueProcReturnType.Success)
			{
				pSPermissionSyncState.DeletePermissionState(msg.ProjUid);
			}
			_context.Error.SendTraceTag(833691u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[QUEUE] HandlePSPermissionSynchronizeProjectSiteMessage: Project site sync job processed for project ({0})", msg.ProjUid);
		}
	}
}
