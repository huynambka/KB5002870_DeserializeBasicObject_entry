using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectModeVisibility
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct SyncedFieldNames
	{
		public const string AssignedTo = "AssignedTo";

		public const string DueDate = "DueDate";

		public const string PercentComplete = "PercentComplete";

		public const string Predecessors = "Predecessors";

		public const string StartDate = "StartDate";

		public const string TaskUID = "TaskUID";

		public const string Title = "Title";
	}

	private struct ResourceInfo
	{
		public readonly Guid ResUid;

		public readonly Microsoft.Office.Project.Server.Library.Resource.Type ResType;

		public ResourceInfo(Guid resUid, Microsoft.Office.Project.Server.Library.Resource.Type resType)
		{
			ResUid = resUid;
			ResType = resType;
		}
	}

	internal class ResourceIdentifierUpdate
	{
		public Guid RES_UID { get; set; }

		public string RES_IDENTIFIER { get; set; }
	}

	internal class CustomVisibilityUser : IExternalUser
	{
		private readonly string _resourceIdentifier;

		public string DisplayName { get; private set; }

		public string UserAccount => string.Empty;

		public string EmailAddress { get; private set; }

		public Guid AdGuid => Guid.Empty;

		public string Department => string.Empty;

		public string DistinguishedName => string.Empty;

		public string Domain => string.Empty;

		public string ID => _resourceIdentifier;

		public CustomVisibilityUser(string displayName, string emailAddress, string resourceIdentifier)
		{
			DisplayName = displayName;
			EmailAddress = emailAddress;
			_resourceIdentifier = resourceIdentifier;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { DisplayName, _resourceIdentifier });
		}
	}

	internal const string WssSyncHierarchyTable = "WssSyncHierarchy";

	private readonly IPlatformContext _context;

	private Dictionary<Guid, Guid> _wssListToPSTaskUid;

	private DataSet _taskDS;

	private ProjectDataSet _projectDS;

	private ProjectTeamDataSet _teamDS;

	private UserSyncUtility _userSyncUtility;

	private List<TaskToWSSListItemMapping> _updateTasks;

	private Dictionary<string, ResourceInfo> _resourceInfoDict;

	private List<string> _resourcesNeedingPromotion;

	private List<ResourceIdentifierUpdate> _updatedIdentifiers;

	private ResourceDataSet _resourcesToBeCreated;

	private readonly Project _projBO;

	private ProjectCheckOutSession _session;

	private readonly bool _ignoreErrorsNotFatalToSynchronizer;

	internal ProjectModeVisibility(IPlatformContext context, bool ignoreErrorsNotFatalToSynchronizer)
	{
		_context = context;
		_projBO = new Project(_context);
		_ignoreErrorsNotFatalToSynchronizer = ignoreErrorsNotFatalToSynchronizer;
	}

	internal void CreateNewProjectFromTaskList(Guid webID, Guid listID, Guid projectID, string projectName)
	{
		ULS.SendTraceTag(1361694u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "User {0} is creating a project [name={1}, UID={2}] from list [{3}] in web [{4}]", _context.ResId, PIIUtility.FormatForPIIScrub(projectName), projectID, listID, webID);
		SPList taskList;
		SPWeb webAndTaskList = GetWebAndTaskList(webID, listID, out taskList);
		try
		{
			if (AssertProjectSiteNotAlreadyInUse(webAndTaskList))
			{
				if (!TryCreateProjectForTaskListImport(webAndTaskList, taskList, projectID, projectName))
				{
					ULS.SendTraceTag(1673186u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Failed to create the project.");
				}
				else
				{
					TriggerInitialSyncFromList(projectID, taskList, webAndTaskList, forcePublish: true);
				}
			}
		}
		finally
		{
			((IDisposable)webAndTaskList)?.Dispose();
		}
	}

	internal void TriggerInitialSyncFromList(Guid projectID, SPList list, SPWeb web, bool forcePublish)
	{
		bool flag = AdminProjectSiteAllocator.HasMppInDocLib(list);
		if (!flag && list.Fields.ContainsField("TaskUID"))
		{
			((IEnumerable)list.Items).OfType<SPListItem>().Apply(delegate(SPListItem listItem)
			{
				if (((SPItem)listItem)["TaskUID"] != null)
				{
					((SPItem)listItem)["TaskUID"] = null;
					((SPItem)listItem).Update();
				}
			});
		}
		ReadExistingProjectState(projectID);
		if (string.IsNullOrEmpty(_projectDS.Project[0].Field<string>("PROJ_LAST_CHANGE_TOKEN")))
		{
			SyncProjectFromList(projectID, web, list, new SPListAdapter(list), forcePublish);
			if (flag)
			{
				AdminProjectSiteAllocator.AppendQueryStringToMppUrl(_context.Error, list, projectID);
			}
		}
	}

	internal void SyncronizeTasksInVisibilityMode(Guid projectUid, DataRow row)
	{
		if (!Project.TryRunActionWithProjectWorkspaceWeb(_context, projectUid, delegate(SPWeb workspaceWeb)
		{
			SPList taskList = AdminProjectSiteAllocator.GetTaskList(workspaceWeb, ensureListIsOverwritable: true);
			if (taskList == null)
			{
				ULS.SendTraceTag(1361695u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Web [{0}] has no synchronizable tasklist, or it was deleted", workspaceWeb.Url);
			}
			else
			{
				ReadExistingProjectState(projectUid);
				SyncProjectFromList(projectUid, workspaceWeb, taskList, GetNativeListChanges(projectUid, taskList));
			}
		}, row))
		{
			ULS.SendTraceTag(1861195u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Project with ID {0} has a declared workspace that no longer exists", projectUid);
		}
	}

	private bool TryGetProjectResourceIdentifiersFromWebAuthor(SPWeb web, out Guid resourceUID, out string resourceName)
	{
		SPUser val = null;
		try
		{
			val = web.Author;
		}
		catch
		{
			ULS.SendTraceTag(3254476u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Unable to retrieve author for site {0}, or author has been removed, using importer identity for task list sync.", PIIUtility.FormatForPIIScrub(web.Name));
		}
		if (val == null)
		{
			resourceUID = Guid.Empty;
			resourceName = string.Empty;
			return false;
		}
		if (SPUserIsSharePointSystemAccount(web.Site, val))
		{
			resourceUID = _context.ResId;
			resourceName = _context.UserName;
			return true;
		}
		string claim = ClaimsHelper.ConvertAccountFormat(((SPPrincipal)val).LoginName);
		resourceName = ((SPPrincipal)val).Name;
		if (TryGetResourceUIDFromClaim(claim, out resourceUID))
		{
			return true;
		}
		ULS.SendTraceTag(1361696u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Couldn't map {0} to a resource; trying to resolve.", PIIUtility.FormatForPIIScrub(((SPPrincipal)val).LoginName));
		if (TryCreateProjectResourceMatchingSPUser(val))
		{
			return TryGetResourceUIDFromClaim(claim, out resourceUID);
		}
		_context.Error.AddGeneralErrorTag(1361697u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "List author could not be translated to Project Server resource", PSErrorID.GeneralItemDoesNotExist);
		resourceUID = Guid.Empty;
		resourceName = string.Empty;
		return false;
	}

	private static bool SPUserIsSharePointSystemAccount(SPSite site, SPUser user)
	{
		return ((SPMember)user).ID == ((SPMember)site.SystemAccount).ID;
	}

	private bool TryCreateProjectResourceMatchingSPUser(SPUser author)
	{
		Security security = new Security(_context);
		if (security.SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			ULS.SendTraceTag(1361698u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Project Server is in SharePoint security mode so initiating incremental sync to import {0}", PIIUtility.FormatForPIIScrub(((SPPrincipal)author).LoginName));
			security.InvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType.Incremental);
			return true;
		}
		ULS.SendTraceTag(1361699u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Project Server is in Project security mode so {0} will not be added as a resource", PIIUtility.FormatForPIIScrub(((SPPrincipal)author).LoginName));
		return false;
	}

	private bool TryGetResourceUIDFromClaim(string claim, out Guid resourceUID)
	{
		ResourceDataSet resUidsByWresClaimsAccounts = new Resource(_context).GetResUidsByWresClaimsAccounts(new string[1] { claim });
		if (resUidsByWresClaimsAccounts != null && resUidsByWresClaimsAccounts.Resources != null && resUidsByWresClaimsAccounts.Resources.Count > 0)
		{
			resourceUID = resUidsByWresClaimsAccounts.Resources[0].RES_UID;
			ULS.SendTraceTag(1361728u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Mapped claim [{0}] to res_uid [{1}]", PIIUtility.FormatForPIIScrub(claim), resourceUID);
			return true;
		}
		ULS.SendTraceTag(1361729u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Couldn't map claim [{0}] to a res_uid", PIIUtility.FormatForPIIScrub(claim));
		resourceUID = Guid.Empty;
		return false;
	}

	private bool TryCreateProjectForTaskListImport(SPWeb web, SPList list, Guid projectID, string projectName)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		if (!TryGetProjectResourceIdentifiersFromWebAuthor(web, out var resourceUID, out var resourceName) && resourceUID != _context.ResId)
		{
			ULS.SendTraceTag(1361730u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Couldn't map the author of list [{0}] to a Project Server resource UID so falling back to importer [{1}]", list.ID, _context.ResId);
			resourceUID = _context.ResId;
			resourceName = _context.UserName;
		}
		ProjectDataSet projectDataSet = new ProjectDataSet();
		ProjectDataSet.ProjectRow projectRow = projectDataSet.Project.NewProjectRow();
		projectRow.PROJ_NAME = projectName;
		projectRow.PROJ_UID = projectID;
		projectRow.PROJ_TYPE = 0;
		bool readOnly = projectDataSet.Project.PROJ_IS_TASK_LISTColumn.ReadOnly;
		projectDataSet.Project.PROJ_IS_TASK_LISTColumn.ReadOnly = false;
		projectRow.PROJ_IS_TASK_LIST = true;
		projectDataSet.Project.PROJ_IS_TASK_LISTColumn.ReadOnly = readOnly;
		projectRow.ProjectOwnerID = resourceUID;
		projectRow.PROJ_PROP_AUTHOR = resourceName;
		projectDataSet.Project.AddProjectRow(projectRow);
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			web.AllProperties["DistinguishedListUid"] = list.ID.ToString(null, CultureInfo.InvariantCulture);
			web.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string sessionDescription = string.Format(CultureInfo.InvariantCulture, "Import list {0} as project \"{1}\"", new object[2] { list.ID, projectName });
		return ProjectCheckOutSession.TryCreateAndCheckOutAProject(_context, sessionDescription, projectID, projectDataSet, _ignoreErrorsNotFatalToSynchronizer, out _session);
	}

	private bool AssertProjectSiteNotAlreadyInUse(SPWeb web)
	{
		if (new Project(_context).IsProjectSiteAlreadyInUse(web, out var projUidForWeb))
		{
			_context.Error.AddGeneralErrorTag(1361732u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Project Site in use", PSErrorID.WSSSpWebAlreadyLinkedToProject, projUidForWeb, web.Url);
			return false;
		}
		return true;
	}

	private void ReadExistingProjectState(Guid projectUid)
	{
		ProjectMain.EntitySqlFilter filter = (ProjectMain.EntitySqlFilter)535;
		_projectDS = _context.Dal.Working.Project.ReadProject(projectUid, (int)filter);
	}

	private IChangeCollection GetNativeListChanges(Guid projectUid, SPList list)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		SPChangeToken startToken = null;
		string text = _projectDS.Project[0].Field<string>("PROJ_LAST_CHANGE_TOKEN");
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(926617u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Resuming project {0} from token {1}", projectUid, text);
			startToken = new SPChangeToken(text);
		}
		return SPChangeCollectionAdapter.GetInstanceWithUnvalidatedToken(list, startToken);
	}

	private void SyncProjectFromList(Guid projectUid, SPWeb web, SPList list, IChangeCollection changes, bool forcePublish = false)
	{
		_updateTasks = new List<TaskToWSSListItemMapping>();
		bool flag = true;
		SPChangeToken lastToken;
		if (changes.Count > 0)
		{
			if (ConvertChangeCollectionToDataSets(projectUid, list, changes, out lastToken))
			{
				flag = _context.Security.RunWithElevatedProjectServerPermissions(() => CommitChangesToProjectServer(projectUid, web, list, _updateTasks));
			}
			else
			{
				ULS.SendTraceTag(926619u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Project {0} not modified, not updating", projectUid);
			}
		}
		else if (forcePublish)
		{
			_context.Security.RunWithElevatedProjectServerPermissions(delegate
			{
				PublishProject(projectUid, web);
			});
			lastToken = changes.LastChangeToken;
		}
		else
		{
			lastToken = null;
		}
		if (lastToken != (SPChangeToken)null && flag)
		{
			ULS.SendTraceTag(926620u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating project {0} to token {1}", projectUid, lastToken);
			_context.Dal.Working.Project.UpdateLastChangeTokenForProject(projectUid, ((object)lastToken).ToString());
			_context.Dal.Operational.Project.UpdateLastChangeTokenForProject(projectUid, ((object)lastToken).ToString());
			UpdateTaskUIDsInTaskList(projectUid, list);
		}
		_userSyncUtility = null;
		if (flag)
		{
			TimelineConverter.VisibilityModeSync(list, _context, projectUid, ref _session, _ignoreErrorsNotFatalToSynchronizer);
		}
		if (_session != null)
		{
			_session.CheckIn();
		}
	}

	private bool ConvertChangeCollectionToDataSets(Guid projectUid, SPList list, IChangeCollection changes, out SPChangeToken lastToken)
	{
		bool isModified = false;
		lastToken = null;
		if (changes.Count > 0)
		{
			PrepareDatasets(projectUid, list);
		}
		while (changes.Count > 0)
		{
			changes.Apply(delegate(IChange itemChange)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected I4, but got Unknown
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				ProjectDataSet.TaskRow taskRow = null;
				SPChangeType changeType = itemChange.ChangeType;
				switch (changeType - 1)
				{
				case 2:
					taskRow = GetTaskRowByListItemUid(projectUid, itemChange.UniqueId);
					if (taskRow != null)
					{
						taskRow.Delete();
						isModified = true;
					}
					break;
				case 0:
				case 1:
					taskRow = GetTaskRowByListItemUid(projectUid, itemChange.UniqueId);
					if (taskRow != null)
					{
						isModified |= SyncListItem(itemChange.ListItem, taskRow);
					}
					else
					{
						isModified |= HandleAddEvent(projectUid, itemChange);
					}
					break;
				default:
					ULS.SendTraceTag(926618u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Change of type {0} for project {1} was encountered, ignoring", itemChange.ChangeType, projectUid);
					break;
				}
			});
			lastToken = changes.LastChangeToken;
			changes = changes.NextChanges;
		}
		return isModified;
	}

	private bool HandleAddEvent(Guid projectUid, IChange itemChange)
	{
		SPListItem listItem = itemChange.ListItem;
		if (listItem != null)
		{
			return CreateTaskFromNewListItem(listItem, projectUid, _updateTasks);
		}
		return false;
	}

	private void PrepareDatasets(Guid projectUid, SPList projectList)
	{
		_taskDS = _context.Dal.Working.Project.ReadTasksForSyncronization(projectUid, retrieveTimelines: false);
		_taskDS.Tables[0].DefaultView.Sort = "WSS_LISTITEM_UID";
		_teamDS = _context.Dal.Working.Project.ReadProjectTeam(projectUid);
		_projectDS.Dependency.DefaultView.Sort = "PROJ_UID, LINK_SUCC_UID";
		_wssListToPSTaskUid = (from row in _taskDS.Tables[0].Rows.OfType<DataRow>()
			where row.Field<Guid?>("WSS_LISTITEM_UID").HasValue
			select row).ToDictionary((DataRow row) => row.Field<Guid>("WSS_LISTITEM_UID"), (DataRow row) => row.Field<Guid>("TASK_UID"));
		GetAllTaskHierarchy(projectList);
	}

	private void GetAllTaskHierarchy(SPList list)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, List<SPListItem>> dictionary = new Dictionary<Guid, List<SPListItem>>();
		Dictionary<int, Guid> dictionary2 = ((IEnumerable)list.Items).OfType<SPListItem>().ToDictionary((SPListItem item) => ((SPItem)item).ID, (SPListItem item) => item.UniqueId);
		foreach (SPListItem item in ((IEnumerable)list.Items).OfType<SPListItem>())
		{
			string text = ((SPItem)item)["ParentID"] as string;
			Guid key = Guid.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				key = dictionary2[new SPFieldLookupValue(text).LookupId];
			}
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<SPListItem>());
			}
			value.Add(item);
			if (!_wssListToPSTaskUid.ContainsKey(item.UniqueId))
			{
				_wssListToPSTaskUid[item.UniqueId] = PSUtility.NewSequentialUid();
			}
		}
		foreach (List<SPListItem> value2 in dictionary.Values)
		{
			value2.Sort(delegate(SPListItem a, SPListItem b)
			{
				double? num = ((SPItem)a)["Order"] as double?;
				double? num2 = ((SPItem)b)["Order"] as double?;
				if (!num.HasValue)
				{
					if (!num2.HasValue)
					{
						return 0;
					}
					return -1;
				}
				return (!num2.HasValue) ? 1 : num.Value.CompareTo(num2.Value);
			});
		}
		DataTable dataTable = new DataTable("WssSyncHierarchy");
		dataTable.Columns.Add(new DataColumn("TASK_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("TASK_OUTLINE_LEVEL", typeof(int)));
		_projectDS.Tables.Add(dataTable);
		BuildHierarchyTableRow(dictionary, dataTable, Guid.Empty, 0);
	}

	private void BuildHierarchyTableRow(Dictionary<Guid, List<SPListItem>> taskChildren, DataTable hierarchyTable, Guid taskGuid, int outlineLevel)
	{
		if (outlineLevel > 0)
		{
			DataRow dataRow = hierarchyTable.NewRow();
			dataRow["TASK_UID"] = _wssListToPSTaskUid[taskGuid];
			dataRow["TASK_OUTLINE_LEVEL"] = outlineLevel;
			hierarchyTable.Rows.Add(dataRow);
		}
		if (taskChildren.ContainsKey(taskGuid))
		{
			List<SPListItem> list = taskChildren[taskGuid];
			for (int i = 0; i < list.Count; i++)
			{
				BuildHierarchyTableRow(taskChildren, hierarchyTable, list[i].UniqueId, outlineLevel + 1);
			}
		}
	}

	private void CreateNewResources(ProjectMain projectMain, Guid projectUid)
	{
		ULS.SendTraceTag(1361734u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Creating resources for project [{0}]", projectUid);
		if (_userSyncUtility != null)
		{
			ADSyncStatus aDSyncStatus = _userSyncUtility.WriteChangesToDatabase();
			if (aDSyncStatus != ADSyncStatus.Succeeded)
			{
				ULS.SendTraceTag(2406032u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Creating new resources failed for project {0}. Status: {1}", projectUid, aDSyncStatus);
			}
			if (_resourcesToBeCreated != null)
			{
				Resource resource = new Resource(_context);
				resource.CreateResources(_resourcesToBeCreated, validateOnly: false, autoCheckIn: true);
			}
		}
		if (_resourcesNeedingPromotion != null)
		{
			new Security(_context).EnsureUsersAreAssignableResources(_resourcesNeedingPromotion.ToArray(), Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource);
		}
		if (_updatedIdentifiers != null)
		{
			_context.Dal.Operational.Resource.UpdateAlternateResUniqueIdentifiers(_updatedIdentifiers);
		}
		if (GetErrorMessage(_context, out var errorString))
		{
			ULS.SendTraceTag(1086479u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Creating new resources failed for project {0}. Errors: {1}", projectUid, errorString);
			ClearContextErrors();
		}
	}

	private void UpdateProjectTeam(ProjectMain projectMain, Guid projectUid)
	{
		if (_teamDS.HasChanges())
		{
			ULS.SendTraceTag(1361735u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Building a team for project [{0}]", projectUid);
			using (ProjectTeam projectTeam = new ProjectTeam(projectMain))
			{
				projectTeam.HandleUpdateProjectTeam(projectUid, _session.SessionUid, _teamDS);
			}
			if (GetErrorMessage(_context, out var errorString))
			{
				ULS.SendTraceTag(1086480u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Updating project team failed for project {0}. Errors: {1}", projectUid, errorString);
				ClearContextErrors();
			}
		}
	}

	private void UpdateTaskUIDsInTaskList(Guid projectUid, SPList list)
	{
		//IL_0117: Expected O, but got Unknown
		ULS.SendTraceTag(926621u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating TaskUIDs for project {0}", projectUid);
		EnsureListHasTaskUIDField(list);
		HashSet<Guid> listItemUids = (from item in ((IEnumerable)list.Items).OfType<SPListItem>()
			where ((SPItem)item)["TaskUID"] == null
			select item.UniqueId).ToSet();
		DataSet tasksUniqueId = _context.Dal.Working.Project.GetTasksUniqueId(projectUid, listItemUids);
		foreach (DataRow row in tasksUniqueId.Tables[0].Rows)
		{
			Guid guid = row.Field<Guid>("WSS_LISTITEM_UID");
			int num = 0;
			while (num < 5)
			{
				try
				{
					SPListItem itemByUniqueId = list.GetItemByUniqueId(guid);
					if (itemByUniqueId != null)
					{
						((SPItem)itemByUniqueId)["TaskUID"] = row.Field<int>("TASK_WINPROJ_UNIQUE_ID");
						((SPItem)itemByUniqueId).Update();
					}
				}
				catch (SPConcurrencyException ex)
				{
					SPConcurrencyException ex2 = ex;
					if (++num < 5)
					{
						ULS.SendTraceTag(926624u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ListItem {0} was modified, retrying operation. Error: {1}", guid, ex2);
					}
					else
					{
						ULS.SendTraceTag(1361736u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Failed to update ListItem {0} after {1} tries.  Giving up!  Error: {2}", guid, 5, ex2);
					}
					continue;
				}
				break;
			}
		}
	}

	private static void EnsureListHasTaskUIDField(SPList list)
	{
		try
		{
			SPField field = list.Fields.GetField("TaskUID");
			ULS.SendTraceTag(926622u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TaskUIDs field exists ID={0}, not recreating", field.Id);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(926623u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TaskUIDs field does not exist, adding the field");
			list.Fields.AddFieldAsXml("<Field Type=\"Integer\" Name=\"TaskUID\" DisplayName=\"TaskUID\" Description=\"ID of Task\" AllowDeletion=\"FALSE\" ShowInDisplayForm=\"FALSE\" ShowInEditForm=\"FALSE\" ShowInNewForm=\"FALSE\" ShowInViewForms=\"FALSE\" />");
		}
	}

	private bool CreateTaskFromNewListItem(SPListItem listItem, Guid projectUid, List<TaskToWSSListItemMapping> updateTasks)
	{
		ProjectDataSet.TaskRow taskRow = _projectDS.Task.NewTaskRow();
		taskRow.TASK_UID = _wssListToPSTaskUid[listItem.UniqueId];
		taskRow.PROJ_UID = projectUid;
		_projectDS.Task.AddTaskRow(taskRow);
		taskRow.AcceptChanges();
		taskRow.SetModified();
		taskRow.TASK_OUTLINE_LEVEL = 1;
		taskRow.TASK_IS_MANUAL = true;
		bool result = SyncListItem(listItem, taskRow);
		TaskToWSSListItemMapping taskToWSSListItemMapping = new TaskToWSSListItemMapping();
		taskToWSSListItemMapping.TASK_UID = taskRow.TASK_UID;
		taskToWSSListItemMapping.WSS_LISTITEM_UID = listItem.UniqueId;
		updateTasks.Add(taskToWSSListItemMapping);
		return result;
	}

	private bool CommitChangesToProjectServer(Guid projectUid, SPWeb web, SPList list, List<TaskToWSSListItemMapping> updateTasks)
	{
		if (!EnsureProjectIsCheckedOut(projectUid))
		{
			return false;
		}
		bool result = true;
		using (ProjectMain projectMain = new ProjectMain(_context))
		{
			ClearContextErrors();
			try
			{
				if (_userSyncUtility != null || _resourcesNeedingPromotion != null)
				{
					CreateNewResources(projectMain, projectUid);
				}
				UpdateProjectTeam(projectMain, projectUid);
				if (CommitEntitiesToProject(projectUid))
				{
					ULS.SendTraceTag(926663u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating table for newly created list items for project {0}", projectUid);
					if (updateTasks.Count > 0)
					{
						_context.Dal.Working.Project.UpdateWSSListItemForTasks(projectUid, updateTasks);
					}
				}
				PublishProject(projectUid, web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6559374u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Exception caught while applying changes. {0}", ex);
				result = false;
			}
		}
		return result;
	}

	private void PublishProject(Guid projectUid, SPWeb web)
	{
		_projBO.QueuePublish(PSUtility.NewSequentialUid(), projectUid, fullPublish: false, new ProjectSiteConfiguration(web.Url, WSS.PWSVisibilityFeatureUid), Guid.Empty, bypassOwnerValidation: true);
		if (GetErrorMessage(_context, out var errorString))
		{
			ULSTraceLevel level = (_ignoreErrorsNotFatalToSynchronizer ? ULSTraceLevel.Verbose : ULSTraceLevel.Medium);
			ULS.SendTraceTag(926660u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, level, "Publish operation failed. Errors: {0}", errorString);
			ClearContextErrors();
		}
	}

	private bool CommitEntitiesToProject(Guid projectUid)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ULS.SendTraceTag(926656u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating project {0}", projectUid);
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Persisting changes to project {0}", new object[1] { projectUid }));
		bool result;
		try
		{
			result = ProjectEngineUpdate.UpdateProjectWithPCS(_context, _projectDS, projectUid, _session.SessionUid, inVisibilitySyncMode: true, skipEventHandlers: true, skipPostSSPUpdate: false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (GetErrorMessage(_context, out var errorString))
		{
			ULS.SendTraceTag(926657u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Updating project failed. Errors: {0}", errorString);
			ClearContextErrors();
		}
		return result;
	}

	private bool EnsureProjectIsCheckedOut(Guid projectUid)
	{
		if (_session == null)
		{
			return ProjectCheckOutSession.TryCheckOutAProject(_context, "Automatic visibility mode sync", projectUid, _ignoreErrorsNotFatalToSynchronizer, out _session);
		}
		return true;
	}

	internal static bool GetErrorMessage(IPlatformContext context, out string errorString)
	{
		if (context.Error.HasErrors)
		{
			PSErrorInfo[] allErrors = context.Error.GetAllErrors();
			errorString = string.Join(", ", allErrors.Select((PSErrorInfo error) => GetErrorDetailsString(error)));
		}
		else
		{
			errorString = null;
		}
		return errorString != null;
	}

	private static string GetErrorDetailsString(PSErrorInfo errInfo)
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { errInfo.ErrName }));
		if (errInfo.ErrorAttributes != null && errInfo.ErrorAttributes.Length > 0)
		{
			string[] array = errInfo.ErrorAttributeNames();
			for (int i = 0; i < errInfo.ErrorAttributes.Length; i++)
			{
				if (!string.IsNullOrWhiteSpace(errInfo.ErrorAttributes[i]))
				{
					stringBuilder.Append(" / ");
					if (array != null && i < array.Length)
					{
						stringBuilder.AppendFormat("{0} = ", array[i]);
					}
					stringBuilder.Append(errInfo.ErrorAttributes[i]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private bool SyncListItem(SPListItem listItem, ProjectDataSet.TaskRow taskRow)
	{
		if (listItem == null)
		{
			return false;
		}
		taskRow.TASK_NAME = (string)((SPItem)listItem)["Title"];
		DateTime? dateTime = (DateTime?)((SPItem)listItem)["StartDate"];
		DateTime? dateTime2 = (DateTime?)((SPItem)listItem)["DueDate"];
		if (dateTime.HasValue)
		{
			if (dateTime2.HasValue && dateTime.Value > dateTime2.Value)
			{
				((SPItem)listItem)["StartDate"] = dateTime2.Value;
				((SPItem)listItem)["DueDate"] = dateTime.Value;
				dateTime = (DateTime?)((SPItem)listItem)["StartDate"];
				dateTime2 = (DateTime?)((SPItem)listItem)["DueDate"];
				((SPItem)listItem).Update();
			}
			if (dateTime.Value.TimeOfDay == TimeSpan.Zero)
			{
				taskRow.TASK_START_DATE = dateTime.Value.Add(_projectDS.Project[0].PROJ_OPT_DEF_START_TIME.TimeOfDay);
			}
			else
			{
				taskRow.TASK_START_DATE = dateTime.Value;
			}
			taskRow.SetTASK_START_TXTNull();
		}
		else
		{
			taskRow.TASK_START_TXT = "";
		}
		if (dateTime2.HasValue)
		{
			if (dateTime2.Value.TimeOfDay == new TimeSpan(0, 0, 0))
			{
				taskRow.TASK_FINISH_DATE = dateTime2.Value.Add(_projectDS.Project[0].PROJ_OPT_DEF_FINISH_TIME.TimeOfDay);
			}
			else
			{
				taskRow.TASK_FINISH_DATE = dateTime2.Value;
			}
			taskRow.SetTASK_FINISH_TXTNull();
		}
		else
		{
			taskRow.TASK_FINISH_TXT = "";
		}
		taskRow.TASK_IS_MILESTONE = !dateTime.HasValue || !dateTime2.HasValue;
		if (((SPItem)listItem)["PercentComplete"] != null)
		{
			taskRow.TASK_PCT_COMP = (int)((double)((SPItem)listItem)["PercentComplete"] * 100.0);
		}
		else
		{
			taskRow.TASK_PCT_COMP = 0;
		}
		SyncResources(taskRow, listItem);
		SyncPredecessor(taskRow, listItem);
		taskRow.TASK_IS_MANUAL = true;
		return true;
	}

	private bool SyncResources(ProjectDataSet.TaskRow taskRow, SPListItem listItem)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		ProjectDataSet ds = (ProjectDataSet)taskRow.Table.DataSet;
		SPFieldUserValueCollection val;
		if (!((SPItem)listItem).Fields.ContainsField("AssignedTo"))
		{
			val = new SPFieldUserValueCollection();
		}
		else
		{
			object obj = ((SPItem)listItem)["AssignedTo"];
			val = (SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null);
			if (val == null)
			{
				val = ((!(((SPItem)listItem)["AssignedTo"] is string text)) ? new SPFieldUserValueCollection() : new SPFieldUserValueCollection(listItem.Web, text));
			}
			foreach (SPFieldUserValue item in (List<SPFieldUserValue>)(object)val)
			{
				if (item == null)
				{
					continue;
				}
				Guid guid = EnsureUserIsResource(listItem, item);
				if (!(guid == Guid.Empty))
				{
					if (_teamDS.ProjectTeam.FindByRES_UIDPROJ_UID(guid, taskRow.PROJ_UID) == null)
					{
						ProjectTeamDataSet.ProjectTeamRow projectTeamRow = _teamDS.ProjectTeam.NewProjectTeamRow();
						projectTeamRow.PROJ_UID = taskRow.PROJ_UID;
						projectTeamRow.RES_UID = guid;
						projectTeamRow.NEW_RES_UID = guid;
						_teamDS.ProjectTeam.AddProjectTeamRow(projectTeamRow);
					}
					CreateAssignment(taskRow, ds, guid);
				}
			}
		}
		DeleteRemainingAssigments(listItem, taskRow.TASK_UID, ds, val);
		return true;
	}

	private Guid EnsureUserIsResource(SPListItem listItem, SPFieldUserValue user)
	{
		EnsureResourcesForSearch();
		bool isGroup;
		SPListItem userItem;
		string resourceUniqueIdentifier = GetResourceUniqueIdentifier(listItem, user, out isGroup, out userItem);
		if (resourceUniqueIdentifier == null)
		{
			return Guid.Empty;
		}
		Guid resUid;
		if (!_resourceInfoDict.TryGetValue(resourceUniqueIdentifier, out var value))
		{
			if (_userSyncUtility == null)
			{
				_userSyncUtility = new UserSyncUtility(_context);
				_userSyncUtility.BeginUpdateSession();
			}
			ADSyncStatus status = ADSyncStatus.Succeeded;
			IExternalUser externalUser = null;
			if (isGroup)
			{
				string emailAddress = string.Empty;
				string displayName;
				if (user.User != null)
				{
					displayName = ((SPPrincipal)user.User).Name;
					emailAddress = user.User.Email;
				}
				else
				{
					displayName = userItem.Title;
				}
				externalUser = new CustomVisibilityUser(displayName, emailAddress, resourceUniqueIdentifier);
				if (_updatedIdentifiers == null)
				{
					_updatedIdentifiers = new List<ResourceIdentifierUpdate>();
				}
			}
			else
			{
				externalUser = new SPUserWrapper(user.User);
			}
			_userSyncUtility.CreateResource(out var user2, ref status, Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource, externalUser, markAsActive: true, allowEmptyAccountField: true);
			if (user2 != null)
			{
				resUid = user2.RES_UID;
				if (isGroup)
				{
					if (_resourcesToBeCreated == null)
					{
						_resourcesToBeCreated = new ResourceDataSet();
					}
					ResourceDataSet.ResourcesRow row = _userSyncUtility.ResourceDataRows.Where((ResourceDataSet.ResourcesRow resourcesRow) => resourcesRow.RES_UID == resUid).First();
					_resourcesToBeCreated.Resources.ImportRow(row);
					user2.AcceptChanges();
					_updatedIdentifiers.Add(new ResourceIdentifierUpdate
					{
						RES_UID = resUid,
						RES_IDENTIFIER = resourceUniqueIdentifier
					});
				}
				_resourceInfoDict[resourceUniqueIdentifier] = new ResourceInfo(resUid, Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource);
			}
			else
			{
				resUid = Guid.Empty;
			}
		}
		else
		{
			resUid = value.ResUid;
			if (value.ResType != Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource && user != null && user.User != null && !user.User.IsDomainGroup)
			{
				if (_resourcesNeedingPromotion == null)
				{
					_resourcesNeedingPromotion = new List<string>();
				}
				_resourcesNeedingPromotion.Add(((SPPrincipal)user.User).LoginName);
			}
		}
		return resUid;
	}

	private static string GetResourceUniqueIdentifier(SPListItem listItem, SPFieldUserValue user, out bool isGroup, out SPListItem userItem)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		isGroup = false;
		userItem = null;
		if (user.User == null)
		{
			try
			{
				userItem = listItem.Web.SiteUserInfoList.GetItemById(((SPFieldLookupValue)user).LookupId);
				SPContentTypeId sharePointGroup = SPBuiltInContentTypeId.SharePointGroup;
				if (((SPContentTypeId)(ref sharePointGroup)).IsParentOf(userItem.ContentTypeId))
				{
					isGroup = true;
					result = string.Format(CultureInfo.InvariantCulture, "G_{0}_{1}", new object[2]
					{
						listItem.Web.Site.ID,
						((SPItem)userItem).ID
					});
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(2406033u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Group with ID {0} would not be found", ((SPFieldLookupValue)user).LookupId);
			}
		}
		else
		{
			if (user.User.IsDomainGroup)
			{
				isGroup = true;
			}
			result = ClaimsHelper.ConvertAccountFormat(((SPPrincipal)user.User).LoginName);
		}
		return result;
	}

	private Guid GetMatchingResUidForUser(SPListItem listItem, SPFieldUserValue user)
	{
		string text = null;
		text = GetResourceUniqueIdentifier(listItem, user, out var _, out var _);
		if (!string.IsNullOrEmpty(text) && _resourceInfoDict.TryGetValue(text, out var value))
		{
			return value.ResUid;
		}
		return Guid.Empty;
	}

	private void DeleteRemainingAssigments(SPListItem listItem, Guid taskUid, ProjectDataSet ds, SPFieldUserValueCollection userColl)
	{
		foreach (ProjectDataSet.AssignmentRow row in ds.Assignment)
		{
			if (row.RowState == DataRowState.Unchanged && !(row.TASK_UID != taskUid))
			{
				EnsureResourcesForSearch();
				if (!((IEnumerable<SPFieldUserValue>)userColl).Any((SPFieldUserValue item) => GetMatchingResUidForUser(listItem, item) == row.RES_UID))
				{
					row.Delete();
				}
			}
		}
	}

	private void EnsureResourcesForSearch()
	{
		if (_resourceInfoDict != null)
		{
			return;
		}
		_resourceInfoDict = new Dictionary<string, ResourceInfo>();
		DataSet resUniqueIdentifiersForSync = _context.Dal.Operational.Resource.GetResUniqueIdentifiersForSync();
		foreach (DataRow row in resUniqueIdentifiersForSync.Tables[0].Rows)
		{
			_resourceInfoDict[row.Field<string>("RES_IDENTIFIER")] = new ResourceInfo(row.Field<Guid>("RES_UID"), (Microsoft.Office.Project.Server.Library.Resource.Type)row.GetValue<int>("RES_TYPE"));
		}
	}

	private void CreateAssignment(ProjectDataSet.TaskRow taskRow, ProjectDataSet ds, Guid resUid)
	{
		if (!ds.Assignment.AsEnumerable().Any((DataRow row) => row.RowState != DataRowState.Deleted && row.Field<Guid>("RES_UID") == resUid && row.Field<Guid>("TASK_UID") == taskRow.TASK_UID))
		{
			ProjectDataSet.AssignmentRow assignmentRow = _projectDS.Assignment.NewAssignmentRow();
			assignmentRow.RES_UID = resUid;
			assignmentRow.TASK_UID = taskRow.TASK_UID;
			assignmentRow.PROJ_UID = taskRow.PROJ_UID;
			assignmentRow.ASSN_UID = PSUtility.NewSequentialUid();
			ULS.SendTraceTag(1086482u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Creating assignment for Task {0}, Resource {1}", assignmentRow.TASK_UID, assignmentRow.RES_UID);
			_projectDS.Assignment.AddAssignmentRow(assignmentRow);
		}
	}

	private ProjectDataSet.TaskRow GetTaskRowByListItemUid(Guid projectUid, Guid listItemUid)
	{
		int num = _taskDS.Tables[0].DefaultView.Find(listItemUid);
		if (num != -1)
		{
			Guid tASK_UID = _taskDS.Tables[0].DefaultView[num].Row.Field<Guid>("TASK_UID");
			return _projectDS.Task.FindByTASK_UIDPROJ_UID(tASK_UID, projectUid);
		}
		TaskToWSSListItemMapping taskToWSSListItemMapping = _updateTasks.Where((TaskToWSSListItemMapping item) => item.WSS_LISTITEM_UID == listItemUid).FirstOrDefault();
		if (taskToWSSListItemMapping != null)
		{
			return _projectDS.Task.FindByTASK_UIDPROJ_UID(taskToWSSListItemMapping.TASK_UID, projectUid);
		}
		return null;
	}

	private bool SyncPredecessor(ProjectDataSet.TaskRow taskRow, SPListItem listItem)
	{
		bool isModified = false;
		object obj = ((SPItem)listItem)["Predecessors"];
		SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
		ProjectDataSet ds = (ProjectDataSet)taskRow.Table.DataSet;
		List<ProjectDataSet.TaskRow> predecessorTaskRows = new List<ProjectDataSet.TaskRow>();
		if (val == null)
		{
			return false;
		}
		foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val)
		{
			SPListItem itemById = listItem.ParentList.GetItemById(item.LookupId);
			ProjectDataSet.TaskRow taskRowByListItemUid = GetTaskRowByListItemUid(taskRow.PROJ_UID, itemById.UniqueId);
			if (taskRowByListItemUid != null)
			{
				predecessorTaskRows.Add(taskRowByListItemUid);
			}
		}
		DataRowView[] enumerable = _projectDS.Dependency.DefaultView.FindRows(new object[2] { taskRow.PROJ_UID, taskRow.TASK_UID });
		enumerable.Apply(delegate(DataRowView dep)
		{
			if (!predecessorTaskRows.Any((ProjectDataSet.TaskRow row) => row.RowState != DataRowState.Deleted && row.TASK_UID == dep.Row.Field<Guid>("LINK_PRED_UID")))
			{
				dep.Row.Delete();
				isModified = true;
			}
		});
		predecessorTaskRows.Apply(delegate(ProjectDataSet.TaskRow item)
		{
			if (!ds.Dependency.AsEnumerable().Any((DataRow row) => row.RowState != DataRowState.Deleted && row.Field<Guid>("PROJ_UID") == taskRow.PROJ_UID && item.TASK_UID == row.Field<Guid>("LINK_PRED_UID") && taskRow.TASK_UID == row.Field<Guid>("LINK_SUCC_UID")))
			{
				ProjectDataSet.DependencyRow dependencyRow = _projectDS.Dependency.NewDependencyRow();
				dependencyRow.PROJ_UID = taskRow.PROJ_UID;
				dependencyRow.LINK_UID = PSUtility.NewSequentialUid();
				dependencyRow.LINK_SUCC_UID = taskRow.TASK_UID;
				dependencyRow.LINK_PRED_UID = item.TASK_UID;
				dependencyRow.LINK_TYPE = 1;
				_projectDS.Dependency.AddDependencyRow(dependencyRow);
				isModified = true;
			}
		});
		return isModified;
	}

	private SPWeb GetWebAndTaskList(Guid webID, Guid listID, out SPList taskList)
	{
		SPWeb val;
		try
		{
			val = _context.Site.OpenWeb(webID);
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(1414306u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "Couldn't access the web with ID {0} in GetWebAndTaskList(webID: {0}, listID: {1})", webID, listID);
			throw new ArgumentOutOfRangeException("webID", webID, "Couldn't find the web with the given ID");
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendExceptionTag(1454866u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex2, "Couldn't access the web with ID {0} in GetWebAndTaskList(webID: {0}, listID: {1})", webID, listID);
			throw new ArgumentOutOfRangeException("webID", webID, "Couldn't find the web with the given ID");
		}
		if (listID != Guid.Empty)
		{
			SPList val2;
			try
			{
				val2 = val.Lists[listID];
			}
			catch (ArgumentException ex3)
			{
				ULS.SendExceptionTag(1414307u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex3, "Couldn't access the list with ID {1} in GetTaskList(webID: {0}, listID: {1})", webID, listID);
				val.Dispose();
				throw new ArgumentOutOfRangeException("listID", listID, "Couldn't find the list with the given ID");
			}
			if (val2.TemplateFeatureId != WSS.HierarchyTasksListFeatureUid)
			{
				val.Dispose();
				throw new ArgumentOutOfRangeException("listID", listID, "The given list is not a hierarchical task list");
			}
			taskList = val2;
		}
		else
		{
			taskList = AdminProjectSiteAllocator.GetTaskList(val);
		}
		return val;
	}

	private void ClearContextErrors()
	{
		if (_ignoreErrorsNotFatalToSynchronizer && _context.Error.HasErrors)
		{
			_context.Error.ClearAllErrors();
		}
	}
}
