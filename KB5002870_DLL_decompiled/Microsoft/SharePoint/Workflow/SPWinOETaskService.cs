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

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOETaskService : SPWorkflowExternalDataExchangeService, ITaskService
{
	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	[ThreadStatic]
	private static IDictionary<Guid, SPListItem> s_pendingTasks;

	[ThreadStatic]
	private static IDictionary<Guid, bool> s_committedTasks;

	public IDictionary<Guid, SPListItem> PendingTask
	{
		get
		{
			if (s_pendingTasks == null)
			{
				s_pendingTasks = new Dictionary<Guid, SPListItem>();
			}
			return s_pendingTasks;
		}
	}

	public IDictionary<Guid, bool> CommittedTask
	{
		get
		{
			if (s_committedTasks == null)
			{
				s_committedTasks = new Dictionary<Guid, bool>();
			}
			return s_committedTasks;
		}
	}

	public event EventHandler<SPTaskServiceEventArgs> OnTaskCreated;

	public event EventHandler<SPTaskServiceEventArgs> OnTaskDeleted;

	public event EventHandler<SPTaskServiceEventArgs> OnTaskChanged;

	public int CreateTask(Guid taskId, SPWorkflowTaskProperties properties, HybridDictionary specialPermissions)
	{
		try
		{
			SPContentTypeId root = SPContentTypeId.Root;
			return CreateTaskWithContentTypeInternal(taskId, properties, useDefaultContentType: true, root, specialPermissions);
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049654u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454024u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public int CreateTaskWithContentType(Guid taskId, SPWorkflowTaskProperties properties, string taskContentTypeId, HybridDictionary specialPermissions)
	{
		try
		{
			SPContentTypeId ctid = new SPContentTypeId(taskContentTypeId);
			return CreateTaskWithContentTypeInternal(taskId, properties, useDefaultContentType: false, ctid, specialPermissions);
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049655u, ULSCat.msoulscat_WSS_Workflow, ex);
				if (string.IsNullOrEmpty(taskContentTypeId))
				{
					ULS.SendTraceTag(23454025u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "TaskContentTypeId is not valid. The passed in string is null or an empty string.");
				}
				if (Guid.Empty == taskId)
				{
					ULS.SendTraceTag(23454026u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "TaskId is an empty guid.");
				}
			}
			else
			{
				ULS.SendTraceTag(23454027u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	internal int CreateTaskWithContentTypeInternal(Guid taskId, SPWorkflowTaskProperties properties, bool useDefaultContentType, SPContentTypeId ctid, HybridDictionary specialPermissions)
	{
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		if (!useDefaultContentType && !ctid.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow"));
		}
		SPWeb parentWeb = base.CurrentWorkflow.ParentWeb;
		SPListItem sPListItem = null;
		SPList taskList = currentWorkflow.TaskList;
		if (taskList == null)
		{
			ULSEvent.eventULS5635.Send(SPResource.GetString("WorkflowTaskListMissing"));
			return -1;
		}
		if (PendingTask.ContainsKey(taskId))
		{
			sPListItem = PendingTask[taskId];
		}
		if (sPListItem == null)
		{
			sPListItem = taskList.AddItem();
		}
		if (sPListItem == null)
		{
			return -1;
		}
		SQM.DpIncrementOne(SQMDP.DATAID_WFLOWTASKSCREATED);
		SPReliabilityMonitorBase.WriteUsageTag(19994656u, "CreateTask Workflow 2010");
		SPField fieldById = taskList.Fields.GetFieldById(SPBuiltInFieldId.TaskStatus, bThrowException: false);
		if (fieldById != null)
		{
			sPListItem.SetValue(null, fieldById.DefaultValue, fieldById, protectFields: true);
		}
		fieldById = taskList.Fields.GetFieldById(SPBuiltInFieldId.Priority, bThrowException: false);
		if (fieldById != null)
		{
			sPListItem.SetValue(null, fieldById.DefaultValue, fieldById, protectFields: true);
		}
		fieldById = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowListId, bThrowException: false);
		if (fieldById != null && currentWorkflow.ListId != Guid.Empty)
		{
			sPListItem.SetValue(null, currentWorkflow.ListId, fieldById, protectFields: true);
		}
		fieldById = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowItemId, bThrowException: false);
		if (fieldById != null && currentWorkflow.ItemId != -1)
		{
			sPListItem.SetValue(null, currentWorkflow.ItemId, fieldById, protectFields: true);
		}
		fieldById = taskList.Fields.GetFieldById(SPBuiltInFieldId.WorkflowName, bThrowException: false);
		if (fieldById != null)
		{
			sPListItem.SetValue(null, currentWorkflow.ParentAssociation.Name, fieldById, protectFields: true);
		}
		if (useDefaultContentType)
		{
			ctid = currentWorkflow.ParentAssociation.TaskListContentTypeId;
		}
		SPContentType sPContentType = null;
		foreach (SPContentType contentType in taskList.ContentTypes)
		{
			if (contentType.Id.Parent == ctid || contentType.Id == ctid)
			{
				sPContentType = contentType;
				break;
			}
		}
		if (sPContentType == null)
		{
			SPContentTypeId sPContentTypeId = taskList.ContentTypes.BestMatch(ctid);
			if (ctid.Parent == sPContentTypeId.Parent)
			{
				ctid = sPContentTypeId;
				sPContentType = taskList.ContentTypes[sPContentTypeId];
			}
		}
		sPListItem[SPBuiltInFieldId.ContentTypeId] = sPContentType.Id;
		sPListItem[SPBuiltInFieldId.GUID] = taskId;
		int reservedItemId = currentWorkflow.GetReservedItemId(taskList, taskId);
		sPListItem[SPBuiltInFieldId.ID] = reservedItemId;
		sPListItem[SPBuiltInFieldId.WorkflowInstanceID] = currentWorkflow.InstanceId.ToString();
		if (!string.IsNullOrEmpty(currentWorkflow.MeetingWorkspaceInstanceId))
		{
			sPListItem[SPBuiltInFieldId.InstanceID] = currentWorkflow.MeetingWorkspaceInstanceId;
		}
		sPListItem[SPBuiltInFieldId.Author] = currentWorkflow.Author;
		SPWorkflowTemplate baseTemplate = currentWorkflow.ParentAssociation.BaseTemplate;
		sPListItem[SPBuiltInFieldId.FormURN] = (string)baseTemplate["Task" + properties.TaskType.ToString(CultureInfo.InvariantCulture) + "_FormURN"];
		sPListItem[SPBuiltInFieldId.SendEmailNotification] = true;
		sPListItem[SPBuiltInFieldId.HasCustomEmailBody] = false;
		properties.ExtendedProperties[SPBuiltInFieldId.GUID] = sPListItem[SPBuiltInFieldId.GUID];
		properties.ExtendedProperties[SPBuiltInFieldId.ID] = sPListItem[SPBuiltInFieldId.ID];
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
		PendingTask[taskId] = sPListItem;
		if (currentWorkflow.ParentList != null)
		{
			string text = "";
			sPListItem[SPBuiltInFieldId.WorkflowLink] = currentWorkflow.FieldUrlValueForParentItem;
			if (currentWorkflow.ParentItem != null)
			{
				text = currentWorkflow.ParentItem.Properties["WorkflowCreationPath"] as string;
			}
			text = text + currentWorkflow.AssociationId.ToString() + ";";
			if (text.Length > 20000)
			{
				text = text.Substring(text.Length - 20000, 20000);
			}
			sPListItem.Properties["WorkflowCreationPath"] = text;
		}
		UpdateTaskInternal(taskId, properties, fSetWorkflowFinalize: false, fCreating: true, specialPermissions);
		if (properties.SendEmailNotification && taskList.EnableAssignToEmail && parentWeb.Site.WebApplication.EmailToNoPermissionWorkflowParticipantsEnabled)
		{
			SPUser sPUser = null;
			string assignedTo = properties.AssignedTo;
			if (!string.IsNullOrEmpty(assignedTo))
			{
				sPUser = parentWeb.SiteUsers.GetByLoginNoThrow(assignedTo);
			}
			if (sPUser != null && !SPUtility.DoesUserHavePermissions(sPUser, SPBasePermissions.ViewListItems, parentWeb))
			{
				SendSimpleTaskCreatedMail(parentWeb, sPUser, taskList, sPListItem, currentWorkflow.Author);
			}
		}
		return currentWorkflow.GetReservedItemId(taskList, taskId);
	}

	private static void SendSimpleTaskCreatedMail(SPWeb web, SPUser user, SPList list, SPListItem item, int idAuthor)
	{
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		MailMessage mailMessage = new MailMessage(fAppendHtmlTag: true, fHtmlEncode: false);
		mailMessage.Web = web;
		mailMessage.From = web.Site.WebApplication.OutboundMailSenderAddress;
		mailMessage.To = user.Email;
		mailMessage.Subject = GetStringEncoded("WorkflowTaskEmailSubjectSimpleCreation");
		SPUser byID = web.AllUsers.GetByID(idAuthor);
		string strRow = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleAssign"), new object[2] { byID.Name, workflowTaskUpdateMailUtil.StrToday }));
		mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(list.Direction, strRow, GetStringEncoded("WorkflowTaskEmailBodySimpleCreation"), workflowTaskUpdateMailUtil.StrTaskInstructionsSimple(), null);
		mailMessage.FSend();
	}

	private static string GetStringEncoded(string strName)
	{
		return SPHttpUtility.HtmlEncode(SPResource.GetString(strName));
	}

	private void CommitTask(Transaction txn, params object[] transData)
	{
		try
		{
			SPListItem sPListItem = transData[0] as SPListItem;
			Guid key = (Guid)transData[1];
			IDictionary<Guid, SPListItem> dictionary = (IDictionary<Guid, SPListItem>)transData[2];
			if (sPListItem == null)
			{
				return;
			}
			dictionary.Remove(key);
			if (transData[3] != null)
			{
				sPListItem.WorkflowFinalize = true;
			}
			try
			{
				sPListItem.Update();
				CommittedTask[key] = true;
				HybridDictionary hybridDictionary = (HybridDictionary)transData[4];
				if (hybridDictionary == null)
				{
					return;
				}
				bool flag = false;
				foreach (string key2 in hybridDictionary.Keys)
				{
					object obj = hybridDictionary[key2];
					if (obj == null || !(obj is SPRoleType sPRoleType))
					{
						continue;
					}
					SPPrincipal sPPrincipal = SPWinOEWSSService.GetUserByLogin(sPListItem.Web, key2);
					if (sPPrincipal == null)
					{
						sPPrincipal = SPWinOEWSSService.GetGroup(sPListItem.Web, key2);
					}
					if (sPPrincipal == null || sPRoleType == SPRoleType.None)
					{
						continue;
					}
					SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sPPrincipal);
					SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
					if (!flag)
					{
						try
						{
							sPListItem.BreakRoleInheritance(copyRoleAssignments: false);
						}
						catch (DirectoryNotFoundException ex)
						{
							ULS.SendTraceTag(3151071u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "item.BreakRoleInheritance() encountered a sql deadlock. This can occur only if the item already has unique permissions, so this exception is ignorable. Exception: {0}", ex.ToString());
						}
						flag = true;
					}
					sPRoleDefinitionBindingCollection.Add(sPListItem.Web.RoleDefinitions.GetByType(sPRoleType));
					sPRoleAssignment.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
					sPListItem.RoleAssignments.Add(sPRoleAssignment);
				}
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454028u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (transData[3] != null)
				{
					sPListItem.WorkflowFinalize = false;
				}
				throw;
			}
		}
		catch (Exception ex3)
		{
			if (SPUtility.IsSaveConflictException(ex3, out var hrErr))
			{
				ULS.SendTraceTag(1979530u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Failed to commit task update for task {0} due to a save conflict. Hr: {1}, exception: {2}", (Guid)transData[1], hrErr, ex3.ToString());
				return;
			}
			SPWorkflowUtility.TraceChannelException(ex3);
			txn.Rollback();
			throw;
		}
	}

	private void UnlockTask(params object[] transData)
	{
		try
		{
			Guid guid = (Guid)transData[1];
			if (!CommittedTask[guid])
			{
				SPListItem task = GetTask(guid);
				if ((string)task[SPBuiltInFieldId.TaskStatus] == SPResource.GetString("WorkflowTaskStatusNotStarted"))
				{
					task[SPBuiltInFieldId.TaskStatus] = SPResource.GetString("WorkflowTaskStatusInProgress");
				}
				PendingTask.Remove(guid);
				task.WorkflowFinalize = true;
				task.SystemUpdate();
				CommittedTask[guid] = true;
			}
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
	}

	private void CommitDelete(Transaction txn, params object[] transData)
	{
		try
		{
			if (transData[0] is SPListItem sPListItem)
			{
				sPListItem.Delete();
			}
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	private void SendOffsiteMail(params object[] transData)
	{
		SPListItem item = transData[0] as SPListItem;
		try
		{
			SPWorkflowTask.SendOffsiteMail(item);
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
		}
	}

	private SPListItem GetTask(Guid taskId)
	{
		SPListItem sPListItem = null;
		if (PendingTask.Count > 0 && PendingTask.ContainsKey(taskId))
		{
			sPListItem = PendingTask[taskId];
		}
		if (sPListItem != null)
		{
			return sPListItem;
		}
		SPList taskList = base.CurrentWorkflow.TaskList;
		if (taskList == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = SPWinOEWSSService.MakeFilterString(base.CurrentWorkflow.InstanceId, taskId);
		sPQuery.MeetingInstanceId = -2;
		sPQuery.RowLimit = 1u;
		try
		{
			SPListItemCollection items = taskList.GetItems(sPQuery);
			foreach (SPListItem item in items)
			{
				string text = (string)item[SPBuiltInFieldId.GUID];
				string g = (string)item[SPBuiltInFieldId.WorkflowInstanceID];
				if (text != null && taskId == new Guid(text) && base.CurrentWorkflow.InstanceId == new Guid(g))
				{
					sPListItem = item;
					break;
				}
			}
			PendingTask[taskId] = sPListItem;
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(23454029u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
		}
		return sPListItem;
	}

	public void UpdateTask(Guid taskId, SPWorkflowTaskProperties properties)
	{
		try
		{
			UpdateTaskInternal(taskId, properties, fSetWorkflowFinalize: true, fCreating: false, null);
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049657u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454030u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	internal void UpdateTaskInternal(Guid taskId, SPWorkflowTaskProperties properties, bool fSetWorkflowFinalize, bool fCreating, HybridDictionary specialPermissions)
	{
		SPListItem task = GetTask(taskId);
		if (task == null)
		{
			return;
		}
		if (properties.Title != null)
		{
			string text = " " + SPResource.GetString(new CultureInfo((int)task.Web.Language, useUserOverride: false), "WorkflowTaskOffsiteSuffix");
			if (string.IsNullOrEmpty(properties.OnBehalfEmail))
			{
				int num = properties.Title.LastIndexOf(text);
				if (num >= 0)
				{
					properties.Title = properties.Title.Substring(0, num);
				}
				properties.Title = StrTruncatedForTextField(properties.Title);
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
			properties.OnBehalfReason = StrTruncatedForTextField(properties.OnBehalfReason);
		}
		PostProcess postSuccess = null;
		if (!string.IsNullOrEmpty(properties.OnBehalfEmail))
		{
			SPFile sPFile = null;
			if (base.CurrentWorkflow.ParentItem != null)
			{
				sPFile = base.CurrentWorkflow.ParentItem.File;
			}
			if (sPFile != null && sPFile.IsIRMed)
			{
				properties.OnBehalfReason = StrTruncatedForTextField(SPResource.GetString(new CultureInfo((int)task.Web.Language, useUserOverride: false), "WorkflowOffsiteReasonIRM"));
			}
			if (base.CurrentWorkflow.ParentWeb.Site.WebApplication.ExternalWorkflowParticipantsEnabled)
			{
				postSuccess = SendOffsiteMail;
			}
		}
		Hashtable hashtable = new Hashtable();
		foreach (DictionaryEntry extendedProperty in properties.ExtendedProperties)
		{
			object key = extendedProperty.Key;
			string text2 = ((key is string) ? ((string)key) : null);
			Guid guid = ((key is Guid) ? ((Guid)key) : Guid.Empty);
			SPField sPField = null;
			object value = extendedProperty.Value;
			if (text2 != null)
			{
				sPField = task.Fields.GetField(text2, bThrowException: false);
			}
			if (sPField == null && guid != Guid.Empty)
			{
				sPField = task.Fields.GetFieldById(guid, bThrowException: false);
			}
			if (sPField != null && sPField.Id == SPBuiltInFieldId.ID)
			{
				continue;
			}
			if (sPField != null && sPField.Type == SPFieldType.User)
			{
				string text3 = (string)extendedProperty.Value;
				if (string.IsNullOrEmpty(text3))
				{
					continue;
				}
				SPUser userByLogin = SPWinOEWSSService.GetUserByLogin(base.CurrentWorkflow.ParentWeb, text3);
				SPGroup sPGroup = null;
				if (userByLogin == null)
				{
					sPGroup = SPWinOEWSSService.GetGroup(base.CurrentWorkflow.ParentWeb, text3);
				}
				if (userByLogin != null)
				{
					value = userByLogin;
				}
				else
				{
					if (sPGroup == null)
					{
						continue;
					}
					value = sPGroup.ID;
				}
			}
			hashtable[key] = value;
		}
		SPWorkflowTask.SetWorkflowData(task, hashtable, ignoreReadOnly: false);
		if (fCreating && !properties.HasCustomEmailBody)
		{
			task[SPBuiltInFieldId.EmailBody] = WorkflowTaskUpdateMailUtil.GenerateEmailBodyForNewTask(task, base.CurrentWorkflow.AuthorUser);
		}
		PendingTask[taskId] = task;
		object[] args = new object[5]
		{
			task,
			taskId,
			PendingTask,
			fSetWorkflowFinalize ? ((object)base.CurrentWorkflow.TaskListId) : null,
			specialPermissions
		};
		SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitTask, postSuccess, args));
	}

	public void DeleteTask(Guid taskId)
	{
		try
		{
			SPListItem task = GetTask(taskId);
			if (task != null)
			{
				PendingTask.Remove(taskId);
				object[] args = new object[1] { task };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitDelete, args));
			}
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049658u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454031u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public void CompleteTask(Guid taskId, string taskOutcome)
	{
		try
		{
			SPListItem task = GetTask(taskId);
			if (task != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable[SPBuiltInFieldId.TaskStatus] = SPResource.GetString(new CultureInfo((int)task.Web.Language, useUserOverride: false), "WorkflowTaskStatusComplete");
				hashtable[SPBuiltInFieldId.WorkflowOutcome] = taskOutcome;
				hashtable[SPBuiltInFieldId.PercentComplete] = 1;
				hashtable[SPBuiltInFieldId.Completed] = "TRUE";
				if ((bool)task[SPBuiltInFieldId.SendEmailNotification])
				{
					hashtable[SPBuiltInFieldId.SendEmailNotification] = task[SPBuiltInFieldId.Editor] == null || task[SPBuiltInFieldId.AssignedTo] == null || task[SPBuiltInFieldId.Editor].ToString() != task[SPBuiltInFieldId.AssignedTo].ToString();
				}
				SPWorkflowTask.SetWorkflowData(task, hashtable, ignoreReadOnly: false);
				PendingTask[taskId] = task;
				object[] args = new object[5]
				{
					task,
					taskId,
					PendingTask,
					base.CurrentWorkflow.TaskListId,
					null
				};
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitTask, null, SPWorkflowPendingWorkOptions.BeginNoTransactionScope, args));
			}
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049840u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454032u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public void RollbackTask(Guid taskId, string reason)
	{
		try
		{
			SPListItem task = GetTask(taskId);
			if (task == null)
			{
				return;
			}
			task.WorkflowFinalize = true;
			SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(task.Web, (string)task[SPBuiltInFieldId.Editor]);
			task.Versions.RestoreByIDInternal((int)task[SPBuiltInFieldId.WorkflowVersion], bWorkflowTask: true);
			if (task.ParentList.EnableAssignToEmail)
			{
				task = GetTask(taskId);
				if ((bool)task[SPBuiltInFieldId.SendEmailNotification])
				{
					SendRollbackMail(task, reason, sPFieldUserValue.User);
				}
			}
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049841u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454033u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	private static void SendRollbackMail(SPListItem item, string reason, SPUser editor)
	{
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		object obj = item[SPBuiltInFieldId.ContentTypeId];
		if (!((!(obj is string id)) ? ((SPContentTypeId)obj) : new SPContentTypeId(id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new SPException(SPResource.GetString("SendMailOnNonWorkflowTask"));
		}
		SPWeb web = item.Web;
		MailMessage mailMessage = new MailMessage(fAppendHtmlTag: true, fHtmlEncode: false);
		mailMessage.Web = web;
		mailMessage.From = web.Site.WebApplication.OutboundMailSenderAddress;
		string text = editor.Email;
		string text2 = item[SPBuiltInFieldId.AssignedTo]?.ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			int id2 = Convert.ToInt32(text2.Substring(0, text2.IndexOf(';')), CultureInfo.InvariantCulture);
			SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(id2);
			if (byIDNoThrow != null && byIDNoThrow.Email != editor.Email && SPUtility.DoesUserHavePermissions(byIDNoThrow, SPBasePermissions.ViewListItems, web))
			{
				text = text + ";" + byIDNoThrow.Email;
			}
		}
		mailMessage.To = text;
		string text3 = (string)item[SPBuiltInFieldId.Title];
		mailMessage.Subject = item.ParentList.Title + " - " + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailSubjectRollback"), new object[1] { text3 });
		mailMessage.Priority = SPMailPriority.High;
		string strRow = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleRollback"), new object[2] { editor.Name, workflowTaskUpdateMailUtil.StrToday }));
		mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(item.ParentList.Direction, strRow, reason, workflowTaskUpdateMailUtil.StrTaskInstructionsCommon(fDownLevel: true), null);
		mailMessage.FSend();
	}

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
		switch (eventName)
		{
		case "OnTaskCreated":
			if (this.OnTaskCreated != null)
			{
				this.OnTaskCreated(null, e);
			}
			break;
		case "OnTaskDeleted":
			if (this.OnTaskDeleted != null)
			{
				this.OnTaskDeleted(null, e);
			}
			break;
		case "OnTaskChanged":
			if (this.OnTaskChanged != null)
			{
				Guid taskId = e.taskId;
				if (e.WorkItem != null)
				{
					SPPendingWork sPPendingWork = (SPPendingWork)e.WorkItem;
					CommittedTask[taskId] = false;
					e.WorkItem = new SPPendingWork(sPPendingWork.Method, UnlockTask, sPPendingWork.Options, sPPendingWork.Args[0], taskId);
				}
				this.OnTaskChanged(null, e);
			}
			break;
		}
	}

	private SPEventReceiverType ErTypeForMethod(string methodName)
	{
		return methodName switch
		{
			"OnTaskCreated" => SPEventReceiverType.ItemAdded, 
			"OnTaskDeleted" => SPEventReceiverType.ItemDeleted, 
			"OnTaskChanged" => SPEventReceiverType.ItemUpdated, 
			_ => SPEventReceiverType.InvalidReceiver, 
		};
	}

	public override void CreateSubscription(MessageEventSubscription sub)
	{
		if (ErTypeForMethod(sub.MethodName) == SPEventReceiverType.InvalidReceiver)
		{
			return;
		}
		Guid listItemGuid = Guid.Empty;
		foreach (CorrelationProperty correlationProperty in sub.CorrelationProperties)
		{
			if (correlationProperty.Name == "taskId")
			{
				listItemGuid = (Guid)correlationProperty.Value;
				break;
			}
		}
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		SPList taskList = currentWorkflow.TaskList;
		SPEventReceiverDefinition sPEventReceiverDefinition = SPWinOEItemEventReceiver.CreateListItemSubscription(sub.SubscriptionId, currentWorkflow, taskList, sub.InterfaceType.GUID, SPWorkflowGUIDs.WorkflowTaskType, listItemGuid, Guid.Empty, ErTypeForMethod(sub.MethodName), typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, sub.MethodName, -1, fReserveId: true);
		object[] args = new object[1] { sPEventReceiverDefinition };
		SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitNewSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, args));
		if (sub.MethodName == "OnTaskChanged")
		{
			SPEventReceiverDefinition sPEventReceiverDefinition2 = SPWinOEItemEventReceiver.CreateListItemSubscription(Guid.Empty, currentWorkflow, taskList, sub.InterfaceType.GUID, Guid.Empty, listItemGuid, Guid.Empty, SPEventReceiverType.ItemUpdating, typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, "OnTaskChanging", -1, fReserveId: true);
			object[] args2 = new object[1] { sPEventReceiverDefinition2 };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitNewSubscription, args2));
			SPEventReceiverDefinition sPEventReceiverDefinition3 = SPWinOEItemEventReceiver.CreateListItemSubscription(Guid.Empty, currentWorkflow, taskList, sub.InterfaceType.GUID, Guid.Empty, listItemGuid, Guid.Empty, SPEventReceiverType.ItemDeleting, typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString(), typeof(SPWinOEItemEventReceiver).FullName, "OnTaskDeleting", -1, fReserveId: true);
			object[] args3 = new object[1] { sPEventReceiverDefinition3 };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitNewSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, args3));
		}
	}

	public override void DeleteSubscription(Guid subID)
	{
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		object[] array = new object[1];
		SPEventReceiverDefinition sPEventReceiverDefinition = currentWorkflow.EventReceivers[subID];
		if (sPEventReceiverDefinition == null)
		{
			return;
		}
		array[0] = sPEventReceiverDefinition;
		SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitDeleteSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, array));
		if (sPEventReceiverDefinition.Type != SPEventReceiverType.ItemUpdated)
		{
			return;
		}
		foreach (SPEventReceiverDefinition eventReceiver in currentWorkflow.EventReceivers)
		{
			if (eventReceiver.Type == SPEventReceiverType.ItemUpdating && eventReceiver.ContextObjectId == sPEventReceiverDefinition.ContextObjectId)
			{
				object[] args = new object[1] { eventReceiver };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitDeleteSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, args));
				break;
			}
			if (eventReceiver.Type == SPEventReceiverType.ItemDeleting && eventReceiver.ContextObjectId == sPEventReceiverDefinition.ContextObjectId)
			{
				object[] args2 = new object[1] { eventReceiver };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitDeleteSubscription, args2));
				break;
			}
		}
	}

	internal static string StrTruncatedForTextField(string str)
	{
		if (str.Length > 255)
		{
			return str.Substring(0, 252) + "...";
		}
		return str;
	}
}
