using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024DB RID: 9435
	internal class SPWinOEWSSService : SPWorkflowExternalDataExchangeService, ISharePointService, IWorkflowModificationService, IListItemService, IWorkflowWebProvider, IListItemByKeyService
	{
		// Token: 0x0601711F RID: 94495 RVA: 0x008CBA34 File Offset: 0x008C9C34
		public SPWinOEWSSService()
		{
			this.RunAsUser = SPWorkflowUserContext.Default;
		}

		// Token: 0x06017120 RID: 94496 RVA: 0x008CBA44 File Offset: 0x008C9C44
		internal static string MakeFilterString(Guid instanceId, Guid taskId)
		{
			string text = "<Where>";
			string text2 = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";
			if (taskId != Guid.Empty)
			{
				string text3 = text;
				text = string.Concat(new string[]
				{
					text3,
					"<Eq><FieldRef ID=\"",
					SPBuiltInFieldId.GUID.ToString("B"),
					"\"/><Value Type=\"Guid\">",
					taskId.ToString(),
					"</Value></Eq>"
				});
			}
			else
			{
				string text4 = text;
				text = string.Concat(new string[]
				{
					text4,
					"<Eq><FieldRef ID=\"",
					SPBuiltInFieldId.WorkflowInstanceID.ToString("B"),
					"\"/><Value Type=\"Guid\">",
					instanceId.ToString(),
					"</Value></Eq>"
				});
				text2 = "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";
			}
			text += "</Where>";
			return text + text2;
		}

		// Token: 0x06017121 RID: 94497 RVA: 0x008CBB35 File Offset: 0x008C9D35
		internal static SPUser GetUserByLogin(SPWeb web, string userString)
		{
			return web.SiteUsers.GetByLoginNoThrow(userString);
		}

		// Token: 0x06017122 RID: 94498 RVA: 0x008CBB44 File Offset: 0x008C9D44
		internal static SPGroup GetGroup(SPWeb web, string groupString)
		{
			SPGroup spgroup = null;
			try
			{
				spgroup = web.SiteGroups[groupString];
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454034U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			return spgroup;
		}

		// Token: 0x06017123 RID: 94499 RVA: 0x008CBB9C File Offset: 0x008C9D9C
		internal static void AddHistoryItem(SPWorkflow wf, IPendingWork wb, SPWorkflowExternalDataExchangeService.BatchOperation method, SPWorkflowHistoryEventType eventId, TimeSpan duration, string outcome, string description, string otherData)
		{
			SPWinOEWSSService.AddHistoryItem(wf, wb, method, eventId, -1, duration, outcome, description, otherData);
		}

		// Token: 0x06017124 RID: 94500 RVA: 0x008CBBBC File Offset: 0x008C9DBC
		internal static void AddHistoryItem(SPWorkflow wf, IPendingWork wb, SPWorkflowExternalDataExchangeService.BatchOperation method, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData)
		{
			if (userId < 0)
			{
				userId = wf.ParentWeb.CurrentUser.ID;
			}
			SPListItem splistItem = SPWorkflow.CreateHistoryEventBatchable(wf.InstanceId, wf.ParentAssociation.Id, wf.ParentAssociation.BaseId, wf.HistoryList, (int)eventId, null, wf.ListId, wf.ItemId, wf.MeetingWorkspaceInstanceId, userId, duration, outcome, description, otherData);
			object[] array = new object[] { splistItem };
			SPWinOeHostServices.CurrentBatch.Add(wb, new SPPendingWork(method, array));
		}

		// Token: 0x06017125 RID: 94501 RVA: 0x008CBC44 File Offset: 0x008C9E44
		public void LogToHistoryList(Guid workflowId, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData)
		{
			SPWinOEWSSService.AddHistoryItem(base.CurrentWorkflow, base.PendingWorkBatch, new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOEWSSService.CommitHistoryItem), eventId, userId, duration, outcome, description, otherData);
		}

		// Token: 0x06017126 RID: 94502 RVA: 0x008CBC78 File Offset: 0x008C9E78
		internal static void CommitHistoryItem(Transaction txn, params object[] transData)
		{
			try
			{
				SPListItem splistItem = transData[0] as SPListItem;
				splistItem.Update();
				SQM.DpIncrementOne(SQMDP.DATAID_WFLOWHISTORYITEMSCREATED);
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017127 RID: 94503 RVA: 0x008CBCC0 File Offset: 0x008C9EC0
		public void SetState(Guid workflowId, int index, int state)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			base.CurrentWorkflow.SetIStatus(index, state);
		}

		// Token: 0x06017128 RID: 94504 RVA: 0x008CBCD8 File Offset: 0x008C9ED8
		public void SendEmail(Guid workflowId, bool includeStatus, StringDictionary headers, string body)
		{
			try
			{
				SPWorkflow currentWorkflow = base.CurrentWorkflow;
				SPWeb parentWeb = currentWorkflow.ParentWeb;
				if (string.IsNullOrEmpty(headers["to"]) && string.IsNullOrEmpty(headers["cc"]) && string.IsNullOrEmpty(headers["bcc"]))
				{
					if (parentWeb != null)
					{
						this.LogError("", SPResource.GetString(parentWeb.LanguageCulture, "WorkflowSendEmailInvalidRecipients", new object[0]));
					}
				}
				else
				{
					if (includeStatus)
					{
						using (new ThreadCultureScope(parentWeb))
						{
							string @string = SPResource.GetString("DirectionDirValue", new object[0]);
							string text = headers["subject"];
							string text2 = parentWeb.Url + "/" + currentWorkflow.StatusUrl;
							string text3 = parentWeb.Url + currentWorkflow.TaskList.DefaultViewUrl;
							body = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowChannelEmailHeader", new object[0]), new object[] { @string, text, text2, text3, body });
						}
					}
					object[] array = new object[] { parentWeb, headers, body };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(null, new PostProcess(this.CommitSendEmail), array));
				}
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049842U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454035U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x06017129 RID: 94505 RVA: 0x008CBEC8 File Offset: 0x008CA0C8
		public void UpdateAllTasks(Guid workflowId, SPWorkflowTaskProperties properties)
		{
			try
			{
				SPWorkflow currentWorkflow = base.CurrentWorkflow;
				ITaskService taskService = base.ParentCollection[typeof(ITaskService)] as ITaskService;
				SPWinOETaskService spwinOETaskService = (SPWinOETaskService)taskService;
				SPWorkflowTaskCollection tasks = currentWorkflow.Tasks;
				if (properties.DueDate == DateTime.MinValue)
				{
					properties.ExtendedProperties[SPBuiltInFieldId.TaskDueDate] = null;
				}
				foreach (object obj in tasks)
				{
					SPWorkflowTask spworkflowTask = (SPWorkflowTask)obj;
					object obj2 = spworkflowTask[SPBuiltInFieldId.GUID];
					object obj3 = spworkflowTask[SPBuiltInFieldId.Completed];
					if ((!(obj3 is bool) || !(bool)obj3) && (!(obj3 is string) || !((string)obj3 == "TRUE")) && (!(obj3 is string) || !((string)obj3 == "1")) && (!(obj3 is int) || (int)obj3 != 1))
					{
						Guid guid;
						if (obj2 is string)
						{
							guid = new Guid((string)spworkflowTask[SPBuiltInFieldId.GUID]);
						}
						else
						{
							if (!(obj2 is Guid))
							{
								break;
							}
							guid = (Guid)obj2;
						}
						spwinOETaskService.UpdateTaskInternal(guid, properties, true, false, null);
					}
				}
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049843U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454036U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x0601712A RID: 94506 RVA: 0x008CC0B8 File Offset: 0x008CA2B8
		public void InitializeWorkflow(Guid workflowId)
		{
		}

		// Token: 0x0601712B RID: 94507 RVA: 0x008CC0BC File Offset: 0x008CA2BC
		private void CommitSendEmail(params object[] transData)
		{
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommitSendEmail for Workflow 2010", TaggingUtilities.ReserveTag(19994657U), TaggingUtilities.ReserveTag(19994658U), TaggingUtilities.ReserveTag(19994659U), SPLogType.Engagement, null))
			{
				try
				{
					SPWeb spweb = transData[0] as SPWeb;
					StringDictionary stringDictionary = transData[1] as StringDictionary;
					stringDictionary["From"] = this.EncodeEmailAddress(spweb.Site.WebApplication, spweb.Title);
					string text = (string)transData[2];
					flag = SPUtility.SendEmail(spweb, stringDictionary, text);
					if (flag)
					{
						spreliabilityMonitor.Success(null);
					}
					ULS.SendTraceTag(3540894U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Completed CommitSendEmail with success: {0}", new object[] { flag });
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994688U), ex, null);
					ULS.SendTraceTag(3540895U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to commit send email with exception {0}", new object[] { ex });
				}
				if (!flag)
				{
					try
					{
						SPWeb spweb2 = transData[0] as SPWeb;
						if (spweb2 != null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994689U), "WorkflowSendEmailError", null);
							this.LogError("", SPResource.GetString(new CultureInfo((int)spweb2.Language, false), "WorkflowSendEmailError", new object[0]));
							this.LogError("", string.Format(CultureInfo.InvariantCulture, SPResource.GetString(new CultureInfo((int)spweb2.Language, false), "WorkflowErrorMoreInfoLink", new object[0]), new object[] { "http://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }));
						}
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994690U), ex2, null);
					}
				}
			}
		}

		// Token: 0x0601712C RID: 94508 RVA: 0x008CC2BC File Offset: 0x008CA4BC
		private string EncodeEmailAddress(SPWebApplication webApp, string friendlyName)
		{
			Encoding encoding = Encoding.UTF8;
			string outboundMailSenderAddress = webApp.OutboundMailSenderAddress;
			if (string.IsNullOrEmpty(friendlyName))
			{
				return outboundMailSenderAddress;
			}
			try
			{
				encoding = Encoding.GetEncoding(webApp.OutboundMailCodePage);
			}
			catch (Exception ex)
			{
				encoding = Encoding.UTF8;
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454037U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			return string.Concat(new string[]
			{
				"\"=?",
				encoding.WebName,
				"?B?",
				Convert.ToBase64String(encoding.GetBytes(friendlyName)),
				"?=\" <",
				outboundMailSenderAddress,
				">"
			});
		}

		// Token: 0x0601712D RID: 94509 RVA: 0x008CC378 File Offset: 0x008CA578
		public void EnableWorkflowModificationOfType(Guid modificationId, Guid modificationTypeId, string contextData, string nameFormatData)
		{
			try
			{
				SPWorkflow currentWorkflow = base.CurrentWorkflow;
				SPWorkflowModification spworkflowModification = currentWorkflow.Modifications[modificationId];
				if (spworkflowModification == null)
				{
					throw new SPException();
				}
				currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(spworkflowModification.SubscriptionId, spworkflowModification.Id, modificationTypeId, contextData, nameFormatData));
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049844U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454038U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x0601712E RID: 94510 RVA: 0x008CC428 File Offset: 0x008CA628
		public void EnableWorkflowModification(Guid modificationId, string contextData)
		{
			try
			{
				SPWorkflow currentWorkflow = base.CurrentWorkflow;
				SPWorkflowModification spworkflowModification = currentWorkflow.Modifications[modificationId];
				if (spworkflowModification == null)
				{
					throw new SPException();
				}
				currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(spworkflowModification.SubscriptionId, spworkflowModification.Id, spworkflowModification.Id, contextData, string.Empty));
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(2003725926U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454039U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x0601712F RID: 94511 RVA: 0x008CC4E0 File Offset: 0x008CA6E0
		public override void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem)
		{
			if (eventType != typeof(IWorkflowModificationService) && eventType != typeof(IListItemService) && eventType != typeof(ISharePointService))
			{
				return;
			}
			SPWorkflowActivationProperties spworkflowActivationProperties = null;
			try
			{
				if (eventName != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a37-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a37-1 = new Dictionary<string, int>(13)
						{
							{ "OnWorkflowActivated", 0 },
							{ "OnWorkflowModified", 1 },
							{ "OnWorkflowItemChanged", 2 },
							{ "OnWorkflowItemDeleted", 3 },
							{ "OnItemCreated", 4 },
							{ "OnItemChanged", 5 },
							{ "OnItemDeleted", 6 },
							{ "OnItemCheckedIn", 7 },
							{ "OnItemCheckedOut", 8 },
							{ "OnItemUncheckedOut", 9 },
							{ "OnItemAttachmentAdded", 10 },
							{ "OnItemAttachmentDeleted", 11 },
							{ "OnItemFileMoved", 12 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a37-1.TryGetValue(eventName, out num))
					{
						ExternalDataEventArgs e;
						switch (num)
						{
						case 0:
							spworkflowActivationProperties = new SPWorkflowActivationProperties(workflow, (string)eventData[0], eventData[1]);
							if (!string.IsNullOrEmpty((string)eventData[2]))
							{
								spworkflowActivationProperties.AssociationData = (string)eventData[2];
							}
							e = new SPActivationEventArgs(workflow.InstanceId, spworkflowActivationProperties);
							goto IL_0203;
						case 1:
							e = new SPModificationEventArgs((Guid)eventData[0], (string)eventData[1], (string)eventData[2]);
							goto IL_0203;
						case 2:
						case 3:
							e = new SPItemEventArgs((Guid)eventData[0], (Hashtable)eventData[1], (Hashtable)eventData[2]);
							goto IL_0203;
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
						case 9:
						case 10:
						case 11:
						case 12:
							e = new SPListItemServiceEventArgs((Guid)eventData[0], (Guid)eventData[1], (int)eventData[2], (string)eventData[3], (Hashtable)eventData[4], (Hashtable)eventData[5]);
							goto IL_0203;
						}
						goto IL_0148;
						IL_0203:
						e.InstanceId = workflow.InstanceId;
						e.WorkHandler = workHandler;
						e.WorkItem = workItem;
						e.Identity = identity;
						switch (eventName)
						{
						case "OnWorkflowActivated":
							if (this.OnWorkflowActivated != null)
							{
								this.OnWorkflowActivated(null, (SPActivationEventArgs)e);
							}
							break;
						case "OnWorkflowModified":
							if (this.OnWorkflowModified != null)
							{
								this.OnWorkflowModified(null, (SPModificationEventArgs)e);
							}
							break;
						case "OnWorkflowItemChanged":
							if (this.OnWorkflowItemChanged != null)
							{
								this.OnWorkflowItemChanged(null, (SPItemEventArgs)e);
							}
							break;
						case "OnWorkflowItemDeleted":
							if (this.OnWorkflowItemDeleted != null)
							{
								this.OnWorkflowItemDeleted(null, (SPItemEventArgs)e);
							}
							break;
						case "OnItemCreated":
							if (this.OnItemCreated != null)
							{
								this.OnItemCreated(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemChanged":
							if (this.OnItemChanged != null)
							{
								this.OnItemChanged(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemDeleted":
							if (this.OnItemDeleted != null)
							{
								this.OnItemDeleted(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemCheckedIn":
							if (this.OnItemCheckedIn != null)
							{
								this.OnItemCheckedIn(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemCheckedOut":
							if (this.OnItemCheckedOut != null)
							{
								this.OnItemCheckedOut(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemUncheckedOut":
							if (this.OnItemUncheckedOut != null)
							{
								this.OnItemUncheckedOut(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemAttachmentAdded":
							if (this.OnItemAttachmentAdded != null)
							{
								this.OnItemAttachmentAdded(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemAttachmentDeleted":
							if (this.OnItemAttachmentDeleted != null)
							{
								this.OnItemAttachmentDeleted(null, (SPListItemServiceEventArgs)e);
							}
							break;
						case "OnItemFileMoved":
							if (this.OnItemFileMoved != null)
							{
								this.OnItemFileMoved(null, (SPListItemServiceEventArgs)e);
							}
							break;
						}
					}
				}
				IL_0148:;
			}
			finally
			{
				if (spworkflowActivationProperties != null)
				{
					spworkflowActivationProperties.Dispose();
				}
			}
		}

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06017130 RID: 94512 RVA: 0x008CC9F0 File Offset: 0x008CABF0
		// (remove) Token: 0x06017131 RID: 94513 RVA: 0x008CCA28 File Offset: 0x008CAC28
		public event EventHandler<SPActivationEventArgs> OnWorkflowActivated;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06017132 RID: 94514 RVA: 0x008CCA60 File Offset: 0x008CAC60
		// (remove) Token: 0x06017133 RID: 94515 RVA: 0x008CCA98 File Offset: 0x008CAC98
		public event EventHandler<SPModificationEventArgs> OnWorkflowModified;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06017134 RID: 94516 RVA: 0x008CCAD0 File Offset: 0x008CACD0
		// (remove) Token: 0x06017135 RID: 94517 RVA: 0x008CCB08 File Offset: 0x008CAD08
		public event EventHandler<SPItemEventArgs> OnWorkflowItemChanged;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06017136 RID: 94518 RVA: 0x008CCB40 File Offset: 0x008CAD40
		// (remove) Token: 0x06017137 RID: 94519 RVA: 0x008CCB78 File Offset: 0x008CAD78
		public event EventHandler<SPItemEventArgs> OnWorkflowItemDeleted;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06017138 RID: 94520 RVA: 0x008CCBB0 File Offset: 0x008CADB0
		// (remove) Token: 0x06017139 RID: 94521 RVA: 0x008CCBE8 File Offset: 0x008CADE8
		public event EventHandler<SPListItemServiceEventArgs> OnItemCreated;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x0601713A RID: 94522 RVA: 0x008CCC20 File Offset: 0x008CAE20
		// (remove) Token: 0x0601713B RID: 94523 RVA: 0x008CCC58 File Offset: 0x008CAE58
		public event EventHandler<SPListItemServiceEventArgs> OnItemChanged;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x0601713C RID: 94524 RVA: 0x008CCC90 File Offset: 0x008CAE90
		// (remove) Token: 0x0601713D RID: 94525 RVA: 0x008CCCC8 File Offset: 0x008CAEC8
		public event EventHandler<SPListItemServiceEventArgs> OnItemDeleted;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x0601713E RID: 94526 RVA: 0x008CCD00 File Offset: 0x008CAF00
		// (remove) Token: 0x0601713F RID: 94527 RVA: 0x008CCD38 File Offset: 0x008CAF38
		public event EventHandler<SPListItemServiceEventArgs> OnItemCheckedIn;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06017140 RID: 94528 RVA: 0x008CCD70 File Offset: 0x008CAF70
		// (remove) Token: 0x06017141 RID: 94529 RVA: 0x008CCDA8 File Offset: 0x008CAFA8
		public event EventHandler<SPListItemServiceEventArgs> OnItemCheckedOut;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06017142 RID: 94530 RVA: 0x008CCDE0 File Offset: 0x008CAFE0
		// (remove) Token: 0x06017143 RID: 94531 RVA: 0x008CCE18 File Offset: 0x008CB018
		public event EventHandler<SPListItemServiceEventArgs> OnItemUncheckedOut;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06017144 RID: 94532 RVA: 0x008CCE50 File Offset: 0x008CB050
		// (remove) Token: 0x06017145 RID: 94533 RVA: 0x008CCE88 File Offset: 0x008CB088
		public event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentAdded;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06017146 RID: 94534 RVA: 0x008CCEC0 File Offset: 0x008CB0C0
		// (remove) Token: 0x06017147 RID: 94535 RVA: 0x008CCEF8 File Offset: 0x008CB0F8
		public event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentDeleted;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06017148 RID: 94536 RVA: 0x008CCF30 File Offset: 0x008CB130
		// (remove) Token: 0x06017149 RID: 94537 RVA: 0x008CCF68 File Offset: 0x008CB168
		public event EventHandler<SPListItemServiceEventArgs> OnItemFileMoved;

		// Token: 0x0601714A RID: 94538 RVA: 0x008CCFA0 File Offset: 0x008CB1A0
		private object GetPredicate(ICollection<CorrelationProperty> predicates, string name)
		{
			foreach (CorrelationProperty correlationProperty in predicates)
			{
				if (correlationProperty.Name == name)
				{
					return correlationProperty.Value;
				}
			}
			return null;
		}

		// Token: 0x0601714B RID: 94539 RVA: 0x008CCFFC File Offset: 0x008CB1FC
		public override void CreateSubscription(MessageEventSubscription sub)
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			string fullName = typeof(SPWinOEItemEventReceiver).FullName;
			string text = typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString();
			bool flag = false;
			string methodName;
			if ((methodName = sub.MethodName) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a53-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a53-1 = new Dictionary<string, int>(12)
					{
						{ "OnWorkflowModified", 0 },
						{ "OnWorkflowItemChanged", 1 },
						{ "OnWorkflowItemDeleted", 2 },
						{ "OnItemCreated", 3 },
						{ "OnItemChanged", 4 },
						{ "OnItemDeleted", 5 },
						{ "OnItemCheckedIn", 6 },
						{ "OnItemCheckedOut", 7 },
						{ "OnItemUncheckedOut", 8 },
						{ "OnItemAttachmentAdded", 9 },
						{ "OnItemAttachmentDeleted", 10 },
						{ "OnItemFileMoved", 11 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6016a53-1.TryGetValue(methodName, out num))
				{
					SPList splist;
					SPEventReceiverType speventReceiverType;
					int num2;
					switch (num)
					{
					case 0:
					{
						Guid guid3 = (Guid)this.GetPredicate(sub.CorrelationProperties, "modificationId");
						currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(sub.SubscriptionId, guid3, guid3, string.Empty, string.Empty));
						return;
					}
					case 1:
						splist = currentWorkflow.ParentList;
						speventReceiverType = SPEventReceiverType.ItemUpdated;
						num2 = currentWorkflow.ParentItem.ID;
						guid2 = SPUtility.ObjectToGuid(currentWorkflow.ParentItem[SPBuiltInFieldId.GUID]);
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "workflowId");
						break;
					case 2:
						splist = currentWorkflow.ParentList;
						speventReceiverType = SPEventReceiverType.ItemDeleted;
						num2 = currentWorkflow.ParentItem.ID;
						guid2 = SPUtility.ObjectToGuid(currentWorkflow.ParentItem[SPBuiltInFieldId.GUID]);
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "workflowId");
						break;
					case 3:
						speventReceiverType = SPEventReceiverType.ItemAdded;
						num2 = -1;
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						guid2 = guid;
						flag = true;
						break;
					case 4:
						speventReceiverType = SPEventReceiverType.ItemUpdated;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 5:
						speventReceiverType = SPEventReceiverType.ItemDeleted;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 6:
						speventReceiverType = SPEventReceiverType.ItemCheckedIn;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 7:
						speventReceiverType = SPEventReceiverType.ItemCheckedOut;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 8:
						speventReceiverType = SPEventReceiverType.ItemUncheckedOut;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 9:
						speventReceiverType = SPEventReceiverType.ItemAttachmentAdded;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 10:
						speventReceiverType = SPEventReceiverType.ItemAttachmentDeleted;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					case 11:
						speventReceiverType = SPEventReceiverType.ItemFileMoved;
						num2 = (int)this.GetPredicate(sub.CorrelationProperties, "itemId");
						num2 = ((num2 <= 0) ? (-1) : num2);
						splist = currentWorkflow.ParentWeb.Lists[(Guid)this.GetPredicate(sub.CorrelationProperties, "listId")];
						guid = (Guid)this.GetPredicate(sub.CorrelationProperties, "id");
						if (num2 != -1)
						{
							guid2 = guid;
						}
						break;
					default:
						return;
					}
					flag = flag && splist != null && num2 == -1;
					SPEventReceiverDefinition speventReceiverDefinition = SPWinOEItemEventReceiver.CreateListItemSubscription(sub.SubscriptionId, currentWorkflow, splist, sub.InterfaceType.GUID, guid, guid2, Guid.Empty, speventReceiverType, text, fullName, sub.MethodName, num2, flag);
					object[] array = new object[] { speventReceiverDefinition };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array));
					return;
				}
			}
		}

		// Token: 0x0601714C RID: 94540 RVA: 0x008CD6AC File Offset: 0x008CB8AC
		public override void DeleteSubscription(Guid subID)
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			if (currentWorkflow.Modifications.DeleteInternal(subID))
			{
				return;
			}
			object[] array = new object[] { currentWorkflow.EventReceivers[subID] };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitDeleteSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array));
		}

		// Token: 0x0601714D RID: 94541 RVA: 0x008CD708 File Offset: 0x008CB908
		private SPWeb GetWebForListItemService()
		{
			SPWorkflowAssociation parentAssociation = base.CurrentWorkflow.ParentAssociation;
			if (parentAssociation == null)
			{
				throw new ArgumentNullException();
			}
			if (parentAssociation.IsDeclarative)
			{
				SPWeb web = this.Web;
				base.CurrentWorkflow.OnDirtyEventReceivers += web.Lists.SetListsStateAsDirty;
				return web;
			}
			return base.CurrentWorkflow.ParentWeb;
		}

		// Token: 0x17006E6D RID: 28269
		// (get) Token: 0x0601714E RID: 94542 RVA: 0x008CD762 File Offset: 0x008CB962
		private Hashtable ListItemCache
		{
			get
			{
				if (SPWinOEWSSService.s_listItemCache == null)
				{
					SPWinOEWSSService.s_listItemCache = new Hashtable();
				}
				return SPWinOEWSSService.s_listItemCache;
			}
		}

		// Token: 0x17006E6E RID: 28270
		// (get) Token: 0x0601714F RID: 94543 RVA: 0x008CD77A File Offset: 0x008CB97A
		private HashSet<Guid> DirtyListIds
		{
			get
			{
				if (SPWinOEWSSService.s_dirtyListIds == null)
				{
					SPWinOEWSSService.s_dirtyListIds = new HashSet<Guid>();
				}
				return SPWinOEWSSService.s_dirtyListIds;
			}
		}

		// Token: 0x06017150 RID: 94544 RVA: 0x008CD792 File Offset: 0x008CB992
		private void ClearListItemCache()
		{
			this.ListItemCache.Clear();
		}

		// Token: 0x06017151 RID: 94545 RVA: 0x008CD79F File Offset: 0x008CB99F
		private void ClearDirtyListIds()
		{
			if (SPWinOEWSSService.s_dirtyListIds != null)
			{
				SPWinOEWSSService.s_dirtyListIds.Clear();
			}
		}

		// Token: 0x06017152 RID: 94546 RVA: 0x008CD7B2 File Offset: 0x008CB9B2
		private string KeyOfListItem(Guid listId, SPItemKey itemKey)
		{
			return listId.ToString() + itemKey.Key;
		}

		// Token: 0x06017153 RID: 94547 RVA: 0x008CD7CC File Offset: 0x008CB9CC
		private void AddListItemToCache(Guid listId, SPItemKey itemKey, SPWinOEWSSService.ListItemRecord itemRecord)
		{
			this.ListItemCache.Add(this.KeyOfListItem(listId, itemKey), itemRecord);
		}

		// Token: 0x06017154 RID: 94548 RVA: 0x008CD7E2 File Offset: 0x008CB9E2
		private SPWinOEWSSService.ListItemRecord GetListItemFromCache(Guid listId, SPItemKey itemKey)
		{
			return this.ListItemCache[this.KeyOfListItem(listId, itemKey)] as SPWinOEWSSService.ListItemRecord;
		}

		// Token: 0x06017155 RID: 94549 RVA: 0x008CD7FC File Offset: 0x008CB9FC
		private SPWinOEWSSService.ListItemRecord RetrieveListItem(SPWeb web, Guid id, Guid listId, int itemId, bool allowCreate)
		{
			return this.RetrieveListItem(web, id, listId, new SPItemKey(itemId), allowCreate);
		}

		// Token: 0x06017156 RID: 94550 RVA: 0x008CD810 File Offset: 0x008CBA10
		private SPWinOEWSSService.ListItemRecord RetrieveListItem(SPWeb web, Guid id, Guid listId, SPItemKey itemKey, bool allowCreate)
		{
			bool flag = allowCreate;
			if (!SPItemKey.IsEmpty(itemKey))
			{
				SPWinOEWSSService.ListItemRecord listItemRecord = this.GetListItemFromCache(listId, itemKey);
				if (listItemRecord != null)
				{
					return listItemRecord;
				}
			}
			SPList splist = web.Lists[listId];
			SPListItem splistItem = null;
			if (!SPItemKey.IsEmpty(itemKey))
			{
				if (!splist.HasExternalDataSource && itemKey.Id > 0)
				{
					splistItem = splist.GetItemById(itemKey.Id);
				}
				else if (splist.HasExternalDataSource)
				{
					splistItem = splist.AddItem();
				}
			}
			if (splistItem == null && allowCreate)
			{
				if (splist.HasExternalDataSource)
				{
					itemKey = new SPItemKey(Guid.NewGuid().ToString());
					splistItem = splist.AddItem();
				}
				else
				{
					int reservedItemId = base.CurrentWorkflow.GetReservedItemId(splist, id);
					splistItem = splist.AddItem();
					if (reservedItemId != -1)
					{
						splistItem[SPBuiltInFieldId.ID] = reservedItemId;
					}
					if (splist.Fields.ContainsField("GUID"))
					{
						splistItem[SPBuiltInFieldId.GUID] = id;
					}
					itemKey = new SPItemKey(reservedItemId);
				}
				flag = true;
			}
			if (splistItem != null)
			{
				SPWinOEWSSService.ListItemRecord listItemRecord = new SPWinOEWSSService.ListItemRecord(itemKey, splistItem, false, flag);
				this.AddListItemToCache(listId, itemKey, listItemRecord);
				return listItemRecord;
			}
			return null;
		}

		// Token: 0x06017157 RID: 94551 RVA: 0x008CD934 File Offset: 0x008CBB34
		private SPWinOEWSSService.ListItemRecord CacheFauxListItem(int newItemId, Guid listId)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = new SPWinOEWSSService.ListItemRecord(SPItemKey.Empty, null, false, false);
			this.AddListItemToCache(listId, new SPItemKey(newItemId), listItemRecord);
			return listItemRecord;
		}

		// Token: 0x06017158 RID: 94552 RVA: 0x008CD960 File Offset: 0x008CBB60
		private bool IsSingleUserField(SPField field)
		{
			if (field.Type == SPFieldType.User)
			{
				SPFieldUser spfieldUser = field as SPFieldUser;
				if (spfieldUser != null && !spfieldUser.AllowMultipleValues)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017159 RID: 94553 RVA: 0x008CD98C File Offset: 0x008CBB8C
		private bool IsMultiUserField(SPField field)
		{
			if (field.Type == SPFieldType.User)
			{
				SPFieldUser spfieldUser = field as SPFieldUser;
				if (spfieldUser != null && spfieldUser.AllowMultipleValues)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601715A RID: 94554 RVA: 0x008CD9B8 File Offset: 0x008CBBB8
		private string ResolveOneUser(object value)
		{
			if (value != null)
			{
				string text = value.ToString();
				if (text.Contains(";#"))
				{
					return text;
				}
				SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(base.CurrentWorkflow.ParentWeb, value.ToString(), SPPrincipalType.All, SPPrincipalSource.All, null, false);
				if (spprincipalInfo != null)
				{
					if (spprincipalInfo.PrincipalType == SPPrincipalType.SecurityGroup)
					{
						ULS.SendTraceTag(19792834U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow 2010 accessing Security Group PrincipalId = {0}, on Web ID = {1}", new object[]
						{
							spprincipalInfo.PrincipalId,
							base.CurrentWorkflow.ParentWeb.ID.ToString()
						});
					}
					return spprincipalInfo.PrincipalId + ";#" + spprincipalInfo.LoginName;
				}
			}
			if (value == null)
			{
				return string.Empty;
			}
			return value.ToString();
		}

		// Token: 0x0601715B RID: 94555 RVA: 0x008CDA88 File Offset: 0x008CBC88
		private string[] SplitNoSplit(string toSplit, string splitOn, string noSplitOn)
		{
			if (toSplit == null)
			{
				throw new ArgumentNullException("toSplit");
			}
			if (splitOn == null)
			{
				throw new ArgumentNullException("splitOn");
			}
			if (noSplitOn == null)
			{
				throw new ArgumentNullException("nosplitOn");
			}
			if (!noSplitOn.StartsWith(splitOn))
			{
				throw new ArgumentException(splitOn);
			}
			List<string> list = new List<string>();
			int num = 0;
			int num2 = 0;
			while (num != -1 && num < toSplit.Length)
			{
				int num3 = toSplit.IndexOf(splitOn, num);
				if (num3 == -1)
				{
					list.Add(toSplit.Substring(num2));
					break;
				}
				int num4 = toSplit.IndexOf(noSplitOn, num3);
				if (num4 == num3)
				{
					num = num3 + noSplitOn.Length;
				}
				else
				{
					list.Add(toSplit.Substring(num2, num3 - num2));
					num = num3 + splitOn.Length;
					num2 = num;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0601715C RID: 94556 RVA: 0x008CDB4A File Offset: 0x008CBD4A
		private void SetFieldsInListItem(SPListItem theSPItem, Hashtable itemProperties)
		{
			this.MassageFieldValuesForList(theSPItem.ParentList, itemProperties);
			this.ApplyFieldValuesToListItem(theSPItem, itemProperties);
		}

		// Token: 0x0601715D RID: 94557 RVA: 0x008CDB64 File Offset: 0x008CBD64
		private void MassageFieldValuesForList(SPList theSPList, Hashtable itemProperties)
		{
			if (itemProperties == null)
			{
				return;
			}
			Hashtable hashtable = new Hashtable();
			IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object key = enumerator.Key;
				object obj = enumerator.Value;
				SPField spfield = null;
				if (key is string)
				{
					spfield = theSPList.Fields.GetField((string)key);
				}
				else if (key is Guid)
				{
					spfield = theSPList.Fields.GetFieldById((Guid)key, false);
				}
				if (spfield != null && obj != null)
				{
					if (obj != null && obj is DateTime)
					{
						DateTime dateTime = (DateTime)obj;
						if (dateTime.Ticks == 0L)
						{
							obj = null;
						}
						else if (dateTime.Kind != DateTimeKind.Local)
						{
							dateTime = theSPList.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
							obj = DateTime.SpecifyKind(dateTime, DateTimeKind.Local);
						}
					}
					if (this.IsSingleUserField(spfield))
					{
						obj = this.ResolveOneUser(obj);
					}
					else if (this.IsMultiUserField(spfield))
					{
						string text = obj.ToString();
						string[] array = this.SplitNoSplit(text, ";", ";#");
						string text2 = string.Empty;
						bool flag = false;
						foreach (string text3 in array)
						{
							if (text3 != null)
							{
								string text4 = text3.Trim();
								if (!string.IsNullOrEmpty(text4))
								{
									if (flag)
									{
										text2 += ";#";
									}
									text2 += this.ResolveOneUser(text4);
									flag = true;
								}
							}
						}
						obj = text2;
					}
					else
					{
						if (spfield.Type == SPFieldType.URL)
						{
							try
							{
								spfield.GetValidatedString(obj);
								goto IL_0231;
							}
							catch (Exception ex)
							{
								obj = "http://" + (string)obj;
								if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
								{
									ULS.SendExceptionTag(23454040U, ULSCat.msoulscat_WSS_Workflow, ex);
								}
								goto IL_0231;
							}
						}
						if (spfield.Type == SPFieldType.ModStat)
						{
							if (obj != null)
							{
								string text5 = obj.ToString();
								int num = SPUtility.StsBinaryCompareIndexOf(text5, ";#");
								if (num >= 0)
								{
									obj = text5.Substring(0, num);
								}
							}
						}
						else if ((spfield.Type == SPFieldType.Number || spfield.Type == SPFieldType.Currency) && obj != null)
						{
							double num2 = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
							if (double.IsInfinity(num2) || double.IsNaN(num2))
							{
								obj = null;
							}
						}
					}
				}
				IL_0231:
				hashtable[key] = obj;
			}
			IDictionaryEnumerator enumerator2 = hashtable.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				object key2 = enumerator2.Key;
				object value = enumerator2.Value;
				itemProperties[key2] = value;
			}
		}

		// Token: 0x0601715E RID: 94558 RVA: 0x008CDDF4 File Offset: 0x008CBFF4
		private void SetFieldsInDocument(SPWinOEWSSService.ListItemRecord theRecord, SPList theSPList, Hashtable itemProperties)
		{
			this.MassageFieldValuesForList(theSPList, itemProperties);
			itemProperties = (Hashtable)itemProperties.Clone();
			this.AnalyzeForModeration(theRecord, itemProperties);
			if (theRecord.Item != null)
			{
				this.ApplyFieldValuesToListItem(theRecord.Item, itemProperties);
				return;
			}
			theRecord.ModifyUncommittedDocumentProperties(itemProperties);
		}

		// Token: 0x0601715F RID: 94559 RVA: 0x008CDE30 File Offset: 0x008CC030
		private void ApplyFieldValuesToListItem(SPListItem theSPItem, Hashtable itemProperties)
		{
			if (itemProperties == null)
			{
				return;
			}
			if (theSPItem == null)
			{
				return;
			}
			IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object key = enumerator.Key;
				object value = enumerator.Value;
				if (key is string)
				{
					theSPItem[(string)key] = value;
				}
				else if (key is Guid)
				{
					theSPItem[(Guid)key] = value;
				}
			}
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			if (theSPItem.ParentList.ID == currentWorkflow.ListId && theSPItem.ID == currentWorkflow.ItemId)
			{
				int num = (int)theSPItem.GetValue("owshiddenversion");
				int num2 = num + 1;
				string text = (string)theSPItem.Properties["WorkflowChangePath"];
				string text2 = string.Concat(new object[]
				{
					text,
					currentWorkflow.AssociationId.ToString(),
					',',
					num2.ToString(),
					';'
				});
				if (text2.Length > 20000)
				{
					text2 = text2.Substring(text2.Length - 20000, 20000);
				}
				theSPItem.Properties["WorkflowChangePath"] = text2;
			}
		}

		// Token: 0x06017160 RID: 94560 RVA: 0x008CDF80 File Offset: 0x008CC180
		private void LogError(string outcome, string errorString)
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			currentWorkflow.CreateHistoryEvent(10, null, null, outcome, errorString, null);
		}

		// Token: 0x06017161 RID: 94561 RVA: 0x008CDFA4 File Offset: 0x008CC1A4
		private void LogError(Exception e, string errorString)
		{
			string text = null;
			if (e is UnauthorizedAccessException)
			{
				text = SPResource.GetString("WorkflowListItemAccessDenied", new object[0]);
			}
			else if (e is SPException)
			{
				SPException ex = e as SPException;
				if (ex.ErrorCode == -2130575339)
				{
					text = SPResource.GetString("WorkflowListItemConflict", new object[0]);
				}
				else if (ex.ErrorCode == -2130575306 || ex.ErrorCode == -2130245362)
				{
					text = SPResource.GetString("WorkflowListItemCheckOutProblem", new object[0]);
				}
				else if (ex.ErrorCode == -2147024738)
				{
					text = SPResource.GetString("WorkflowListItemRequireCheckOut", new object[0]);
				}
			}
			if (text == null)
			{
				text = SPResource.GetString("WorkflowListItemUnknownException", new object[0]);
			}
			this.LogError(text, errorString);
		}

		// Token: 0x06017162 RID: 94562 RVA: 0x008CE064 File Offset: 0x008CC264
		public void UpdateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties)
		{
			this.UpdateListItemInternal(id, listId, new SPItemKey(itemId), itemProperties);
		}

		// Token: 0x06017163 RID: 94563 RVA: 0x008CE078 File Offset: 0x008CC278
		private void UpdateListItemInternal(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			Exception ex = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				try
				{
					if (splist.BaseType == SPBaseType.DocumentLibrary)
					{
						throw new ArgumentException("listId");
					}
					flag = true;
					listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
					if (splist.HasExternalDataSource)
					{
						if (listItemRecord.EntityInstanceProperties == null)
						{
							listItemRecord.EntityInstanceProperties = itemProperties;
						}
						else
						{
							IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
							while (enumerator.MoveNext())
							{
								listItemRecord.EntityInstanceProperties[enumerator.Key] = enumerator.Value;
							}
						}
					}
					else
					{
						SPListItem item = listItemRecord.Item;
						this.SetFieldsInListItem(item, itemProperties);
					}
					if (!listItemRecord.AddedToBatch)
					{
						object[] array = new object[] { listItemRecord };
						SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdateListItem), array));
						listItemRecord.AddedToBatch = true;
					}
				}
				catch (Exception ex2)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454041U, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
					if (splist == null || !splist.HasExternalDataSource)
					{
						throw;
					}
					ex = ex2;
				}
			}
			catch (Exception ex3)
			{
				string @string = SPResource.GetString("WorkflowUpdateListItemError", new object[0]);
				if (flag && listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowErrorMoreInfoLink", new object[0]), new object[] { "https://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }));
				}
				else
				{
					this.LogError(ex3, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex3);
				throw;
			}
			if (ex != null)
			{
				string string2 = SPResource.GetString("WorkflowExternalDataUpdateListItemError", new object[0]);
				this.LogError(ex, string2);
				SPWorkflowUtility.TraceChannelException(ex);
				throw ex;
			}
		}

		// Token: 0x06017164 RID: 94564 RVA: 0x008CE288 File Offset: 0x008CC488
		private void CommitUpdateListItem(Transaction txn, params object[] transData)
		{
			Exception ex = null;
			bool flag = false;
			try
			{
				this.GetWebForListItemService();
				this.ClearListItemCache();
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPListItem item = listItemRecord.Item;
				SPList parentList = item.ParentList;
				try
				{
					if (!parentList.HasExternalDataSource)
					{
						if (this.DirtyListIds.Contains(parentList.ID))
						{
							parentList.DirtyProps();
						}
						item.Update();
					}
					else
					{
						SPListDataSource dataSource = parentList.DataSource;
						List<DictionaryEntry> list = new List<DictionaryEntry>();
						Hashtable entityInstanceProperties = listItemRecord.EntityInstanceProperties;
						foreach (object obj in entityInstanceProperties)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							if (dictionaryEntry.Value is DateTime)
							{
								list.Add(dictionaryEntry);
							}
						}
						foreach (DictionaryEntry dictionaryEntry2 in list)
						{
							DateTime dateTime = (DateTime)dictionaryEntry2.Value;
							if (dateTime == DateTime.MinValue)
							{
								entityInstanceProperties[dictionaryEntry2.Key] = null;
							}
							else if (dateTime.Kind == DateTimeKind.Unspecified)
							{
								entityInstanceProperties[dictionaryEntry2.Key] = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
							}
						}
						using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(parentList.ParentWeb.Site)))
						{
							if (!BdcClientUtil.CheckSupportedAuthConfiguration(dataSource.LobSystemInstance))
							{
								ULS.SendTraceTag(1731604585U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
								throw new NotSupportedException();
							}
							if (listItemRecord.IsNewItem)
							{
								flag = true;
								Identity identity = dataSource.CreateEntityInstance(listItemRecord.EntityInstanceProperties);
								listItemRecord.ItemKey.Key = EntityInstanceIdEncoder.EncodeEntityInstanceId(identity.GetIdentifierValues());
							}
							else
							{
								string key = listItemRecord.ItemKey.Key;
								dataSource.UpdateEntityInstance(key, null, listItemRecord.EntityInstanceProperties);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454042U, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
					if (parentList == null || !parentList.HasExternalDataSource)
					{
						throw;
					}
					ex = ex2;
				}
			}
			catch (Exception ex3)
			{
				this.LogError(ex3, SPResource.GetString("WorkflowUpdateListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex3);
				txn.Rollback();
				throw;
			}
			if (ex != null)
			{
				string text = (flag ? SPResource.GetString("WorkflowExternalDataCreateListItemError", new object[0]) : SPResource.GetString("WorkflowExternalDataUpdateListItemError", new object[0]));
				this.LogError(ex, text);
				SPWorkflowUtility.TraceChannelException(ex);
				throw ex;
			}
		}

		// Token: 0x06017165 RID: 94565 RVA: 0x008CE598 File Offset: 0x008CC798
		public void UpdateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
		{
			this.UpdateListItemInternal(id, listId, itemKey, itemProperties);
		}

		// Token: 0x06017166 RID: 94566 RVA: 0x008CE5A8 File Offset: 0x008CC7A8
		private void ApplyListItemPermissionAsOwner(SPListItem item, SPWinOEWSSService.PermissionRecord permissionRecord, bool isNewItem)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (permissionRecord == null)
			{
				throw new ArgumentNullException("permissionRecord");
			}
			if (permissionRecord.IsEmpty)
			{
				return;
			}
			SPWeb web = this.Web;
			if (web == null)
			{
				throw new InvalidOperationException("web");
			}
			SPUser ownerUser = base.CurrentWorkflow.OwnerUser;
			if (ownerUser == null)
			{
				throw new InvalidOperationException("owner");
			}
			if (this.RunAsUser == SPWorkflowUserContext.Owner || ownerUser.ID == base.CurrentWorkflow.AuthorUser.ID)
			{
				this.ApplyListItemPermissionAsOwnerInternal(item, permissionRecord, isNewItem, ownerUser, web);
				return;
			}
			using (SPSite spsite = new SPSite(web.Site.ID, ownerUser.UserToken))
			{
				if (spsite == null)
				{
					throw new InvalidOperationException("ownerSite");
				}
				using (SPWeb spweb = spsite.OpenWeb(web.ID))
				{
					if (spweb == null)
					{
						throw new InvalidOperationException("ownerWeb");
					}
					SPList splist = spweb.Lists[item.ParentList.ID];
					SPListItem itemById = splist.GetItemById(item.ID);
					this.ApplyListItemPermissionAsOwnerInternal(itemById, permissionRecord, isNewItem, ownerUser, spweb);
				}
			}
		}

		// Token: 0x06017167 RID: 94567 RVA: 0x008CE6E0 File Offset: 0x008CC8E0
		private void ApplyListItemPermissionAsOwnerInternal(SPListItem ownerItem, SPWinOEWSSService.PermissionRecord permissionRecord, bool isNewItem, SPUser owner, SPWeb ownerWeb)
		{
			if (ownerItem == null)
			{
				throw new ArgumentNullException("ownerItem");
			}
			if (permissionRecord == null)
			{
				throw new ArgumentNullException("permissionRecord");
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (ownerWeb == null)
			{
				throw new ArgumentNullException("ownerWeb");
			}
			if (!ownerItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				throw new UnauthorizedAccessException(SPResource.GetString("WorkflowOwnerNoPermissionLog", new object[0]));
			}
			if (permissionRecord.IsPermissionResetInCache && !isNewItem)
			{
				ownerItem.ResetRoleInheritance();
			}
			HybridDictionary uncommittedAddedPermissions = permissionRecord.UncommittedAddedPermissions;
			HybridDictionary uncommittedRemovedPermissions = permissionRecord.UncommittedRemovedPermissions;
			if (uncommittedAddedPermissions.Count > 0 || uncommittedRemovedPermissions.Count > 0)
			{
				this.ApplyUncommittedPermission(ownerItem, uncommittedAddedPermissions, uncommittedRemovedPermissions);
			}
			permissionRecord.ClearPermissionCache();
		}

		// Token: 0x06017168 RID: 94568 RVA: 0x008CE78C File Offset: 0x008CC98C
		private void ApplyUncommittedPermission(SPListItem item, HybridDictionary addedPermissions, HybridDictionary removedPermissions)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (addedPermissions == null)
			{
				throw new ArgumentNullException("addedPermissions");
			}
			if (removedPermissions == null)
			{
				throw new ArgumentNullException("removedPermissions");
			}
			if (!item.HasUniqueRoleAssignments)
			{
				item.BreakRoleInheritance(true);
			}
			bool flag = false;
			bool flag2 = false;
			this.ApplyUncommittedAddedPermissions(item, addedPermissions, ref flag, ref flag2);
			this.ApplyUncommittedRemovedPermissions(item, removedPermissions, ref flag, ref flag2);
			if (flag)
			{
				ULS.SendTraceTag(825521258U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, SPResource.GetString("WorkflowInvalidUserOrGroupLog", new object[0]));
			}
			if (flag2)
			{
				ULS.SendTraceTag(825521274U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, SPResource.GetString("WorkflowRoleDefinitionErrorLog", new object[0]));
			}
		}

		// Token: 0x06017169 RID: 94569 RVA: 0x008CE838 File Offset: 0x008CCA38
		private void AddRoleAssignmentsToItem(SPListItem item, SPPrincipal principal, SPRoleDefinitionBindingCollection rb, ref SPWinOEWSSService.WorkflowUserGroupHelper workflowUserGroupHelper)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			if (rb == null)
			{
				throw new ArgumentNullException("rb");
			}
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(principal);
			sproleAssignment.ImportRoleDefinitionBindings(rb);
			if (principal is SPGroup)
			{
				item.RoleAssignments.Add(sproleAssignment);
				return;
			}
			SPUser spuser = principal as SPUser;
			if (spuser == null)
			{
				throw new ArgumentException("principal");
			}
			item.RoleAssignments.AddToCurrentScopeOnly(sproleAssignment);
			if (workflowUserGroupHelper == null)
			{
				workflowUserGroupHelper = new SPWinOEWSSService.WorkflowUserGroupHelper();
			}
			workflowUserGroupHelper.AddUser(spuser.ID);
			SPGroup workflowUserGroup = workflowUserGroupHelper.GetWorkflowUserGroup(item.Web);
			if (item.RoleAssignments.TryGetByPrincipalId(workflowUserGroup.ID) == null)
			{
				item.RoleAssignments.Add(workflowUserGroup);
			}
		}

		// Token: 0x0601716A RID: 94570 RVA: 0x008CE8FC File Offset: 0x008CCAFC
		private void ApplyUncommittedAddedPermissions(SPListItem item, HybridDictionary addedPermissions, ref bool hasInvalidUser, ref bool hasInvalidPermission)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (addedPermissions == null)
			{
				throw new ArgumentNullException("addedPermissions");
			}
			SPWinOEWSSService.WorkflowUserGroupHelper workflowUserGroupHelper = null;
			try
			{
				foreach (object obj in addedPermissions.Keys)
				{
					int num = (int)obj;
					object obj2 = addedPermissions[num];
					if (obj2 != null)
					{
						SPPrincipal spprincipal = item.Web.SiteUsers.GetByIDNoThrow(num);
						if (spprincipal == null)
						{
							spprincipal = item.Web.SiteGroups.GetByIDNoThrow(num);
						}
						if (spprincipal == null)
						{
							hasInvalidUser = true;
						}
						else
						{
							SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
							ArrayList arrayList = obj2 as ArrayList;
							SPRoleDefinition sproleDefinition;
							if (arrayList != null)
							{
								using (IEnumerator enumerator2 = arrayList.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										object obj3 = enumerator2.Current;
										sproleDefinition = this.GetRoleDefinitionFromListItem(item, obj3);
										if (sproleDefinition != null)
										{
											sproleDefinitionBindingCollection.Add(sproleDefinition);
										}
										else
										{
											hasInvalidPermission = true;
										}
									}
									goto IL_0107;
								}
								goto IL_00EA;
							}
							goto IL_00EA;
							IL_0107:
							if (sproleDefinitionBindingCollection.Count != 0)
							{
								this.AddRoleAssignmentsToItem(item, spprincipal, sproleDefinitionBindingCollection, ref workflowUserGroupHelper);
								continue;
							}
							continue;
							IL_00EA:
							sproleDefinition = this.GetRoleDefinitionFromListItem(item, obj2);
							if (sproleDefinition != null)
							{
								sproleDefinitionBindingCollection.Add(sproleDefinition);
								goto IL_0107;
							}
							hasInvalidPermission = true;
							goto IL_0107;
						}
					}
				}
			}
			finally
			{
				if (workflowUserGroupHelper != null)
				{
					workflowUserGroupHelper.CommitAddUser(item.Web);
				}
			}
		}

		// Token: 0x0601716B RID: 94571 RVA: 0x008CEAA8 File Offset: 0x008CCCA8
		private void ApplyUncommittedRemovedPermissions(SPListItem item, HybridDictionary removedPermissions, ref bool hasInvalidUser, ref bool hasInvalidPermission)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (removedPermissions == null)
			{
				throw new ArgumentNullException("removedPermissions");
			}
			foreach (object obj in removedPermissions.Keys)
			{
				int num = (int)obj;
				object obj2 = removedPermissions[num];
				if (obj2 != null)
				{
					SPPrincipal spprincipal = item.Web.SiteUsers.GetByIDNoThrow(num);
					if (spprincipal == null)
					{
						spprincipal = item.Web.SiteGroups.GetByIDNoThrow(num);
					}
					if (spprincipal == null)
					{
						hasInvalidUser = true;
					}
					else
					{
						ArrayList arrayList = obj2 as ArrayList;
						SPRoleDefinition sproleDefinition;
						if (arrayList != null)
						{
							try
							{
								SPRoleAssignment assignmentByPrincipal = item.RoleAssignments.GetAssignmentByPrincipal(spprincipal);
								foreach (object obj3 in arrayList)
								{
									sproleDefinition = this.GetRoleDefinitionFromListItem(item, obj3);
									if (sproleDefinition != null)
									{
										assignmentByPrincipal.RoleDefinitionBindings.Remove(sproleDefinition);
									}
									else
									{
										hasInvalidPermission = true;
									}
								}
								assignmentByPrincipal.Update();
								continue;
							}
							catch (ArgumentException ex)
							{
								if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
								{
									ULS.SendExceptionTag(23454044U, ULSCat.msoulscat_WSS_Workflow, ex);
								}
								continue;
							}
						}
						sproleDefinition = this.GetRoleDefinitionFromListItem(item, obj2);
						if (sproleDefinition != null)
						{
							try
							{
								SPRoleAssignment assignmentByPrincipal2 = item.RoleAssignments.GetAssignmentByPrincipal(spprincipal);
								assignmentByPrincipal2.RoleDefinitionBindings.Remove(sproleDefinition);
								assignmentByPrincipal2.Update();
								continue;
							}
							catch (ArgumentException ex2)
							{
								if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
								{
									ULS.SendExceptionTag(23454045U, ULSCat.msoulscat_WSS_Workflow, ex2);
								}
								continue;
							}
						}
						hasInvalidPermission = true;
					}
				}
			}
		}

		// Token: 0x0601716C RID: 94572 RVA: 0x008CECC8 File Offset: 0x008CCEC8
		private SPRoleDefinition GetRoleDefinitionFromListItem(SPListItem item, object roleVal)
		{
			SPRoleDefinition sproleDefinition = null;
			if (roleVal is SPRoleType)
			{
				SPRoleType sproleType = (SPRoleType)roleVal;
				if (sproleType != SPRoleType.None)
				{
					sproleDefinition = item.Web.RoleDefinitions.GetByType(sproleType);
				}
			}
			else if (roleVal is int)
			{
				sproleDefinition = item.Web.RoleDefinitions.GetByIdNoThrow((int)roleVal);
			}
			return sproleDefinition;
		}

		// Token: 0x0601716D RID: 94573 RVA: 0x008CED20 File Offset: 0x008CCF20
		private void AnalyzeForModeration(SPWinOEWSSService.ListItemRecord theRecord, Hashtable itemProperties)
		{
			IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
			bool flag = false;
			string text = null;
			string text2 = null;
			while (enumerator.MoveNext())
			{
				bool flag2 = false;
				bool flag3 = false;
				object key = enumerator.Key;
				object value = enumerator.Value;
				if (key != null)
				{
					if (key is string)
					{
						string text3 = key.ToString();
						if (text3 == "_ModerationStatus")
						{
							flag2 = true;
						}
						else if (text3 == "_ModerationComments")
						{
							flag3 = true;
						}
					}
					else if (key is Guid)
					{
						Guid guid = (Guid)key;
						if (guid == SPBuiltInFieldId._ModerationStatus)
						{
							flag2 = true;
						}
						else if (guid == SPBuiltInFieldId._ModerationComments)
						{
							flag3 = true;
						}
					}
					if (flag2 && flag3)
					{
						throw new InvalidOperationException();
					}
					if (flag2)
					{
						string text4 = null;
						if (value != null)
						{
							text4 = value.ToString();
						}
						text = text4;
						flag = true;
					}
					else if (flag3)
					{
						string text5 = null;
						if (value != null)
						{
							text5 = value.ToString();
						}
						text2 = text5;
						flag = true;
					}
				}
			}
			if (flag)
			{
				itemProperties.Remove("_ModerationStatus");
				itemProperties.Remove(SPBuiltInFieldId._ModerationStatus);
				itemProperties.Remove("_ModerationComments");
				itemProperties.Remove(SPBuiltInFieldId._ModerationComments);
				theRecord.DelayModeration(text, text2);
			}
		}

		// Token: 0x0601716E RID: 94574 RVA: 0x008CEE58 File Offset: 0x008CD058
		private static string FixFileExtension(string fileName, string templateName)
		{
			return WorkflowUtils.FixFileExtension(fileName, templateName);
		}

		// Token: 0x0601716F RID: 94575 RVA: 0x008CEE61 File Offset: 0x008CD061
		private static string DetermineTemplateUrl(SPList theSPList, Hashtable itemProperties)
		{
			return WorkflowUtils.DetermineTemplateUrl(theSPList, itemProperties);
		}

		// Token: 0x06017170 RID: 94576 RVA: 0x008CEE6C File Offset: 0x008CD06C
		internal static byte[] DetermineBytes(SPWeb web, SPList theSPList, Hashtable itemProperties)
		{
			if (!(theSPList is SPDocumentLibrary))
			{
				throw new ArgumentException("theSPList");
			}
			string text = SPWinOEWSSService.DetermineTemplateUrl(theSPList, itemProperties);
			return SPWinOEWSSService.DetermineBytesForTemplate(web, text);
		}

		// Token: 0x06017171 RID: 94577 RVA: 0x008CEEA0 File Offset: 0x008CD0A0
		internal static byte[] DetermineBytesForTemplate(SPWeb web, string docTemplateUrl)
		{
			if (docTemplateUrl.Length > 0)
			{
				return web.GetFile(SPResourcePath.FromNonCanonicalUrl(docTemplateUrl)).OpenBinary();
			}
			return new byte[] { 0 };
		}

		// Token: 0x06017172 RID: 94578 RVA: 0x008CEED4 File Offset: 0x008CD0D4
		public int CreateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents)
		{
			return this.CreateDocumentInternal(id, listId, itemId, itemProperties, fileContents);
		}

		// Token: 0x06017173 RID: 94579 RVA: 0x008CEEE4 File Offset: 0x008CD0E4
		private SPContentTypeId GetContentTypeIdIfAvailable(SPList list, Hashtable itemProperties)
		{
			SPContentTypeId spcontentTypeId = SPContentTypeId.Empty;
			object obj;
			if (itemProperties.ContainsKey("ContentTypeId"))
			{
				obj = "ContentTypeId";
			}
			else
			{
				if (!itemProperties.ContainsKey(SPBuiltInFieldId.ContentTypeId))
				{
					return SPContentTypeId.Empty;
				}
				obj = SPBuiltInFieldId.ContentTypeId;
			}
			spcontentTypeId = new SPContentTypeId((string)itemProperties[obj]);
			spcontentTypeId = list.ContentTypes.BestMatch(spcontentTypeId);
			itemProperties[obj] = spcontentTypeId;
			return spcontentTypeId;
		}

		// Token: 0x06017174 RID: 94580 RVA: 0x008CEF64 File Offset: 0x008CD164
		private int CreateDocumentInternal(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents)
		{
			int num = -1;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				string text = "";
				if (base.CurrentWorkflow.ParentItem != null)
				{
					text = base.CurrentWorkflow.ParentItem.Properties["WorkflowCreationPath"] as string;
				}
				text = text + base.CurrentWorkflow.AssociationId.ToString() + ";";
				if (text.Length > 20000)
				{
					text = text.Substring(text.Length - 20000, 20000);
				}
				if (splist.BaseType != SPBaseType.DocumentLibrary)
				{
					throw new ArgumentException("listId");
				}
				object[] array = new object[5];
				num = base.CurrentWorkflow.GetReservedItemId(splist, id);
				SPWinOEWSSService.ListItemRecord listItemRecord = this.CacheFauxListItem(num, listId);
				SPContentTypeId contentTypeIdIfAvailable = this.GetContentTypeIdIfAvailable(splist, itemProperties);
				string text2 = SPWinOEWSSService.DetermineTemplateUrl(splist, itemProperties);
				if (fileContents != null)
				{
					listItemRecord.ModifyDocumentBytes(fileContents);
				}
				else
				{
					listItemRecord.ModifyDocumentBytes(SPWinOEWSSService.DetermineBytesForTemplate(webForListItemService, text2));
				}
				string text3 = SPWinOEWSSService.FixFileExtension((string)itemProperties["FileLeafRef"], text2);
				itemProperties.Remove("FileLeafRef");
				if (!text3.StartsWith("/", StringComparison.Ordinal))
				{
					text3 = splist.RootFolder.Url + "/" + text3;
				}
				bool flag = false;
				if (contentTypeIdIfAvailable.IsChildOf(SPBuiltInContentTypeId.Folder))
				{
					flag = true;
					int num2 = text3.LastIndexOf('.');
					if (num2 > -1)
					{
						text3 = text3.Substring(0, num2);
					}
				}
				bool flag2 = false;
				foreach (object obj in splist.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					if (spcontentType.Id.Parent == contentTypeIdIfAvailable || spcontentType.Id == contentTypeIdIfAvailable)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					SPContentTypeId spcontentTypeId = splist.ContentTypes.BestMatch(contentTypeIdIfAvailable);
					if (contentTypeIdIfAvailable.Parent == spcontentTypeId.Parent)
					{
						itemProperties["ContentTypeId"] = spcontentTypeId.ToString();
					}
				}
				this.SetFieldsInDocument(listItemRecord, splist, itemProperties);
				array[0] = splist;
				array[1] = text3;
				Hashtable hashtable = new Hashtable(1);
				hashtable["vti_workflow_ItemId"] = num;
				array[2] = hashtable;
				array[3] = listItemRecord;
				array[4] = text;
				if (!flag)
				{
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCreateListItemInDocLib), array));
				}
				else
				{
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCreateFolderInDocLib), array));
				}
				listItemRecord.AddedToBatch = true;
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowCreateListItemError", new object[0]);
				if (itemProperties["FileLeafRef"] == null)
				{
					this.LogError(SPResource.GetString("WorkflowMissingFileNameError", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				throw;
			}
			return num;
		}

		// Token: 0x06017175 RID: 94581 RVA: 0x008CF2B4 File Offset: 0x008CD4B4
		public int CreateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties)
		{
			SPItemKey spitemKey = this.CreateListItemInternal(id, listId, new SPItemKey(itemId), itemProperties);
			return spitemKey.Id;
		}

		// Token: 0x06017176 RID: 94582 RVA: 0x008CF2D8 File Offset: 0x008CD4D8
		private SPItemKey CreateListItemInternal(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
		{
			Exception ex = null;
			SPItemKey spitemKey = SPItemKey.Empty;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				try
				{
					string text = "";
					if (base.CurrentWorkflow.ParentItem != null)
					{
						text = base.CurrentWorkflow.ParentItem.Properties["WorkflowCreationPath"] as string;
					}
					text = text + base.CurrentWorkflow.AssociationId.ToString() + ";";
					if (text.Length > 20000)
					{
						text = text.Substring(text.Length - 20000, 20000);
					}
					if (splist.BaseType == SPBaseType.DocumentLibrary)
					{
						throw new ArgumentException("listId");
					}
					if (splist.HasExternalDataSource)
					{
						Identity newItemValidIdentity = splist.DataSource.GetNewItemValidIdentity(itemProperties);
						if (newItemValidIdentity != null)
						{
							spitemKey.Key = newItemValidIdentity.Serialize();
						}
					}
					SPWinOEWSSService.ListItemRecord listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, spitemKey, true);
					SPListItem item = listItemRecord.Item;
					SPContentTypeId contentTypeIdIfAvailable = this.GetContentTypeIdIfAvailable(splist, itemProperties);
					if (!splist.HasExternalDataSource)
					{
						this.SetFieldsInListItem(item, itemProperties);
						if (!string.IsNullOrEmpty(text))
						{
							item.Properties["WorkflowCreationPath"] = text;
						}
					}
					else
					{
						listItemRecord.EntityInstanceProperties = itemProperties;
					}
					if (contentTypeIdIfAvailable.IsChildOf(SPBuiltInContentTypeId.Discussion))
					{
						SPUtility.PrepareNewDiscussionItem(item, (string)itemProperties["Title"]);
					}
					else if (contentTypeIdIfAvailable.IsChildOf(SPBuiltInContentTypeId.Folder))
					{
						string text2 = (string)itemProperties["FileLeafRef"];
						string text3 = (string)itemProperties["Title"];
						string text4 = "";
						itemProperties.Remove("FileLeafRef");
						itemProperties.Remove("Title");
						if (string.IsNullOrEmpty(text2))
						{
							text2 = text3;
						}
						else if (!string.IsNullOrEmpty(text3) && !SPUtility.StsCompareStrings(text2, text3))
						{
							text4 = text2;
							text2 = text3;
						}
						if (!string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text4))
						{
							int num = text4.LastIndexOf('/');
							if (num >= 0)
							{
								text2 = text4.Substring(num + 1);
								text4 = text4.Substring(0, num);
							}
						}
						item.Name = text2;
						if (!string.IsNullOrEmpty(text4))
						{
							if (!text4.StartsWith("/", StringComparison.Ordinal))
							{
								text4 = splist.RootFolder.Url + "/" + text4;
							}
							item.SetParentFolderForNewListItem(text4);
						}
						item.FileSystemObjectType = SPFileSystemObjectType.Folder;
					}
					else
					{
						string text5 = (string)itemProperties["FileLeafRef"];
						itemProperties.Remove("FileLeafRef");
						if (!string.IsNullOrEmpty(text5))
						{
							if (!text5.StartsWith("/", StringComparison.Ordinal))
							{
								text5 = splist.RootFolder.Url + "/" + text5;
							}
							item.SetParentFolderForNewListItem(text5);
						}
					}
					object[] array = new object[] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdateListItem), array));
					listItemRecord.AddedToBatch = true;
					spitemKey = listItemRecord.ItemKey;
				}
				catch (Exception ex2)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454046U, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
					if (splist == null || !splist.HasExternalDataSource)
					{
						throw;
					}
					ex = ex2;
				}
			}
			catch (Exception ex3)
			{
				string @string = SPResource.GetString("WorkflowCreateListItemError", new object[0]);
				this.LogError(ex3, @string);
				SPWorkflowUtility.TraceChannelException(ex3);
				throw;
			}
			if (ex != null)
			{
				string string2 = SPResource.GetString("WorkflowExternalDataCreateListItemError", new object[0]);
				this.LogError(ex, string2);
				SPWorkflowUtility.TraceChannelException(ex);
				throw ex;
			}
			return spitemKey;
		}

		// Token: 0x06017177 RID: 94583 RVA: 0x008CF6B0 File Offset: 0x008CD8B0
		public SPItemKey CreateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
		{
			return this.CreateListItemInternal(id, listId, itemKey, itemProperties);
		}

		// Token: 0x17006E6F RID: 28271
		// (get) Token: 0x06017178 RID: 94584 RVA: 0x008CF6BD File Offset: 0x008CD8BD
		private Random RandomGenerator
		{
			get
			{
				if (SPWinOEWSSService._randomGenerator == null)
				{
					SPWinOEWSSService._randomGenerator = new Random();
				}
				return SPWinOEWSSService._randomGenerator;
			}
		}

		// Token: 0x06017179 RID: 94585 RVA: 0x008CF6D8 File Offset: 0x008CD8D8
		private string CreateUniqueName(string original)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = original.LastIndexOf('.');
			if (num >= 0)
			{
				stringBuilder.Append(original.Substring(0, num));
			}
			else
			{
				stringBuilder.Append(original);
			}
			DateTime now = DateTime.Now;
			stringBuilder.Append("(");
			stringBuilder.Append(now.ToString("yyyy-MM-dd_H-mm-ss", CultureInfo.InvariantCulture));
			stringBuilder.Append("_");
			stringBuilder.Append(this.RandomGenerator.Next(0, 100000).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(")");
			if (num >= 0)
			{
				stringBuilder.Append(original.Substring(num, original.Length - num));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17006E70 RID: 28272
		// (get) Token: 0x0601717A RID: 94586 RVA: 0x008CF798 File Offset: 0x008CD998
		internal static bool UsePath
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPWinOEWSSService.UsePathKillSwitch, "11/08/2016", "Use decoded Url");
			}
		}

		// Token: 0x0601717B RID: 94587 RVA: 0x008CF7B4 File Offset: 0x008CD9B4
		private void CommitCreateFolderInDocLib(Transaction txn, params object[] transData)
		{
			try
			{
				SPList splist = transData[0] as SPList;
				string text = (string)transData[1];
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[3] as SPWinOEWSSService.ListItemRecord;
				this.ClearListItemCache();
				SPFolder spfolder;
				if (SPWinOEWSSService.UsePath)
				{
					spfolder = this.Web.GetFolder(SPResourcePath.FromNonCanonicalUrl(text));
				}
				else
				{
					spfolder = this.Web.GetFolder(text);
				}
				if (spfolder.Exists)
				{
					text = this.CreateUniqueName(text);
				}
				int num = text.LastIndexOf('/');
				string text2 = splist.RootFolder.Url;
				if (num > -1)
				{
					text2 = text.Substring(0, num);
					text = text.Substring(num + 1);
				}
				SPListItem splistItem = splist.AddItem(SPResourcePath.FromDecodedUrl(text2), SPFileSystemObjectType.Folder, SPResourcePath.FromNonCanonicalUrl(text));
				this.ApplyFieldValuesToListItem(splistItem, listItemRecord.UncommittedProperties);
				splistItem.Update();
				if (listItemRecord.NeedsDelayedModeration)
				{
					listItemRecord.DoDelayedModeration(splistItem);
					splistItem.Update();
				}
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowCreateListItemError", new object[0]);
				if (transData[1] == null)
				{
					this.LogError(SPResource.GetString("WorkflowMissingFileNameError", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601717C RID: 94588 RVA: 0x008CF8EC File Offset: 0x008CDAEC
		private void CommitCreateListItemInDocLib(Transaction txn, params object[] transData)
		{
			try
			{
				SPList splist = transData[0] as SPList;
				SPFileCollection files = splist.RootFolder.Files;
				string text = (string)transData[1];
				Hashtable hashtable = transData[2] as Hashtable;
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[3] as SPWinOEWSSService.ListItemRecord;
				string text2 = (string)transData[4];
				this.ClearListItemCache();
				SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				SPFileCollectionAddParameters spfileCollectionAddParameters2 = new SPFileCollectionAddParameters
				{
					Overwrite = false,
					PropertiesArray = obj
				};
				SPFile spfile;
				try
				{
					spfile = files.Add(SPResourcePath.FromNonCanonicalUrl(text), listItemRecord.DocumentBytes, spfileCollectionAddParameters2);
				}
				catch (SPException ex)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454047U, ULSCat.msoulscat_WSS_Workflow, ex);
					}
					if (ex.ErrorCode != -2130575257)
					{
						throw;
					}
					text = this.CreateUniqueName(text);
					spfile = files.Add(SPResourcePath.FromNonCanonicalUrl(text), listItemRecord.DocumentBytes, spfileCollectionAddParameters);
				}
				listItemRecord.Item = spfile.Item;
				SPListItem item = spfile.Item;
				this.ApplyFieldValuesToListItem(item, listItemRecord.UncommittedProperties);
				if (!string.IsNullOrEmpty(text2))
				{
					item.Properties["WorkflowCreationPath"] = text2;
				}
				spfile.Item.Update();
				if (listItemRecord.NeedsDelayedModeration)
				{
					listItemRecord.DoDelayedModeration(item);
					item.Update();
				}
			}
			catch (Exception ex2)
			{
				string @string = SPResource.GetString("WorkflowCreateListItemError", new object[0]);
				if (transData[1] == null)
				{
					this.LogError(SPResource.GetString("WorkflowMissingFileNameError", new object[0]), @string);
				}
				else
				{
					this.LogError(ex2, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex2);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601717D RID: 94589 RVA: 0x008CFAC8 File Offset: 0x008CDCC8
		public void CopyListItem(Guid id, Guid listId, int itemId, Guid toListId, bool overwrite)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				SPList splist2 = webForListItemService.Lists[toListId];
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemId, false);
				string text = "";
				if (base.CurrentWorkflow.ParentItem != null)
				{
					text = base.CurrentWorkflow.ParentItem.Properties["WorkflowCreationPath"] as string;
				}
				text = text + base.CurrentWorkflow.AssociationId.ToString() + ";";
				if (text.Length > 20000)
				{
					text = text.Substring(text.Length - 20000, 20000);
				}
				SPListItem item = listItemRecord.Item;
				if (splist.BaseType != splist2.BaseType)
				{
					throw new SPException();
				}
				if (splist.BaseType == SPBaseType.DocumentLibrary)
				{
					object[] array = new object[4];
					array[0] = item.File;
					string text2 = splist2.RootFolder + "/" + item.Name;
					array[1] = text2;
					array[2] = overwrite;
					array[3] = text;
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCopyFile), array));
				}
				else
				{
					SPFieldCollection fields = splist.Fields;
					SPFieldCollection fields2 = splist2.Fields;
					SPListItem splistItem = splist2.AddItem();
					bool flag = false;
					foreach (object obj in fields)
					{
						SPField spfield = (SPField)obj;
						Guid id2 = spfield.Id;
						bool flag2 = spfield.Type == SPFieldType.Attachments;
						if (this.FieldShouldBeCopied(spfield) || flag2)
						{
							SPField spfield2 = null;
							try
							{
								spfield2 = fields2[id2];
							}
							catch (ArgumentException ex)
							{
								if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
								{
									ULS.SendExceptionTag(23454048U, ULSCat.msoulscat_WSS_Workflow, ex);
								}
							}
							if (spfield2 == null)
							{
								try
								{
									spfield2 = fields2[spfield.Title];
								}
								catch (ArgumentException ex2)
								{
									if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
									{
										ULS.SendExceptionTag(23454049U, ULSCat.msoulscat_WSS_Workflow, ex2);
									}
								}
							}
							if (spfield2 != null && this.FieldShouldBeCopiedTo(spfield, spfield2))
							{
								if (flag2)
								{
									flag = true;
								}
								else if (spfield.InternalName == "MetaInfo")
								{
									MetaInfoHandler metaInfoHandler = new MetaInfoHandler(SPUtility.ByteArrayFromString((string)item[id2]));
									if (metaInfoHandler.Contains("WorkflowCreationPath"))
									{
										metaInfoHandler.Remove("WorkflowCreationPath");
									}
									if (metaInfoHandler.Contains("WorkflowChangePath"))
									{
										metaInfoHandler.Remove("WorkflowChangePath");
									}
									splistItem[spfield2.Id] = metaInfoHandler.ToString();
								}
								else
								{
									splistItem[spfield2.Id] = item[id2];
								}
							}
						}
					}
					try
					{
						splistItem[SPBuiltInFieldId.ContentTypeId] = item[SPBuiltInFieldId.ContentTypeId];
					}
					catch (ArgumentException ex3)
					{
						if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454050U, ULSCat.msoulscat_WSS_Workflow, ex3);
						}
					}
					if (flag)
					{
						SPAttachment[] array2 = new SPAttachment[item.Attachments.Count];
						((ICollection)item.Attachments).CopyTo(array2, 0);
						foreach (SPAttachment spattachment in array2)
						{
							SPResourcePath spresourcePath = SPResourcePath.Concat(item.Attachments.PathPrefix, spattachment.FileName);
							spresourcePath = webForListItemService.GetServerRelativeUrlFromUrl(spresourcePath, true, false);
							SPFile file = webForListItemService.GetFile(spresourcePath);
							byte[] array4 = file.OpenBinary();
							splistItem.Attachments.Add(spattachment.FileName, array4);
						}
					}
					splistItem.Properties["WorkflowCreationPath"] = text;
					splistItem.Properties["WorkflowChangePath"] = "";
					object[] array5 = new object[] { splistItem };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCopyListItem), array5));
				}
			}
			catch (Exception ex4)
			{
				string @string = SPResource.GetString("WorkflowCopyListItemError", new object[0]);
				if (listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex4, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex4);
				throw;
			}
		}

		// Token: 0x0601717E RID: 94590 RVA: 0x008CFFC4 File Offset: 0x008CE1C4
		private bool FieldShouldBeCopiedTo(SPField fromField, SPField toField)
		{
			if (fromField.Type != toField.Type)
			{
				return false;
			}
			if (fromField.Type == SPFieldType.Lookup)
			{
				SPFieldLookup spfieldLookup = fromField as SPFieldLookup;
				SPFieldLookup spfieldLookup2 = toField as SPFieldLookup;
				return spfieldLookup.LookupWebId == spfieldLookup2.LookupWebId && spfieldLookup.LookupList == spfieldLookup2.LookupList;
			}
			if (fromField.Type == SPFieldType.User)
			{
				SPFieldUser spfieldUser = fromField as SPFieldUser;
				SPFieldUser spfieldUser2 = toField as SPFieldUser;
				if (spfieldUser2.SelectionMode == SPFieldUserSelectionMode.PeopleOnly && spfieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleAndGroups)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601717F RID: 94591 RVA: 0x008D004C File Offset: 0x008CE24C
		private bool FieldShouldBeCopied(SPField field)
		{
			return !field.ReadOnlyField && field.GetTypeOrBaseTypeIfTypeIsInvalid() != SPFieldType.Invalid && field.GetTypeOrBaseTypeIfTypeIsInvalid() != SPFieldType.File && field.GetTypeOrBaseTypeIfTypeIsInvalid() != SPFieldType.Computed && !(field.InternalName == "_HasCopyDestinations") && !(field.InternalName == "_CopySource") && !(field.InternalName == "ContentTypeId");
		}

		// Token: 0x06017180 RID: 94592 RVA: 0x008D00BC File Offset: 0x008CE2BC
		private void CommitCopyFile(Transaction txn, params object[] transData)
		{
			try
			{
				SPFile spfile = transData[0] as SPFile;
				string text = (string)transData[1];
				bool flag = (bool)transData[2];
				try
				{
					spfile.CopyTo(text, flag);
				}
				catch (SPException ex)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454051U, ULSCat.msoulscat_WSS_Workflow, ex);
					}
					if (flag || (ex.ErrorCode != -2130575257 && ex.ErrorCode != -2130245339 && ex.ErrorCode != -2130245374))
					{
						throw;
					}
					text = this.CreateUniqueName(text);
					spfile.CopyTo(text);
				}
				SPFile spfile2;
				if (SPWinOEWSSService.UsePath)
				{
					spfile2 = spfile.Files.Web.GetFile(SPResourcePath.FromNonCanonicalUrl(text));
				}
				else
				{
					spfile2 = spfile.Files.Web.GetFile(text);
				}
				if (spfile2.Exists && spfile2.Item[SPBuiltInFieldId.ContentTypeId] != spfile.Item[SPBuiltInFieldId.ContentTypeId])
				{
					try
					{
						spfile2.Item[SPBuiltInFieldId.ContentTypeId] = spfile.Item[SPBuiltInFieldId.ContentTypeId];
						spfile2.Update();
					}
					catch (ArgumentException ex2)
					{
						if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454080U, ULSCat.msoulscat_WSS_Workflow, ex2);
						}
					}
				}
			}
			catch (Exception ex3)
			{
				this.LogError(ex3, SPResource.GetString("WorkflowCopyListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex3);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017181 RID: 94593 RVA: 0x008D0280 File Offset: 0x008CE480
		private void CommitCopyListItem(Transaction txn, params object[] transData)
		{
			try
			{
				SPListItem splistItem = transData[0] as SPListItem;
				splistItem.Update();
			}
			catch (Exception ex)
			{
				this.LogError(ex, SPResource.GetString("WorkflowCopyListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017182 RID: 94594 RVA: 0x008D02D4 File Offset: 0x008CE4D4
		public void UpdateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents)
		{
			this.UpdateDocumentInternal(id, listId, itemId, itemProperties, overwriteFromTemplate, fileContents);
		}

		// Token: 0x06017183 RID: 94595 RVA: 0x008D02E8 File Offset: 0x008CE4E8
		private void UpdateDocumentInternal(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				if (splist.BaseType != SPBaseType.DocumentLibrary)
				{
					throw new ArgumentException("listId");
				}
				flag = true;
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemId, false);
				this.SetFieldsInDocument(listItemRecord, splist, itemProperties);
				if (fileContents != null)
				{
					listItemRecord.ModifyDocumentBytes(fileContents);
				}
				else if (overwriteFromTemplate)
				{
					listItemRecord.ModifyDocumentBytes(SPWinOEWSSService.DetermineBytes(webForListItemService, splist, itemProperties));
				}
				if (!listItemRecord.AddedToBatch)
				{
					object[] array = new object[] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdateDocument), array));
					listItemRecord.AddedToBatch = true;
				}
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowUpdateListItemError", new object[0]);
				if (flag && listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				throw;
			}
		}

		// Token: 0x06017184 RID: 94596 RVA: 0x008D03F4 File Offset: 0x008CE5F4
		private void CommitUpdateDocument(Transaction txn, params object[] transData)
		{
			try
			{
				this.ClearListItemCache();
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPListItem item = listItemRecord.Item;
				if (item == null)
				{
					throw new InvalidOperationException();
				}
				if (listItemRecord.UncommittedProperties.Count > 0)
				{
					throw new InvalidOperationException();
				}
				if (this.DirtyListIds.Contains(item.ParentList.ID))
				{
					item.ParentList.DirtyProps();
				}
				item.Update();
				if (listItemRecord.NeedsDelayedModeration)
				{
					listItemRecord.DoDelayedModeration(item);
					item.Update();
				}
				SPFile file = item.File;
				if (file != null && listItemRecord.DocumentBytes != null)
				{
					file.SaveBinary(listItemRecord.DocumentBytes);
				}
			}
			catch (Exception ex)
			{
				this.LogError(ex, SPResource.GetString("WorkflowUpdateListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017185 RID: 94597 RVA: 0x008D04C8 File Offset: 0x008CE6C8
		private void CommitUpdatePermission(Transaction txn, params object[] transData)
		{
			try
			{
				this.ClearListItemCache();
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPWinOEWSSService.PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
				SPListItem item = listItemRecord.Item;
				if (item == null)
				{
					throw new InvalidOperationException();
				}
				if (item.ParentList.HasExternalDataSource)
				{
					throw new NotSupportedException();
				}
				this.ApplyListItemPermissionAsOwner(item, itemPermissionRecord, listItemRecord.IsNewItem);
				this.DirtyListIds.Add(item.ParentList.ID);
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowUpdateListItemSpecialPermissionsError", new object[0]);
				if (ex is NotSupportedException)
				{
					this.LogError(SPResource.GetString("WorkflowExternalListItemPermissionError", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017186 RID: 94598 RVA: 0x008D0594 File Offset: 0x008CE794
		public void DeleteListItem(Guid id, Guid listId, int itemId)
		{
			this.DeleteListItem(id, listId, new SPItemKey(itemId));
		}

		// Token: 0x06017187 RID: 94599 RVA: 0x008D05A4 File Offset: 0x008CE7A4
		public void DeleteListItem(Guid id, Guid listId, SPItemKey itemKey)
		{
			Exception ex = null;
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				try
				{
					listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
					object[] array = new object[] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitDeleteListItem), array));
				}
				catch (Exception ex2)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454081U, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
					if (splist == null || !splist.HasExternalDataSource)
					{
						throw;
					}
					ex = ex2;
				}
			}
			catch (Exception ex3)
			{
				string @string = SPResource.GetString("WorkflowDeleteListItemError", new object[0]);
				if (listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex3, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex3);
				throw;
			}
			if (ex != null)
			{
				string string2 = SPResource.GetString("WorkflowExternalDataDeleteListItemError", new object[0]);
				this.LogError(ex, string2);
				SPWorkflowUtility.TraceChannelException(ex);
				throw ex;
			}
		}

		// Token: 0x06017188 RID: 94600 RVA: 0x008D06CC File Offset: 0x008CE8CC
		private void CommitDeleteListItem(Transaction txn, params object[] transData)
		{
			Exception ex = null;
			try
			{
				SPList splist = null;
				try
				{
					SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
					SPListItem item = listItemRecord.Item;
					splist = item.ParentList;
					if (splist.HasExternalDataSource)
					{
						if (listItemRecord.IsNewItem)
						{
							goto IL_00C1;
						}
						string key = listItemRecord.ItemKey.Key;
						SPListDataSource dataSource = splist.DataSource;
						using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(splist.ParentWeb.Site)))
						{
							if (!BdcClientUtil.CheckSupportedAuthConfiguration(dataSource.LobSystemInstance))
							{
								ULS.SendTraceTag(1731604586U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
								throw new NotSupportedException();
							}
							dataSource.DeleteItem(key);
							goto IL_00C1;
						}
					}
					if (item.Web.Site.WebApplication.RecycleBinEnabled)
					{
						item.Recycle();
					}
					else
					{
						item.Delete();
					}
					IL_00C1:;
				}
				catch (Exception ex2)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454082U, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
					if (splist == null || !splist.HasExternalDataSource)
					{
						throw;
					}
					ex = ex2;
				}
			}
			catch (Exception ex3)
			{
				this.LogError(ex3, SPResource.GetString("WorkflowDeleteListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex3);
				txn.Rollback();
				throw;
			}
			if (ex != null)
			{
				string @string = SPResource.GetString("WorkflowExternalDataDeleteListItemError", new object[0]);
				this.LogError(ex, @string);
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw ex;
			}
		}

		// Token: 0x06017189 RID: 94601 RVA: 0x008D087C File Offset: 0x008CEA7C
		public void CheckOutListItem(Guid id, Guid listId, int itemId)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemId, false);
				object[] array = new object[] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCheckOutItem), array));
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowCheckOutListItemError", new object[0]);
				if (listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				throw;
			}
		}

		// Token: 0x0601718A RID: 94602 RVA: 0x008D0918 File Offset: 0x008CEB18
		private void CommitCheckOutItem(Transaction txn, params object[] transData)
		{
			try
			{
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPFile file = listItemRecord.Item.File;
				file.CheckOut();
			}
			catch (Exception ex)
			{
				this.LogError(ex, SPResource.GetString("WorkflowCheckOutListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601718B RID: 94603 RVA: 0x008D0978 File Offset: 0x008CEB78
		public void CheckInListItem(Guid id, Guid listId, int itemId, string comment)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemId, false);
				object[] array = new object[] { listItemRecord, comment };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitCheckInItem), array));
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowCheckInListItemError", new object[0]);
				if (listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				throw;
			}
		}

		// Token: 0x0601718C RID: 94604 RVA: 0x008D0A1C File Offset: 0x008CEC1C
		private void CommitCheckInItem(Transaction txn, params object[] transData)
		{
			try
			{
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPFile file = listItemRecord.Item.File;
				string text = (string)transData[1];
				file.CheckIn(text);
			}
			catch (Exception ex)
			{
				this.LogError(ex, SPResource.GetString("WorkflowCheckInListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601718D RID: 94605 RVA: 0x008D0A88 File Offset: 0x008CEC88
		public void UndoCheckOutListItem(Guid id, Guid listId, int itemId)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemId, false);
				object[] array = new object[] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUndoCheckOutItem), array));
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowUndoCheckOutListItemError", new object[0]);
				if (listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				throw;
			}
		}

		// Token: 0x0601718E RID: 94606 RVA: 0x008D0B24 File Offset: 0x008CED24
		private void CommitUndoCheckOutItem(Transaction txn, params object[] transData)
		{
			try
			{
				SPWinOEWSSService.ListItemRecord listItemRecord = transData[0] as SPWinOEWSSService.ListItemRecord;
				SPFile file = listItemRecord.Item.File;
				file.UndoCheckOut();
			}
			catch (Exception ex)
			{
				this.LogError(ex, SPResource.GetString("WorkflowUndoCheckOutListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601718F RID: 94607 RVA: 0x008D0B84 File Offset: 0x008CED84
		public void InitializeForEvent(Guid id, Guid listId, int itemId)
		{
		}

		// Token: 0x06017190 RID: 94608 RVA: 0x008D0B88 File Offset: 0x008CED88
		public void UpdateListItemPermissions(Guid id, Guid listId, SPItemKey itemKey, HybridDictionary addedPermissions, HybridDictionary removedPermissions)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				flag = true;
				if (splist.HasExternalDataSource)
				{
					throw new NotSupportedException();
				}
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
				if (listItemRecord == null)
				{
					throw new InvalidOperationException();
				}
				SPWinOEWSSService.PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
				itemPermissionRecord.ModifyUncommittedSpecialPermissions(addedPermissions, removedPermissions);
				if (!itemPermissionRecord.AddedToBatch)
				{
					object[] array = new object[] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdatePermission), array));
					itemPermissionRecord.AddedToBatch = true;
				}
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowUpdateListItemSpecialPermissionsError", new object[0]);
				if (ex is NotSupportedException)
				{
					this.LogError(SPResource.GetString("WorkflowExternalListItemPermissionError", new object[0]), @string);
				}
				else if (flag && listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				throw;
			}
		}

		// Token: 0x06017191 RID: 94609 RVA: 0x008D0CA4 File Offset: 0x008CEEA4
		public void ResetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				flag = true;
				if (splist.HasExternalDataSource)
				{
					throw new NotSupportedException();
				}
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
				if (listItemRecord == null)
				{
					throw new InvalidOperationException();
				}
				SPWinOEWSSService.PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
				itemPermissionRecord.ClearPermissionCache();
				itemPermissionRecord.IsPermissionResetInCache = true;
				if (!itemPermissionRecord.AddedToBatch)
				{
					object[] array = new object[] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdatePermission), array));
					itemPermissionRecord.AddedToBatch = true;
				}
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowResetListItemSpecialPermissionsError", new object[0]);
				if (ex is NotSupportedException)
				{
					this.LogError(SPResource.GetString("WorkflowExternalListItemPermissionError", new object[0]), @string);
				}
				else if (flag && listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				SPWorkflowUtility.TraceChannelException(ex);
				throw;
			}
		}

		// Token: 0x06017192 RID: 94610 RVA: 0x008D0DC4 File Offset: 0x008CEFC4
		private HybridDictionary GetListItemPermissionsAsOwner(SPListItem item, SPWinOEWSSService.PermissionRecord permissionRecord)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (permissionRecord == null)
			{
				throw new ArgumentNullException("permissionRecord");
			}
			HybridDictionary hybridDictionary = new HybridDictionary();
			SPWeb web = this.Web;
			if (web == null)
			{
				throw new InvalidOperationException("web");
			}
			if (this.RunAsUser == SPWorkflowUserContext.Owner || base.CurrentWorkflow.OwnerUser.ID == base.CurrentWorkflow.AuthorUser.ID)
			{
				SPWinOEWSSService.GetListItemPermissionsAsOwnerInternal(item, permissionRecord, web, ref hybridDictionary);
			}
			else
			{
				SPUser ownerUser = base.CurrentWorkflow.OwnerUser;
				if (ownerUser == null)
				{
					throw new InvalidOperationException("owner");
				}
				using (SPSite spsite = new SPSite(web.Site.ID, ownerUser.UserToken))
				{
					if (spsite == null)
					{
						throw new InvalidOperationException("ownerSite");
					}
					using (SPWeb spweb = spsite.OpenWeb(web.ID))
					{
						if (spweb == null)
						{
							throw new InvalidOperationException("ownerWeb");
						}
						SPWinOEWSSService.GetListItemPermissionsAsOwnerInternal(item, permissionRecord, spweb, ref hybridDictionary);
					}
				}
			}
			return hybridDictionary;
		}

		// Token: 0x06017193 RID: 94611 RVA: 0x008D0EE0 File Offset: 0x008CF0E0
		public void UpdateModerationStatus(Guid id, Guid listId, SPItemKey itemKey, SPModerationStatusType newModerationStatus, string comments)
		{
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				flag = true;
				if (splist.HasExternalDataSource)
				{
					throw new NotSupportedException();
				}
				this.ClearListItemCache();
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
				SPListItem item = listItemRecord.Item;
				if (!item.DoesUserHavePermissions(SPBasePermissions.EditListItems | SPBasePermissions.ApproveItems))
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						try
						{
							ULS.SendTraceTag(23951253U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWeb.CurrentUser.ID: {0} on SPListItem.ID {1} in SPLIst.ID: {2} does not have permissions: SPBasePermissions.ApproveItems or SPBasePermissions.EditListItems. UnauthorizedAccessException exception is being thrown. ", new object[]
							{
								webForListItemService.CurrentUser.ID,
								item.ID,
								listId
							});
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(23951254U, ULSCat.msoulscat_WSS_Workflow, ex);
						}
					}
					throw new UnauthorizedAccessException();
				}
				if (!splist.EnableModeration)
				{
					this.LogError("", SPResource.GetString(webForListItemService.LanguageCulture, "WorkflowContentApporvalNotEnabledError", new object[0]));
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						ULS.SendTraceTag(23951255U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPList.EnableModeration is false but user is trying to use it in workflow. Content Approval logic is being skipped.");
					}
				}
				else
				{
					object[] array = new object[]
					{
						listId,
						itemKey,
						newModerationStatus,
						comments,
						webForListItemService.CurrentUser.ID
					};
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						try
						{
							ULS.SendTraceTag(23951256U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Calling CommitUpdateModerationStatus with the following values. ListId: {0} SPItemKey.Key: {1} SPModerationStatusType: {2} SPWeb.CurrentUser.Xml (ID is passed): {3}", new object[]
							{
								listId,
								itemKey.Key,
								newModerationStatus,
								webForListItemService.CurrentUser.Xml
							});
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(23951257U, ULSCat.msoulscat_WSS_Workflow, ex2);
						}
					}
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitUpdateModerationStatus), array));
				}
			}
			catch (Exception ex3)
			{
				if (flag && listItemRecord == null)
				{
					this.LogError(ex3, SPResource.GetString("WorkflowListItemNotFound", new object[0]));
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						ULS.SendExceptionTag(23951258U, ULSCat.msoulscat_WSS_Workflow, ex3);
					}
				}
				else
				{
					this.LogError(ex3, SPResource.GetString("WorkflowUpdateListItemError", new object[0]));
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						ULS.SendExceptionTag(23951259U, ULSCat.msoulscat_WSS_Workflow, ex3);
					}
				}
				SPWorkflowUtility.TraceChannelException(ex3);
				throw;
			}
		}

		// Token: 0x06017194 RID: 94612 RVA: 0x008D11D8 File Offset: 0x008CF3D8
		private void CommitUpdateModerationStatus(Transaction txn, params object[] transData)
		{
			try
			{
				Guid guid = (Guid)transData[0];
				int id = ((SPItemKey)transData[1]).Id;
				SPModerationStatusType spmoderationStatusType = (SPModerationStatusType)transData[2];
				string text = (string)transData[3];
				int num = (int)transData[4];
				SPWeb parentWeb = base.CurrentWorkflow.ParentWeb;
				SPList splist = parentWeb.Lists[guid];
				SPListItem itemById = splist.GetItemById(id);
				SPModerationInformation moderationInformation = itemById.ModerationInformation;
				if (moderationInformation != null)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						try
						{
							ULS.SendTraceTag(23951260U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPModerationInformation is not null. Attemping to update item with new value.");
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(23951261U, ULSCat.msoulscat_WSS_Workflow, ex);
						}
					}
					moderationInformation.Status = spmoderationStatusType;
					if (text != null)
					{
						if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
						{
							try
							{
								ULS.SendTraceTag(23951262U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPModerationInformation.Status (comments) is not null and being set to user defined value.");
							}
							catch (Exception ex2)
							{
								ULS.SendExceptionTag(23951263U, ULSCat.msoulscat_WSS_Workflow, ex2);
							}
						}
						moderationInformation.Comment = text;
					}
					if (splist.BaseType != SPBaseType.DocumentLibrary)
					{
						if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
						{
							try
							{
								ULS.SendTraceTag(23951264U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Not SPBaseType.DocumentLibrary updating field (SPListItem[SPBuiltInFieldId.Editor]) to passed in user id: {0} for itemid {1} in SPList.ID: {2}.", new object[] { num, itemById.ID, splist.ID });
							}
							catch (Exception ex3)
							{
								ULS.SendExceptionTag(23951265U, ULSCat.msoulscat_WSS_Workflow, ex3);
							}
						}
						itemById[SPBuiltInFieldId.Editor] = num;
					}
					itemById.Update();
				}
			}
			catch (Exception ex4)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					ULS.SendExceptionTag(23951266U, ULSCat.msoulscat_WSS_Workflow, ex4);
				}
				this.LogError(ex4, SPResource.GetString("WorkflowUpdateListItemError", new object[0]));
				SPWorkflowUtility.TraceChannelException(ex4);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017195 RID: 94613 RVA: 0x008D143C File Offset: 0x008CF63C
		private static void GetListItemPermissionsAsOwnerInternal(SPListItem item, SPWinOEWSSService.PermissionRecord permissionRecord, SPWeb ownerWeb, ref HybridDictionary permissions)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (permissions == null)
			{
				throw new ArgumentNullException("permissions");
			}
			if (ownerWeb == null)
			{
				throw new ArgumentNullException("ownerWeb");
			}
			if (permissions == null)
			{
				throw new ArgumentNullException("permissions");
			}
			SPList splist = ownerWeb.Lists[item.ParentList.ID];
			string text = item.Url.Substring(0, item.Url.LastIndexOf("/", StringComparison.Ordinal));
			if (!string.IsNullOrEmpty(text))
			{
				text = SPUrlUtility.CombineUrl(ownerWeb.ServerRelativeUrl, text);
			}
			SPSecurableObject spsecurableObject;
			if (item.IsNew)
			{
				if (string.IsNullOrEmpty(text))
				{
					spsecurableObject = splist;
				}
				else
				{
					spsecurableObject = SPUtility.GetSecurableObjectFromUrl(ownerWeb, text);
				}
			}
			else
			{
				SPListItem itemById = splist.GetItemById(item.ID);
				if (itemById.HasUniqueRoleAssignments && permissionRecord.IsPermissionResetInCache)
				{
					if (string.IsNullOrEmpty(text))
					{
						spsecurableObject = splist;
					}
					else
					{
						spsecurableObject = SPUtility.GetSecurableObjectFromUrl(ownerWeb, text);
					}
				}
				else
				{
					spsecurableObject = itemById;
				}
			}
			if (spsecurableObject != null)
			{
				foreach (object obj in spsecurableObject.RoleAssignments)
				{
					SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
					ArrayList arrayList = new ArrayList();
					foreach (object obj2 in sproleAssignment.RoleDefinitionBindings)
					{
						SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
						arrayList.Add(sproleDefinition.Id);
					}
					permissions[sproleAssignment.Member.ID] = arrayList;
				}
			}
		}

		// Token: 0x06017196 RID: 94614 RVA: 0x008D15FC File Offset: 0x008CF7FC
		public HybridDictionary GetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey)
		{
			return this.GetListItemPermissionsInternal(id, listId, itemKey);
		}

		// Token: 0x06017197 RID: 94615 RVA: 0x008D1608 File Offset: 0x008CF808
		internal HybridDictionary GetListItemPermissionsInternal(Guid id, Guid listId, SPItemKey itemKey)
		{
			if (SPItemKey.IsEmpty(itemKey))
			{
				throw new ArgumentException("itemKey");
			}
			HybridDictionary hybridDictionary = null;
			SPWinOEWSSService.ListItemRecord listItemRecord = null;
			bool flag = false;
			try
			{
				SPWeb webForListItemService = this.GetWebForListItemService();
				SPList splist = webForListItemService.Lists[listId];
				flag = true;
				if (splist.HasExternalDataSource)
				{
					throw new NotSupportedException();
				}
				listItemRecord = this.RetrieveListItem(webForListItemService, id, listId, itemKey, false);
				SPListItem item = listItemRecord.Item;
				SPWinOEWSSService.PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
				hybridDictionary = this.GetListItemPermissionsAsOwner(item, itemPermissionRecord);
				HybridDictionary uncommittedAddedPermissions = itemPermissionRecord.UncommittedAddedPermissions;
				foreach (object obj in uncommittedAddedPermissions.Keys)
				{
					ArrayList arrayList = (ArrayList)uncommittedAddedPermissions[obj];
					if (hybridDictionary.Contains(obj))
					{
						ArrayList arrayList2 = hybridDictionary[obj] as ArrayList;
						foreach (object obj2 in arrayList)
						{
							if (!arrayList2.Contains(obj2))
							{
								arrayList2.Add(obj2);
							}
						}
						hybridDictionary[obj] = arrayList2;
					}
					else
					{
						hybridDictionary[obj] = arrayList;
					}
				}
				HybridDictionary uncommittedRemovedPermissions = itemPermissionRecord.UncommittedRemovedPermissions;
				foreach (object obj3 in uncommittedRemovedPermissions.Keys)
				{
					ArrayList arrayList3 = (ArrayList)uncommittedRemovedPermissions[obj3];
					if (hybridDictionary.Contains(obj3))
					{
						ArrayList arrayList4 = hybridDictionary[obj3] as ArrayList;
						foreach (object obj4 in arrayList3)
						{
							if (arrayList4.Contains(obj4))
							{
								arrayList4.Remove(obj4);
							}
						}
						hybridDictionary[obj3] = arrayList4;
					}
				}
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("WorkflowGetListItemSpecialPermissionsError", new object[0]);
				if (ex is NotSupportedException)
				{
					this.LogError(SPResource.GetString("WorkflowExternalListItemPermissionError", new object[0]), @string);
				}
				else if (flag && listItemRecord == null)
				{
					this.LogError(SPResource.GetString("WorkflowListItemNotFound", new object[0]), @string);
				}
				else
				{
					this.LogError(ex, @string);
				}
				throw;
			}
			if (hybridDictionary == null)
			{
				hybridDictionary = new HybridDictionary();
			}
			return hybridDictionary;
		}

		// Token: 0x06017198 RID: 94616 RVA: 0x008D18FC File Offset: 0x008CFAFC
		public override void BeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
		{
			base.BeforeWorkflowRun(workflow, pendingWork);
			this.InitializeChannel();
		}

		// Token: 0x06017199 RID: 94617 RVA: 0x008D190C File Offset: 0x008CFB0C
		public override void AfterWorkflowRun(Guid instanceId)
		{
			if (SPWinOEWSSService.s_webs != null)
			{
				for (int i = 0; i < SPWinOEWSSService.s_webs.Count; i++)
				{
					if (SPWinOEWSSService.s_webs[i] != null)
					{
						SPWorkflow spworkflow = SPGlobal.WorkflowManager.FetchRunningInstance(instanceId);
						if (spworkflow != null)
						{
							spworkflow.OnDirtyEventReceivers -= SPWinOEWSSService.s_webs[i].Lists.SetListsStateAsDirty;
						}
						SPSite site = SPWinOEWSSService.s_webs[i].Site;
						SPWinOEWSSService.s_webs[i].Close();
						if (site != null)
						{
							site.Close();
						}
					}
					SPWinOEWSSService.s_webs[i] = null;
				}
			}
			this.InitializeChannel();
			this.ClearDirtyListIds();
			base.AfterWorkflowRun(instanceId);
		}

		// Token: 0x0601719A RID: 94618 RVA: 0x008D19C1 File Offset: 0x008CFBC1
		private void InitializeChannel()
		{
			this.RunAsUser = SPWorkflowUserContext.Default;
			this.ClearListItemCache();
			SPWinOEWSSService.s_webs = null;
		}

		// Token: 0x17006E71 RID: 28273
		// (get) Token: 0x0601719B RID: 94619 RVA: 0x008D19D6 File Offset: 0x008CFBD6
		// (set) Token: 0x0601719C RID: 94620 RVA: 0x008D19DD File Offset: 0x008CFBDD
		public SPWorkflowUserContext RunAsUser
		{
			get
			{
				return SPWinOEWSSService.s_runAsUser;
			}
			set
			{
				SPWinOEWSSService.s_runAsUser = value;
			}
		}

		// Token: 0x17006E72 RID: 28274
		// (get) Token: 0x0601719D RID: 94621 RVA: 0x008D19E8 File Offset: 0x008CFBE8
		public SPWeb Web
		{
			get
			{
				if (SPWinOEWSSService.s_webs == null)
				{
					SPWinOEWSSService.s_webs = new List<SPWeb>();
					for (int i = 0; i < 3; i++)
					{
						SPWinOEWSSService.s_webs.Add(null);
					}
				}
				if (SPWinOEWSSService.s_webs[(int)this.RunAsUser] == null)
				{
					SPWinOEWSSService.s_webs[(int)this.RunAsUser] = SPWinOEWSSService.GetWebForWorkflow(base.CurrentWorkflow, this.RunAsUser);
				}
				return SPWinOEWSSService.s_webs[(int)this.RunAsUser];
			}
		}

		// Token: 0x0601719E RID: 94622 RVA: 0x008D1A60 File Offset: 0x008CFC60
		internal static SPWeb GetWebForWorkflow(SPWorkflow wf)
		{
			return SPWinOEWSSService.GetWebForWorkflow(wf, SPWorkflowUserContext.Default);
		}

		// Token: 0x0601719F RID: 94623 RVA: 0x008D1A6C File Offset: 0x008CFC6C
		internal static SPWeb GetWebForWorkflow(SPWorkflow wf, SPWorkflowUserContext runAsUser)
		{
			SPUserToken spuserToken = null;
			switch (runAsUser)
			{
			case SPWorkflowUserContext.Default:
				if (wf.ParentAssociation.IsDeclarative)
				{
					spuserToken = wf.AuthorUser.UserToken;
					if (SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
					{
						goto IL_01BA;
					}
					try
					{
						ULS.SendTraceTag(23951267U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Default. SPWorkflow.AuthorWorkflow.Xml: {0}", new object[] { wf.AuthorUser.Xml });
						goto IL_01BA;
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(23951296U, ULSCat.msoulscat_WSS_Workflow, ex);
						goto IL_01BA;
					}
				}
				spuserToken = SPUserToken.SystemAccount;
				if (SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					goto IL_01BA;
				}
				try
				{
					ULS.SendTraceTag(23951297U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Default. Run as user is SPUserToken.SystemAccount.");
					goto IL_01BA;
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(23951298U, ULSCat.msoulscat_WSS_Workflow, ex2);
					goto IL_01BA;
				}
				break;
			case SPWorkflowUserContext.Initiator:
				break;
			case SPWorkflowUserContext.Owner:
				goto IL_0152;
			default:
				goto IL_01BA;
			}
			spuserToken = wf.AuthorUser.UserToken;
			if (SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				goto IL_01BA;
			}
			try
			{
				ULS.SendTraceTag(23951299U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Initiator. SPWorkflow.UserToken.Xml: {0}", new object[] { wf.AuthorUser.Xml });
				goto IL_01BA;
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(23951300U, ULSCat.msoulscat_WSS_Workflow, ex3);
				goto IL_01BA;
			}
			IL_0152:
			spuserToken = wf.OwnerUser.UserToken;
			if (!SPKillSwitch.IsActivated(SPWinOEWSSService.SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951301U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Owner. SPWorkflow.OwnerUser.Xml: {0}", new object[] { wf.OwnerUser.Xml });
				}
				catch (Exception ex4)
				{
					ULS.SendExceptionTag(23951302U, ULSCat.msoulscat_WSS_Workflow, ex4);
				}
			}
			IL_01BA:
			Guid id = wf.ParentWeb.Site.ID;
			SPSite spsite = new SPSite(id, wf.ParentWeb.Site.Zone, spuserToken);
			if (spsite != null)
			{
				return spsite.OpenWeb(wf.ParentWeb.ID);
			}
			return null;
		}

		// Token: 0x0400EF77 RID: 61303
		private const int INT_E_CHECKOUT_REQUIRED = -2147024738;

		// Token: 0x0400EF78 RID: 61304
		private const int INT_E_CANNOT_COPY_TO_SELF = -2130245339;

		// Token: 0x0400EF79 RID: 61305
		private const int INT_E_ALREADY_EXISTS = -2130245374;

		// Token: 0x0400EF7A RID: 61306
		private const int INT_E_CHECKED_OUT = -2130245362;

		// Token: 0x0400EF7B RID: 61307
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EF7C RID: 61308
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch2 = new Guid("79CA152A-B578-4905-8134-22154FFFA6AD");

		// Token: 0x0400EF8A RID: 61322
		[ThreadStatic]
		private static Hashtable s_listItemCache;

		// Token: 0x0400EF8B RID: 61323
		[ThreadStatic]
		private static HashSet<Guid> s_dirtyListIds;

		// Token: 0x0400EF8C RID: 61324
		[ThreadStatic]
		private static Random _randomGenerator;

		// Token: 0x0400EF8D RID: 61325
		private static readonly Guid UsePathKillSwitch = new Guid("6285763A-CAFC-449C-A29E-CB9B0D71A591");

		// Token: 0x0400EF8E RID: 61326
		[ThreadStatic]
		private static SPWorkflowUserContext s_runAsUser;

		// Token: 0x0400EF8F RID: 61327
		[ThreadStatic]
		[NonSerialized]
		private static List<SPWeb> s_webs = null;

		// Token: 0x020024DC RID: 9436
		private class PermissionRecord
		{
			// Token: 0x17006E73 RID: 28275
			// (get) Token: 0x060171A2 RID: 94626 RVA: 0x008D1CE9 File Offset: 0x008CFEE9
			// (set) Token: 0x060171A3 RID: 94627 RVA: 0x008D1CF1 File Offset: 0x008CFEF1
			internal bool AddedToBatch
			{
				get
				{
					return this.m_addedToBatch;
				}
				set
				{
					this.m_addedToBatch = value;
				}
			}

			// Token: 0x17006E74 RID: 28276
			// (get) Token: 0x060171A4 RID: 94628 RVA: 0x008D1CFA File Offset: 0x008CFEFA
			internal bool IsEmpty
			{
				get
				{
					return (this.m_addedPermissions == null || this.m_addedPermissions.Count == 0) && (this.m_removedPermissions == null || this.m_removedPermissions.Count == 0) && !this.m_permissionResetInCache;
				}
			}

			// Token: 0x17006E75 RID: 28277
			// (get) Token: 0x060171A5 RID: 94629 RVA: 0x008D1D31 File Offset: 0x008CFF31
			internal HybridDictionary UncommittedAddedPermissions
			{
				get
				{
					if (this.m_addedPermissions == null)
					{
						this.m_addedPermissions = new HybridDictionary();
					}
					return this.m_addedPermissions;
				}
			}

			// Token: 0x17006E76 RID: 28278
			// (get) Token: 0x060171A6 RID: 94630 RVA: 0x008D1D4C File Offset: 0x008CFF4C
			internal HybridDictionary UncommittedRemovedPermissions
			{
				get
				{
					if (this.m_removedPermissions == null)
					{
						this.m_removedPermissions = new HybridDictionary();
					}
					return this.m_removedPermissions;
				}
			}

			// Token: 0x17006E77 RID: 28279
			// (get) Token: 0x060171A7 RID: 94631 RVA: 0x008D1D67 File Offset: 0x008CFF67
			// (set) Token: 0x060171A8 RID: 94632 RVA: 0x008D1D6F File Offset: 0x008CFF6F
			internal bool IsPermissionResetInCache
			{
				get
				{
					return this.m_permissionResetInCache;
				}
				set
				{
					this.m_permissionResetInCache = value;
				}
			}

			// Token: 0x060171A9 RID: 94633 RVA: 0x008D1D78 File Offset: 0x008CFF78
			internal void ModifyUncommittedSpecialPermissions(HybridDictionary addedPermissions, HybridDictionary removedPermissions)
			{
				if (addedPermissions == null && removedPermissions == null)
				{
					return;
				}
				HybridDictionary hybridDictionary = null;
				HybridDictionary hybridDictionary2 = null;
				if (addedPermissions != null)
				{
					hybridDictionary = new HybridDictionary();
					foreach (object obj in addedPermissions.Keys)
					{
						object obj2 = addedPermissions[obj];
						if (obj2 != null && (obj2 is SPRoleType || obj2 is int || obj2 is ArrayList))
						{
							ArrayList arrayList = obj2 as ArrayList;
							if (arrayList != null)
							{
								arrayList = (ArrayList)arrayList.Clone();
							}
							else
							{
								arrayList = new ArrayList();
								arrayList.Add(obj2);
							}
							hybridDictionary[obj] = arrayList;
						}
					}
				}
				if (removedPermissions != null)
				{
					hybridDictionary2 = new HybridDictionary();
					foreach (object obj3 in removedPermissions.Keys)
					{
						object obj4 = removedPermissions[obj3];
						if (obj4 != null && (obj4 is SPRoleType || obj4 is int || obj4 is ArrayList))
						{
							ArrayList arrayList2;
							if (obj4 is ArrayList)
							{
								arrayList2 = (ArrayList)((ArrayList)obj4).Clone();
							}
							else
							{
								arrayList2 = new ArrayList();
								arrayList2.Add(obj4);
							}
							hybridDictionary2[obj3] = arrayList2;
						}
					}
				}
				if (hybridDictionary != null)
				{
					foreach (object obj5 in hybridDictionary.Keys)
					{
						ArrayList arrayList3 = hybridDictionary[obj5] as ArrayList;
						if (arrayList3 != null && this.UncommittedRemovedPermissions.Contains(obj5))
						{
							ArrayList arrayList4 = this.UncommittedRemovedPermissions[obj5] as ArrayList;
							foreach (object obj6 in arrayList3)
							{
								if (arrayList4.Contains(obj6))
								{
									arrayList4.Remove(obj6);
								}
							}
							this.UncommittedRemovedPermissions[obj5] = arrayList4;
						}
					}
				}
				if (hybridDictionary2 != null)
				{
					foreach (object obj7 in hybridDictionary2.Keys)
					{
						ArrayList arrayList5 = hybridDictionary2[obj7] as ArrayList;
						if (arrayList5 != null && this.UncommittedAddedPermissions.Contains(obj7))
						{
							ArrayList arrayList6 = this.UncommittedAddedPermissions[obj7] as ArrayList;
							foreach (object obj8 in arrayList5)
							{
								if (arrayList6.Contains(obj8))
								{
									arrayList6.Remove(obj8);
								}
							}
							this.UncommittedAddedPermissions[obj7] = arrayList6;
						}
					}
				}
				if (hybridDictionary != null)
				{
					foreach (object obj9 in hybridDictionary.Keys)
					{
						ArrayList arrayList7 = hybridDictionary[obj9] as ArrayList;
						if (arrayList7 != null)
						{
							if (this.UncommittedAddedPermissions.Contains(obj9))
							{
								ArrayList arrayList8 = this.UncommittedAddedPermissions[obj9] as ArrayList;
								foreach (object obj10 in arrayList7)
								{
									if (!arrayList8.Contains(obj10))
									{
										arrayList8.Add(obj10);
									}
								}
								this.UncommittedAddedPermissions[obj9] = arrayList8;
							}
							else
							{
								this.UncommittedAddedPermissions[obj9] = arrayList7;
							}
						}
					}
				}
				if (hybridDictionary2 != null)
				{
					foreach (object obj11 in hybridDictionary2.Keys)
					{
						ArrayList arrayList9 = hybridDictionary2[obj11] as ArrayList;
						if (arrayList9 != null)
						{
							if (this.UncommittedRemovedPermissions.Contains(obj11))
							{
								ArrayList arrayList10 = this.UncommittedRemovedPermissions[obj11] as ArrayList;
								foreach (object obj12 in arrayList9)
								{
									if (!arrayList10.Contains(obj12))
									{
										arrayList10.Add(obj12);
									}
								}
								this.UncommittedRemovedPermissions[obj11] = arrayList10;
							}
							else
							{
								this.UncommittedRemovedPermissions[obj11] = arrayList9;
							}
						}
					}
				}
			}

			// Token: 0x060171AA RID: 94634 RVA: 0x008D22C0 File Offset: 0x008D04C0
			internal void ClearPermissionCache()
			{
				this.UncommittedAddedPermissions.Clear();
				this.UncommittedRemovedPermissions.Clear();
				this.m_permissionResetInCache = false;
			}

			// Token: 0x0400EF90 RID: 61328
			private HybridDictionary m_addedPermissions;

			// Token: 0x0400EF91 RID: 61329
			private HybridDictionary m_removedPermissions;

			// Token: 0x0400EF92 RID: 61330
			private bool m_permissionResetInCache;

			// Token: 0x0400EF93 RID: 61331
			private bool m_addedToBatch;
		}

		// Token: 0x020024DD RID: 9437
		private class ListItemRecord
		{
			// Token: 0x060171AB RID: 94635 RVA: 0x008D22DF File Offset: 0x008D04DF
			public ListItemRecord(SPItemKey itemKey, SPListItem item, bool addedToBatch, bool isNewItem)
			{
				this.ItemKey = itemKey;
				this.m_item = item;
				this.m_addedToBatch = addedToBatch;
				this.IsNewItem = isNewItem;
			}

			// Token: 0x17006E78 RID: 28280
			// (get) Token: 0x060171AC RID: 94636 RVA: 0x008D2304 File Offset: 0x008D0504
			// (set) Token: 0x060171AD RID: 94637 RVA: 0x008D230C File Offset: 0x008D050C
			public SPListItem Item
			{
				get
				{
					return this.m_item;
				}
				set
				{
					this.m_item = value;
				}
			}

			// Token: 0x17006E79 RID: 28281
			// (get) Token: 0x060171AE RID: 94638 RVA: 0x008D2315 File Offset: 0x008D0515
			// (set) Token: 0x060171AF RID: 94639 RVA: 0x008D231D File Offset: 0x008D051D
			public bool AddedToBatch
			{
				get
				{
					return this.m_addedToBatch;
				}
				set
				{
					this.m_addedToBatch = value;
				}
			}

			// Token: 0x060171B0 RID: 94640 RVA: 0x008D2326 File Offset: 0x008D0526
			internal void DelayModeration(string modStatValue, string modStatComments)
			{
				this.m_modStatValue = modStatValue;
				this.m_modStatComments = modStatComments;
				this.m_doDelayedModerationUpdates = true;
			}

			// Token: 0x17006E7A RID: 28282
			// (get) Token: 0x060171B1 RID: 94641 RVA: 0x008D233D File Offset: 0x008D053D
			internal bool NeedsDelayedModeration
			{
				get
				{
					return this.m_doDelayedModerationUpdates;
				}
			}

			// Token: 0x060171B2 RID: 94642 RVA: 0x008D2345 File Offset: 0x008D0545
			internal void DoDelayedModeration(SPListItem theItem)
			{
				if (this.m_modStatValue != null)
				{
					theItem["_ModerationStatus"] = this.m_modStatValue;
				}
				if (this.m_modStatComments != null)
				{
					theItem["_ModerationComments"] = this.m_modStatComments;
				}
			}

			// Token: 0x17006E7B RID: 28283
			// (get) Token: 0x060171B3 RID: 94643 RVA: 0x008D2379 File Offset: 0x008D0579
			internal Hashtable UncommittedProperties
			{
				get
				{
					if (this.m_documentProperties == null)
					{
						this.m_documentProperties = new Hashtable();
					}
					return this.m_documentProperties;
				}
			}

			// Token: 0x17006E7C RID: 28284
			// (get) Token: 0x060171B4 RID: 94644 RVA: 0x008D2394 File Offset: 0x008D0594
			internal SPWinOEWSSService.PermissionRecord ItemPermissionRecord
			{
				get
				{
					if (this.m_itemPermissionRecord == null)
					{
						this.m_itemPermissionRecord = new SPWinOEWSSService.PermissionRecord();
					}
					return this.m_itemPermissionRecord;
				}
			}

			// Token: 0x17006E7D RID: 28285
			// (get) Token: 0x060171B5 RID: 94645 RVA: 0x008D23AF File Offset: 0x008D05AF
			internal byte[] DocumentBytes
			{
				get
				{
					return this.m_documentBytes;
				}
			}

			// Token: 0x060171B6 RID: 94646 RVA: 0x008D23B8 File Offset: 0x008D05B8
			internal void ModifyUncommittedDocumentProperties(Hashtable itemProperties)
			{
				IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object key = enumerator.Key;
					object value = enumerator.Value;
					this.UncommittedProperties[key] = value;
				}
			}

			// Token: 0x060171B7 RID: 94647 RVA: 0x008D23F1 File Offset: 0x008D05F1
			internal void ModifyDocumentBytes(byte[] documentBytes)
			{
				this.m_documentBytes = documentBytes;
			}

			// Token: 0x17006E7E RID: 28286
			// (get) Token: 0x060171B8 RID: 94648 RVA: 0x008D23FA File Offset: 0x008D05FA
			// (set) Token: 0x060171B9 RID: 94649 RVA: 0x008D2402 File Offset: 0x008D0602
			internal Hashtable EntityInstanceProperties { get; set; }

			// Token: 0x17006E7F RID: 28287
			// (get) Token: 0x060171BA RID: 94650 RVA: 0x008D240B File Offset: 0x008D060B
			// (set) Token: 0x060171BB RID: 94651 RVA: 0x008D2413 File Offset: 0x008D0613
			internal SPItemKey ItemKey { get; private set; }

			// Token: 0x17006E80 RID: 28288
			// (get) Token: 0x060171BC RID: 94652 RVA: 0x008D241C File Offset: 0x008D061C
			// (set) Token: 0x060171BD RID: 94653 RVA: 0x008D2424 File Offset: 0x008D0624
			internal bool IsNewItem { get; private set; }

			// Token: 0x0400EF94 RID: 61332
			private SPListItem m_item;

			// Token: 0x0400EF95 RID: 61333
			private bool m_addedToBatch;

			// Token: 0x0400EF96 RID: 61334
			private bool m_doDelayedModerationUpdates;

			// Token: 0x0400EF97 RID: 61335
			private string m_modStatValue;

			// Token: 0x0400EF98 RID: 61336
			private string m_modStatComments;

			// Token: 0x0400EF99 RID: 61337
			private byte[] m_documentBytes;

			// Token: 0x0400EF9A RID: 61338
			private Hashtable m_documentProperties;

			// Token: 0x0400EF9B RID: 61339
			private SPWinOEWSSService.PermissionRecord m_itemPermissionRecord;
		}

		// Token: 0x020024DE RID: 9438
		private class WorkflowUserGroupHelper
		{
			// Token: 0x060171BE RID: 94654 RVA: 0x008D242D File Offset: 0x008D062D
			internal SPGroup GetWorkflowUserGroup(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				if (this.m_group != null)
				{
					return this.m_group;
				}
				this.m_group = SPWinOEWSSService.WorkflowUserGroupHelper.EnsureWorkflowUserGroup(web);
				return this.m_group;
			}

			// Token: 0x060171BF RID: 94655 RVA: 0x008D245E File Offset: 0x008D065E
			internal void AddUser(int userId)
			{
				if (this.m_users == null)
				{
					this.m_users = new List<int>();
				}
				this.m_users.Add(userId);
			}

			// Token: 0x060171C0 RID: 94656 RVA: 0x008D2500 File Offset: 0x008D0700
			internal void CommitAddUser(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				if (this.m_users == null)
				{
					return;
				}
				IEnumerable<int> userIds = this.m_users.Distinct<int>();
				if (web.CurrentUser != null && web.CurrentUser.ID == 1073741823)
				{
					SPWinOEWSSService.WorkflowUserGroupHelper.CommitAddUserInternal(web, userIds);
					return;
				}
				SPUtility.ValidateFormDigest();
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ID))
						{
							SPWinOEWSSService.WorkflowUserGroupHelper.CommitAddUserInternal(spweb, userIds);
						}
					}
				});
			}

			// Token: 0x060171C1 RID: 94657 RVA: 0x008D2638 File Offset: 0x008D0838
			private static SPGroup EnsureWorkflowUserGroup(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				SPGroup spgroup = SPWinOEWSSService.WorkflowUserGroupHelper.GetExistingWorkflowUserGroup(web);
				if (spgroup != null)
				{
					return spgroup;
				}
				if (web.CurrentUser != null && web.CurrentUser.ID == 1073741823)
				{
					spgroup = SPWinOEWSSService.WorkflowUserGroupHelper.CreateWorkflowUserGroup(web);
				}
				else
				{
					int groupId = 0;
					SPUtility.ValidateFormDigest();
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite = new SPSite(web.Site.ID))
						{
							using (SPWeb spweb = spsite.OpenWeb(web.ID))
							{
								SPGroup spgroup2 = SPWinOEWSSService.WorkflowUserGroupHelper.CreateWorkflowUserGroup(spweb);
								if (spgroup2 != null)
								{
									groupId = spgroup2.ID;
								}
							}
						}
					});
					if (groupId != 0)
					{
						spgroup = web.SiteGroups.GetByIDNoThrow(groupId);
					}
				}
				return spgroup;
			}

			// Token: 0x060171C2 RID: 94658 RVA: 0x008D26F4 File Offset: 0x008D08F4
			private static void CommitAddUserInternal(SPWeb web, IEnumerable<int> userIds)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				if (userIds == null)
				{
					throw new ArgumentNullException("userIds");
				}
				SPGroup spgroup = SPWinOEWSSService.WorkflowUserGroupHelper.GetExistingWorkflowUserGroup(web);
				if (spgroup == null)
				{
					spgroup = SPWinOEWSSService.WorkflowUserGroupHelper.CreateWorkflowUserGroup(web);
				}
				if (spgroup == null)
				{
					throw new InvalidOperationException();
				}
				foreach (int num in userIds)
				{
					if (spgroup.Users.GetByIDNoThrow(num) == null)
					{
						SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(num);
						if (byIDNoThrow != null)
						{
							spgroup.Users.AddUser(byIDNoThrow);
						}
					}
				}
			}

			// Token: 0x060171C3 RID: 94659 RVA: 0x008D2798 File Offset: 0x008D0998
			private static SPGroup GetExistingWorkflowUserGroup(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				string text = web.AllProperties["vti_workflowusergroup"] as string;
				int num;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
				{
					return web.SiteGroups.GetByIDNoThrow(num);
				}
				return null;
			}

			// Token: 0x060171C4 RID: 94660 RVA: 0x008D27EC File Offset: 0x008D09EC
			private static SPGroup CreateWorkflowUserGroup(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				string @string = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupName", new object[] { web.Title });
				string text = SPUtilityInternal.NormalizeSharePointGroupName(@string, web.Title);
				string string2 = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupDescription", new object[] { web.Title });
				string string3 = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupDescriptionRichText", new object[]
				{
					SPHttpUtility.HtmlEncode(web.Title),
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, false))
				});
				SPGroup spgroup = null;
				SPUser currentUser = web.CurrentUser;
				try
				{
					web.SiteGroups.Add(text, currentUser, currentUser, string2);
					spgroup = web.SiteGroups[text];
				}
				catch (SPException)
				{
					string text2 = @string + " " + (new Random().Next(9000) + 1000).ToString(CultureInfo.InvariantCulture);
					string text3 = SPUtilityInternal.NormalizeSharePointGroupName(text2, web.Title);
					try
					{
						web.SiteGroups.Add(text3, currentUser, currentUser, string2);
						spgroup = web.SiteGroups[text3];
					}
					catch (SPException)
					{
						text2 = @string + " " + Guid.NewGuid().ToString();
						text3 = SPUtilityInternal.NormalizeSharePointGroupName(text2, web.Title);
						try
						{
							web.SiteGroups.Add(text3, currentUser, currentUser, string2);
							spgroup = web.SiteGroups[text3];
						}
						catch (SPException)
						{
							string string4 = SPResource.GetString(web.LanguageCulture, "WorkflowUserGroupCreationError", new object[] { text3 });
							ULS.SendTraceTag(1664693615U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, string4);
							throw;
						}
					}
				}
				if (web.AssociatedOwnerGroup != null)
				{
					spgroup.Owner = web.AssociatedOwnerGroup;
					spgroup.Update();
				}
				SPFieldMultiLineText spfieldMultiLineText = null;
				try
				{
					SPField spfield = web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
					spfieldMultiLineText = spfield as SPFieldMultiLineText;
				}
				catch (ArgumentException ex)
				{
					if (!SPKillSwitch.IsActivated(SPWinOEWSSService.WorkflowUserGroupHelper.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454043U, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				if (spfieldMultiLineText != null)
				{
					string text4 = (spfieldMultiLineText.RichText ? string3 : string2);
					SPListItem itemByIdSelectedFields = web.SiteUserInfoList.GetItemByIdSelectedFields(spgroup.ID, new string[0]);
					if (itemByIdSelectedFields != null)
					{
						itemByIdSelectedFields[spfieldMultiLineText.InternalName] = text4;
						itemByIdSelectedFields.Update();
					}
				}
				web.AllProperties["vti_workflowusergroup"] = spgroup.ID.ToString(CultureInfo.InvariantCulture);
				web.Update();
				return spgroup;
			}

			// Token: 0x0400EF9F RID: 61343
			private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

			// Token: 0x0400EFA0 RID: 61344
			private SPGroup m_group;

			// Token: 0x0400EFA1 RID: 61345
			private List<int> m_users;
		}
	}
}
