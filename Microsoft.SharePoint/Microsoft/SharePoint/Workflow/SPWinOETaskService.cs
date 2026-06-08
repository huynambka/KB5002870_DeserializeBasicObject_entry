using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Transactions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024DA RID: 9434
	internal class SPWinOETaskService : SPWorkflowExternalDataExchangeService, ITaskService
	{
		// Token: 0x17006E6B RID: 28267
		// (get) Token: 0x06017101 RID: 94465 RVA: 0x008C9C61 File Offset: 0x008C7E61
		public IDictionary<Guid, SPListItem> PendingTask
		{
			get
			{
				if (SPWinOETaskService.s_pendingTasks == null)
				{
					SPWinOETaskService.s_pendingTasks = new Dictionary<Guid, SPListItem>();
				}
				return SPWinOETaskService.s_pendingTasks;
			}
		}

		// Token: 0x17006E6C RID: 28268
		// (get) Token: 0x06017102 RID: 94466 RVA: 0x008C9C79 File Offset: 0x008C7E79
		public IDictionary<Guid, bool> CommittedTask
		{
			get
			{
				if (SPWinOETaskService.s_committedTasks == null)
				{
					SPWinOETaskService.s_committedTasks = new Dictionary<Guid, bool>();
				}
				return SPWinOETaskService.s_committedTasks;
			}
		}

		// Token: 0x06017103 RID: 94467 RVA: 0x008C9C94 File Offset: 0x008C7E94
		public int CreateTask(Guid taskId, SPWorkflowTaskProperties properties, HybridDictionary specialPermissions)
		{
			int num;
			try
			{
				SPContentTypeId root = SPContentTypeId.Root;
				num = this.CreateTaskWithContentTypeInternal(taskId, properties, true, root, specialPermissions);
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049654U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454024U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
			return num;
		}

		// Token: 0x06017104 RID: 94468 RVA: 0x008C9D18 File Offset: 0x008C7F18
		public int CreateTaskWithContentType(Guid taskId, SPWorkflowTaskProperties properties, string taskContentTypeId, HybridDictionary specialPermissions)
		{
			int num;
			try
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(taskContentTypeId);
				num = this.CreateTaskWithContentTypeInternal(taskId, properties, false, spcontentTypeId, specialPermissions);
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049655U, ULSCat.msoulscat_WSS_Workflow, ex);
					if (string.IsNullOrEmpty(taskContentTypeId))
					{
						ULS.SendTraceTag(23454025U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "TaskContentTypeId is not valid. The passed in string is null or an empty string.");
					}
					if (Guid.Empty == taskId)
					{
						ULS.SendTraceTag(23454026U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "TaskId is an empty guid.");
					}
				}
				else
				{
					ULS.SendTraceTag(23454027U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
			return num;
		}

		// Token: 0x06017105 RID: 94469 RVA: 0x008C9DE4 File Offset: 0x008C7FE4
		internal int CreateTaskWithContentTypeInternal(Guid taskId, SPWorkflowTaskProperties properties, bool useDefaultContentType, SPContentTypeId ctid, HybridDictionary specialPermissions)
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			if (!useDefaultContentType && !ctid.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow", new object[0]));
			}
			SPWeb parentWeb = base.CurrentWorkflow.ParentWeb;
			SPListItem splistItem = null;
			SPList taskList = currentWorkflow.TaskList;
			if (taskList == null)
			{
				ULSEvent.eventULS5635.Send(SPResource.GetString("WorkflowTaskListMissing", new object[0]));
				return -1;
			}
			if (this.PendingTask.ContainsKey(taskId))
			{
				splistItem = this.PendingTask[taskId];
			}
			if (splistItem == null)
			{
				splistItem = taskList.AddItem();
			}
			if (splistItem == null)
			{
				return -1;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWTASKSCREATED);
			SPReliabilityMonitorBase.WriteUsageTag(19994656U, "CreateTask Workflow 2010", null, default(Guid), null, null);
			SPField spfield = taskList.Fields.GetFieldById(SPBuiltInFieldId.TaskStatus, false);
			if (spfield != null)
			{
				splistItem.SetValue(null, spfield.DefaultValue, spfield, true);
			}
			spfield = taskList.Fields.GetFieldById(SPBuiltInFieldId.Priority, false);
			if (spfield != null)
			{
				splistItem.SetValue(null, spfield.DefaultValue, spfield, true);
			}
			spfield = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowListId, false);
			if (spfield != null && currentWorkflow.ListId != Guid.Empty)
			{
				splistItem.SetValue(null, currentWorkflow.ListId, spfield, true);
			}
			spfield = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowItemId, false);
			if (spfield != null && currentWorkflow.ItemId != -1)
			{
				splistItem.SetValue(null, currentWorkflow.ItemId, spfield, true);
			}
			spfield = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowName, false);
			if (spfield != null)
			{
				splistItem.SetValue(null, currentWorkflow.ParentAssociation.Name, spfield, true);
			}
			if (useDefaultContentType)
			{
				ctid = currentWorkflow.ParentAssociation.TaskListContentTypeId;
			}
			SPContentType spcontentType = null;
			foreach (object obj in taskList.ContentTypes)
			{
				SPContentType spcontentType2 = (SPContentType)obj;
				if (spcontentType2.Id.Parent == ctid || spcontentType2.Id == ctid)
				{
					spcontentType = spcontentType2;
					break;
				}
			}
			if (spcontentType == null)
			{
				SPContentTypeId spcontentTypeId = taskList.ContentTypes.BestMatch(ctid);
				if (ctid.Parent == spcontentTypeId.Parent)
				{
					ctid = spcontentTypeId;
					spcontentType = taskList.ContentTypes[spcontentTypeId];
				}
			}
			splistItem[SPBuiltInFieldId.ContentTypeId] = spcontentType.Id;
			splistItem[SPBuiltInFieldId.GUID] = taskId;
			int reservedItemId = currentWorkflow.GetReservedItemId(taskList, taskId);
			splistItem[SPBuiltInFieldId.ID] = reservedItemId;
			splistItem[SPBuiltInFieldId.WorkflowInstanceID] = currentWorkflow.InstanceId.ToString();
			if (!string.IsNullOrEmpty(currentWorkflow.MeetingWorkspaceInstanceId))
			{
				splistItem[SPBuiltInFieldId.InstanceID] = currentWorkflow.MeetingWorkspaceInstanceId;
			}
			splistItem[SPBuiltInFieldId.Author] = currentWorkflow.Author;
			SPWorkflowTemplate baseTemplate = currentWorkflow.ParentAssociation.BaseTemplate;
			splistItem[SPBuiltInFieldId.FormURN] = (string)baseTemplate["Task" + properties.TaskType.ToString(CultureInfo.InvariantCulture) + "_FormURN"];
			splistItem[SPBuiltInFieldId.SendEmailNotification] = true;
			splistItem[SPBuiltInFieldId.HasCustomEmailBody] = false;
			properties.ExtendedProperties[SPBuiltInFieldId.GUID] = splistItem[SPBuiltInFieldId.GUID];
			properties.ExtendedProperties[SPBuiltInFieldId.ID] = splistItem[SPBuiltInFieldId.ID];
			if (properties.ExtendedProperties.ContainsKey("WorkflowVersion"))
			{
				properties.ExtendedProperties.Remove("WorkflowVersion");
			}
			if (properties.ExtendedProperties.ContainsKey(SPBuiltInFieldId.WorkflowVersion))
			{
				properties.ExtendedProperties.Remove(SPBuiltInFieldId.WorkflowVersion);
			}
			if (!properties.ExtendedProperties.ContainsKey("StartDate") && !properties.ExtendedProperties.ContainsKey(SPBuiltInFieldId.StartDate))
			{
				properties.StartDate = DateTime.Now;
			}
			if (!properties.ExtendedProperties.ContainsKey(SPBuiltInFieldId.TaskType) || properties.ExtendedProperties[SPBuiltInFieldId.TaskType] == null)
			{
				properties.TaskType = properties.TaskType;
			}
			this.PendingTask[taskId] = splistItem;
			if (currentWorkflow.ParentList != null)
			{
				string text = "";
				splistItem[SPBuiltInFieldId.WorkflowLink] = currentWorkflow.FieldUrlValueForParentItem;
				if (currentWorkflow.ParentItem != null)
				{
					text = currentWorkflow.ParentItem.Properties["WorkflowCreationPath"] as string;
				}
				text = text + currentWorkflow.AssociationId.ToString() + ";";
				if (text.Length > 20000)
				{
					text = text.Substring(text.Length - 20000, 20000);
				}
				splistItem.Properties["WorkflowCreationPath"] = text;
			}
			this.UpdateTaskInternal(taskId, properties, false, true, specialPermissions);
			if (properties.SendEmailNotification && taskList.EnableAssignToEmail && parentWeb.Site.WebApplication.EmailToNoPermissionWorkflowParticipantsEnabled)
			{
				SPUser spuser = null;
				string assignedTo = properties.AssignedTo;
				if (!string.IsNullOrEmpty(assignedTo))
				{
					spuser = parentWeb.SiteUsers.GetByLoginNoThrow(assignedTo);
				}
				if (spuser != null && !SPUtility.DoesUserHavePermissions(spuser, SPBasePermissions.ViewListItems, parentWeb))
				{
					SPWinOETaskService.SendSimpleTaskCreatedMail(parentWeb, spuser, taskList, splistItem, currentWorkflow.Author);
				}
			}
			return currentWorkflow.GetReservedItemId(taskList, taskId);
		}

		// Token: 0x06017106 RID: 94470 RVA: 0x008CA384 File Offset: 0x008C8584
		private static void SendSimpleTaskCreatedMail(SPWeb web, SPUser user, SPList list, SPListItem item, int idAuthor)
		{
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				MailMessage mailMessage = new MailMessage(true, false);
				mailMessage.Web = web;
				mailMessage.From = web.Site.WebApplication.OutboundMailSenderAddress;
				mailMessage.To = user.Email;
				mailMessage.Subject = SPWinOETaskService.GetStringEncoded("WorkflowTaskEmailSubjectSimpleCreation");
				SPUser byID = web.AllUsers.GetByID(idAuthor);
				string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleAssign", new object[0]), new object[] { byID.Name, workflowTaskUpdateMailUtil.StrToday }));
				mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(list.Direction, text, SPWinOETaskService.GetStringEncoded("WorkflowTaskEmailBodySimpleCreation"), workflowTaskUpdateMailUtil.StrTaskInstructionsSimple(), null);
				mailMessage.FSend();
			}
		}

		// Token: 0x06017107 RID: 94471 RVA: 0x008CA46C File Offset: 0x008C866C
		private static string GetStringEncoded(string strName)
		{
			return SPHttpUtility.HtmlEncode(SPResource.GetString(strName, new object[0]));
		}

		// Token: 0x06017108 RID: 94472 RVA: 0x008CA480 File Offset: 0x008C8680
		private void CommitTask(Transaction txn, params object[] transData)
		{
			try
			{
				SPListItem splistItem = transData[0] as SPListItem;
				Guid guid = (Guid)transData[1];
				IDictionary<Guid, SPListItem> dictionary = (IDictionary<Guid, SPListItem>)transData[2];
				if (splistItem != null)
				{
					dictionary.Remove(guid);
					if (transData[3] != null)
					{
						splistItem.WorkflowFinalize = true;
					}
					try
					{
						splistItem.Update();
						this.CommittedTask[guid] = true;
						HybridDictionary hybridDictionary = (HybridDictionary)transData[4];
						if (hybridDictionary != null)
						{
							bool flag = false;
							foreach (object obj in hybridDictionary.Keys)
							{
								string text = (string)obj;
								object obj2 = hybridDictionary[text];
								if (obj2 != null && obj2 is SPRoleType)
								{
									SPRoleType sproleType = (SPRoleType)obj2;
									SPPrincipal spprincipal = SPWinOEWSSService.GetUserByLogin(splistItem.Web, text);
									if (spprincipal == null)
									{
										spprincipal = SPWinOEWSSService.GetGroup(splistItem.Web, text);
									}
									if (spprincipal != null && sproleType != SPRoleType.None)
									{
										SPRoleAssignment sproleAssignment = new SPRoleAssignment(spprincipal);
										SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
										if (!flag)
										{
											try
											{
												splistItem.BreakRoleInheritance(false);
											}
											catch (DirectoryNotFoundException ex)
											{
												ULS.SendTraceTag(3151071U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "item.BreakRoleInheritance() encountered a sql deadlock. This can occur only if the item already has unique permissions, so this exception is ignorable. Exception: {0}", new object[] { ex.ToString() });
											}
											flag = true;
										}
										sproleDefinitionBindingCollection.Add(splistItem.Web.RoleDefinitions.GetByType(sproleType));
										sproleAssignment.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
										splistItem.RoleAssignments.Add(sproleAssignment);
									}
								}
							}
						}
					}
					catch (Exception ex2)
					{
						if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454028U, ULSCat.msoulscat_WSS_Workflow, ex2);
						}
						if (transData[3] != null)
						{
							splistItem.WorkflowFinalize = false;
						}
						throw;
					}
				}
			}
			catch (Exception ex3)
			{
				int num;
				if (!SPUtility.IsSaveConflictException(ex3, out num))
				{
					SPWorkflowUtility.TraceChannelException(ex3);
					txn.Rollback();
					throw;
				}
				ULS.SendTraceTag(1979530U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Failed to commit task update for task {0} due to a save conflict. Hr: {1}, exception: {2}", new object[]
				{
					(Guid)transData[1],
					num,
					ex3.ToString()
				});
			}
		}

		// Token: 0x06017109 RID: 94473 RVA: 0x008CA704 File Offset: 0x008C8904
		private void UnlockTask(params object[] transData)
		{
			try
			{
				Guid guid = (Guid)transData[1];
				if (!this.CommittedTask[guid])
				{
					SPListItem task = this.GetTask(guid);
					if ((string)task[SPBuiltInFieldId.TaskStatus] == SPResource.GetString("WorkflowTaskStatusNotStarted", new object[0]))
					{
						task[SPBuiltInFieldId.TaskStatus] = SPResource.GetString("WorkflowTaskStatusInProgress", new object[0]);
					}
					this.PendingTask.Remove(guid);
					task.WorkflowFinalize = true;
					task.SystemUpdate();
					this.CommittedTask[guid] = true;
				}
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				throw;
			}
		}

		// Token: 0x0601710A RID: 94474 RVA: 0x008CA7B4 File Offset: 0x008C89B4
		private void CommitDelete(Transaction txn, params object[] transData)
		{
			try
			{
				SPListItem splistItem = transData[0] as SPListItem;
				if (splistItem != null)
				{
					splistItem.Delete();
				}
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0601710B RID: 94475 RVA: 0x008CA7F4 File Offset: 0x008C89F4
		private void SendOffsiteMail(params object[] transData)
		{
			SPListItem splistItem = transData[0] as SPListItem;
			try
			{
				SPWorkflowTask.SendOffsiteMail(splistItem);
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
			}
		}

		// Token: 0x0601710C RID: 94476 RVA: 0x008CA82C File Offset: 0x008C8A2C
		private SPListItem GetTask(Guid taskId)
		{
			SPListItem splistItem = null;
			if (this.PendingTask.Count > 0 && this.PendingTask.ContainsKey(taskId))
			{
				splistItem = this.PendingTask[taskId];
			}
			if (splistItem != null)
			{
				return splistItem;
			}
			SPList taskList = base.CurrentWorkflow.TaskList;
			if (taskList == null)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = SPWinOEWSSService.MakeFilterString(base.CurrentWorkflow.InstanceId, taskId);
			spquery.MeetingInstanceId = -2;
			spquery.RowLimit = 1U;
			try
			{
				SPListItemCollection items = taskList.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem2 = (SPListItem)obj;
					string text = (string)splistItem2[SPBuiltInFieldId.GUID];
					string text2 = (string)splistItem2[SPBuiltInFieldId.WorkflowInstanceID];
					if (text != null && taskId == new Guid(text) && base.CurrentWorkflow.InstanceId == new Guid(text2))
					{
						splistItem = splistItem2;
						break;
					}
				}
				this.PendingTask[taskId] = splistItem;
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454029U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			return splistItem;
		}

		// Token: 0x0601710D RID: 94477 RVA: 0x008CA994 File Offset: 0x008C8B94
		public void UpdateTask(Guid taskId, SPWorkflowTaskProperties properties)
		{
			try
			{
				this.UpdateTaskInternal(taskId, properties, true, false, null);
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049657U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454030U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x0601710E RID: 94478 RVA: 0x008CAA10 File Offset: 0x008C8C10
		internal void UpdateTaskInternal(Guid taskId, SPWorkflowTaskProperties properties, bool fSetWorkflowFinalize, bool fCreating, HybridDictionary specialPermissions)
		{
			SPListItem task = this.GetTask(taskId);
			if (task == null)
			{
				return;
			}
			if (properties.Title != null)
			{
				string text = " " + SPResource.GetString(new CultureInfo((int)task.Web.Language, false), "WorkflowTaskOffsiteSuffix", new object[0]);
				if (string.IsNullOrEmpty(properties.OnBehalfEmail))
				{
					int num = properties.Title.LastIndexOf(text);
					if (num >= 0)
					{
						properties.Title = properties.Title.Substring(0, num);
					}
					properties.Title = SPWinOETaskService.StrTruncatedForTextField(properties.Title);
				}
				else if (!properties.Title.EndsWith(text))
				{
					int length = text.Length;
					if (properties.Title.Length + length > 255)
					{
						properties.Title = properties.Title.Substring(0, 252 - length) + "..." + text;
					}
					else
					{
						properties.Title += text;
					}
				}
			}
			if (properties.OnBehalfReason != null)
			{
				properties.OnBehalfReason = SPWinOETaskService.StrTruncatedForTextField(properties.OnBehalfReason);
			}
			PostProcess postProcess = null;
			if (!string.IsNullOrEmpty(properties.OnBehalfEmail))
			{
				SPFile spfile = null;
				if (base.CurrentWorkflow.ParentItem != null)
				{
					spfile = base.CurrentWorkflow.ParentItem.File;
				}
				if (spfile != null && spfile.IsIRMed)
				{
					properties.OnBehalfReason = SPWinOETaskService.StrTruncatedForTextField(SPResource.GetString(new CultureInfo((int)task.Web.Language, false), "WorkflowOffsiteReasonIRM", new object[0]));
				}
				if (base.CurrentWorkflow.ParentWeb.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
				{
					postProcess = new PostProcess(this.SendOffsiteMail);
				}
			}
			Hashtable hashtable = new Hashtable();
			foreach (object obj in properties.ExtendedProperties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				object key = dictionaryEntry.Key;
				string text2 = ((key is string) ? ((string)key) : null);
				Guid guid = ((key is Guid) ? ((Guid)key) : Guid.Empty);
				SPField spfield = null;
				object obj2 = dictionaryEntry.Value;
				if (text2 != null)
				{
					spfield = task.Fields.GetField(text2, false);
				}
				if (spfield == null && guid != Guid.Empty)
				{
					spfield = task.Fields.GetFieldById(guid, false);
				}
				if (spfield == null || !(spfield.Id == SPBuiltInFieldId.ID))
				{
					if (spfield != null && spfield.Type == SPFieldType.User)
					{
						string text3 = (string)dictionaryEntry.Value;
						if (string.IsNullOrEmpty(text3))
						{
							continue;
						}
						SPUser userByLogin = SPWinOEWSSService.GetUserByLogin(base.CurrentWorkflow.ParentWeb, text3);
						SPGroup spgroup = null;
						if (userByLogin == null)
						{
							spgroup = SPWinOEWSSService.GetGroup(base.CurrentWorkflow.ParentWeb, text3);
						}
						if (userByLogin != null)
						{
							obj2 = userByLogin;
						}
						else
						{
							if (spgroup == null)
							{
								continue;
							}
							obj2 = spgroup.ID;
						}
					}
					hashtable[key] = obj2;
				}
			}
			SPWorkflowTask.SetWorkflowData(task, hashtable, false);
			if (fCreating && !properties.HasCustomEmailBody)
			{
				task[SPBuiltInFieldId.EmailBody] = WorkflowTaskUpdateMailUtil.GenerateEmailBodyForNewTask(task, base.CurrentWorkflow.AuthorUser);
			}
			this.PendingTask[taskId] = task;
			object[] array = new object[]
			{
				task,
				taskId,
				this.PendingTask,
				fSetWorkflowFinalize ? base.CurrentWorkflow.TaskListId : null,
				specialPermissions
			};
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitTask), postProcess, array));
		}

		// Token: 0x0601710F RID: 94479 RVA: 0x008CADCC File Offset: 0x008C8FCC
		public void DeleteTask(Guid taskId)
		{
			try
			{
				SPListItem task = this.GetTask(taskId);
				if (task != null)
				{
					this.PendingTask.Remove(taskId);
					object[] array = new object[] { task };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitDelete), array));
				}
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049658U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454031U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x06017110 RID: 94480 RVA: 0x008CAE88 File Offset: 0x008C9088
		public void CompleteTask(Guid taskId, string taskOutcome)
		{
			try
			{
				SPListItem task = this.GetTask(taskId);
				if (task != null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable[SPBuiltInFieldId.TaskStatus] = SPResource.GetString(new CultureInfo((int)task.Web.Language, false), "WorkflowTaskStatusComplete", new object[0]);
					hashtable[SPBuiltInFieldId.WorkflowOutcome] = taskOutcome;
					hashtable[SPBuiltInFieldId.PercentComplete] = 1;
					hashtable[SPBuiltInFieldId.Completed] = "TRUE";
					if ((bool)task[SPBuiltInFieldId.SendEmailNotification])
					{
						hashtable[SPBuiltInFieldId.SendEmailNotification] = task[SPBuiltInFieldId.Editor] == null || task[SPBuiltInFieldId.AssignedTo] == null || task[SPBuiltInFieldId.Editor].ToString() != task[SPBuiltInFieldId.AssignedTo].ToString();
					}
					SPWorkflowTask.SetWorkflowData(task, hashtable, false);
					this.PendingTask[taskId] = task;
					object[] array = new object[]
					{
						task,
						taskId,
						this.PendingTask,
						base.CurrentWorkflow.TaskListId,
						null
					};
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.CommitTask), null, SPWorkflowPendingWorkOptions.BeginNoTransactionScope, array));
				}
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049840U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454032U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x06017111 RID: 94481 RVA: 0x008CB064 File Offset: 0x008C9264
		public void RollbackTask(Guid taskId, string reason)
		{
			try
			{
				SPListItem splistItem = this.GetTask(taskId);
				if (splistItem != null)
				{
					splistItem.WorkflowFinalize = true;
					SPFieldUserValue spfieldUserValue = new SPFieldUserValue(splistItem.Web, (string)splistItem[SPBuiltInFieldId.Editor]);
					splistItem.Versions.RestoreByIDInternal((int)splistItem[SPBuiltInFieldId.WorkflowVersion], true);
					if (splistItem.ParentList.EnableAssignToEmail)
					{
						splistItem = this.GetTask(taskId);
						if ((bool)splistItem[SPBuiltInFieldId.SendEmailNotification])
						{
							SPWinOETaskService.SendRollbackMail(splistItem, reason, spfieldUserValue.User);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOETaskService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049841U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				else
				{
					ULS.SendTraceTag(23454033U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				throw;
			}
		}

		// Token: 0x06017112 RID: 94482 RVA: 0x008CB15C File Offset: 0x008C935C
		private static void SendRollbackMail(SPListItem item, string reason, SPUser editor)
		{
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				object obj = item[SPBuiltInFieldId.ContentTypeId];
				string text = obj as string;
				SPContentTypeId spcontentTypeId;
				if (text != null)
				{
					spcontentTypeId = new SPContentTypeId(text);
				}
				else
				{
					spcontentTypeId = (SPContentTypeId)obj;
				}
				if (!spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
				{
					throw new SPException(SPResource.GetString("SendMailOnNonWorkflowTask", new object[0]));
				}
				SPWeb web = item.Web;
				MailMessage mailMessage = new MailMessage(true, false);
				mailMessage.Web = web;
				mailMessage.From = web.Site.WebApplication.OutboundMailSenderAddress;
				string text2 = editor.Email;
				object obj2 = item[SPBuiltInFieldId.AssignedTo];
				string text3 = ((obj2 == null) ? null : obj2.ToString());
				if (!string.IsNullOrEmpty(text3))
				{
					int num = Convert.ToInt32(text3.Substring(0, text3.IndexOf(';')), CultureInfo.InvariantCulture);
					SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(num);
					if (byIDNoThrow != null && byIDNoThrow.Email != editor.Email && SPUtility.DoesUserHavePermissions(byIDNoThrow, SPBasePermissions.ViewListItems, web))
					{
						text2 = text2 + ";" + byIDNoThrow.Email;
					}
				}
				mailMessage.To = text2;
				string text4 = (string)item[SPBuiltInFieldId.Title];
				mailMessage.Subject = item.ParentList.Title + " - " + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailSubjectRollback", new object[0]), new object[] { text4 });
				mailMessage.Priority = SPMailPriority.High;
				string text5 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleRollback", new object[0]), new object[] { editor.Name, workflowTaskUpdateMailUtil.StrToday }));
				mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(item.ParentList.Direction, text5, reason, workflowTaskUpdateMailUtil.StrTaskInstructionsCommon(true), null);
				mailMessage.FSend();
			}
		}

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06017113 RID: 94483 RVA: 0x008CB37C File Offset: 0x008C957C
		// (remove) Token: 0x06017114 RID: 94484 RVA: 0x008CB3B4 File Offset: 0x008C95B4
		public event EventHandler<SPTaskServiceEventArgs> OnTaskCreated;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06017115 RID: 94485 RVA: 0x008CB3EC File Offset: 0x008C95EC
		// (remove) Token: 0x06017116 RID: 94486 RVA: 0x008CB424 File Offset: 0x008C9624
		public event EventHandler<SPTaskServiceEventArgs> OnTaskDeleted;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06017117 RID: 94487 RVA: 0x008CB45C File Offset: 0x008C965C
		// (remove) Token: 0x06017118 RID: 94488 RVA: 0x008CB494 File Offset: 0x008C9694
		public event EventHandler<SPTaskServiceEventArgs> OnTaskChanged;

		// Token: 0x06017119 RID: 94489 RVA: 0x008CB4CC File Offset: 0x008C96CC
		public override void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem)
		{
			if (eventType != typeof(ITaskService))
			{
				return;
			}
			SPTaskServiceEventArgs e = new SPTaskServiceEventArgs((Guid)eventData[0], (string)eventData[1], (SPWorkflowTaskProperties)eventData[2], (SPWorkflowTaskProperties)eventData[3]);
			e.InstanceId = workflow.InstanceId;
			e.WorkHandler = workHandler;
			e.WorkItem = workItem;
			e.Identity = identity;
			if (eventName != null)
			{
				if (!(eventName == "OnTaskCreated"))
				{
					if (!(eventName == "OnTaskDeleted"))
					{
						if (!(eventName == "OnTaskChanged"))
						{
							return;
						}
						if (this.OnTaskChanged != null)
						{
							Guid taskId = e.taskId;
							if (e.WorkItem != null)
							{
								SPPendingWork sppendingWork = (SPPendingWork)e.WorkItem;
								this.CommittedTask[taskId] = false;
								e.WorkItem = new SPPendingWork(sppendingWork.Method, new PostProcess(this.UnlockTask), sppendingWork.Options, new object[]
								{
									sppendingWork.Args[0],
									taskId
								});
							}
							this.OnTaskChanged(null, e);
						}
					}
					else if (this.OnTaskDeleted != null)
					{
						this.OnTaskDeleted(null, e);
						return;
					}
				}
				else if (this.OnTaskCreated != null)
				{
					this.OnTaskCreated(null, e);
					return;
				}
				return;
			}
		}

		// Token: 0x0601711A RID: 94490 RVA: 0x008CB618 File Offset: 0x008C9818
		private SPEventReceiverType ErTypeForMethod(string methodName)
		{
			if (methodName != null)
			{
				if (methodName == "OnTaskCreated")
				{
					return SPEventReceiverType.ItemAdded;
				}
				if (methodName == "OnTaskDeleted")
				{
					return SPEventReceiverType.ItemDeleted;
				}
				if (methodName == "OnTaskChanged")
				{
					return SPEventReceiverType.ItemUpdated;
				}
			}
			return SPEventReceiverType.InvalidReceiver;
		}

		// Token: 0x0601711B RID: 94491 RVA: 0x008CB664 File Offset: 0x008C9864
		public override void CreateSubscription(MessageEventSubscription sub)
		{
			if (this.ErTypeForMethod(sub.MethodName) == SPEventReceiverType.InvalidReceiver)
			{
				return;
			}
			Guid guid = Guid.Empty;
			foreach (CorrelationProperty correlationProperty in sub.CorrelationProperties)
			{
				if (correlationProperty.Name == "taskId")
				{
					guid = (Guid)correlationProperty.Value;
					break;
				}
			}
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			SPList taskList = currentWorkflow.TaskList;
			SPEventReceiverDefinition speventReceiverDefinition = SPWinOEItemEventReceiver.CreateListItemSubscription(sub.SubscriptionId, currentWorkflow, taskList, sub.InterfaceType.GUID, SPWorkflowGUIDs.WorkflowTaskType, guid, Guid.Empty, this.ErTypeForMethod(sub.MethodName), typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, sub.MethodName, -1, true);
			object[] array = new object[] { speventReceiverDefinition };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array));
			if (sub.MethodName == "OnTaskChanged")
			{
				SPEventReceiverDefinition speventReceiverDefinition2 = SPWinOEItemEventReceiver.CreateListItemSubscription(Guid.Empty, currentWorkflow, taskList, sub.InterfaceType.GUID, Guid.Empty, guid, Guid.Empty, SPEventReceiverType.ItemUpdating, typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, "OnTaskChanging", -1, true);
				object[] array2 = new object[] { speventReceiverDefinition2 };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription), array2));
				SPEventReceiverDefinition speventReceiverDefinition3 = SPWinOEItemEventReceiver.CreateListItemSubscription(Guid.Empty, currentWorkflow, taskList, sub.InterfaceType.GUID, Guid.Empty, guid, Guid.Empty, SPEventReceiverType.ItemDeleting, typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, "OnTaskDeleting", -1, true);
				object[] array3 = new object[] { speventReceiverDefinition3 };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array3));
			}
		}

		// Token: 0x0601711C RID: 94492 RVA: 0x008CB8A8 File Offset: 0x008C9AA8
		public override void DeleteSubscription(Guid subID)
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			object[] array = new object[1];
			SPEventReceiverDefinition speventReceiverDefinition = currentWorkflow.EventReceivers[subID];
			if (speventReceiverDefinition == null)
			{
				return;
			}
			array[0] = speventReceiverDefinition;
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitDeleteSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array));
			if (speventReceiverDefinition.Type == SPEventReceiverType.ItemUpdated)
			{
				foreach (object obj in currentWorkflow.EventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition2 = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition2.Type == SPEventReceiverType.ItemUpdating && speventReceiverDefinition2.ContextObjectId == speventReceiverDefinition.ContextObjectId)
					{
						object[] array2 = new object[] { speventReceiverDefinition2 };
						SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitDeleteSubscription), SPWorkflowPendingWorkOptions.RequireTransactionScope, array2));
						break;
					}
					if (speventReceiverDefinition2.Type == SPEventReceiverType.ItemDeleting && speventReceiverDefinition2.ContextObjectId == speventReceiverDefinition.ContextObjectId)
					{
						object[] array3 = new object[] { speventReceiverDefinition2 };
						SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitDeleteSubscription), array3));
						break;
					}
				}
			}
		}

		// Token: 0x0601711D RID: 94493 RVA: 0x008CB9FC File Offset: 0x008C9BFC
		internal static string StrTruncatedForTextField(string str)
		{
			if (str.Length > 255)
			{
				return str.Substring(0, 252) + "...";
			}
			return str;
		}

		// Token: 0x0400EF71 RID: 61297
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EF72 RID: 61298
		[ThreadStatic]
		private static IDictionary<Guid, SPListItem> s_pendingTasks;

		// Token: 0x0400EF73 RID: 61299
		[ThreadStatic]
		private static IDictionary<Guid, bool> s_committedTasks;
	}
}
