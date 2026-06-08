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

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOEWSSService : SPWorkflowExternalDataExchangeService, ISharePointService, IWorkflowModificationService, IListItemService, IWorkflowWebProvider, IListItemByKeyService
{
	private class PermissionRecord
	{
		private HybridDictionary m_addedPermissions;

		private HybridDictionary m_removedPermissions;

		private bool m_permissionResetInCache;

		private bool m_addedToBatch;

		internal bool AddedToBatch
		{
			get
			{
				return m_addedToBatch;
			}
			set
			{
				m_addedToBatch = value;
			}
		}

		internal bool IsEmpty
		{
			get
			{
				if ((m_addedPermissions == null || m_addedPermissions.Count == 0) && (m_removedPermissions == null || m_removedPermissions.Count == 0) && !m_permissionResetInCache)
				{
					return true;
				}
				return false;
			}
		}

		internal HybridDictionary UncommittedAddedPermissions
		{
			get
			{
				if (m_addedPermissions == null)
				{
					m_addedPermissions = new HybridDictionary();
				}
				return m_addedPermissions;
			}
		}

		internal HybridDictionary UncommittedRemovedPermissions
		{
			get
			{
				if (m_removedPermissions == null)
				{
					m_removedPermissions = new HybridDictionary();
				}
				return m_removedPermissions;
			}
		}

		internal bool IsPermissionResetInCache
		{
			get
			{
				return m_permissionResetInCache;
			}
			set
			{
				m_permissionResetInCache = value;
			}
		}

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
				foreach (object key in addedPermissions.Keys)
				{
					object obj = addedPermissions[key];
					if (obj != null && (obj is SPRoleType || obj is int || obj is ArrayList))
					{
						ArrayList arrayList2;
						if (obj is ArrayList arrayList)
						{
							arrayList2 = (ArrayList)arrayList.Clone();
						}
						else
						{
							arrayList2 = new ArrayList();
							arrayList2.Add(obj);
						}
						hybridDictionary[key] = arrayList2;
					}
				}
			}
			if (removedPermissions != null)
			{
				hybridDictionary2 = new HybridDictionary();
				foreach (object key2 in removedPermissions.Keys)
				{
					object obj2 = removedPermissions[key2];
					if (obj2 != null && (obj2 is SPRoleType || obj2 is int || obj2 is ArrayList))
					{
						ArrayList arrayList3 = null;
						if (obj2 is ArrayList)
						{
							arrayList3 = (ArrayList)((ArrayList)obj2).Clone();
						}
						else
						{
							arrayList3 = new ArrayList();
							arrayList3.Add(obj2);
						}
						hybridDictionary2[key2] = arrayList3;
					}
				}
			}
			if (hybridDictionary != null)
			{
				foreach (object key3 in hybridDictionary.Keys)
				{
					if (!(hybridDictionary[key3] is ArrayList arrayList4) || !UncommittedRemovedPermissions.Contains(key3))
					{
						continue;
					}
					ArrayList arrayList5 = UncommittedRemovedPermissions[key3] as ArrayList;
					foreach (object item in arrayList4)
					{
						if (arrayList5.Contains(item))
						{
							arrayList5.Remove(item);
						}
					}
					UncommittedRemovedPermissions[key3] = arrayList5;
				}
			}
			if (hybridDictionary2 != null)
			{
				foreach (object key4 in hybridDictionary2.Keys)
				{
					if (!(hybridDictionary2[key4] is ArrayList arrayList6) || !UncommittedAddedPermissions.Contains(key4))
					{
						continue;
					}
					ArrayList arrayList7 = UncommittedAddedPermissions[key4] as ArrayList;
					foreach (object item2 in arrayList6)
					{
						if (arrayList7.Contains(item2))
						{
							arrayList7.Remove(item2);
						}
					}
					UncommittedAddedPermissions[key4] = arrayList7;
				}
			}
			if (hybridDictionary != null)
			{
				foreach (object key5 in hybridDictionary.Keys)
				{
					if (!(hybridDictionary[key5] is ArrayList arrayList8))
					{
						continue;
					}
					if (UncommittedAddedPermissions.Contains(key5))
					{
						ArrayList arrayList9 = UncommittedAddedPermissions[key5] as ArrayList;
						foreach (object item3 in arrayList8)
						{
							if (!arrayList9.Contains(item3))
							{
								arrayList9.Add(item3);
							}
						}
						UncommittedAddedPermissions[key5] = arrayList9;
					}
					else
					{
						UncommittedAddedPermissions[key5] = arrayList8;
					}
				}
			}
			if (hybridDictionary2 == null)
			{
				return;
			}
			foreach (object key6 in hybridDictionary2.Keys)
			{
				if (!(hybridDictionary2[key6] is ArrayList arrayList10))
				{
					continue;
				}
				if (UncommittedRemovedPermissions.Contains(key6))
				{
					ArrayList arrayList11 = UncommittedRemovedPermissions[key6] as ArrayList;
					foreach (object item4 in arrayList10)
					{
						if (!arrayList11.Contains(item4))
						{
							arrayList11.Add(item4);
						}
					}
					UncommittedRemovedPermissions[key6] = arrayList11;
				}
				else
				{
					UncommittedRemovedPermissions[key6] = arrayList10;
				}
			}
		}

		internal void ClearPermissionCache()
		{
			UncommittedAddedPermissions.Clear();
			UncommittedRemovedPermissions.Clear();
			m_permissionResetInCache = false;
		}
	}

	private class ListItemRecord
	{
		private SPListItem m_item;

		private bool m_addedToBatch;

		private bool m_doDelayedModerationUpdates;

		private string m_modStatValue;

		private string m_modStatComments;

		private byte[] m_documentBytes;

		private Hashtable m_documentProperties;

		private PermissionRecord m_itemPermissionRecord;

		public SPListItem Item
		{
			get
			{
				return m_item;
			}
			set
			{
				m_item = value;
			}
		}

		public bool AddedToBatch
		{
			get
			{
				return m_addedToBatch;
			}
			set
			{
				m_addedToBatch = value;
			}
		}

		internal bool NeedsDelayedModeration => m_doDelayedModerationUpdates;

		internal Hashtable UncommittedProperties
		{
			get
			{
				if (m_documentProperties == null)
				{
					m_documentProperties = new Hashtable();
				}
				return m_documentProperties;
			}
		}

		internal PermissionRecord ItemPermissionRecord
		{
			get
			{
				if (m_itemPermissionRecord == null)
				{
					m_itemPermissionRecord = new PermissionRecord();
				}
				return m_itemPermissionRecord;
			}
		}

		internal byte[] DocumentBytes => m_documentBytes;

		internal Hashtable EntityInstanceProperties { get; set; }

		internal SPItemKey ItemKey { get; private set; }

		internal bool IsNewItem { get; private set; }

		public ListItemRecord(SPItemKey itemKey, SPListItem item, bool addedToBatch, bool isNewItem)
		{
			ItemKey = itemKey;
			m_item = item;
			m_addedToBatch = addedToBatch;
			IsNewItem = isNewItem;
		}

		internal void DelayModeration(string modStatValue, string modStatComments)
		{
			m_modStatValue = modStatValue;
			m_modStatComments = modStatComments;
			m_doDelayedModerationUpdates = true;
		}

		internal void DoDelayedModeration(SPListItem theItem)
		{
			if (m_modStatValue != null)
			{
				theItem["_ModerationStatus"] = m_modStatValue;
			}
			if (m_modStatComments != null)
			{
				theItem["_ModerationComments"] = m_modStatComments;
			}
		}

		internal void ModifyUncommittedDocumentProperties(Hashtable itemProperties)
		{
			IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object key = enumerator.Key;
				object value = enumerator.Value;
				UncommittedProperties[key] = value;
			}
		}

		internal void ModifyDocumentBytes(byte[] documentBytes)
		{
			m_documentBytes = documentBytes;
		}
	}

	private class WorkflowUserGroupHelper
	{
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		private SPGroup m_group;

		private List<int> m_users;

		internal SPGroup GetWorkflowUserGroup(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (m_group != null)
			{
				return m_group;
			}
			m_group = EnsureWorkflowUserGroup(web);
			return m_group;
		}

		internal void AddUser(int userId)
		{
			if (m_users == null)
			{
				m_users = new List<int>();
			}
			m_users.Add(userId);
		}

		internal void CommitAddUser(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (m_users == null)
			{
				return;
			}
			IEnumerable<int> userIds = m_users.Distinct();
			if (web.CurrentUser != null && web.CurrentUser.ID == 1073741823)
			{
				CommitAddUserInternal(web, userIds);
				return;
			}
			SPUtility.ValidateFormDigest();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(web.Site.ID);
				using SPWeb web2 = sPSite.OpenWeb(web.ID);
				CommitAddUserInternal(web2, userIds);
			});
		}

		private static SPGroup EnsureWorkflowUserGroup(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPGroup sPGroup = GetExistingWorkflowUserGroup(web);
			if (sPGroup != null)
			{
				return sPGroup;
			}
			if (web.CurrentUser != null && web.CurrentUser.ID == 1073741823)
			{
				sPGroup = CreateWorkflowUserGroup(web);
			}
			else
			{
				int groupId = 0;
				SPUtility.ValidateFormDigest();
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(web.Site.ID);
					using SPWeb web2 = sPSite.OpenWeb(web.ID);
					SPGroup sPGroup2 = CreateWorkflowUserGroup(web2);
					if (sPGroup2 != null)
					{
						groupId = sPGroup2.ID;
					}
				});
				if (groupId != 0)
				{
					sPGroup = web.SiteGroups.GetByIDNoThrow(groupId);
				}
			}
			return sPGroup;
		}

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
			SPGroup sPGroup = GetExistingWorkflowUserGroup(web);
			if (sPGroup == null)
			{
				sPGroup = CreateWorkflowUserGroup(web);
			}
			if (sPGroup == null)
			{
				throw new InvalidOperationException();
			}
			foreach (int userId in userIds)
			{
				if (sPGroup.Users.GetByIDNoThrow(userId) == null)
				{
					SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(userId);
					if (byIDNoThrow != null)
					{
						sPGroup.Users.AddUser(byIDNoThrow);
					}
				}
			}
		}

		private static SPGroup GetExistingWorkflowUserGroup(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string text = web.AllProperties["vti_workflowusergroup"] as string;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
			{
				return web.SiteGroups.GetByIDNoThrow(result);
			}
			return null;
		}

		private static SPGroup CreateWorkflowUserGroup(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string text = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupName", web.Title);
			string name = SPUtilityInternal.NormalizeSharePointGroupName(text, web.Title);
			string text2 = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupDescription", web.Title);
			string text3 = SPResource.GetString(web.LanguageCulture, "DefaultWorkflowUserGroupDescriptionRichText", SPHttpUtility.HtmlEncode(web.Title), SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, allowHashParameter: false)));
			SPGroup sPGroup = null;
			SPUser currentUser = web.CurrentUser;
			try
			{
				web.SiteGroups.Add(name, currentUser, currentUser, text2);
				sPGroup = web.SiteGroups[name];
			}
			catch (SPException)
			{
				string name2 = text + " " + (new Random().Next(9000) + 1000).ToString(CultureInfo.InvariantCulture);
				string name3 = SPUtilityInternal.NormalizeSharePointGroupName(name2, web.Title);
				try
				{
					web.SiteGroups.Add(name3, currentUser, currentUser, text2);
					sPGroup = web.SiteGroups[name3];
				}
				catch (SPException)
				{
					name2 = text + " " + Guid.NewGuid().ToString();
					name3 = SPUtilityInternal.NormalizeSharePointGroupName(name2, web.Title);
					try
					{
						web.SiteGroups.Add(name3, currentUser, currentUser, text2);
						sPGroup = web.SiteGroups[name3];
						goto end_IL_0139;
					}
					catch (SPException)
					{
						string output = SPResource.GetString(web.LanguageCulture, "WorkflowUserGroupCreationError", name3);
						ULS.SendTraceTag(1664693615u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, output);
						throw;
					}
					end_IL_0139:;
				}
			}
			if (web.AssociatedOwnerGroup != null)
			{
				sPGroup.Owner = web.AssociatedOwnerGroup;
				sPGroup.Update();
			}
			SPFieldMultiLineText sPFieldMultiLineText = null;
			try
			{
				SPField sPField = web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
				sPFieldMultiLineText = sPField as SPFieldMultiLineText;
			}
			catch (ArgumentException ex4)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454043u, ULSCat.msoulscat_WSS_Workflow, ex4);
				}
			}
			if (sPFieldMultiLineText != null)
			{
				string value = (sPFieldMultiLineText.RichText ? text3 : text2);
				SPListItem itemByIdSelectedFields = web.SiteUserInfoList.GetItemByIdSelectedFields(sPGroup.ID);
				if (itemByIdSelectedFields != null)
				{
					itemByIdSelectedFields[sPFieldMultiLineText.InternalName] = value;
					itemByIdSelectedFields.Update();
				}
			}
			web.AllProperties["vti_workflowusergroup"] = sPGroup.ID.ToString(CultureInfo.InvariantCulture);
			web.Update();
			return sPGroup;
		}
	}

	private const int INT_E_CHECKOUT_REQUIRED = -2147024738;

	private const int INT_E_CANNOT_COPY_TO_SELF = -2130245339;

	private const int INT_E_ALREADY_EXISTS = -2130245374;

	private const int INT_E_CHECKED_OUT = -2130245362;

	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch2 = new Guid("79CA152A-B578-4905-8134-22154FFFA6AD");

	[ThreadStatic]
	private static Hashtable s_listItemCache;

	[ThreadStatic]
	private static HashSet<Guid> s_dirtyListIds;

	[ThreadStatic]
	private static Random _randomGenerator;

	private static readonly Guid UsePathKillSwitch = new Guid("6285763A-CAFC-449C-A29E-CB9B0D71A591");

	[ThreadStatic]
	private static SPWorkflowUserContext s_runAsUser;

	[NonSerialized]
	[ThreadStatic]
	private static List<SPWeb> s_webs = null;

	private Hashtable ListItemCache
	{
		get
		{
			if (s_listItemCache == null)
			{
				s_listItemCache = new Hashtable();
			}
			return s_listItemCache;
		}
	}

	private HashSet<Guid> DirtyListIds
	{
		get
		{
			if (s_dirtyListIds == null)
			{
				s_dirtyListIds = new HashSet<Guid>();
			}
			return s_dirtyListIds;
		}
	}

	private Random RandomGenerator
	{
		get
		{
			if (_randomGenerator == null)
			{
				_randomGenerator = new Random();
			}
			return _randomGenerator;
		}
	}

	internal static bool UsePath => !SPKillSwitch.IsActivated(UsePathKillSwitch, "11/08/2016", "Use decoded Url");

	public SPWorkflowUserContext RunAsUser
	{
		get
		{
			return s_runAsUser;
		}
		set
		{
			s_runAsUser = value;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (s_webs == null)
			{
				s_webs = new List<SPWeb>();
				for (int i = 0; i < 3; i++)
				{
					s_webs.Add(null);
				}
			}
			if (s_webs[(int)RunAsUser] == null)
			{
				s_webs[(int)RunAsUser] = GetWebForWorkflow(base.CurrentWorkflow, RunAsUser);
			}
			return s_webs[(int)RunAsUser];
		}
	}

	public event EventHandler<SPActivationEventArgs> OnWorkflowActivated;

	public event EventHandler<SPModificationEventArgs> OnWorkflowModified;

	public event EventHandler<SPItemEventArgs> OnWorkflowItemChanged;

	public event EventHandler<SPItemEventArgs> OnWorkflowItemDeleted;

	public event EventHandler<SPListItemServiceEventArgs> OnItemCreated;

	public event EventHandler<SPListItemServiceEventArgs> OnItemChanged;

	public event EventHandler<SPListItemServiceEventArgs> OnItemDeleted;

	public event EventHandler<SPListItemServiceEventArgs> OnItemCheckedIn;

	public event EventHandler<SPListItemServiceEventArgs> OnItemCheckedOut;

	public event EventHandler<SPListItemServiceEventArgs> OnItemUncheckedOut;

	public event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentAdded;

	public event EventHandler<SPListItemServiceEventArgs> OnItemAttachmentDeleted;

	public event EventHandler<SPListItemServiceEventArgs> OnItemFileMoved;

	public SPWinOEWSSService()
	{
		RunAsUser = SPWorkflowUserContext.Default;
	}

	internal static string MakeFilterString(Guid instanceId, Guid taskId)
	{
		string text = "<Where>";
		string text2 = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";
		if (taskId != Guid.Empty)
		{
			string text3 = text;
			text = text3 + "<Eq><FieldRef ID=\"" + SPBuiltInFieldId.GUID.ToString("B") + "\"/><Value Type=\"Guid\">" + taskId.ToString() + "</Value></Eq>";
		}
		else
		{
			string text4 = text;
			text = text4 + "<Eq><FieldRef ID=\"" + SPBuiltInFieldId.WorkflowInstanceID.ToString("B") + "\"/><Value Type=\"Guid\">" + instanceId.ToString() + "</Value></Eq>";
			text2 = "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";
		}
		text += "</Where>";
		return text + text2;
	}

	internal static SPUser GetUserByLogin(SPWeb web, string userString)
	{
		return web.SiteUsers.GetByLoginNoThrow(userString);
	}

	internal static SPGroup GetGroup(SPWeb web, string groupString)
	{
		SPGroup result = null;
		try
		{
			result = web.SiteGroups[groupString];
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(23454034u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
		}
		return result;
	}

	internal static void AddHistoryItem(SPWorkflow wf, IPendingWork wb, BatchOperation method, SPWorkflowHistoryEventType eventId, TimeSpan duration, string outcome, string description, string otherData)
	{
		AddHistoryItem(wf, wb, method, eventId, -1, duration, outcome, description, otherData);
	}

	internal static void AddHistoryItem(SPWorkflow wf, IPendingWork wb, BatchOperation method, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData)
	{
		if (userId < 0)
		{
			userId = wf.ParentWeb.CurrentUser.ID;
		}
		SPListItem sPListItem = SPWorkflow.CreateHistoryEventBatchable(wf.InstanceId, wf.ParentAssociation.Id, wf.ParentAssociation.BaseId, wf.HistoryList, (int)eventId, null, wf.ListId, wf.ItemId, wf.MeetingWorkspaceInstanceId, userId, duration, outcome, description, otherData);
		object[] args = new object[1] { sPListItem };
		SPWinOeHostServices.CurrentBatch.Add(wb, new SPPendingWork(method, args));
	}

	public void LogToHistoryList(Guid workflowId, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData)
	{
		AddHistoryItem(base.CurrentWorkflow, base.PendingWorkBatch, CommitHistoryItem, eventId, userId, duration, outcome, description, otherData);
	}

	internal static void CommitHistoryItem(Transaction txn, params object[] transData)
	{
		try
		{
			SPListItem sPListItem = transData[0] as SPListItem;
			sPListItem.Update();
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWHISTORYITEMSCREATED);
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void SetState(Guid workflowId, int index, int state)
	{
		if (index != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		base.CurrentWorkflow.SetIStatus(index, state);
	}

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
					LogError("", SPResource.GetString(parentWeb.LanguageCulture, "WorkflowSendEmailInvalidRecipients"));
				}
				return;
			}
			if (includeStatus)
			{
				using (new ThreadCultureScope(parentWeb))
				{
					string text = SPResource.GetString("DirectionDirValue");
					string text2 = headers["subject"];
					string text3 = parentWeb.Url + "/" + currentWorkflow.StatusUrl;
					string text4 = parentWeb.Url + currentWorkflow.TaskList.DefaultViewUrl;
					body = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowChannelEmailHeader"), text, text2, text3, text4, body);
				}
			}
			object[] args = new object[3] { parentWeb, headers, body };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(null, CommitSendEmail, args));
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049842u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454035u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public void UpdateAllTasks(Guid workflowId, SPWorkflowTaskProperties properties)
	{
		try
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			ITaskService taskService = base.ParentCollection[typeof(ITaskService)] as ITaskService;
			SPWinOETaskService sPWinOETaskService = (SPWinOETaskService)taskService;
			SPWorkflowTaskCollection tasks = currentWorkflow.Tasks;
			if (properties.DueDate == DateTime.MinValue)
			{
				properties.ExtendedProperties[SPBuiltInFieldId.TaskDueDate] = null;
			}
			foreach (SPWorkflowTask item in tasks)
			{
				object obj = item[SPBuiltInFieldId.GUID];
				object obj2 = item[SPBuiltInFieldId.Completed];
				if ((obj2 is bool && (bool)obj2) || (obj2 is string && (string)obj2 == "TRUE") || (obj2 is string && (string)obj2 == "1") || (obj2 is int && (int)obj2 == 1))
				{
					continue;
				}
				Guid taskId;
				if (obj is string)
				{
					taskId = new Guid((string)item[SPBuiltInFieldId.GUID]);
				}
				else
				{
					if (!(obj is Guid))
					{
						break;
					}
					taskId = (Guid)obj;
				}
				sPWinOETaskService.UpdateTaskInternal(taskId, properties, fSetWorkflowFinalize: true, fCreating: false, null);
			}
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049843u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454036u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public void InitializeWorkflow(Guid workflowId)
	{
	}

	private void CommitSendEmail(params object[] transData)
	{
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommitSendEmail for Workflow 2010", TaggingUtilities.ReserveTag(19994657u), TaggingUtilities.ReserveTag(19994658u), TaggingUtilities.ReserveTag(19994659u));
		try
		{
			SPWeb sPWeb = transData[0] as SPWeb;
			StringDictionary stringDictionary = transData[1] as StringDictionary;
			stringDictionary["From"] = EncodeEmailAddress(sPWeb.Site.WebApplication, sPWeb.Title);
			string messageBody = (string)transData[2];
			flag = SPUtility.SendEmail(sPWeb, stringDictionary, messageBody);
			if (flag)
			{
				sPReliabilityMonitor.Success();
			}
			ULS.SendTraceTag(3540894u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Completed CommitSendEmail with success: {0}", flag);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994688u), ex);
			ULS.SendTraceTag(3540895u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to commit send email with exception {0}", ex);
		}
		if (flag)
		{
			return;
		}
		try
		{
			if (transData[0] is SPWeb sPWeb2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994689u), "WorkflowSendEmailError");
				LogError("", SPResource.GetString(new CultureInfo((int)sPWeb2.Language, useUserOverride: false), "WorkflowSendEmailError"));
				LogError("", string.Format(CultureInfo.InvariantCulture, SPResource.GetString(new CultureInfo((int)sPWeb2.Language, useUserOverride: false), "WorkflowErrorMoreInfoLink"), new object[1] { "http://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }));
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19994690u), ex2);
		}
	}

	private string EncodeEmailAddress(SPWebApplication webApp, string friendlyName)
	{
		Encoding uTF = Encoding.UTF8;
		string outboundMailSenderAddress = webApp.OutboundMailSenderAddress;
		if (string.IsNullOrEmpty(friendlyName))
		{
			return outboundMailSenderAddress;
		}
		try
		{
			uTF = Encoding.GetEncoding(webApp.OutboundMailCodePage);
		}
		catch (Exception ex)
		{
			uTF = Encoding.UTF8;
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(23454037u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
		}
		return "\"=?" + uTF.WebName + "?B?" + Convert.ToBase64String(uTF.GetBytes(friendlyName)) + "?=\" <" + outboundMailSenderAddress + ">";
	}

	public void EnableWorkflowModificationOfType(Guid modificationId, Guid modificationTypeId, string contextData, string nameFormatData)
	{
		try
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			SPWorkflowModification sPWorkflowModification = currentWorkflow.Modifications[modificationId];
			if (sPWorkflowModification == null)
			{
				throw new SPException();
			}
			currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(sPWorkflowModification.SubscriptionId, sPWorkflowModification.Id, modificationTypeId, contextData, nameFormatData));
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049844u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454038u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public void EnableWorkflowModification(Guid modificationId, string contextData)
	{
		try
		{
			SPWorkflow currentWorkflow = base.CurrentWorkflow;
			SPWorkflowModification sPWorkflowModification = currentWorkflow.Modifications[modificationId];
			if (sPWorkflowModification == null)
			{
				throw new SPException();
			}
			currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(sPWorkflowModification.SubscriptionId, sPWorkflowModification.Id, sPWorkflowModification.Id, contextData, string.Empty));
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(2003725926u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			else
			{
				ULS.SendTraceTag(23454039u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
			}
			throw;
		}
	}

	public override void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem)
	{
		if (eventType != typeof(IWorkflowModificationService) && eventType != typeof(IListItemService) && eventType != typeof(ISharePointService))
		{
			return;
		}
		SPWorkflowActivationProperties sPWorkflowActivationProperties = null;
		ExternalDataEventArgs e = null;
		try
		{
			switch (eventName)
			{
			default:
				return;
			case "OnWorkflowActivated":
				sPWorkflowActivationProperties = new SPWorkflowActivationProperties(workflow, (string)eventData[0], eventData[1]);
				if (!string.IsNullOrEmpty((string)eventData[2]))
				{
					sPWorkflowActivationProperties.AssociationData = (string)eventData[2];
				}
				e = new SPActivationEventArgs(workflow.InstanceId, sPWorkflowActivationProperties);
				break;
			case "OnWorkflowModified":
				e = new SPModificationEventArgs((Guid)eventData[0], (string)eventData[1], (string)eventData[2]);
				break;
			case "OnWorkflowItemChanged":
			case "OnWorkflowItemDeleted":
				e = new SPItemEventArgs((Guid)eventData[0], (Hashtable)eventData[1], (Hashtable)eventData[2]);
				break;
			case "OnItemCreated":
			case "OnItemChanged":
			case "OnItemDeleted":
			case "OnItemCheckedIn":
			case "OnItemCheckedOut":
			case "OnItemUncheckedOut":
			case "OnItemAttachmentAdded":
			case "OnItemAttachmentDeleted":
			case "OnItemFileMoved":
				e = new SPListItemServiceEventArgs((Guid)eventData[0], (Guid)eventData[1], (int)eventData[2], (string)eventData[3], (Hashtable)eventData[4], (Hashtable)eventData[5]);
				break;
			}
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
		finally
		{
			sPWorkflowActivationProperties?.Dispose();
		}
	}

	private object GetPredicate(ICollection<CorrelationProperty> predicates, string name)
	{
		foreach (CorrelationProperty predicate in predicates)
		{
			if (predicate.Name == name)
			{
				return predicate.Value;
			}
		}
		return null;
	}

	public override void CreateSubscription(MessageEventSubscription sub)
	{
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		SPList sPList = null;
		Guid empty = Guid.Empty;
		Guid listItemGuid = Guid.Empty;
		string fullName = typeof(SPWinOEItemEventReceiver).FullName;
		string assemblyName = typeof(SPWinOEItemEventReceiver).Assembly.FullName.ToString();
		int num = -1;
		bool flag = false;
		SPEventReceiverType rt;
		switch (sub.MethodName)
		{
		default:
			return;
		case "OnWorkflowModified":
		{
			Guid guid = (Guid)GetPredicate(sub.CorrelationProperties, "modificationId");
			currentWorkflow.Modifications.AddOrUpdate(new SPWorkflowModification(sub.SubscriptionId, guid, guid, string.Empty, string.Empty));
			return;
		}
		case "OnWorkflowItemChanged":
			sPList = currentWorkflow.ParentList;
			rt = SPEventReceiverType.ItemUpdated;
			num = currentWorkflow.ParentItem.ID;
			listItemGuid = SPUtility.ObjectToGuid(currentWorkflow.ParentItem[SPBuiltInFieldId.GUID]);
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "workflowId");
			break;
		case "OnWorkflowItemDeleted":
			sPList = currentWorkflow.ParentList;
			rt = SPEventReceiverType.ItemDeleted;
			num = currentWorkflow.ParentItem.ID;
			listItemGuid = SPUtility.ObjectToGuid(currentWorkflow.ParentItem[SPBuiltInFieldId.GUID]);
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "workflowId");
			break;
		case "OnItemCreated":
			rt = SPEventReceiverType.ItemAdded;
			num = -1;
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			listItemGuid = empty;
			flag = true;
			break;
		case "OnItemChanged":
			rt = SPEventReceiverType.ItemUpdated;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemDeleted":
			rt = SPEventReceiverType.ItemDeleted;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemCheckedIn":
			rt = SPEventReceiverType.ItemCheckedIn;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemCheckedOut":
			rt = SPEventReceiverType.ItemCheckedOut;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemUncheckedOut":
			rt = SPEventReceiverType.ItemUncheckedOut;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemAttachmentAdded":
			rt = SPEventReceiverType.ItemAttachmentAdded;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemAttachmentDeleted":
			rt = SPEventReceiverType.ItemAttachmentDeleted;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		case "OnItemFileMoved":
			rt = SPEventReceiverType.ItemFileMoved;
			num = (int)GetPredicate(sub.CorrelationProperties, "itemId");
			num = ((num <= 0) ? (-1) : num);
			sPList = currentWorkflow.ParentWeb.Lists[(Guid)GetPredicate(sub.CorrelationProperties, "listId")];
			empty = (Guid)GetPredicate(sub.CorrelationProperties, "id");
			if (num != -1)
			{
				listItemGuid = empty;
			}
			break;
		}
		flag = flag && sPList != null && num == -1;
		SPEventReceiverDefinition sPEventReceiverDefinition = SPWinOEItemEventReceiver.CreateListItemSubscription(sub.SubscriptionId, currentWorkflow, sPList, sub.InterfaceType.GUID, empty, listItemGuid, Guid.Empty, rt, assemblyName, fullName, sub.MethodName, num, flag);
		object[] args = new object[1] { sPEventReceiverDefinition };
		SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitNewSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, args));
	}

	public override void DeleteSubscription(Guid subID)
	{
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		if (!currentWorkflow.Modifications.DeleteInternal(subID))
		{
			object[] args = new object[1] { currentWorkflow.EventReceivers[subID] };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(SPWinOESubscriptionService.CommitDeleteSubscription, SPWorkflowPendingWorkOptions.RequireTransactionScope, args));
		}
	}

	private SPWeb GetWebForListItemService()
	{
		SPWorkflowAssociation parentAssociation = base.CurrentWorkflow.ParentAssociation;
		if (parentAssociation == null)
		{
			throw new ArgumentNullException();
		}
		if (parentAssociation.IsDeclarative)
		{
			SPWeb web = Web;
			base.CurrentWorkflow.OnDirtyEventReceivers += web.Lists.SetListsStateAsDirty;
			return web;
		}
		return base.CurrentWorkflow.ParentWeb;
	}

	private void ClearListItemCache()
	{
		ListItemCache.Clear();
	}

	private void ClearDirtyListIds()
	{
		if (s_dirtyListIds != null)
		{
			s_dirtyListIds.Clear();
		}
	}

	private string KeyOfListItem(Guid listId, SPItemKey itemKey)
	{
		return listId.ToString() + itemKey.Key;
	}

	private void AddListItemToCache(Guid listId, SPItemKey itemKey, ListItemRecord itemRecord)
	{
		ListItemCache.Add(KeyOfListItem(listId, itemKey), itemRecord);
	}

	private ListItemRecord GetListItemFromCache(Guid listId, SPItemKey itemKey)
	{
		return ListItemCache[KeyOfListItem(listId, itemKey)] as ListItemRecord;
	}

	private ListItemRecord RetrieveListItem(SPWeb web, Guid id, Guid listId, int itemId, bool allowCreate)
	{
		return RetrieveListItem(web, id, listId, new SPItemKey(itemId), allowCreate);
	}

	private ListItemRecord RetrieveListItem(SPWeb web, Guid id, Guid listId, SPItemKey itemKey, bool allowCreate)
	{
		bool isNewItem = allowCreate;
		ListItemRecord listItemRecord = null;
		if (!SPItemKey.IsEmpty(itemKey))
		{
			listItemRecord = GetListItemFromCache(listId, itemKey);
			if (listItemRecord != null)
			{
				return listItemRecord;
			}
		}
		SPList sPList = web.Lists[listId];
		SPListItem sPListItem = null;
		if (!SPItemKey.IsEmpty(itemKey))
		{
			if (!sPList.HasExternalDataSource && itemKey.Id > 0)
			{
				sPListItem = sPList.GetItemById(itemKey.Id);
			}
			else if (sPList.HasExternalDataSource)
			{
				sPListItem = sPList.AddItem();
			}
		}
		if (sPListItem == null && allowCreate)
		{
			if (sPList.HasExternalDataSource)
			{
				itemKey = new SPItemKey(Guid.NewGuid().ToString());
				sPListItem = sPList.AddItem();
			}
			else
			{
				int reservedItemId = base.CurrentWorkflow.GetReservedItemId(sPList, id);
				sPListItem = sPList.AddItem();
				if (reservedItemId != -1)
				{
					sPListItem[SPBuiltInFieldId.ID] = reservedItemId;
				}
				if (sPList.Fields.ContainsField("GUID"))
				{
					sPListItem[SPBuiltInFieldId.GUID] = id;
				}
				itemKey = new SPItemKey(reservedItemId);
			}
			isNewItem = true;
		}
		if (sPListItem != null)
		{
			listItemRecord = new ListItemRecord(itemKey, sPListItem, addedToBatch: false, isNewItem);
			AddListItemToCache(listId, itemKey, listItemRecord);
			return listItemRecord;
		}
		return null;
	}

	private ListItemRecord CacheFauxListItem(int newItemId, Guid listId)
	{
		ListItemRecord listItemRecord = new ListItemRecord(SPItemKey.Empty, null, addedToBatch: false, isNewItem: false);
		AddListItemToCache(listId, new SPItemKey(newItemId), listItemRecord);
		return listItemRecord;
	}

	private bool IsSingleUserField(SPField field)
	{
		if (field.Type == SPFieldType.User && field is SPFieldUser { AllowMultipleValues: false })
		{
			return true;
		}
		return false;
	}

	private bool IsMultiUserField(SPField field)
	{
		if (field.Type == SPFieldType.User && field is SPFieldUser { AllowMultipleValues: not false })
		{
			return true;
		}
		return false;
	}

	private string ResolveOneUser(object value)
	{
		if (value != null)
		{
			string text = value.ToString();
			if (text.Contains(";#"))
			{
				return text;
			}
			SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(base.CurrentWorkflow.ParentWeb, value.ToString(), SPPrincipalType.All, SPPrincipalSource.All, null, inputIsEmailOnly: false);
			if (sPPrincipalInfo != null)
			{
				if (sPPrincipalInfo.PrincipalType == SPPrincipalType.SecurityGroup)
				{
					ULS.SendTraceTag(19792834u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow 2010 accessing Security Group PrincipalId = {0}, on Web ID = {1}", sPPrincipalInfo.PrincipalId, base.CurrentWorkflow.ParentWeb.ID.ToString());
				}
				return sPPrincipalInfo.PrincipalId + ";#" + sPPrincipalInfo.LoginName;
			}
		}
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}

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
		string[] array = null;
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
				continue;
			}
			list.Add(toSplit.Substring(num2, num3 - num2));
			num = num3 + splitOn.Length;
			num2 = num;
		}
		return list.ToArray();
	}

	private void SetFieldsInListItem(SPListItem theSPItem, Hashtable itemProperties)
	{
		MassageFieldValuesForList(theSPItem.ParentList, itemProperties);
		ApplyFieldValuesToListItem(theSPItem, itemProperties);
	}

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
			SPField sPField = null;
			if (key is string)
			{
				sPField = theSPList.Fields.GetField((string)key);
			}
			else if (key is Guid)
			{
				sPField = theSPList.Fields.GetFieldById((Guid)key, bThrowException: false);
			}
			if (sPField != null && obj != null)
			{
				if (obj != null && obj is DateTime date)
				{
					if (date.Ticks == 0)
					{
						obj = null;
					}
					else if (date.Kind != DateTimeKind.Local)
					{
						DateTime value = theSPList.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(date);
						obj = DateTime.SpecifyKind(value, DateTimeKind.Local);
					}
				}
				if (IsSingleUserField(sPField))
				{
					obj = ResolveOneUser(obj);
				}
				else if (IsMultiUserField(sPField))
				{
					string toSplit = obj.ToString();
					string[] array = SplitNoSplit(toSplit, ";", ";#");
					string text = string.Empty;
					bool flag = false;
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						if (text2 == null)
						{
							continue;
						}
						string value2 = text2.Trim();
						if (!string.IsNullOrEmpty(value2))
						{
							if (flag)
							{
								text += ";#";
							}
							text += ResolveOneUser(value2);
							flag = true;
						}
					}
					obj = text;
				}
				else if (sPField.Type == SPFieldType.URL)
				{
					try
					{
						sPField.GetValidatedString(obj);
					}
					catch (Exception ex)
					{
						obj = "http://" + (string)obj;
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454040u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
					}
				}
				else if (sPField.Type == SPFieldType.ModStat)
				{
					if (obj != null)
					{
						string text3 = obj.ToString();
						int num = SPUtility.StsBinaryCompareIndexOf(text3, ";#");
						if (num >= 0)
						{
							obj = text3.Substring(0, num);
						}
					}
				}
				else if ((sPField.Type == SPFieldType.Number || sPField.Type == SPFieldType.Currency) && obj != null)
				{
					double d = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
					if (double.IsInfinity(d) || double.IsNaN(d))
					{
						obj = null;
					}
				}
			}
			hashtable[key] = obj;
		}
		IDictionaryEnumerator enumerator2 = hashtable.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			object key2 = enumerator2.Key;
			object value3 = enumerator2.Value;
			itemProperties[key2] = value3;
		}
	}

	private void SetFieldsInDocument(ListItemRecord theRecord, SPList theSPList, Hashtable itemProperties)
	{
		MassageFieldValuesForList(theSPList, itemProperties);
		itemProperties = (Hashtable)itemProperties.Clone();
		AnalyzeForModeration(theRecord, itemProperties);
		if (theRecord.Item != null)
		{
			ApplyFieldValuesToListItem(theRecord.Item, itemProperties);
		}
		else
		{
			theRecord.ModifyUncommittedDocumentProperties(itemProperties);
		}
	}

	private void ApplyFieldValuesToListItem(SPListItem theSPItem, Hashtable itemProperties)
	{
		if (itemProperties == null || theSPItem == null)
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
			string text2 = text + currentWorkflow.AssociationId.ToString() + ',' + num2.ToString() + ';';
			if (text2.Length > 20000)
			{
				text2 = text2.Substring(text2.Length - 20000, 20000);
			}
			theSPItem.Properties["WorkflowChangePath"] = text2;
		}
	}

	private void LogError(string outcome, string errorString)
	{
		SPWorkflow currentWorkflow = base.CurrentWorkflow;
		currentWorkflow.CreateHistoryEvent(10, null, null, outcome, errorString, null);
	}

	private void LogError(Exception e, string errorString)
	{
		string text = null;
		if (e is UnauthorizedAccessException)
		{
			text = SPResource.GetString("WorkflowListItemAccessDenied");
		}
		else if (e is SPException)
		{
			SPException ex = e as SPException;
			if (ex.ErrorCode == -2130575339)
			{
				text = SPResource.GetString("WorkflowListItemConflict");
			}
			else if (ex.ErrorCode == -2130575306 || ex.ErrorCode == -2130245362)
			{
				text = SPResource.GetString("WorkflowListItemCheckOutProblem");
			}
			else if (ex.ErrorCode == -2147024738)
			{
				text = SPResource.GetString("WorkflowListItemRequireCheckOut");
			}
		}
		if (text == null)
		{
			text = SPResource.GetString("WorkflowListItemUnknownException");
		}
		LogError(text, errorString);
	}

	public void UpdateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties)
	{
		UpdateListItemInternal(id, listId, new SPItemKey(itemId), itemProperties);
	}

	private void UpdateListItemInternal(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
	{
		ListItemRecord listItemRecord = null;
		bool flag = false;
		Exception ex = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			try
			{
				if (sPList.BaseType == SPBaseType.DocumentLibrary)
				{
					throw new ArgumentException("listId");
				}
				flag = true;
				listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
				if (sPList.HasExternalDataSource)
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
					SetFieldsInListItem(item, itemProperties);
				}
				if (!listItemRecord.AddedToBatch)
				{
					object[] args = new object[1] { listItemRecord };
					SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdateListItem, args));
					listItemRecord.AddedToBatch = true;
				}
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454041u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (sPList == null || !sPList.HasExternalDataSource)
				{
					throw;
				}
				ex = ex2;
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowUpdateListItemError");
			if (flag && listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
				LogError(SPResource.GetString("WorkflowListItemNotFound"), string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowErrorMoreInfoLink"), new object[1] { "https://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }));
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
		if (ex != null)
		{
			string errorString2 = SPResource.GetString("WorkflowExternalDataUpdateListItemError");
			LogError(ex, errorString2);
			SPWorkflowUtility.TraceChannelException(ex);
			throw ex;
		}
	}

	private void CommitUpdateListItem(Transaction txn, params object[] transData)
	{
		Exception ex = null;
		bool flag = false;
		try
		{
			GetWebForListItemService();
			ClearListItemCache();
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			SPListItem item = listItemRecord.Item;
			SPList parentList = item.ParentList;
			try
			{
				if (!parentList.HasExternalDataSource)
				{
					if (DirtyListIds.Contains(parentList.ID))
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
					foreach (DictionaryEntry item2 in entityInstanceProperties)
					{
						if (item2.Value is DateTime)
						{
							list.Add(item2);
						}
					}
					foreach (DictionaryEntry item3 in list)
					{
						DateTime dateTime = (DateTime)item3.Value;
						if (dateTime == DateTime.MinValue)
						{
							entityInstanceProperties[item3.Key] = null;
						}
						else if (dateTime.Kind == DateTimeKind.Unspecified)
						{
							entityInstanceProperties[item3.Key] = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
						}
					}
					using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(parentList.ParentWeb.Site)))
					{
						if (!BdcClientUtil.CheckSupportedAuthConfiguration(dataSource.LobSystemInstance))
						{
							ULS.SendTraceTag(1731604585u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
							throw new NotSupportedException();
						}
						if (listItemRecord.IsNewItem)
						{
							flag = true;
							Identity val = dataSource.CreateEntityInstance(listItemRecord.EntityInstanceProperties);
							listItemRecord.ItemKey.Key = EntityInstanceIdEncoder.EncodeEntityInstanceId(val.GetIdentifierValues());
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
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454042u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (parentList == null || !parentList.HasExternalDataSource)
				{
					throw;
				}
				ex = ex2;
			}
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowUpdateListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
		if (ex != null)
		{
			string errorString = (flag ? SPResource.GetString("WorkflowExternalDataCreateListItemError") : SPResource.GetString("WorkflowExternalDataUpdateListItemError"));
			LogError(ex, errorString);
			SPWorkflowUtility.TraceChannelException(ex);
			throw ex;
		}
	}

	public void UpdateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
	{
		UpdateListItemInternal(id, listId, itemKey, itemProperties);
	}

	private void ApplyListItemPermissionAsOwner(SPListItem item, PermissionRecord permissionRecord, bool isNewItem)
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
		SPWeb web = Web;
		if (web == null)
		{
			throw new InvalidOperationException("web");
		}
		SPUser ownerUser = base.CurrentWorkflow.OwnerUser;
		if (ownerUser == null)
		{
			throw new InvalidOperationException("owner");
		}
		if (RunAsUser == SPWorkflowUserContext.Owner || ownerUser.ID == base.CurrentWorkflow.AuthorUser.ID)
		{
			ApplyListItemPermissionAsOwnerInternal(item, permissionRecord, isNewItem, ownerUser, web);
			return;
		}
		using SPSite sPSite = new SPSite(web.Site.ID, ownerUser.UserToken);
		if (sPSite == null)
		{
			throw new InvalidOperationException("ownerSite");
		}
		using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
		if (sPWeb == null)
		{
			throw new InvalidOperationException("ownerWeb");
		}
		SPList sPList = sPWeb.Lists[item.ParentList.ID];
		SPListItem itemById = sPList.GetItemById(item.ID);
		ApplyListItemPermissionAsOwnerInternal(itemById, permissionRecord, isNewItem, ownerUser, sPWeb);
	}

	private void ApplyListItemPermissionAsOwnerInternal(SPListItem ownerItem, PermissionRecord permissionRecord, bool isNewItem, SPUser owner, SPWeb ownerWeb)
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
			throw new UnauthorizedAccessException(SPResource.GetString("WorkflowOwnerNoPermissionLog"));
		}
		if (permissionRecord.IsPermissionResetInCache && !isNewItem)
		{
			ownerItem.ResetRoleInheritance();
		}
		HybridDictionary uncommittedAddedPermissions = permissionRecord.UncommittedAddedPermissions;
		HybridDictionary uncommittedRemovedPermissions = permissionRecord.UncommittedRemovedPermissions;
		if (uncommittedAddedPermissions.Count > 0 || uncommittedRemovedPermissions.Count > 0)
		{
			ApplyUncommittedPermission(ownerItem, uncommittedAddedPermissions, uncommittedRemovedPermissions);
		}
		permissionRecord.ClearPermissionCache();
	}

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
			item.BreakRoleInheritance(copyRoleAssignments: true);
		}
		bool hasInvalidUser = false;
		bool hasInvalidPermission = false;
		ApplyUncommittedAddedPermissions(item, addedPermissions, ref hasInvalidUser, ref hasInvalidPermission);
		ApplyUncommittedRemovedPermissions(item, removedPermissions, ref hasInvalidUser, ref hasInvalidPermission);
		if (hasInvalidUser)
		{
			ULS.SendTraceTag(825521258u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, SPResource.GetString("WorkflowInvalidUserOrGroupLog"));
		}
		if (hasInvalidPermission)
		{
			ULS.SendTraceTag(825521274u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, SPResource.GetString("WorkflowRoleDefinitionErrorLog"));
		}
	}

	private void AddRoleAssignmentsToItem(SPListItem item, SPPrincipal principal, SPRoleDefinitionBindingCollection rb, ref WorkflowUserGroupHelper workflowUserGroupHelper)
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
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(principal);
		sPRoleAssignment.ImportRoleDefinitionBindings(rb);
		if (principal is SPGroup)
		{
			item.RoleAssignments.Add(sPRoleAssignment);
			return;
		}
		if (!(principal is SPUser sPUser))
		{
			throw new ArgumentException("principal");
		}
		item.RoleAssignments.AddToCurrentScopeOnly(sPRoleAssignment);
		if (workflowUserGroupHelper == null)
		{
			workflowUserGroupHelper = new WorkflowUserGroupHelper();
		}
		workflowUserGroupHelper.AddUser(sPUser.ID);
		SPGroup workflowUserGroup = workflowUserGroupHelper.GetWorkflowUserGroup(item.Web);
		if (item.RoleAssignments.TryGetByPrincipalId(workflowUserGroup.ID) == null)
		{
			item.RoleAssignments.Add(workflowUserGroup);
		}
	}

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
		WorkflowUserGroupHelper workflowUserGroupHelper = null;
		try
		{
			foreach (int key in addedPermissions.Keys)
			{
				object obj = addedPermissions[key];
				if (obj == null)
				{
					continue;
				}
				SPPrincipal byIDNoThrow = item.Web.SiteUsers.GetByIDNoThrow(key);
				if (byIDNoThrow == null)
				{
					byIDNoThrow = item.Web.SiteGroups.GetByIDNoThrow(key);
				}
				if (byIDNoThrow == null)
				{
					hasInvalidUser = true;
					continue;
				}
				SPRoleDefinition sPRoleDefinition = null;
				SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				if (obj is ArrayList arrayList)
				{
					foreach (object item2 in arrayList)
					{
						sPRoleDefinition = GetRoleDefinitionFromListItem(item, item2);
						if (sPRoleDefinition != null)
						{
							sPRoleDefinitionBindingCollection.Add(sPRoleDefinition);
						}
						else
						{
							hasInvalidPermission = true;
						}
					}
				}
				else
				{
					sPRoleDefinition = GetRoleDefinitionFromListItem(item, obj);
					if (sPRoleDefinition != null)
					{
						sPRoleDefinitionBindingCollection.Add(sPRoleDefinition);
					}
					else
					{
						hasInvalidPermission = true;
					}
				}
				if (sPRoleDefinitionBindingCollection.Count != 0)
				{
					AddRoleAssignmentsToItem(item, byIDNoThrow, sPRoleDefinitionBindingCollection, ref workflowUserGroupHelper);
				}
			}
		}
		finally
		{
			workflowUserGroupHelper?.CommitAddUser(item.Web);
		}
	}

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
		foreach (int key in removedPermissions.Keys)
		{
			object obj = removedPermissions[key];
			if (obj == null)
			{
				continue;
			}
			SPPrincipal byIDNoThrow = item.Web.SiteUsers.GetByIDNoThrow(key);
			if (byIDNoThrow == null)
			{
				byIDNoThrow = item.Web.SiteGroups.GetByIDNoThrow(key);
			}
			if (byIDNoThrow == null)
			{
				hasInvalidUser = true;
				continue;
			}
			SPRoleDefinition sPRoleDefinition = null;
			if (obj is ArrayList arrayList)
			{
				try
				{
					SPRoleAssignment assignmentByPrincipal = item.RoleAssignments.GetAssignmentByPrincipal(byIDNoThrow);
					foreach (object item2 in arrayList)
					{
						sPRoleDefinition = GetRoleDefinitionFromListItem(item, item2);
						if (sPRoleDefinition != null)
						{
							assignmentByPrincipal.RoleDefinitionBindings.Remove(sPRoleDefinition);
						}
						else
						{
							hasInvalidPermission = true;
						}
					}
					assignmentByPrincipal.Update();
				}
				catch (ArgumentException ex)
				{
					if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454044u, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				continue;
			}
			sPRoleDefinition = GetRoleDefinitionFromListItem(item, obj);
			if (sPRoleDefinition != null)
			{
				try
				{
					SPRoleAssignment assignmentByPrincipal2 = item.RoleAssignments.GetAssignmentByPrincipal(byIDNoThrow);
					assignmentByPrincipal2.RoleDefinitionBindings.Remove(sPRoleDefinition);
					assignmentByPrincipal2.Update();
				}
				catch (ArgumentException ex2)
				{
					if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454045u, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
				}
			}
			else
			{
				hasInvalidPermission = true;
			}
		}
	}

	private SPRoleDefinition GetRoleDefinitionFromListItem(SPListItem item, object roleVal)
	{
		SPRoleDefinition result = null;
		if (roleVal is SPRoleType sPRoleType)
		{
			if (sPRoleType != SPRoleType.None)
			{
				result = item.Web.RoleDefinitions.GetByType(sPRoleType);
			}
		}
		else if (roleVal is int)
		{
			result = item.Web.RoleDefinitions.GetByIdNoThrow((int)roleVal);
		}
		return result;
	}

	private void AnalyzeForModeration(ListItemRecord theRecord, Hashtable itemProperties)
	{
		IDictionaryEnumerator enumerator = itemProperties.GetEnumerator();
		bool flag = false;
		string modStatValue = null;
		string modStatComments = null;
		while (enumerator.MoveNext())
		{
			bool flag2 = false;
			bool flag3 = false;
			object key = enumerator.Key;
			object value = enumerator.Value;
			if (key == null)
			{
				continue;
			}
			if (key is string)
			{
				string text = key.ToString();
				if (text == "_ModerationStatus")
				{
					flag2 = true;
				}
				else if (text == "_ModerationComments")
				{
					flag3 = true;
				}
			}
			else if (key is Guid guid)
			{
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
				string text2 = null;
				if (value != null)
				{
					text2 = value.ToString();
				}
				modStatValue = text2;
				flag = true;
			}
			else if (flag3)
			{
				string text3 = null;
				if (value != null)
				{
					text3 = value.ToString();
				}
				modStatComments = text3;
				flag = true;
			}
		}
		if (flag)
		{
			itemProperties.Remove("_ModerationStatus");
			itemProperties.Remove(SPBuiltInFieldId._ModerationStatus);
			itemProperties.Remove("_ModerationComments");
			itemProperties.Remove(SPBuiltInFieldId._ModerationComments);
			theRecord.DelayModeration(modStatValue, modStatComments);
		}
	}

	private static string FixFileExtension(string fileName, string templateName)
	{
		return WorkflowUtils.FixFileExtension(fileName, templateName);
	}

	private static string DetermineTemplateUrl(SPList theSPList, Hashtable itemProperties)
	{
		return WorkflowUtils.DetermineTemplateUrl(theSPList, itemProperties);
	}

	internal static byte[] DetermineBytes(SPWeb web, SPList theSPList, Hashtable itemProperties)
	{
		if (!(theSPList is SPDocumentLibrary))
		{
			throw new ArgumentException("theSPList");
		}
		string docTemplateUrl = DetermineTemplateUrl(theSPList, itemProperties);
		return DetermineBytesForTemplate(web, docTemplateUrl);
	}

	internal static byte[] DetermineBytesForTemplate(SPWeb web, string docTemplateUrl)
	{
		if (docTemplateUrl.Length > 0)
		{
			return web.GetFile(SPResourcePath.FromNonCanonicalUrl(docTemplateUrl)).OpenBinary();
		}
		return new byte[1] { 0 };
	}

	public int CreateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents)
	{
		return CreateDocumentInternal(id, listId, itemId, itemProperties, fileContents);
	}

	private SPContentTypeId GetContentTypeIdIfAvailable(SPList list, Hashtable itemProperties)
	{
		SPContentTypeId empty = SPContentTypeId.Empty;
		object obj = null;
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
		empty = new SPContentTypeId((string)itemProperties[obj]);
		empty = list.ContentTypes.BestMatch(empty);
		itemProperties[obj] = empty;
		return empty;
	}

	private int CreateDocumentInternal(Guid id, Guid listId, int itemId, Hashtable itemProperties, byte[] fileContents)
	{
		int num = -1;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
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
			if (sPList.BaseType != SPBaseType.DocumentLibrary)
			{
				throw new ArgumentException("listId");
			}
			object[] array = new object[5];
			num = base.CurrentWorkflow.GetReservedItemId(sPList, id);
			ListItemRecord listItemRecord = CacheFauxListItem(num, listId);
			SPContentTypeId contentTypeIdIfAvailable = GetContentTypeIdIfAvailable(sPList, itemProperties);
			string text2 = DetermineTemplateUrl(sPList, itemProperties);
			if (fileContents != null)
			{
				listItemRecord.ModifyDocumentBytes(fileContents);
			}
			else
			{
				listItemRecord.ModifyDocumentBytes(DetermineBytesForTemplate(webForListItemService, text2));
			}
			string text3 = FixFileExtension((string)itemProperties["FileLeafRef"], text2);
			itemProperties.Remove("FileLeafRef");
			if (!text3.StartsWith("/", StringComparison.Ordinal))
			{
				text3 = sPList.RootFolder.Url + "/" + text3;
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
			foreach (SPContentType contentType in sPList.ContentTypes)
			{
				if (contentType.Id.Parent == contentTypeIdIfAvailable || contentType.Id == contentTypeIdIfAvailable)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				SPContentTypeId sPContentTypeId = sPList.ContentTypes.BestMatch(contentTypeIdIfAvailable);
				if (contentTypeIdIfAvailable.Parent == sPContentTypeId.Parent)
				{
					itemProperties["ContentTypeId"] = sPContentTypeId.ToString();
				}
			}
			SetFieldsInDocument(listItemRecord, sPList, itemProperties);
			array[0] = sPList;
			array[1] = text3;
			Hashtable hashtable = new Hashtable(1);
			hashtable["vti_workflow_ItemId"] = num;
			array[2] = hashtable;
			array[3] = listItemRecord;
			array[4] = text;
			if (!flag)
			{
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCreateListItemInDocLib, array));
			}
			else
			{
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCreateFolderInDocLib, array));
			}
			listItemRecord.AddedToBatch = true;
			return num;
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCreateListItemError");
			if (itemProperties["FileLeafRef"] == null)
			{
				LogError(SPResource.GetString("WorkflowMissingFileNameError"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
	}

	public int CreateListItem(Guid id, Guid listId, int itemId, Hashtable itemProperties)
	{
		SPItemKey sPItemKey = CreateListItemInternal(id, listId, new SPItemKey(itemId), itemProperties);
		return sPItemKey.Id;
	}

	private SPItemKey CreateListItemInternal(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
	{
		Exception ex = null;
		SPItemKey sPItemKey = SPItemKey.Empty;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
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
				if (sPList.BaseType == SPBaseType.DocumentLibrary)
				{
					throw new ArgumentException("listId");
				}
				if (sPList.HasExternalDataSource)
				{
					Identity newItemValidIdentity = sPList.DataSource.GetNewItemValidIdentity(itemProperties);
					if (newItemValidIdentity != null)
					{
						sPItemKey.Key = newItemValidIdentity.Serialize();
					}
				}
				ListItemRecord listItemRecord = RetrieveListItem(webForListItemService, id, listId, sPItemKey, allowCreate: true);
				SPListItem item = listItemRecord.Item;
				SPContentTypeId contentTypeIdIfAvailable = GetContentTypeIdIfAvailable(sPList, itemProperties);
				if (!sPList.HasExternalDataSource)
				{
					SetFieldsInListItem(item, itemProperties);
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
							text4 = sPList.RootFolder.Url + "/" + text4;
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
							text5 = sPList.RootFolder.Url + "/" + text5;
						}
						item.SetParentFolderForNewListItem(text5);
					}
				}
				object[] args = new object[1] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdateListItem, args));
				listItemRecord.AddedToBatch = true;
				sPItemKey = listItemRecord.ItemKey;
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454046u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (sPList == null || !sPList.HasExternalDataSource)
				{
					throw;
				}
				ex = ex2;
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCreateListItemError");
			LogError(e, errorString);
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
		if (ex != null)
		{
			string errorString2 = SPResource.GetString("WorkflowExternalDataCreateListItemError");
			LogError(ex, errorString2);
			SPWorkflowUtility.TraceChannelException(ex);
			throw ex;
		}
		return sPItemKey;
	}

	public SPItemKey CreateListItem(Guid id, Guid listId, SPItemKey itemKey, Hashtable itemProperties)
	{
		return CreateListItemInternal(id, listId, itemKey, itemProperties);
	}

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
		stringBuilder.Append(RandomGenerator.Next(0, 100000).ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(")");
		if (num >= 0)
		{
			stringBuilder.Append(original.Substring(num, original.Length - num));
		}
		return stringBuilder.ToString();
	}

	private void CommitCreateFolderInDocLib(Transaction txn, params object[] transData)
	{
		try
		{
			SPList sPList = transData[0] as SPList;
			string text = (string)transData[1];
			ListItemRecord listItemRecord = transData[3] as ListItemRecord;
			ClearListItemCache();
			SPFolder sPFolder = ((!UsePath) ? Web.GetFolder(text) : Web.GetFolder(SPResourcePath.FromNonCanonicalUrl(text)));
			if (sPFolder.Exists)
			{
				text = CreateUniqueName(text);
			}
			int num = text.LastIndexOf('/');
			string path = sPList.RootFolder.Url;
			if (num > -1)
			{
				path = text.Substring(0, num);
				text = text.Substring(num + 1);
			}
			SPListItem sPListItem = sPList.AddItem(SPResourcePath.FromDecodedUrl(path), SPFileSystemObjectType.Folder, SPResourcePath.FromNonCanonicalUrl(text));
			ApplyFieldValuesToListItem(sPListItem, listItemRecord.UncommittedProperties);
			sPListItem.Update();
			if (listItemRecord.NeedsDelayedModeration)
			{
				listItemRecord.DoDelayedModeration(sPListItem);
				sPListItem.Update();
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCreateListItemError");
			if (transData[1] == null)
			{
				LogError(SPResource.GetString("WorkflowMissingFileNameError"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	private void CommitCreateListItemInDocLib(Transaction txn, params object[] transData)
	{
		try
		{
			SPList sPList = transData[0] as SPList;
			SPFileCollection files = sPList.RootFolder.Files;
			string text = (string)transData[1];
			Hashtable ht = transData[2] as Hashtable;
			ListItemRecord listItemRecord = transData[3] as ListItemRecord;
			string value = (string)transData[4];
			ClearListItemCache();
			SPFileCollectionAddParameters parameters = new SPFileCollectionAddParameters();
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, ht);
			SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
			sPFileCollectionAddParameters.Overwrite = false;
			sPFileCollectionAddParameters.PropertiesArray = o;
			SPFileCollectionAddParameters parameters2 = sPFileCollectionAddParameters;
			SPFile sPFile;
			try
			{
				sPFile = files.Add(SPResourcePath.FromNonCanonicalUrl(text), listItemRecord.DocumentBytes, parameters2);
			}
			catch (SPException ex)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454047u, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				if (ex.ErrorCode != -2130575257)
				{
					throw;
				}
				text = CreateUniqueName(text);
				sPFile = files.Add(SPResourcePath.FromNonCanonicalUrl(text), listItemRecord.DocumentBytes, parameters);
			}
			listItemRecord.Item = sPFile.Item;
			SPListItem item = sPFile.Item;
			ApplyFieldValuesToListItem(item, listItemRecord.UncommittedProperties);
			if (!string.IsNullOrEmpty(value))
			{
				item.Properties["WorkflowCreationPath"] = value;
			}
			sPFile.Item.Update();
			if (listItemRecord.NeedsDelayedModeration)
			{
				listItemRecord.DoDelayedModeration(item);
				item.Update();
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCreateListItemError");
			if (transData[1] == null)
			{
				LogError(SPResource.GetString("WorkflowMissingFileNameError"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void CopyListItem(Guid id, Guid listId, int itemId, Guid toListId, bool overwrite)
	{
		ListItemRecord listItemRecord = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			SPList sPList2 = webForListItemService.Lists[toListId];
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemId, allowCreate: false);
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
			if (sPList.BaseType != sPList2.BaseType)
			{
				throw new SPException();
			}
			if (sPList.BaseType == SPBaseType.DocumentLibrary)
			{
				object[] array = new object[4] { item.File, null, null, null };
				string text2 = string.Concat(sPList2.RootFolder, "/", item.Name);
				array[1] = text2;
				array[2] = overwrite;
				array[3] = text;
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCopyFile, array));
				return;
			}
			SPFieldCollection fields = sPList.Fields;
			SPFieldCollection fields2 = sPList2.Fields;
			SPListItem sPListItem = sPList2.AddItem();
			bool flag = false;
			foreach (SPField item2 in fields)
			{
				Guid id2 = item2.Id;
				bool flag2 = item2.Type == SPFieldType.Attachments;
				if (!FieldShouldBeCopied(item2) && !flag2)
				{
					continue;
				}
				SPField sPField2 = null;
				try
				{
					sPField2 = fields2[id2];
				}
				catch (ArgumentException ex)
				{
					if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454048u, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				if (sPField2 == null)
				{
					try
					{
						sPField2 = fields2[item2.Title];
					}
					catch (ArgumentException ex2)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454049u, ULSCat.msoulscat_WSS_Workflow, ex2);
						}
					}
				}
				if (sPField2 == null || !FieldShouldBeCopiedTo(item2, sPField2))
				{
					continue;
				}
				if (flag2)
				{
					flag = true;
				}
				else if (item2.InternalName == "MetaInfo")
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
					sPListItem[sPField2.Id] = metaInfoHandler.ToString();
				}
				else
				{
					sPListItem[sPField2.Id] = item[id2];
				}
			}
			try
			{
				sPListItem[SPBuiltInFieldId.ContentTypeId] = item[SPBuiltInFieldId.ContentTypeId];
			}
			catch (ArgumentException ex3)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454050u, ULSCat.msoulscat_WSS_Workflow, ex3);
				}
			}
			if (flag)
			{
				SPAttachment[] array2 = new SPAttachment[item.Attachments.Count];
				((ICollection)item.Attachments).CopyTo((Array)array2, 0);
				SPAttachment[] array3 = array2;
				foreach (SPAttachment sPAttachment in array3)
				{
					SPResourcePath fullOrRelativePath = SPResourcePath.Concat(item.Attachments.PathPrefix, sPAttachment.FileName);
					fullOrRelativePath = webForListItemService.GetServerRelativeUrlFromUrl(fullOrRelativePath, includeQueryString: true, canonicalizeUrl: false);
					SPFile file = webForListItemService.GetFile(fullOrRelativePath);
					byte[] data = file.OpenBinary();
					sPListItem.Attachments.Add(sPAttachment.FileName, data);
				}
			}
			sPListItem.Properties["WorkflowCreationPath"] = text;
			sPListItem.Properties["WorkflowChangePath"] = "";
			object[] args = new object[1] { sPListItem };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCopyListItem, args));
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCopyListItemError");
			if (listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
	}

	private bool FieldShouldBeCopiedTo(SPField fromField, SPField toField)
	{
		if (fromField.Type != toField.Type)
		{
			return false;
		}
		if (fromField.Type == SPFieldType.Lookup)
		{
			SPFieldLookup sPFieldLookup = fromField as SPFieldLookup;
			SPFieldLookup sPFieldLookup2 = toField as SPFieldLookup;
			if (sPFieldLookup.LookupWebId == sPFieldLookup2.LookupWebId)
			{
				return sPFieldLookup.LookupList == sPFieldLookup2.LookupList;
			}
			return false;
		}
		if (fromField.Type == SPFieldType.User)
		{
			SPFieldUser sPFieldUser = fromField as SPFieldUser;
			SPFieldUser sPFieldUser2 = toField as SPFieldUser;
			if (sPFieldUser2.SelectionMode == SPFieldUserSelectionMode.PeopleOnly && sPFieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleAndGroups)
			{
				return false;
			}
		}
		return true;
	}

	private bool FieldShouldBeCopied(SPField field)
	{
		if (field.ReadOnlyField)
		{
			return false;
		}
		if (field.GetTypeOrBaseTypeIfTypeIsInvalid() == SPFieldType.Invalid || field.GetTypeOrBaseTypeIfTypeIsInvalid() == SPFieldType.File || field.GetTypeOrBaseTypeIfTypeIsInvalid() == SPFieldType.Computed)
		{
			return false;
		}
		if (field.InternalName == "_HasCopyDestinations" || field.InternalName == "_CopySource" || field.InternalName == "ContentTypeId")
		{
			return false;
		}
		return true;
	}

	private void CommitCopyFile(Transaction txn, params object[] transData)
	{
		try
		{
			SPFile sPFile = transData[0] as SPFile;
			string text = (string)transData[1];
			bool flag = (bool)transData[2];
			try
			{
				sPFile.CopyTo(text, flag);
			}
			catch (SPException ex)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454051u, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				if (flag || (ex.ErrorCode != -2130575257 && ex.ErrorCode != -2130245339 && ex.ErrorCode != -2130245374))
				{
					throw;
				}
				text = CreateUniqueName(text);
				sPFile.CopyTo(text);
			}
			SPFile sPFile2 = ((!UsePath) ? sPFile.Files.Web.GetFile(text) : sPFile.Files.Web.GetFile(SPResourcePath.FromNonCanonicalUrl(text)));
			if (!sPFile2.Exists || sPFile2.Item[SPBuiltInFieldId.ContentTypeId] == sPFile.Item[SPBuiltInFieldId.ContentTypeId])
			{
				return;
			}
			try
			{
				sPFile2.Item[SPBuiltInFieldId.ContentTypeId] = sPFile.Item[SPBuiltInFieldId.ContentTypeId];
				sPFile2.Update();
			}
			catch (ArgumentException ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454080u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
			}
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowCopyListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	private void CommitCopyListItem(Transaction txn, params object[] transData)
	{
		try
		{
			SPListItem sPListItem = transData[0] as SPListItem;
			sPListItem.Update();
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowCopyListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void UpdateDocument(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents)
	{
		UpdateDocumentInternal(id, listId, itemId, itemProperties, overwriteFromTemplate, fileContents);
	}

	private void UpdateDocumentInternal(Guid id, Guid listId, int itemId, Hashtable itemProperties, bool overwriteFromTemplate, byte[] fileContents)
	{
		ListItemRecord listItemRecord = null;
		bool flag = false;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			if (sPList.BaseType != SPBaseType.DocumentLibrary)
			{
				throw new ArgumentException("listId");
			}
			flag = true;
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemId, allowCreate: false);
			SetFieldsInDocument(listItemRecord, sPList, itemProperties);
			if (fileContents != null)
			{
				listItemRecord.ModifyDocumentBytes(fileContents);
			}
			else if (overwriteFromTemplate)
			{
				listItemRecord.ModifyDocumentBytes(DetermineBytes(webForListItemService, sPList, itemProperties));
			}
			if (!listItemRecord.AddedToBatch)
			{
				object[] args = new object[1] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdateDocument, args));
				listItemRecord.AddedToBatch = true;
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowUpdateListItemError");
			if (flag && listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
	}

	private void CommitUpdateDocument(Transaction txn, params object[] transData)
	{
		try
		{
			ClearListItemCache();
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			SPListItem item = listItemRecord.Item;
			if (item == null)
			{
				throw new InvalidOperationException();
			}
			if (listItemRecord.UncommittedProperties.Count > 0)
			{
				throw new InvalidOperationException();
			}
			if (DirtyListIds.Contains(item.ParentList.ID))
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
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowUpdateListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	private void CommitUpdatePermission(Transaction txn, params object[] transData)
	{
		try
		{
			ClearListItemCache();
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
			SPListItem item = listItemRecord.Item;
			if (item == null)
			{
				throw new InvalidOperationException();
			}
			if (item.ParentList.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			ApplyListItemPermissionAsOwner(item, itemPermissionRecord, listItemRecord.IsNewItem);
			DirtyListIds.Add(item.ParentList.ID);
		}
		catch (Exception ex)
		{
			string errorString = SPResource.GetString("WorkflowUpdateListItemSpecialPermissionsError");
			if (ex is NotSupportedException)
			{
				LogError(SPResource.GetString("WorkflowExternalListItemPermissionError"), errorString);
			}
			else
			{
				LogError(ex, errorString);
			}
			SPWorkflowUtility.TraceChannelException(ex);
			txn.Rollback();
			throw;
		}
	}

	public void DeleteListItem(Guid id, Guid listId, int itemId)
	{
		DeleteListItem(id, listId, new SPItemKey(itemId));
	}

	public void DeleteListItem(Guid id, Guid listId, SPItemKey itemKey)
	{
		Exception ex = null;
		ListItemRecord listItemRecord = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			try
			{
				listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
				object[] args = new object[1] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitDeleteListItem, args));
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454081u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (sPList == null || !sPList.HasExternalDataSource)
				{
					throw;
				}
				ex = ex2;
			}
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowDeleteListItemError");
			if (listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			SPWorkflowUtility.TraceChannelException(e);
			throw;
		}
		if (ex != null)
		{
			string errorString2 = SPResource.GetString("WorkflowExternalDataDeleteListItemError");
			LogError(ex, errorString2);
			SPWorkflowUtility.TraceChannelException(ex);
			throw ex;
		}
	}

	private void CommitDeleteListItem(Transaction txn, params object[] transData)
	{
		Exception ex = null;
		try
		{
			SPList sPList = null;
			try
			{
				ListItemRecord listItemRecord = transData[0] as ListItemRecord;
				SPListItem item = listItemRecord.Item;
				sPList = item.ParentList;
				if (sPList.HasExternalDataSource)
				{
					if (!listItemRecord.IsNewItem)
					{
						string key = listItemRecord.ItemKey.Key;
						SPListDataSource dataSource = sPList.DataSource;
						using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(sPList.ParentWeb.Site)))
						{
							if (!BdcClientUtil.CheckSupportedAuthConfiguration(dataSource.LobSystemInstance))
							{
								ULS.SendTraceTag(1731604586u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
								throw new NotSupportedException();
							}
							dataSource.DeleteItem(key);
						}
					}
				}
				else if (item.Web.Site.WebApplication.RecycleBinEnabled)
				{
					item.Recycle();
				}
				else
				{
					item.Delete();
				}
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454082u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				if (sPList == null || !sPList.HasExternalDataSource)
				{
					throw;
				}
				ex = ex2;
			}
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowDeleteListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
		if (ex != null)
		{
			string errorString = SPResource.GetString("WorkflowExternalDataDeleteListItemError");
			LogError(ex, errorString);
			SPWorkflowUtility.TraceChannelException(ex);
			txn.Rollback();
			throw ex;
		}
	}

	public void CheckOutListItem(Guid id, Guid listId, int itemId)
	{
		ListItemRecord listItemRecord = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemId, allowCreate: false);
			object[] args = new object[1] { listItemRecord };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCheckOutItem, args));
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCheckOutListItemError");
			if (listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			throw;
		}
	}

	private void CommitCheckOutItem(Transaction txn, params object[] transData)
	{
		try
		{
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			SPFile file = listItemRecord.Item.File;
			file.CheckOut();
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowCheckOutListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void CheckInListItem(Guid id, Guid listId, int itemId, string comment)
	{
		ListItemRecord listItemRecord = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemId, allowCreate: false);
			object[] args = new object[2] { listItemRecord, comment };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitCheckInItem, args));
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowCheckInListItemError");
			if (listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			throw;
		}
	}

	private void CommitCheckInItem(Transaction txn, params object[] transData)
	{
		try
		{
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			SPFile file = listItemRecord.Item.File;
			string comment = (string)transData[1];
			file.CheckIn(comment);
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowCheckInListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void UndoCheckOutListItem(Guid id, Guid listId, int itemId)
	{
		ListItemRecord listItemRecord = null;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemId, allowCreate: false);
			object[] args = new object[1] { listItemRecord };
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUndoCheckOutItem, args));
		}
		catch (Exception e)
		{
			string errorString = SPResource.GetString("WorkflowUndoCheckOutListItemError");
			if (listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(e, errorString);
			}
			throw;
		}
	}

	private void CommitUndoCheckOutItem(Transaction txn, params object[] transData)
	{
		try
		{
			ListItemRecord listItemRecord = transData[0] as ListItemRecord;
			SPFile file = listItemRecord.Item.File;
			file.UndoCheckOut();
		}
		catch (Exception e)
		{
			LogError(e, SPResource.GetString("WorkflowUndoCheckOutListItemError"));
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	public void InitializeForEvent(Guid id, Guid listId, int itemId)
	{
	}

	public void UpdateListItemPermissions(Guid id, Guid listId, SPItemKey itemKey, HybridDictionary addedPermissions, HybridDictionary removedPermissions)
	{
		ListItemRecord listItemRecord = null;
		PermissionRecord permissionRecord = null;
		bool flag = false;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			flag = true;
			if (sPList.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
			if (listItemRecord == null)
			{
				throw new InvalidOperationException();
			}
			permissionRecord = listItemRecord.ItemPermissionRecord;
			permissionRecord.ModifyUncommittedSpecialPermissions(addedPermissions, removedPermissions);
			if (!permissionRecord.AddedToBatch)
			{
				object[] args = new object[1] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdatePermission, args));
				permissionRecord.AddedToBatch = true;
			}
		}
		catch (Exception ex)
		{
			string errorString = SPResource.GetString("WorkflowUpdateListItemSpecialPermissionsError");
			if (ex is NotSupportedException)
			{
				LogError(SPResource.GetString("WorkflowExternalListItemPermissionError"), errorString);
			}
			else if (flag && listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(ex, errorString);
			}
			SPWorkflowUtility.TraceChannelException(ex);
			throw;
		}
	}

	public void ResetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey)
	{
		ListItemRecord listItemRecord = null;
		PermissionRecord permissionRecord = null;
		bool flag = false;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			flag = true;
			if (sPList.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
			if (listItemRecord == null)
			{
				throw new InvalidOperationException();
			}
			permissionRecord = listItemRecord.ItemPermissionRecord;
			permissionRecord.ClearPermissionCache();
			permissionRecord.IsPermissionResetInCache = true;
			if (!permissionRecord.AddedToBatch)
			{
				object[] args = new object[1] { listItemRecord };
				SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdatePermission, args));
				permissionRecord.AddedToBatch = true;
			}
		}
		catch (Exception ex)
		{
			string errorString = SPResource.GetString("WorkflowResetListItemSpecialPermissionsError");
			if (ex is NotSupportedException)
			{
				LogError(SPResource.GetString("WorkflowExternalListItemPermissionError"), errorString);
			}
			else if (flag && listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(ex, errorString);
			}
			SPWorkflowUtility.TraceChannelException(ex);
			throw;
		}
	}

	private HybridDictionary GetListItemPermissionsAsOwner(SPListItem item, PermissionRecord permissionRecord)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (permissionRecord == null)
		{
			throw new ArgumentNullException("permissionRecord");
		}
		HybridDictionary permissions = new HybridDictionary();
		SPWeb web = Web;
		if (web == null)
		{
			throw new InvalidOperationException("web");
		}
		if (RunAsUser == SPWorkflowUserContext.Owner || base.CurrentWorkflow.OwnerUser.ID == base.CurrentWorkflow.AuthorUser.ID)
		{
			GetListItemPermissionsAsOwnerInternal(item, permissionRecord, web, ref permissions);
		}
		else
		{
			SPUser ownerUser = base.CurrentWorkflow.OwnerUser;
			if (ownerUser == null)
			{
				throw new InvalidOperationException("owner");
			}
			using SPSite sPSite = new SPSite(web.Site.ID, ownerUser.UserToken);
			if (sPSite == null)
			{
				throw new InvalidOperationException("ownerSite");
			}
			using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
			if (sPWeb == null)
			{
				throw new InvalidOperationException("ownerWeb");
			}
			GetListItemPermissionsAsOwnerInternal(item, permissionRecord, sPWeb, ref permissions);
		}
		return permissions;
	}

	public void UpdateModerationStatus(Guid id, Guid listId, SPItemKey itemKey, SPModerationStatusType newModerationStatus, string comments)
	{
		ListItemRecord listItemRecord = null;
		bool flag = false;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			flag = true;
			if (sPList.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			ClearListItemCache();
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
			SPListItem item = listItemRecord.Item;
			if (!item.DoesUserHavePermissions(SPBasePermissions.EditListItems | SPBasePermissions.ApproveItems))
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					try
					{
						ULS.SendTraceTag(23951253u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWeb.CurrentUser.ID: {0} on SPListItem.ID {1} in SPLIst.ID: {2} does not have permissions: SPBasePermissions.ApproveItems or SPBasePermissions.EditListItems. UnauthorizedAccessException exception is being thrown. ", webForListItemService.CurrentUser.ID, item.ID, listId);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(23951254u, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
				throw new UnauthorizedAccessException();
			}
			if (!sPList.EnableModeration)
			{
				LogError("", SPResource.GetString(webForListItemService.LanguageCulture, "WorkflowContentApporvalNotEnabledError"));
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					ULS.SendTraceTag(23951255u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPList.EnableModeration is false but user is trying to use it in workflow. Content Approval logic is being skipped.");
				}
				return;
			}
			object[] args = new object[5]
			{
				listId,
				itemKey,
				newModerationStatus,
				comments,
				webForListItemService.CurrentUser.ID
			};
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951256u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Calling CommitUpdateModerationStatus with the following values. ListId: {0} SPItemKey.Key: {1} SPModerationStatusType: {2} SPWeb.CurrentUser.Xml (ID is passed): {3}", listId, itemKey.Key, newModerationStatus, webForListItemService.CurrentUser.Xml);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(23951257u, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
			}
			SPWinOeHostServices.CurrentBatch.Add(base.PendingWorkBatch, new SPPendingWork(CommitUpdateModerationStatus, args));
		}
		catch (Exception ex3)
		{
			if (flag && listItemRecord == null)
			{
				LogError(ex3, SPResource.GetString("WorkflowListItemNotFound"));
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					ULS.SendExceptionTag(23951258u, ULSCat.msoulscat_WSS_Workflow, ex3);
				}
			}
			else
			{
				LogError(ex3, SPResource.GetString("WorkflowUpdateListItemError"));
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					ULS.SendExceptionTag(23951259u, ULSCat.msoulscat_WSS_Workflow, ex3);
				}
			}
			SPWorkflowUtility.TraceChannelException(ex3);
			throw;
		}
	}

	private void CommitUpdateModerationStatus(Transaction txn, params object[] transData)
	{
		try
		{
			Guid uniqueID = (Guid)transData[0];
			int id = ((SPItemKey)transData[1]).Id;
			SPModerationStatusType status = (SPModerationStatusType)transData[2];
			string text = (string)transData[3];
			int num = (int)transData[4];
			SPWeb parentWeb = base.CurrentWorkflow.ParentWeb;
			SPList sPList = parentWeb.Lists[uniqueID];
			SPListItem itemById = sPList.GetItemById(id);
			SPModerationInformation moderationInformation = itemById.ModerationInformation;
			if (moderationInformation == null)
			{
				return;
			}
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951260u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPModerationInformation is not null. Attemping to update item with new value.");
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23951261u, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			moderationInformation.Status = status;
			if (text != null)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					try
					{
						ULS.SendTraceTag(23951262u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPModerationInformation.Status (comments) is not null and being set to user defined value.");
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(23951263u, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
				}
				moderationInformation.Comment = text;
			}
			if (sPList.BaseType != SPBaseType.DocumentLibrary)
			{
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					try
					{
						ULS.SendTraceTag(23951264u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Not SPBaseType.DocumentLibrary updating field (SPListItem[SPBuiltInFieldId.Editor]) to passed in user id: {0} for itemid {1} in SPList.ID: {2}.", num, itemById.ID, sPList.ID);
					}
					catch (Exception ex3)
					{
						ULS.SendExceptionTag(23951265u, ULSCat.msoulscat_WSS_Workflow, ex3);
					}
				}
				itemById[SPBuiltInFieldId.Editor] = num;
			}
			itemById.Update();
		}
		catch (Exception ex4)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				ULS.SendExceptionTag(23951266u, ULSCat.msoulscat_WSS_Workflow, ex4);
			}
			LogError(ex4, SPResource.GetString("WorkflowUpdateListItemError"));
			SPWorkflowUtility.TraceChannelException(ex4);
			txn.Rollback();
			throw;
		}
	}

	private static void GetListItemPermissionsAsOwnerInternal(SPListItem item, PermissionRecord permissionRecord, SPWeb ownerWeb, ref HybridDictionary permissions)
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
		SPSecurableObject sPSecurableObject = null;
		SPList sPList = ownerWeb.Lists[item.ParentList.ID];
		string text = item.Url.Substring(0, item.Url.LastIndexOf("/", StringComparison.Ordinal));
		if (!string.IsNullOrEmpty(text))
		{
			text = SPUrlUtility.CombineUrl(ownerWeb.ServerRelativeUrl, text);
		}
		if (item.IsNew)
		{
			sPSecurableObject = ((!string.IsNullOrEmpty(text)) ? SPUtility.GetSecurableObjectFromUrl(ownerWeb, text) : sPList);
		}
		else
		{
			SPListItem itemById = sPList.GetItemById(item.ID);
			sPSecurableObject = ((!itemById.HasUniqueRoleAssignments || !permissionRecord.IsPermissionResetInCache) ? itemById : ((!string.IsNullOrEmpty(text)) ? SPUtility.GetSecurableObjectFromUrl(ownerWeb, text) : sPList));
		}
		if (sPSecurableObject == null)
		{
			return;
		}
		foreach (SPRoleAssignment roleAssignment in sPSecurableObject.RoleAssignments)
		{
			ArrayList arrayList = new ArrayList();
			foreach (SPRoleDefinition roleDefinitionBinding in roleAssignment.RoleDefinitionBindings)
			{
				arrayList.Add(roleDefinitionBinding.Id);
			}
			permissions[roleAssignment.Member.ID] = arrayList;
		}
	}

	public HybridDictionary GetListItemPermissions(Guid id, Guid listId, SPItemKey itemKey)
	{
		return GetListItemPermissionsInternal(id, listId, itemKey);
	}

	internal HybridDictionary GetListItemPermissionsInternal(Guid id, Guid listId, SPItemKey itemKey)
	{
		if (SPItemKey.IsEmpty(itemKey))
		{
			throw new ArgumentException("itemKey");
		}
		HybridDictionary hybridDictionary = null;
		ListItemRecord listItemRecord = null;
		bool flag = false;
		try
		{
			SPWeb webForListItemService = GetWebForListItemService();
			SPList sPList = webForListItemService.Lists[listId];
			flag = true;
			if (sPList.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			listItemRecord = RetrieveListItem(webForListItemService, id, listId, itemKey, allowCreate: false);
			SPListItem item = listItemRecord.Item;
			PermissionRecord itemPermissionRecord = listItemRecord.ItemPermissionRecord;
			hybridDictionary = GetListItemPermissionsAsOwner(item, itemPermissionRecord);
			HybridDictionary uncommittedAddedPermissions = itemPermissionRecord.UncommittedAddedPermissions;
			foreach (object key in uncommittedAddedPermissions.Keys)
			{
				ArrayList arrayList = (ArrayList)uncommittedAddedPermissions[key];
				if (hybridDictionary.Contains(key))
				{
					ArrayList arrayList2 = hybridDictionary[key] as ArrayList;
					foreach (object item2 in arrayList)
					{
						if (!arrayList2.Contains(item2))
						{
							arrayList2.Add(item2);
						}
					}
					hybridDictionary[key] = arrayList2;
				}
				else
				{
					hybridDictionary[key] = arrayList;
				}
			}
			HybridDictionary uncommittedRemovedPermissions = itemPermissionRecord.UncommittedRemovedPermissions;
			foreach (object key2 in uncommittedRemovedPermissions.Keys)
			{
				ArrayList arrayList3 = (ArrayList)uncommittedRemovedPermissions[key2];
				if (!hybridDictionary.Contains(key2))
				{
					continue;
				}
				ArrayList arrayList4 = hybridDictionary[key2] as ArrayList;
				foreach (object item3 in arrayList3)
				{
					if (arrayList4.Contains(item3))
					{
						arrayList4.Remove(item3);
					}
				}
				hybridDictionary[key2] = arrayList4;
			}
		}
		catch (Exception ex)
		{
			string errorString = SPResource.GetString("WorkflowGetListItemSpecialPermissionsError");
			if (ex is NotSupportedException)
			{
				LogError(SPResource.GetString("WorkflowExternalListItemPermissionError"), errorString);
			}
			else if (flag && listItemRecord == null)
			{
				LogError(SPResource.GetString("WorkflowListItemNotFound"), errorString);
			}
			else
			{
				LogError(ex, errorString);
			}
			throw;
		}
		if (hybridDictionary == null)
		{
			hybridDictionary = new HybridDictionary();
		}
		return hybridDictionary;
	}

	public override void BeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
	{
		base.BeforeWorkflowRun(workflow, pendingWork);
		InitializeChannel();
	}

	public override void AfterWorkflowRun(Guid instanceId)
	{
		if (s_webs != null)
		{
			for (int i = 0; i < s_webs.Count; i++)
			{
				if (s_webs[i] != null)
				{
					SPWorkflow sPWorkflow = SPGlobal.WorkflowManager.FetchRunningInstance(instanceId);
					if (sPWorkflow != null)
					{
						sPWorkflow.OnDirtyEventReceivers -= s_webs[i].Lists.SetListsStateAsDirty;
					}
					SPSite site = s_webs[i].Site;
					s_webs[i].Close();
					site?.Close();
				}
				s_webs[i] = null;
			}
		}
		InitializeChannel();
		ClearDirtyListIds();
		base.AfterWorkflowRun(instanceId);
	}

	private void InitializeChannel()
	{
		RunAsUser = SPWorkflowUserContext.Default;
		ClearListItemCache();
		s_webs = null;
	}

	internal static SPWeb GetWebForWorkflow(SPWorkflow wf)
	{
		return GetWebForWorkflow(wf, SPWorkflowUserContext.Default);
	}

	internal static SPWeb GetWebForWorkflow(SPWorkflow wf, SPWorkflowUserContext runAsUser)
	{
		SPUserToken userToken = null;
		switch (runAsUser)
		{
		case SPWorkflowUserContext.Default:
			if (wf.ParentAssociation.IsDeclarative)
			{
				userToken = wf.AuthorUser.UserToken;
				if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
				{
					try
					{
						ULS.SendTraceTag(23951267u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Default. SPWorkflow.AuthorWorkflow.Xml: {0}", wf.AuthorUser.Xml);
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(23951296u, ULSCat.msoulscat_WSS_Workflow, ex2);
					}
				}
				break;
			}
			userToken = SPUserToken.SystemAccount;
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951297u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Default. Run as user is SPUserToken.SystemAccount.");
				}
				catch (Exception ex3)
				{
					ULS.SendExceptionTag(23951298u, ULSCat.msoulscat_WSS_Workflow, ex3);
				}
			}
			break;
		case SPWorkflowUserContext.Initiator:
			userToken = wf.AuthorUser.UserToken;
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951299u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Initiator. SPWorkflow.UserToken.Xml: {0}", wf.AuthorUser.Xml);
				}
				catch (Exception ex4)
				{
					ULS.SendExceptionTag(23951300u, ULSCat.msoulscat_WSS_Workflow, ex4);
				}
			}
			break;
		case SPWorkflowUserContext.Owner:
			userToken = wf.OwnerUser.UserToken;
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch2, "7/21/2017", "SharePoint2010WorkflowLoggingKillswitch2"))
			{
				try
				{
					ULS.SendTraceTag(23951301u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowUserContext.Owner. SPWorkflow.OwnerUser.Xml: {0}", wf.OwnerUser.Xml);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23951302u, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
			break;
		}
		Guid iD = wf.ParentWeb.Site.ID;
		return new SPSite(iD, wf.ParentWeb.Site.Zone, userToken)?.OpenWeb(wf.ParentWeb.ID);
	}
}
