using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWSSDeliverableSync, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWSSDocSync, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWSSIssueSync, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWSSRiskSync, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWSSSync, QueueConstants.QueueID.ProjectQ)]
internal class RdsWssSyncProcessor : RDSBaseMessageProcessor
{
	private const int c_phaseHRefTransfer = -1;

	private WssSyncError m_wssSyncError;

	public RdsWssSyncProcessor(IPlatformContext context)
		: base(context)
	{
		m_wssSyncError = new WssSyncError();
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			Guid projectUID = msg2.ProjectUID;
			ReportingWssDal reportingWss = m_context.Dal.Reporting.ReportingWss;
			bool flag2 = reportingWss.ProjectWorspaceExists(projectUID);
			runRDSTransformation(msg2);
			if (m_wssSyncError.HasFormatErrors)
			{
				m_context.Error.SendEventTag(1635085689u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.WSSFormatError);
			}
			switch (m_wssSyncError.GetFinalErrorState())
			{
			case WssSyncErrorState.Success:
				if (flag2)
				{
					ReportingPostProjectWorkspaceChangedEventArgs e = new ReportingPostProjectWorkspaceChangedEventArgs(projectUID);
					try
					{
						ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectWorkspaceChanged(m_context, e);
					}
					catch (Exception ex)
					{
						m_context.Error.SendEventWithExceptionTag(1635085690u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectWorkspaceChanged", e.ToString(), ex);
					}
				}
				else
				{
					ReportingPostProjectWorkspaceCreatedEventArgs e2 = new ReportingPostProjectWorkspaceCreatedEventArgs(projectUID);
					try
					{
						ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectWorkspaceCreated(m_context, e2);
					}
					catch (Exception ex2)
					{
						m_context.Error.SendEventWithExceptionTag(1635085921u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectWorkspaceCreated", e2.ToString(), ex2);
					}
				}
				flag = true;
				break;
			case WssSyncErrorState.RetryableError:
				throw new ReportException("RDS failed while trying to sync one or more SP lists. The RDS queue message will be retried.");
			default:
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				throw new ReportException("RDS failed while trying to sync one or more SP lists. The RDS queue message will NOT be retried.");
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(1635085922u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingWSSSyncMessageFailed, msg.MessageBody.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(1635085923u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] ULS Event: ReportingWSSSyncMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(WSSSyncMessageEx wssSyncMessage)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		Guid projectUID = wssSyncMessage.ProjectUID;
		bool forceFullSync = wssSyncMessage.ForceFullSync;
		string webUrlByProjectUid = GetWebUrlByProjectUid(m_context, projectUID);
		WSSTransferMetadata wssTransferMetadata = reportingPlatformReader.GetWssTransferMetadata(m_context, projectUID, m_wssSyncError);
		if (string.IsNullOrEmpty(webUrlByProjectUid))
		{
			try
			{
				m_context.Error.SendTraceTag(1635085928u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] No SP web associated with project '{0}'. Project workspace data will be deleted from project server reporting database.", projectUID);
				DeleteWssData(projectUID, wssTransferMetadata);
			}
			catch (Exception ex)
			{
				m_context.Error.SendTraceTag(1635085944u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to delete WSS data associated with project '{0}' from project server reporting database. Error: {1}.", projectUID, ex);
				m_wssSyncError.SetRetryableLevel(0);
			}
			if (!KillSwitch.FixWSSReferenceInReportingSchemaKillSwitch_IsActivated)
			{
				try
				{
					m_context.Error.SendTraceTag(36991054u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Delete ProjectWorkspaceInternalHRef from project server reporting database.");
					SyncProjectWorkspaceInternalHRefField(projectUID, deleteHRef: true);
					return;
				}
				catch (Exception ex2)
				{
					m_context.Error.SendTraceTag(36991055u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to delete ProjectWorkspaceInternalHRef field associated with project '{0}' Error: {1}", projectUID, ex2);
					m_wssSyncError.SetRetryableLevel(0);
					return;
				}
			}
			return;
		}
		try
		{
			SPSite val = new SPSite(webUrlByProjectUid);
			try
			{
				if (val == null)
				{
					throw new ReportException("Fail to create a SPSite for the url: '" + webUrlByProjectUid + "'");
				}
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (val2 == null)
					{
						throw new ReportException("Fail to create a web for the url: " + webUrlByProjectUid);
					}
					SyncWSSData(projectUID, val2, wssTransferMetadata, forceFullSync);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(1635085925u, ULSCat.msoulscat_PS_ProjectReporting, $"[RDS] Failed to determine the SP Web associated with project '{projectUID.ToString(string.Empty, CultureInfo.InvariantCulture)}'.", PSErrorID.ReportingGetSPWebFailed, ex3.Message);
			m_context.Error.SendTraceTag(1635085926u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to determine the SP Web associated with project '{0}'. Error: {1}.", projectUID, ex3);
			m_wssSyncError.SetRetryableLevel(0);
		}
	}

	private void DeleteWssData(Guid projectUid, WSSTransferMetadata wssTransferMetadata)
	{
		ReportingWssDal reportingWss = m_context.Dal.Reporting.ReportingWss;
		try
		{
			m_context.Dal.BeginTransaction();
			reportingWss.DeleteWssData(projectUid, wssTransferMetadata);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635086183u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] WSSSyncMessage (Wss delete) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostProjectWorkspaceDeletedEventArgs e = new ReportingPostProjectWorkspaceDeletedEventArgs(projectUid);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectWorkspaceDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635086184u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectWorkspaceDeleted", e.ToString(), ex2);
		}
	}

	private void SyncWSSData(Guid projectUid, SPWeb spweb, WSSTransferMetadata wssTransferMetadata, bool forceFullSync)
	{
		try
		{
			SyncProjectWorkspaceInternalHRefField(projectUid);
		}
		catch (Exception ex)
		{
			m_context.Error.AddGeneralErrorTag(1635086185u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting ProjectWorkspaceInternalHRef field sync failed", PSErrorID.ReportingWssSyncHRefFailed, ex.Message);
			m_context.Error.SendTraceTag(1635086186u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to transfer ProjectWorkspaceInternalHRef field associated with project '{0}' to project server reporting database. Error: {1}", projectUid, ex);
			m_wssSyncError.SetRetryableLevel(-1);
		}
		foreach (WSSListMetadata wSSList in wssTransferMetadata.WSSLists)
		{
			try
			{
				SyncWSSList(projectUid, spweb, wSSList, forceFullSync);
			}
			catch (Exception ex2)
			{
				m_context.Error.AddGeneralErrorTag(1635086187u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting Wss list sync failed", PSErrorID.ReportingWssSyncListFailed, projectUid, wSSList.ListType.ToString(), ex2.Message);
				m_context.Error.SendTraceTag(1635086188u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to transfer SP list {0} associated with project '{1}' to project server reporting database. Error: {2}", wSSList.ListType, projectUid, ex2);
				m_wssSyncError.SetRetryableLevel(wSSList.ListType);
			}
			try
			{
				TransferWSSLinks(projectUid, spweb, wSSList);
			}
			catch (Exception ex3)
			{
				m_context.Error.AddGeneralErrorTag(1635086189u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting transfer WSS links failed.", PSErrorID.ReportingWssTransferLinksFailed, ex3.Message);
				m_context.Error.SendTraceTag(1635086190u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to transfer WSS object links data associated with project '{0}' to project server reporting database. Error: {1}", projectUid, ex3);
				m_wssSyncError.SetRetryableLevel(wSSList.ListType);
			}
		}
	}

	private void SyncWSSList(Guid projectUid, SPWeb spweb, WSSListMetadata wssListMetadata, bool forceFullSync)
	{
		SPList list = wssListMetadata.GetList(spweb);
		DateTime utcNow = DateTime.UtcNow;
		SPChangeToken lastQueryChangeToken = wssListMetadata.GetLastQueryChangeToken();
		SPChangeToken val = wssListMetadata.GetLastQueryChangeToken();
		if (list != null)
		{
			lastQueryChangeToken = wssListMetadata.GetLastQueryChangeToken();
			val = list.CurrentChangeToken;
			if (!forceFullSync && lastQueryChangeToken != (SPChangeToken)null && val == lastQueryChangeToken)
			{
				m_context.Error.SendTraceTag(1635086192u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, $"[RDS] Sync SP list {wssListMetadata.ListType} for project {projectUid}. The change token indicates no changes were done since the last sync. Syncing SP list skipped.");
				return;
			}
			wssListMetadata.ValidateWssListMetadata(m_context.Site.ID, projectUid, list, m_wssSyncError);
		}
		TransferWSSListData(projectUid, list, wssListMetadata, utcNow, forceFullSync, val);
	}

	private void TransferWSSListData(Guid projectUid, SPList splist, WSSListMetadata wssListMetadata, DateTime dtStartSyncTime, bool forceFullSync, SPChangeToken currentChangeToken)
	{
		ReportingWssDal reportingWss = m_context.Dal.Reporting.ReportingWss;
		if (splist == null)
		{
			reportingWss.DeleteWssListData(projectUid, wssListMetadata);
			return;
		}
		using WSSDataTransfer wSSDataTransfer = new WSSDataTransfer(m_context, m_wssSyncError);
		try
		{
			wSSDataTransfer.BuildTransferData(projectUid, splist, wssListMetadata, forceFullSync, out var syncWasIncremental, out var syncItemsCount);
			m_context.Dal.BeginTransaction();
			reportingWss.TransferData(wSSDataTransfer.CommandDescriptionArray, wSSDataTransfer.TransferElementArray);
			reportingWss.SaveTransferResults(projectUid, wssListMetadata.ListType, splist.ID, dtStartSyncTime, ((object)currentChangeToken).ToString(), syncItemsCount, syncWasIncremental);
			m_context.Dal.CommitTransaction();
			reportingWss.SaveTransferTime(projectUid, wssListMetadata.ListType, (int)(DateTime.UtcNow - dtStartSyncTime).TotalMilliseconds, syncWasIncremental);
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635086193u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] WSSSyncMessage (Wss data) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SyncProjectWorkspaceInternalHRefField(Guid projectUid, bool deleteHRef = false)
	{
		ReportingProjectDal reportingProject = m_context.Dal.Reporting.ReportingProject;
		string projectWorkspaceInternalHRef = string.Empty;
		if (!deleteHRef)
		{
			Reporting reporting = new Reporting(m_context);
			projectWorkspaceInternalHRef = reporting.GetProjectWorkspaceInternalHRef(projectUid);
		}
		try
		{
			m_context.Dal.BeginTransaction();
			reportingProject.UpdateProjectWorkspaceInternalHRef(projectUid, projectWorkspaceInternalHRef);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void TransferWSSLinks(Guid projectUid, SPWeb spweb, WSSListMetadata wssListMetadata)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		int objectTypeId = GetObjectTypeId((PWSListTemplateType)wssListMetadata.ListType);
		if (objectTypeId == -1)
		{
			m_context.Error.SendTraceTag(2405396u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.VerboseEx, "[RDS] Attempting to sync type {1}, Project Server doesn't sync this type, skipping", wssListMetadata.ListType);
			return;
		}
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		ReportingWssDal reportingWss = m_context.Dal.Reporting.ReportingWss;
		bool deleteReferencingItems = false;
		ReportingWSSObjectLinkDataSet wssObjectLinkData;
		if (wssListMetadata.ListType == 1104)
		{
			try
			{
				wssObjectLinkData = reportingPlatformReader.GetWSSObjectLink(projectUid, wssListMetadata.ListType);
			}
			catch (Exception ex)
			{
				m_wssSyncError.SetRetryableLevel(wssListMetadata.ListType);
				throw new ReportException("Failed to read the WSS object links from the published database. Project UID='" + projectUid, ex);
			}
			try
			{
				m_context.Dal.BeginTransaction();
				reportingWss.UpdateWSSObjectLinkData(projectUid, objectTypeId, wssObjectLinkData, deleteReferencingItems);
				m_context.Dal.CommitTransaction();
				return;
			}
			catch (Exception ex2)
			{
				m_context.Error.SendTraceTag(1635086194u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] WSSSyncMessage (link data) failed. The operation will be rolled back. Error: {0}", ex2);
				m_context.Dal.RollbackTransaction();
				throw;
			}
		}
		wssObjectLinkData = new ReportingWSSObjectLinkDataSet();
		SPList splist = wssListMetadata.GetList(spweb);
		if (splist == null)
		{
			deleteReferencingItems = true;
		}
		if (splist != null)
		{
			if (!splist.Fields.Contains(SPBuiltInFieldId.RelatedItems))
			{
				return;
			}
			SPQuery val = new SPQuery();
			val.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"UniqueId\"/><FieldRef Name=\"RelatedItems\"/>";
			val.ViewAttributes = "Scope=\"Recursive\"";
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(splist, val, delegate(SPListItem li)
			{
				//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b8: Expected I4, but got Unknown
				//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Expected I4, but got Unknown
				//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d6: Expected O, but got Unknown
				if (li[SPBuiltInFieldId.RelatedItems] == null)
				{
					return;
				}
				IEnumerable<ProjectOlpDataTransform.SerializedItem> enumerable = null;
				string text = li[SPBuiltInFieldId.RelatedItems].ToString();
				try
				{
					enumerable = new JavaScriptSerializer().Deserialize<IEnumerable<ProjectOlpDataTransform.SerializedItem>>(text);
				}
				catch (ArgumentException ex4)
				{
					m_context.Error.SendTraceTag(1635086191u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] SP List Item [WebId={0}, ListId={1}, ItemId={2}] threw an ArgumentException while deserializing \"{3}\", skipping this item. Exception was: {4}", spweb.ID, splist.ID, ((SPItem)li).ID, text, ex4);
					return;
				}
				catch (InvalidOperationException ex5)
				{
					m_context.Error.SendTraceTag(2762259u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] SP List Item [WebId={0}, ListId={1}, ItemId={2}] threw an InvalidOperationException while deserializing \"{3}\", skipping this item. Exception was: {4}", spweb.ID, splist.ID, ((SPItem)li).ID, text, ex5);
					return;
				}
				foreach (ProjectOlpDataTransform.SerializedItem item in enumerable)
				{
					Guid guid = (item.WebId.HasValue ? item.WebId.Value : spweb.ID);
					try
					{
						SPWeb val2 = spweb.Site.OpenWeb(guid);
						try
						{
							SPList val3 = null;
							if (!item.ListId.HasValue)
							{
								val3 = splist;
							}
							else
							{
								foreach (SPList item2 in (SPBaseCollection)val2.Lists)
								{
									SPList val4 = item2;
									if (val4.ID == item.ListId.Value)
									{
										val3 = val4;
										break;
									}
								}
							}
							if (val3 == null)
							{
								m_context.Error.SendTraceTag(2421441u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] SP list {text} not found in the project workspace associated with project '{projectUid}'. It was likely deleted. Skipping the list item...");
							}
							else
							{
								SPListItem val5 = null;
								try
								{
									val5 = val3.GetItemById(item.ItemId);
								}
								catch (ArgumentException)
								{
								}
								if (val5 == null)
								{
									m_context.Error.SendTraceTag(2421442u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] SP list item [ListId={val3.ID}, ItemId={item.ItemId}] not found in the project workspace associated with project '{projectUid}'. It was likely deleted. Skipping the list item...");
								}
								else if (!(val3.ParentWeb.GetProperty((object)"MSPWAPROJUID") is string input))
								{
									m_context.Error.SendTraceTag(2495057u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format("[RDS] SP Web [WebId={0}] does not have a Project Uid Property (e.g. {1})... skipping", spweb.ID, "MSPWAPROJUID"));
								}
								else
								{
									Guid object2ProjectUID = Guid.Parse(input);
									ReportingWSSObjectLinkDataSet.WSSObjectLinkDataRow wSSObjectLinkDataRow = wssObjectLinkData.WSSObjectLinkData.NewWSSObjectLinkDataRow();
									wSSObjectLinkDataRow.Object1ProjectItemUID = li.UniqueId;
									wSSObjectLinkDataRow.Object1ProjectUID = projectUid;
									wSSObjectLinkDataRow.Object1SPItemID = ((SPItem)li).ID;
									wSSObjectLinkDataRow.Object1Type = GetObjectTypeId((PWSListTemplateType)splist.BaseTemplate);
									wSSObjectLinkDataRow.Object2ProjectItemUID = val5.UniqueId;
									wSSObjectLinkDataRow.Object2ProjectUID = object2ProjectUID;
									wSSObjectLinkDataRow.Object2SPItemID = ((SPItem)val5).ID;
									wSSObjectLinkDataRow.Object2Type = GetObjectTypeId((PWSListTemplateType)val3.BaseTemplate);
									wSSObjectLinkDataRow.RelationshipTypeID = 1;
									if (wSSObjectLinkDataRow.Object1Type != -1 && wSSObjectLinkDataRow.Object2Type != -1)
									{
										wssObjectLinkData.WSSObjectLinkData.AddWSSObjectLinkDataRow(wSSObjectLinkDataRow);
									}
								}
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (FileNotFoundException)
					{
						m_context.Error.SendTraceTag(2421443u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] SP Web {text} not found in the project workspace associated with project '{projectUid}'. Skip syncing the SP list");
					}
				}
			}, null);
		}
		try
		{
			m_context.Dal.BeginTransaction();
			reportingWss.UpdateWSSObjectLinkData(projectUid, objectTypeId, wssObjectLinkData, deleteReferencingItems);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex3)
		{
			m_context.Error.SendTraceTag(2458128u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] WSSSyncMessage (link data) failed. The operation will be rolled back. Error: {0}", ex3);
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private static int GetObjectTypeId(PWSListTemplateType type)
	{
		switch (type)
		{
		case PWSListTemplateType.Commitments:
			return 6;
		case PWSListTemplateType.Documents:
			return 3;
		case PWSListTemplateType.Issues:
			return 4;
		case PWSListTemplateType.Risks:
			return 5;
		case PWSListTemplateType.TasksWithTimeline:
		case PWSListTemplateType.Tasks:
			return 2;
		default:
			return -1;
		}
	}

	internal static string GetWebUrlByProjectUid(IPlatformContext context, Guid projectUid)
	{
		Admin admin = new Admin(context);
		if (!admin.TryGetServerRootURL(projectUid, out var wssServerRootUrl, out var webName))
		{
			return string.Empty;
		}
		try
		{
			return new Uri(wssServerRootUrl + "/" + webName).ToString();
		}
		catch (UriFormatException)
		{
			return string.Empty;
		}
	}

	private static bool GetMessage(object msgBody, out WSSSyncMessageEx msg)
	{
		msg = msgBody as WSSSyncMessageEx;
		return msg != null;
	}
}
