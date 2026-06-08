using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ObjectLinkProvider : BusinessObject
{
	private const int linkTypeMinimum = 0;

	private const int linkTypeMaximum = 9;

	private const string olpMatchColumnName = "OlpMatchFound";

	private static Hashtable deliverableListHashTable = new Hashtable();

	private static string MapWebObjectTypeToCommaListForSql(WebObjectType type)
	{
		if (type == (WebObjectType.Project | WebObjectType.Task | WebObjectType.Document | WebObjectType.Issue | WebObjectType.Risk | WebObjectType.Commitment | WebObjectType.GenericSharePointListItem) || type == WebObjectType.AllObjectTypes || type == (WebObjectType)0)
		{
			return string.Empty;
		}
		string text = "";
		if ((type & WebObjectType.Project) == WebObjectType.Project)
		{
			text = "1,";
		}
		if ((type & WebObjectType.Task) == WebObjectType.Task)
		{
			text += "2,";
		}
		if ((type & WebObjectType.Document) == WebObjectType.Document)
		{
			text += "3,";
		}
		if ((type & WebObjectType.Issue) == WebObjectType.Issue)
		{
			text += "4,";
		}
		if ((type & WebObjectType.Risk) == WebObjectType.Risk)
		{
			text += "5,";
		}
		if ((type & WebObjectType.Commitment) == WebObjectType.Commitment)
		{
			text += "6,";
		}
		if ((type & WebObjectType.GenericSharePointListItem) == WebObjectType.GenericSharePointListItem)
		{
			text += "7,";
		}
		return text.TrimEnd(',');
	}

	public string GetCommitmentProjects(Guid projectGuid, bool includeAllVisibleProjects)
	{
		try
		{
			new Security(_context);
			DataSet commitmentProjects = _context.Dal.Operational.ObjectLinkProvider.GetCommitmentProjects(projectGuid, includeAllVisibleProjects);
			ISet<Guid> projUids = (from row in commitmentProjects.Tables[0].Rows.OfType<DataRow>()
				select (Guid)row["PROJ_UID"]).ToSet();
			IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(projUids);
			ISet<Guid> set = (from perm in projectPermissions
				where perm.Value.Contains(PSSecurityCategoryPermission.CreateObjectLinks)
				select perm.Key).ToSet();
			Admin admin = new Admin(_context);
			ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(set);
			Dictionary<Guid, ProjectWSSInfoDataSet.ProjWssInfoRow> dictionary = projectWSSInfoDataSet.ProjWssInfo.Rows.OfType<ProjectWSSInfoDataSet.ProjWssInfoRow>().ToDictionary((ProjectWSSInfoDataSet.ProjWssInfoRow row) => row.PROJECT_UID);
			foreach (DataRow row in commitmentProjects.Tables[0].Rows)
			{
				Guid guid = (Guid)row["PROJ_UID"];
				if (!set.Contains(guid))
				{
					_context.Error.SendTraceTag(926317161u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Removed project: '" + PIIUtility.FormatForPIIScrub((string)row["PROJ_NAME"]) + "' from list of returned projects because thelogged in user has no access.");
					row.Delete();
					continue;
				}
				if (!dictionary.ContainsKey(guid))
				{
					row.Delete();
					continue;
				}
				ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = dictionary[guid];
				if (GetCommitmentListGuid(Uri.EscapeUriString(projWssInfoRow.PROJECT_WORKSPACE_URL)) == Guid.Empty)
				{
					row.Delete();
				}
			}
			commitmentProjects.AcceptChanges();
			return commitmentProjects.GetXml();
		}
		catch (ObjectLinkProviderException)
		{
			return string.Empty;
		}
	}

	public DataSet ReadDeliverable(Guid projectUid, Guid deliverableUid)
	{
		try
		{
			if (!CheckOlpReadPermissionForProject(projectUid))
			{
				return null;
			}
			DataSet dataSet = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjectsDenormalized(projectUid, deliverableUid, "1,2");
			DataTable dataTable = dataSet.Tables[0];
			dataTable.Columns.Add("WorkspaceUri", typeof(string));
			dataTable.Columns.Add("WorkspaceName", typeof(string));
			dataTable.Columns.Add("WorkspaceVServerUri", typeof(string));
			dataTable.Columns.Add("WorkspaceDeliverableListUid", typeof(Guid));
			dataTable.Columns.Add("ObjectTimeStamp", typeof(long));
			if (dataTable.Rows.Count == 1)
			{
				DataRow dataRow = dataTable.Rows[0];
				Guid projectUID = (Guid)dataRow["OwningProjectUid"];
				Admin admin = new Admin(_context);
				ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(projectUID);
				if (projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
				{
					ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = (ProjectWSSInfoDataSet.ProjWssInfoRow)projectWSSInfoDataSet.ProjWssInfo.Rows[0];
					dataRow["WorkspaceUri"] = Uri.EscapeUriString(projWssInfoRow.PROJECT_WORKSPACE_URL);
					dataRow["WorkspaceName"] = projWssInfoRow.PROJECT_WORKSPACE_NAME;
					dataRow["WorkspaceVServerUri"] = projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL;
					dataRow["WorkspaceDeliverableListUid"] = GetCommitmentListGuid(Uri.EscapeUriString(projWssInfoRow.PROJECT_WORKSPACE_URL)).ToString(string.Empty, CultureInfo.InvariantCulture);
					dataRow["ObjectTimeStamp"] = 0;
				}
				else
				{
					dataRow["WorkspaceUri"] = string.Empty;
					dataRow["WorkspaceName"] = string.Empty;
					dataRow["WorkspaceVServerUri"] = string.Empty;
					dataRow["WorkspaceDeliverableListUid"] = Guid.Empty.ToString(string.Empty, CultureInfo.InvariantCulture);
					dataRow["ObjectTimeStamp"] = 0;
				}
			}
			dataSet.AcceptChanges();
			return dataSet;
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public DataSet ReadProjectDeliverableSettings(Guid projectUid)
	{
		try
		{
			if (!CheckOlpReadPermissionForProject(projectUid))
			{
				return null;
			}
			DataSet dataSet = new DataSet("DeliverableInformation");
			DataTable dataTable = dataSet.Tables.Add("Information");
			dataTable.Columns.Add("WorkspaceUri", typeof(string));
			dataTable.Columns.Add("WorkspaceName", typeof(string));
			dataTable.Columns.Add("WorkspaceVServerUri", typeof(string));
			dataTable.Columns.Add("WorkspaceDeliverableListUid", typeof(Guid));
			DataRow dataRow = dataTable.NewRow();
			Admin admin = new Admin(_context);
			ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(projectUid);
			if (projectWSSInfoDataSet.ProjWssInfo.Rows.Count == 0)
			{
				_context.Error.ClearAllErrors();
				dataRow["WorkspaceUri"] = string.Empty;
				dataRow["WorkspaceName"] = string.Empty;
				dataRow["WorkspaceVServerUri"] = string.Empty;
				dataRow["WorkspaceDeliverableListUid"] = Guid.Empty;
			}
			else
			{
				ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = (ProjectWSSInfoDataSet.ProjWssInfoRow)projectWSSInfoDataSet.ProjWssInfo.Rows[0];
				dataRow["WorkspaceUri"] = Uri.EscapeUriString(projWssInfoRow.PROJECT_WORKSPACE_URL);
				dataRow["WorkspaceName"] = projWssInfoRow.PROJECT_WORKSPACE_NAME;
				dataRow["WorkspaceVServerUri"] = projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL;
				dataRow["WorkspaceDeliverableListUid"] = GetCommitmentListGuid(Uri.EscapeUriString(projWssInfoRow.PROJECT_WORKSPACE_URL)).ToString(string.Empty, CultureInfo.InvariantCulture);
			}
			dataTable.Rows.Add(dataRow);
			dataSet.AcceptChanges();
			return dataSet;
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public DataSet ReadAllDeliverables(Guid projectUid, long afterTimeStamp)
	{
		try
		{
			Security security = new Security(_context);
			if (!security.CheckUserObjectPermission(projectUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.ViewProjectWorkspace))
			{
				_context.Error.AddGeneralErrorTag(895903340u, ULSCat.msoulscat_PS_ProjectOperations, "Cannot read deliverable information for this project.", PSErrorID.GeneralSecurityAccessDenied);
				return null;
			}
			if (afterTimeStamp != 0)
			{
				_context.Error.AddGeneralErrorTag(4018714u, ULSCat.msoulscat_PS_ProjectOperations, "AfterTimeStamp parameter must be zero.", PSErrorID.GeneralRequestInvalidParameter);
				return null;
			}
			DataSet dataSet = _context.Dal.Operational.ObjectLinkProvider.ReadProjectLinkedWebObjectsDenormalized(projectUid, "6");
			DataTable dataTable = dataSet.Tables[0];
			dataTable.Columns.Add("WorkspaceUri", typeof(string));
			dataTable.Columns.Add("WorkspaceName", typeof(string));
			dataTable.Columns.Add("WorkspaceVServerUri", typeof(string));
			dataTable.Columns.Add("WorkspaceDeliverableListUid", typeof(Guid));
			dataTable.Columns.Add("ObjectTimeStamp", typeof(long));
			Guid empty = Guid.Empty;
			string stringToEscape = "";
			string value = "";
			string value2 = "";
			string value3 = "";
			Admin admin = new Admin(_context);
			DataRow[] array = dataTable.Select("", "OwningProjectUid");
			foreach (DataRow dataRow in array)
			{
				Guid guid = (Guid)dataRow["OwningProjectUid"];
				if (guid != empty)
				{
					ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(guid);
					if (projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
					{
						ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = (ProjectWSSInfoDataSet.ProjWssInfoRow)projectWSSInfoDataSet.ProjWssInfo.Rows[0];
						stringToEscape = projWssInfoRow.PROJECT_WORKSPACE_URL;
						value = projWssInfoRow.PROJECT_WORKSPACE_NAME;
						value2 = projWssInfoRow.PROJECT_WORKSPACE_VSERVER_URL;
						value3 = GetCommitmentListGuid(Uri.EscapeUriString(stringToEscape)).ToString(string.Empty, CultureInfo.InvariantCulture);
					}
					else
					{
						stringToEscape = string.Empty;
						value = string.Empty;
						value2 = string.Empty;
						value3 = Guid.Empty.ToString(string.Empty, CultureInfo.InvariantCulture);
					}
				}
				dataRow["WorkspaceUri"] = Uri.EscapeUriString(stringToEscape);
				dataRow["WorkspaceName"] = value;
				dataRow["WorkspaceVServerUri"] = value2;
				dataRow["WorkspaceDeliverableListUid"] = value3;
				dataRow["ObjectTimeStamp"] = 0;
			}
			dataSet.AcceptChanges();
			return dataSet;
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	private bool CheckOlpReadPermissionForProject(Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			throw new ObjectLinkProviderException(_context, "CheckOlpWritePermissionForProject cannot take Guid.Empty for the project Uid", PSErrorID.GeneralInvalidValue);
		}
		Security security = new Security(_context);
		bool flag = security.CheckUserObjectPermission(projectUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.ViewProjectWorkspace);
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(930112121u, ULSCat.msoulscat_PS_ProjectOperations, projectUid.ToString(string.Empty, CultureInfo.InvariantCulture), PSErrorID.GeneralSecurityAccessDenied);
		}
		return flag;
	}

	private bool CheckOlpWritePermissionForProject(Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			throw new ObjectLinkProviderException(_context, "CheckOlpWritePermissionForProject cannot take Guid.Empty for the project Uid", PSErrorID.GeneralInvalidValue);
		}
		Security security = new Security(_context);
		bool flag = security.CheckUserObjectPermission(projectUid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.CreateObjectLinks);
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(930112122u, ULSCat.msoulscat_PS_ProjectOperations, null, PSErrorID.GeneralSecurityAccessDenied);
		}
		return flag;
	}

	private ObjectLinkProviderDataSet CheckReadPermissionsForWebObjects(ObjectLinkProviderDataSet dataSet)
	{
		Guid guid = Guid.Empty;
		DataRow[] array = dataSet.WebObjects.Select("", "WOBJ_PROJ_UID");
		for (int i = 0; i < array.Length; i++)
		{
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = (ObjectLinkProviderDataSet.WebObjectsRow)array[i];
			if (webObjectsRow.WOBJ_PROJ_UID == Guid.Empty)
			{
				throw new ObjectLinkProviderException(_context, "A null guid was passed as the projectUid into CheckWritePermissionsForWebObjects.", PSErrorID.GeneralInvalidValue);
			}
			if (webObjectsRow.WOBJ_PROJ_UID != guid)
			{
				guid = webObjectsRow.WOBJ_PROJ_UID;
				if (!CheckOlpReadPermissionForProject(webObjectsRow.WOBJ_PROJ_UID))
				{
					return null;
				}
			}
		}
		return dataSet;
	}

	private ObjectLinkProviderDataSet CheckWritePermissionsForWebObjects(ObjectLinkProviderDataSet dataSet)
	{
		Guid guid = Guid.Empty;
		DataRow[] array = dataSet.WebObjects.Select("", "WOBJ_PROJ_UID");
		for (int i = 0; i < array.Length; i++)
		{
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = (ObjectLinkProviderDataSet.WebObjectsRow)array[i];
			if (webObjectsRow.WOBJ_PROJ_UID == Guid.Empty)
			{
				throw new ObjectLinkProviderException(_context, "A null guid was passed as the projectUid into CheckWritePermissionsForWebObjects.", PSErrorID.GeneralInvalidValue);
			}
			if (webObjectsRow.WOBJ_PROJ_UID != guid)
			{
				guid = webObjectsRow.WOBJ_PROJ_UID;
				if (!CheckOlpWritePermissionForProject(webObjectsRow.WOBJ_PROJ_UID))
				{
					return null;
				}
			}
		}
		return dataSet;
	}

	public ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid objectUid, int filterWebObjectTypes)
	{
		try
		{
			ObjectLinkProviderDataSet dataSet = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjects(objectUid, MapWebObjectTypeToCommaListForSql((WebObjectType)filterWebObjectTypes));
			return CheckReadPermissionsForWebObjects(dataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projectUid, int filterWebObjectTypes, bool includeTaskLinkedObjects)
	{
		try
		{
			if (includeTaskLinkedObjects)
			{
				ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadProjectLinkedWebObjects(projectUid, MapWebObjectTypeToCommaListForSql((WebObjectType)filterWebObjectTypes));
				if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
				{
					_context.Error.SendTraceTag(926317163u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No linked web objects were found for projectUid: {0}", projectUid);
					return new ObjectLinkProviderDataSet();
				}
				return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadProjectWebObject(projectUid);
			if (objectLinkProviderDataSet2.WebObjects.Count == 0)
			{
				_context.Error.SendTraceTag(926317164u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No linked web objects were found for projectUid: {0}", projectUid);
				return new ObjectLinkProviderDataSet();
			}
			Guid wOBJ_UID = ((ObjectLinkProviderDataSet.WebObjectsRow)objectLinkProviderDataSet2.WebObjects.Rows[0]).WOBJ_UID;
			return ReadLinkedWebObjects(wOBJ_UID, filterWebObjectTypes);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadTaskLinkedWebObjects(Guid taskUid, int filterWebObjectTypes)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadTaskWebObject(taskUid);
			if (objectLinkProviderDataSet.WebObjects.Count == 0)
			{
				_context.Error.SendTraceTag(926317165u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "ReadTaskLinkedWebObjects was called with a taskUid that returned no rows:\nTaskUid: {0}", taskUid);
				return new ObjectLinkProviderDataSet();
			}
			Guid wOBJ_UID = ((ObjectLinkProviderDataSet.WebObjectsRow)objectLinkProviderDataSet.WebObjects.Rows[0]).WOBJ_UID;
			return ReadLinkedWebObjects(wOBJ_UID, filterWebObjectTypes);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadSharePointItemLinkedWebObjects(int tpId, Guid sharePointListName, int filterWebObjectTypes)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadSharePointWebObject(tpId, sharePointListName);
			if (objectLinkProviderDataSet.WebObjects.Count == 0)
			{
				_context.Error.SendTraceTag(926317166u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "ReadSharePointItemLinkedWebObjects was called with a tpId that returned no rows:\ntpId: " + tpId.ToString(CultureInfo.InvariantCulture));
				return new ObjectLinkProviderDataSet();
			}
			Guid wOBJ_UID = ((ObjectLinkProviderDataSet.WebObjectsRow)objectLinkProviderDataSet.WebObjects.Rows[0]).WOBJ_UID;
			return ReadLinkedWebObjects(wOBJ_UID, filterWebObjectTypes);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadWebObject(Guid webObjectUid)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid);
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(926317167u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "ReadWebObject returned no object for WEB_OBJECT_UID: {0}", webObjectUid);
			}
			return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadProjectWebObject(Guid projectUid, bool includeTaskObjects)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = null;
			objectLinkProviderDataSet = ((!includeTaskObjects) ? _context.Dal.Operational.ObjectLinkProvider.ReadProjectWebObject(projectUid) : _context.Dal.Operational.ObjectLinkProvider.ReadProjectWebObjectWithTasks(projectUid));
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(926317168u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No web objects were found with the specified projectUid.");
				return objectLinkProviderDataSet;
			}
			return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadTaskWebObject(Guid taskUid)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadTaskWebObject(taskUid);
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(926317169u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No web objects were found with the specified taskUid: {0}", taskUid);
				return objectLinkProviderDataSet;
			}
			return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadSharePointWebObject(int tpId, Guid sharePointListName)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadSharePointWebObject(tpId, sharePointListName);
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(926317170u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No web objects were found with the specified tpId: " + tpId.ToString(CultureInfo.InvariantCulture));
				return objectLinkProviderDataSet;
			}
			return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public ObjectLinkProviderDataSet ReadObjectByDescription(string description)
	{
		try
		{
			if (string.IsNullOrEmpty(description))
			{
				return new ObjectLinkProviderDataSet();
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadDescriptionWebObject(description);
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.SendTraceTag(926317177u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No web objects were found with the specified description: " + PIIUtility.FormatForPIIScrub(description));
				return objectLinkProviderDataSet;
			}
			return CheckReadPermissionsForWebObjects(objectLinkProviderDataSet);
		}
		catch (ObjectLinkProviderException)
		{
			return null;
		}
	}

	public int CreateWebObjectLinksByGuid(Guid webObjectUid, Guid[] webObjectUidsToLinkTo, WebObjectLinkType[] linkTypes)
	{
		try
		{
			if (webObjectUidsToLinkTo.Length != linkTypes.Length)
			{
				throw new ObjectLinkProviderException(_context, "The number of elements must be the same in webObjectUidsToLinkTo and linkTypes", PSErrorID.GeneralInvalidValue);
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid);
			if (objectLinkProviderDataSet.WebObjects.Count == 0)
			{
				throw new ObjectLinkProviderException(_context, "Web object could not be found", PSErrorID.GeneralItemDoesNotExist);
			}
			if (!CheckOlpWritePermissionForProject(objectLinkProviderDataSet.WebObjects[0].WOBJ_PROJ_UID))
			{
				return 0;
			}
			for (int i = 0; i < webObjectUidsToLinkTo.Length; i++)
			{
				if (webObjectUidsToLinkTo[i] == webObjectUid)
				{
					throw new ObjectLinkProviderException(_context, "Object cannot be linked to self.", PSErrorID.GeneralInvalidValue);
				}
				objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUidsToLinkTo[i]);
				if (objectLinkProviderDataSet.WebObjects.Count == 0)
				{
					throw new ObjectLinkProviderException(_context, "Web object could not be found", PSErrorID.GeneralItemDoesNotExist);
				}
				if (!CheckOlpWritePermissionForProject(objectLinkProviderDataSet.WebObjects[0].WOBJ_PROJ_UID))
				{
					return 0;
				}
			}
			for (int j = 0; j < webObjectUidsToLinkTo.Length; j++)
			{
				_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(webObjectUid, webObjectUidsToLinkTo[j], (int)linkTypes[j]);
				_context.Error.SendTraceTag(930112304u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Created Web Object Link between {{0}} and {{1}}.", webObjectUid, webObjectUidsToLinkTo[j]);
			}
			return webObjectUidsToLinkTo.Length;
		}
		catch (ObjectLinkProviderException)
		{
			return 0;
		}
	}

	public int CreateWebObjectLinks(ObjectLinkProviderDataSet primaryDataSet, ObjectLinkProviderDataSet linkDataSet, WebObjectLinkType[] linkTypes)
	{
		try
		{
			if (primaryDataSet.WebObjects.Rows.Count != 1)
			{
				_context.Error.AddGeneralErrorTag(880423279u, ULSCat.msoulscat_PS_ProjectOperations, "CreateWebObjectLink", PSErrorID.WSSOLPCreateLinkFailure, null);
				_context.Error.SendTraceTag(926317172u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Failed to link web objects because CreateWebObjectLinks must have only one row in the primaryDataSet.");
				return 0;
			}
			if (linkDataSet.WebObjects.Rows.Count != linkTypes.Length)
			{
				_context.Error.AddGeneralErrorTag(880423280u, ULSCat.msoulscat_PS_ProjectOperations, "CreateWebObjectLink", PSErrorID.WSSOLPCreateLinkFailure, null);
				_context.Error.SendTraceTag(926317173u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Failed to link web objects because CreateWebObjectLinks requires one link type for each row in the linkDataSet.\nEntries in linkDataSet: " + linkDataSet.WebObjects.Rows.Count.ToString(CultureInfo.InvariantCulture) + "\nEntries in linkTypes: " + linkTypes.Length.ToString(CultureInfo.InvariantCulture));
				return 0;
			}
			ReadWebObjectsFromDatabase(primaryDataSet);
			ReadWebObjectsFromDatabase(linkDataSet);
			if (CheckWritePermissionsForWebObjects(primaryDataSet) == null || CheckWritePermissionsForWebObjects(linkDataSet) == null)
			{
				return 0;
			}
			foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject in linkDataSet.WebObjects)
			{
				if (webObject.WOBJ_UID == primaryDataSet.WebObjects[0].WOBJ_UID)
				{
					_context.Error.AddGeneralErrorTag(946105959u, ULSCat.msoulscat_PS_ProjectOperations, "Object cannot be linked to itself: " + webObject.WOBJ_UID.ToString(string.Empty, CultureInfo.InvariantCulture), PSErrorID.WSSOLPCreateLinkFailure);
					return 0;
				}
			}
			DataRow[] array = primaryDataSet.WebObjects.Select("OlpMatchFound<>true");
			for (int i = 0; i < array.Length; i++)
			{
				ObjectLinkProviderDataSet.WebObjectsRow webObjectRow = (ObjectLinkProviderDataSet.WebObjectsRow)array[i];
				CreateWebObjectInDatabase(webObjectRow);
			}
			DataRow[] array2 = linkDataSet.WebObjects.Select("OlpMatchFound<>true");
			for (int j = 0; j < array2.Length; j++)
			{
				ObjectLinkProviderDataSet.WebObjectsRow webObjectRow2 = (ObjectLinkProviderDataSet.WebObjectsRow)array2[j];
				CreateWebObjectInDatabase(webObjectRow2);
			}
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow2 = primaryDataSet.WebObjects[0];
			Guid wOBJ_UID = webObjectsRow2.WOBJ_UID;
			for (int k = 0; k < linkDataSet.WebObjects.Rows.Count; k++)
			{
				try
				{
					ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow3 = linkDataSet.WebObjects[k];
					Guid wOBJ_UID2 = webObjectsRow3.WOBJ_UID;
					_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(wOBJ_UID, wOBJ_UID2, (int)linkTypes[k]);
				}
				catch (Exception ex)
				{
					_context.Error.AddGeneralErrorTag(880423281u, ULSCat.msoulscat_PS_ProjectOperations, "CreateWebObjectLink", PSErrorID.WSSOLPCreateLinkFailure, null);
					_context.Error.SendTraceTag(926317174u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Failed to add link. Exception: {0}", ex);
					throw;
				}
			}
			return linkDataSet.WebObjects.Rows.Count;
		}
		catch (ObjectLinkProviderException)
		{
			return 0;
		}
	}

	public void ReadOrCreateWebObjects(ref ObjectLinkProviderDataSet lookupDataSet)
	{
		try
		{
			lookupDataSet.WebObjects.AcceptChanges();
			ReadWebObjectsFromDatabase(lookupDataSet);
			foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject in lookupDataSet.WebObjects)
			{
				if ((bool)webObject["OlpMatchFound"])
				{
					if (!CheckOlpReadPermissionForProject(webObject.WOBJ_PROJ_UID))
					{
						lookupDataSet.WebObjects.RejectChanges();
						return;
					}
				}
				else if (!CheckOlpWritePermissionForProject(webObject.WOBJ_PROJ_UID))
				{
					lookupDataSet.WebObjects.RejectChanges();
					return;
				}
			}
			DataRow[] array = lookupDataSet.WebObjects.Select("OlpMatchFound=false");
			for (int i = 0; i < array.Length; i++)
			{
				ObjectLinkProviderDataSet.WebObjectsRow webObjectRow = (ObjectLinkProviderDataSet.WebObjectsRow)array[i];
				CreateWebObjectInDatabase(webObjectRow);
			}
		}
		catch (ObjectLinkProviderException)
		{
		}
	}

	private bool SyncWebObjectRowToDatabase(ObjectLinkProviderDataSet.WebObjectsRow webObject)
	{
		webObject.AcceptChanges();
		AddQueryStateColumn(webObject.Table);
		ReadWebObjectFromDatabase(webObject);
		if ((bool)webObject["OlpMatchFound"])
		{
			if (!CheckOlpReadPermissionForProject(webObject.WOBJ_PROJ_UID))
			{
				webObject.RejectChanges();
				return false;
			}
		}
		else
		{
			if (!CheckOlpWritePermissionForProject(webObject.WOBJ_PROJ_UID))
			{
				webObject.RejectChanges();
				return false;
			}
			CreateWebObjectInDatabase(webObject);
		}
		return true;
	}

	public void CreateWebObjectLink(ref ObjectLinkProviderDataSet.WebObjectsRow object1, ref ObjectLinkProviderDataSet.WebObjectsRow object2, WebObjectLinkType linkType)
	{
		if (!SyncWebObjectRowToDatabase(object1) || !SyncWebObjectRowToDatabase(object2))
		{
			object1.RejectChanges();
		}
		else
		{
			_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(object1.WOBJ_UID, object2.WOBJ_UID, (int)linkType);
		}
	}

	public int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid1);
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid2);
			if (objectLinkProviderDataSet.WebObjects.Count == 0)
			{
				throw new ObjectLinkProviderException(_context, "Invalid web object guid", PSErrorID.GeneralItemDoesNotExist);
			}
			if (objectLinkProviderDataSet2.WebObjects.Count == 0)
			{
				throw new ObjectLinkProviderException(_context, "Invalid web object guid", PSErrorID.GeneralItemDoesNotExist);
			}
			if (!CheckOlpWritePermissionForProject(objectLinkProviderDataSet.WebObjects[0].WOBJ_PROJ_UID) || !CheckOlpWritePermissionForProject(objectLinkProviderDataSet2.WebObjects[0].WOBJ_PROJ_UID))
			{
				return 0;
			}
			WebObjectLinkType webObjectLinkType = WebObjectLinkType.NoLink;
			IProjectServerDataReader projectServerDataReader = null;
			try
			{
				projectServerDataReader = _context.Dal.Operational.ObjectLinkProvider.ReadWebObjectLinkType(webObjectUid1, webObjectUid2);
				webObjectLinkType = (projectServerDataReader.Read() ? ((WebObjectLinkType)projectServerDataReader.GetInt32(0)) : WebObjectLinkType.NoLink);
			}
			finally
			{
				if (projectServerDataReader != null && !projectServerDataReader.IsClosed)
				{
					projectServerDataReader.Close();
				}
			}
			if (webObjectLinkType == WebObjectLinkType.NoLink)
			{
				_context.Error.SendTraceTag(930112305u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Attempted to delete link between objects that were not linked.\n{0}\n{1}", webObjectUid1, webObjectUid2);
				return 0;
			}
			_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(webObjectUid1, webObjectUid2);
			return 1;
		}
		catch (ObjectLinkProviderException)
		{
			return 0;
		}
	}

	public void DeleteProjectWebObjects(Guid projectUid)
	{
		try
		{
			if (!CheckOlpWritePermissionForProject(projectUid))
			{
				return;
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadAllProjectWebObjects(projectUid);
			foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject in objectLinkProviderDataSet.WebObjects)
			{
				ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjects(webObject.WOBJ_UID, MapWebObjectTypeToCommaListForSql(WebObjectType.AllObjectTypes));
				foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject2 in objectLinkProviderDataSet2.WebObjects)
				{
					_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(webObject.WOBJ_UID, webObject2.WOBJ_UID);
				}
			}
			_context.Dal.Operational.ObjectLinkProvider.RemoveAllProjectObjects(projectUid);
		}
		catch (ObjectLinkProviderException)
		{
		}
	}

	public void DeleteWebObject(Guid webObjectUid)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid);
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0 || !CheckOlpWritePermissionForProject(objectLinkProviderDataSet.WebObjects[0].WOBJ_PROJ_UID))
			{
				return;
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjects(webObjectUid, MapWebObjectTypeToCommaListForSql(WebObjectType.AllObjectTypes));
			foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject in objectLinkProviderDataSet2.WebObjects)
			{
				_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(webObjectUid, webObject.WOBJ_UID);
			}
			_context.Dal.Operational.ObjectLinkProvider.RemoveObject(webObjectUid);
		}
		catch (ObjectLinkProviderException)
		{
		}
	}

	private static void AddQueryStateColumn(DataTable table)
	{
		if (!table.Columns.Contains("OlpMatchFound"))
		{
			table.Columns.Add("OlpMatchFound", typeof(bool));
		}
	}

	protected void ReadWebObjectsFromDatabase(ObjectLinkProviderDataSet webObjects)
	{
		foreach (ObjectLinkProviderDataSet.WebObjectsRow webObject in webObjects.WebObjects)
		{
			ReadWebObjectFromDatabase(webObject);
		}
	}

	protected bool ReadWebObjectFromDatabase(ObjectLinkProviderDataSet.WebObjectsRow webObjectRow)
	{
		AddQueryStateColumn(webObjectRow.Table);
		ObjectLinkProviderDataSet objectLinkProviderDataSet = null;
		if (webObjectRow.WOBJ_UID != Guid.Empty)
		{
			objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectRow.WOBJ_UID);
		}
		if (objectLinkProviderDataSet == null || objectLinkProviderDataSet.WebObjects.Count == 0)
		{
			switch ((WebObjectDatabaseType)webObjectRow.WOBJ_TYPE)
			{
			case WebObjectDatabaseType.Project:
				if (webObjectRow.WOBJ_PROJ_UID == Guid.Empty)
				{
					throw new ObjectLinkProviderException(_context, "A row was passed to ReadWebObjectFromDatabase with object type project, but no project_uid was supplied", PSErrorID.GeneralInvalidValue);
				}
				objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadProjectWebObject(webObjectRow.WOBJ_PROJ_UID);
				break;
			case WebObjectDatabaseType.Task:
				if (webObjectRow.WOBJ_TASK_UID == Guid.Empty)
				{
					throw new ObjectLinkProviderException(_context, "A row was passed to ReadWebObjectFromDatabase with object type task, but no task_uid was supplied", PSErrorID.GeneralInvalidValue);
				}
				objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadTaskWebObject(webObjectRow.WOBJ_TASK_UID);
				break;
			case WebObjectDatabaseType.Document:
			case WebObjectDatabaseType.Issue:
			case WebObjectDatabaseType.Risk:
			case WebObjectDatabaseType.Commitment:
			case WebObjectDatabaseType.GenericSharePointListItem:
				if (webObjectRow.IsWOBJ_TP_IDNull() || webObjectRow.WOBJ_LIST_NAME == Guid.Empty)
				{
					throw new ObjectLinkProviderException(_context, "A row was passed to ReadWebObjectFromDatabase with object type web object, but either the tp_id, the list name(guid) or both were missing.", PSErrorID.GeneralInvalidValue);
				}
				objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadSharePointWebObject(webObjectRow.WOBJ_TP_ID, webObjectRow.WOBJ_LIST_NAME);
				break;
			default:
				throw new ObjectLinkProviderException(_context, "The supplied web object type does not match a standard web object database type", PSErrorID.GeneralInvalidValue);
			}
		}
		if (objectLinkProviderDataSet.WebObjects.Rows.Count > 0)
		{
			webObjectRow.ItemArray = objectLinkProviderDataSet.WebObjects.Rows[0].ItemArray;
			webObjectRow["OlpMatchFound"] = true;
			return true;
		}
		webObjectRow["OlpMatchFound"] = false;
		return false;
	}

	protected void CreateWebObjectInDatabase(ObjectLinkProviderDataSet.WebObjectsRow webObjectRow)
	{
		NormalizeWebObjectRowForDatabase(webObjectRow);
		int num = _context.Dal.Operational.ObjectLinkProvider.CreateWebObject(webObjectRow.WOBJ_UID, webObjectRow.WOBJ_TYPE, webObjectRow.WOBJ_PROJ_UID, webObjectRow.WOBJ_TASK_UID, webObjectRow.WOBJ_TP_ID, webObjectRow.WOBJ_LIST_NAME, webObjectRow.WOBJ_DESC);
		if (num != 1)
		{
			throw new ObjectLinkProviderException(_context, "New web object row did not insert correctly. i=" + num, PSErrorID.GeneralItemDoesNotExist);
		}
	}

	protected static void NormalizeWebObjectRowForDatabase(ObjectLinkProviderDataSet.WebObjectsRow webObjectRow)
	{
		if (webObjectRow.WOBJ_UID == Guid.Empty)
		{
			webObjectRow.WOBJ_UID = PSUtility.NewSequentialUid();
		}
		if (webObjectRow.IsWOBJ_TASK_UIDNull())
		{
			webObjectRow.WOBJ_TASK_UID = Guid.Empty;
		}
		if (webObjectRow.IsWOBJ_DESCNull())
		{
			webObjectRow.WOBJ_DESC = "";
		}
		if (webObjectRow.IsWOBJ_LIST_NAMENull())
		{
			webObjectRow.WOBJ_LIST_NAME = Guid.Empty;
		}
		if (webObjectRow.IsWOBJ_TP_IDNull())
		{
			webObjectRow.WOBJ_TP_ID = -1;
		}
	}

	public WebObjectLinkType ReadObjectLinkType(Guid object1, Guid object2)
	{
		try
		{
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(object1);
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(object2);
			if (objectLinkProviderDataSet.WebObjects.Count == 0 || objectLinkProviderDataSet2.WebObjects.Count == 0)
			{
				throw new ObjectLinkProviderException(_context, "One or both of the specified web object guids do not point to a valid web object", PSErrorID.GeneralItemDoesNotExist);
			}
			if (!CheckOlpReadPermissionForProject(objectLinkProviderDataSet.WebObjects[0].WOBJ_PROJ_UID) || !CheckOlpReadPermissionForProject(objectLinkProviderDataSet2.WebObjects[0].WOBJ_PROJ_UID))
			{
				return WebObjectLinkType.NoLink;
			}
			IProjectServerDataReader projectServerDataReader = _context.Dal.Operational.ObjectLinkProvider.ReadWebObjectLinkType(object1, object2);
			try
			{
				if (projectServerDataReader.Read())
				{
					return (WebObjectLinkType)projectServerDataReader.GetInt32(0);
				}
				return WebObjectLinkType.NoLink;
			}
			finally
			{
				if (!projectServerDataReader.IsClosed)
				{
					projectServerDataReader.Close();
				}
			}
		}
		catch (ObjectLinkProviderException)
		{
			return WebObjectLinkType.NoLink;
		}
	}

	public static void RemoveCachedDeliverableListUidForProject(string sitePath)
	{
		if (!string.IsNullOrEmpty(sitePath) && Uri.IsWellFormedUriString(sitePath, UriKind.Absolute))
		{
			Uri uri = new Uri(sitePath);
			string text = uri.Host + uri.AbsolutePath;
			text = text.ToLower(CultureInfo.InvariantCulture);
			deliverableListHashTable.Remove(text);
		}
	}

	private static Guid GetCommitmentListGuid(string sitePath)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		if (string.IsNullOrEmpty(sitePath) || !Uri.IsWellFormedUriString(sitePath, UriKind.Absolute))
		{
			return Guid.Empty;
		}
		Uri uri = new Uri(sitePath);
		string keyPath = uri.Host + uri.AbsolutePath;
		keyPath = keyPath.ToLower(CultureInfo.InvariantCulture);
		if (!deliverableListHashTable.ContainsKey(keyPath))
		{
			Guid retVal = Guid.Empty;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Expected O, but got Unknown
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Invalid comparison between Unknown and I4
				SPSite val = new SPSite(sitePath);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2.Exists)
						{
							foreach (SPList item in (SPBaseCollection)val2.Lists)
							{
								SPList val3 = item;
								if ((int)val3.BaseTemplate == 1104)
								{
									deliverableListHashTable[keyPath] = val3.ID;
									retVal = val3.ID;
									break;
								}
							}
							return;
						}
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
			});
			return retVal;
		}
		return (Guid)deliverableListHashTable[keyPath];
	}

	public void UpdateItemLinks(ObjectLinkProviderDataSet dsOlp, PWSLinkDataSet dsPws)
	{
		try
		{
			if (dsOlp.WebObjects.Rows.Count != 1)
			{
				_context.Error.SendTraceTag(1634888305u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "ObjectLinkProvider.UpdateItemLinks: The ObjectLinkProviderDataSet argument must contain exactly one record in the WebObjects table.");
				return;
			}
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = dsOlp.WebObjects[0];
			if (!CheckOlpWritePermissionForProject(webObjectsRow.WOBJ_PROJ_UID))
			{
				return;
			}
			SyncWebObjectRowToDatabase(webObjectsRow);
			PWSLinkDataSet.LinkedItemsDataTable linkedItems = dsPws.LinkedItems;
			PWSLinkDataSet.LinkedItemsDataTable linkedItemsDataTable = (PWSLinkDataSet.LinkedItemsDataTable)linkedItems.GetChanges(DataRowState.Added);
			PWSLinkDataSet.LinkedItemsDataTable linkedItemsDataTable2 = (PWSLinkDataSet.LinkedItemsDataTable)linkedItems.GetChanges(DataRowState.Modified);
			PWSLinkDataSet.LinkedItemsDataTable linkedItemsDataTable3 = (PWSLinkDataSet.LinkedItemsDataTable)linkedItems.GetChanges(DataRowState.Deleted);
			if (linkedItemsDataTable != null)
			{
				foreach (PWSLinkDataSet.LinkedItemsRow item in linkedItemsDataTable)
				{
					ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow2 = dsOlp.WebObjects.NewWebObjectsRow();
					webObjectsRow2.WOBJ_UID = item.WOBJ_UID;
					webObjectsRow2.WOBJ_TYPE = item.WOBJ_TYPE;
					webObjectsRow2.WOBJ_PROJ_UID = webObjectsRow.WOBJ_PROJ_UID;
					if (webObjectsRow2.WOBJ_TYPE == 2)
					{
						webObjectsRow2.WOBJ_TASK_UID = item.UniqueId;
					}
					else
					{
						webObjectsRow2.WOBJ_LIST_NAME = item.ListID;
						webObjectsRow2.WOBJ_TP_ID = item.ID;
					}
					dsOlp.WebObjects.AddWebObjectsRow(webObjectsRow2);
					SyncWebObjectRowToDatabase(webObjectsRow2);
					_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(webObjectsRow.WOBJ_UID, webObjectsRow2.WOBJ_UID, item.LinkType);
				}
			}
			if (linkedItemsDataTable2 != null)
			{
				foreach (PWSLinkDataSet.LinkedItemsRow item2 in linkedItemsDataTable2)
				{
					_context.Dal.Operational.ObjectLinkProvider.SetLinkType(webObjectsRow.WOBJ_UID, item2.WOBJ_UID, item2.LinkType);
				}
			}
			if (linkedItemsDataTable3 == null)
			{
				return;
			}
			foreach (PWSLinkDataSet.LinkedItemsRow item3 in linkedItemsDataTable3)
			{
				item3.RejectChanges();
				_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(webObjectsRow.WOBJ_UID, item3.WOBJ_UID);
			}
		}
		catch (ObjectLinkProviderException)
		{
		}
	}

	public Guid UnlinkCommitmentFromProject(Guid projectUid, Guid commitmentGuid)
	{
		try
		{
			if (!CheckOlpWritePermissionForProject(projectUid))
			{
				_context.Error.AddGeneralErrorTag(38135956u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Do not have permission to unlink deliverable"), PSErrorID.GeneralSecurityAccessDenied);
				return Guid.Empty;
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjects(commitmentGuid, MapWebObjectTypeToCommaListForSql(WebObjectType.Project | WebObjectType.Task));
			if (objectLinkProviderDataSet.WebObjects.Rows.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(38135957u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "The supplied web object is not linked"), PSErrorID.GeneralInvalidValue);
				return Guid.Empty;
			}
			foreach (ObjectLinkProviderDataSet.WebObjectsRow row in objectLinkProviderDataSet.WebObjects.Rows)
			{
				if ((row.WOBJ_TYPE == 1 || row.WOBJ_TYPE == 2) && row.WOBJ_PROJ_UID == projectUid)
				{
					_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(commitmentGuid, row.WOBJ_UID);
					return row.WOBJ_UID;
				}
			}
			return Guid.Empty;
		}
		catch (ObjectLinkProviderException)
		{
			_context.Error.AddGeneralErrorTag(38135958u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Unlink deliverable to project or task failed "), PSErrorID.GeneralUnhandledException);
			return Guid.Empty;
		}
	}

	public Guid LinkWebObjectToProjectOrTask(Guid webObjectUid, Guid projectUid, Guid taskUid)
	{
		try
		{
			if (!CheckOlpWritePermissionForProject(projectUid))
			{
				_context.Error.AddGeneralErrorTag(38135959u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Do not have permission to link object with project or task"), PSErrorID.GeneralSecurityAccessDenied);
				return Guid.Empty;
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = _context.Dal.Operational.ObjectLinkProvider.ReadWebObject(webObjectUid);
			if (objectLinkProviderDataSet == null || objectLinkProviderDataSet.WebObjects.Rows.Count != 1)
			{
				throw new ObjectLinkProviderException(_context, "Invalid web object uid", PSErrorID.GeneralItemDoesNotExist);
			}
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = (ObjectLinkProviderDataSet.WebObjectsRow)objectLinkProviderDataSet.WebObjects.Rows[0];
			if (webObjectsRow.WOBJ_PROJ_UID != projectUid && !CheckOlpWritePermissionForProject(webObjectsRow.WOBJ_PROJ_UID))
			{
				_context.Error.AddGeneralErrorTag(38135960u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Do not have permission to link object with project or task"), PSErrorID.GeneralSecurityAccessDenied);
				return Guid.Empty;
			}
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow2 = objectLinkProviderDataSet.WebObjects.NewWebObjectsRow();
			webObjectsRow2.WOBJ_UID = PSUtility.NewSequentialUid();
			webObjectsRow2.WOBJ_PROJ_UID = projectUid;
			if (taskUid == Guid.Empty)
			{
				webObjectsRow2.WOBJ_TYPE = 1;
			}
			else
			{
				webObjectsRow2.WOBJ_TYPE = 2;
				webObjectsRow2.WOBJ_TASK_UID = taskUid;
			}
			objectLinkProviderDataSet.WebObjects.AddWebObjectsRow(webObjectsRow2);
			SyncWebObjectRowToDatabase(webObjectsRow2);
			WebObjectLinkType wobjLinkType = ((webObjectsRow.WOBJ_PROJ_UID == projectUid) ? WebObjectLinkType.General : WebObjectLinkType.Affected);
			_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(webObjectsRow2.WOBJ_UID, webObjectUid, (int)wobjLinkType);
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = _context.Dal.Operational.ObjectLinkProvider.ReadLinkedWebObjects(webObjectUid, MapWebObjectTypeToCommaListForSql(WebObjectType.Project | WebObjectType.Task));
			foreach (ObjectLinkProviderDataSet.WebObjectsRow row in objectLinkProviderDataSet2.WebObjects.Rows)
			{
				if ((row.WOBJ_TYPE == 1 || row.WOBJ_TYPE == 2) && row.WOBJ_PROJ_UID == projectUid && row.WOBJ_UID != webObjectsRow2.WOBJ_UID)
				{
					_context.Dal.Operational.ObjectLinkProvider.DeleteWebObjectLink(webObjectUid, row.WOBJ_UID);
				}
			}
			return webObjectUid;
		}
		catch (ObjectLinkProviderException)
		{
			_context.Error.AddGeneralErrorTag(38135961u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Link web object to project or task failed "), PSErrorID.GeneralUnhandledException);
			return Guid.Empty;
		}
	}

	public Guid LinkCommitmentToProjectOrTask(Guid commitmentProjectUid, int commitmentTpId, Guid commitmentListName, Guid projectUid, Guid taskUid)
	{
		try
		{
			if (!CheckOlpWritePermissionForProject(commitmentProjectUid) || !CheckOlpWritePermissionForProject(projectUid))
			{
				_context.Error.AddGeneralErrorTag(38135962u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Do not have permission to create deliverable"), PSErrorID.GeneralSecurityAccessDenied);
				return Guid.Empty;
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet = ReadSharePointWebObject(commitmentTpId, commitmentListName);
			Guid guid;
			if (objectLinkProviderDataSet != null && objectLinkProviderDataSet.WebObjects.Rows.Count > 0)
			{
				guid = ((ObjectLinkProviderDataSet.WebObjectsRow)objectLinkProviderDataSet.WebObjects.Rows[0]).WOBJ_UID;
				UnlinkCommitmentFromProject(projectUid, guid);
				if (_context.Error.HasErrors)
				{
					_context.Error.AddGeneralErrorTag(38135963u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Unlink deliverable from project failed "), PSErrorID.GeneralUnhandledException);
					return Guid.Empty;
				}
			}
			else
			{
				guid = PSUtility.NewSequentialUid();
			}
			ObjectLinkProviderDataSet objectLinkProviderDataSet2 = new ObjectLinkProviderDataSet();
			WebObjectLinkType wobjLinkType = ((commitmentProjectUid == projectUid) ? WebObjectLinkType.General : WebObjectLinkType.Affected);
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = objectLinkProviderDataSet2.WebObjects.NewWebObjectsRow();
			if (taskUid != Guid.Empty)
			{
				webObjectsRow.WOBJ_TYPE = 2;
				webObjectsRow.WOBJ_TASK_UID = taskUid;
			}
			else
			{
				webObjectsRow.WOBJ_TYPE = 1;
			}
			webObjectsRow.WOBJ_PROJ_UID = projectUid;
			webObjectsRow.WOBJ_UID = PSUtility.NewSequentialUid();
			objectLinkProviderDataSet2.WebObjects.AddWebObjectsRow(webObjectsRow);
			SyncWebObjectRowToDatabase(webObjectsRow);
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow2 = objectLinkProviderDataSet2.WebObjects.NewWebObjectsRow();
			webObjectsRow2.WOBJ_UID = guid;
			webObjectsRow2.WOBJ_PROJ_UID = commitmentProjectUid;
			webObjectsRow2.WOBJ_TYPE = 6;
			webObjectsRow2.WOBJ_TP_ID = commitmentTpId;
			webObjectsRow2.WOBJ_LIST_NAME = commitmentListName;
			objectLinkProviderDataSet2.WebObjects.AddWebObjectsRow(webObjectsRow2);
			SyncWebObjectRowToDatabase(webObjectsRow2);
			_context.Dal.Operational.ObjectLinkProvider.CreateWebObjectLink(webObjectsRow2.WOBJ_UID, webObjectsRow.WOBJ_UID, (int)wobjLinkType);
			return webObjectsRow2.WOBJ_UID;
		}
		catch (ObjectLinkProviderException)
		{
			_context.Error.AddGeneralErrorTag(38135964u, ULSCat.msoulscat_PS_ProjectOperations, string.Format(CultureInfo.InvariantCulture, "Link deliverable to project or task failed "), PSErrorID.GeneralUnhandledException);
		}
		return Guid.Empty;
	}

	public ObjectLinkProvider(IPlatformContext context)
		: base(context)
	{
	}
}
