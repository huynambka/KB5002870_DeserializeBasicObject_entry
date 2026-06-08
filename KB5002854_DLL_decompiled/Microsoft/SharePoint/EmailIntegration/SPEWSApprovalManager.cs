using System;
using System.Text;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.EmailIntegration;

internal class SPEWSApprovalManager
{
	private enum RequestType
	{
		Create,
		Modify,
		Delete,
		Rename,
		None
	}

	private enum JobStatus
	{
		PendingApproval,
		Success,
		Error
	}

	private const string ALIAS_LIST_FIELD_NAME = "Alias";

	private const string TITLE_LIST_FIELD_NAME = "Title";

	private const string DESC_LIST_FIELD_NAME = "Description";

	private const string CONTACT_LIST_FIELD_NAME = "ContactCN";

	private const string JUST_LIST_FIELD_NAME = "Justification";

	private const string OEMAIL_LIST_FIELD_NAME = "OwnerEmail";

	private const string REQTYPE_LIST_FIELD_NAME = "RequestType";

	private const string JOBSTAT_LIST_FIELD_NAME = "JobStatus";

	private const string JOBID_LIST_FIELD_NAME = "JobID";

	private const string MODSTAT_LIST_FIELD_NAME = "_ModerationStatus";

	private const string NEWALIAS_LIST_FIELD_NAME = "NewAlias";

	private const string MODCOM_LIST_FIELD_NAME = "_ModerationComments";

	private const string FLAGS_LIST_FIELD_NAME = "Flags";

	private const string ERRORCODE_LIST_FIELD_NAME = "ErrorCode";

	private const string EMAILWEBSERVICE_CREATEAPPROVAL_KEY = "EmailWebService_CreateApproval";

	private const string EMAILWEBSERVICE_DELETEAPPROVAL_KEY = "EmailWebService_DeleteApproval";

	private const string EMAILWEBSERVICE_RENAMEAPPROVAL_KEY = "EmailWebService_RenameApproval";

	private const string EMAILWEBSERVICE_MODIFYAPPROVAL_KEY = "EmailWebService_ModifyApproval";

	private SPList mApprovalList;

	internal SPList ApprovalList
	{
		get
		{
			if (mApprovalList == null)
			{
				SPWeb rootWeb = SPControl.GetContextSite(HttpContext.Current).RootWeb;
				mApprovalList = GetApprovalList(rootWeb);
			}
			return mApprovalList;
		}
	}

	internal bool RequireCreateDLApproval
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_CreateApproval"))
			{
				return Convert.ToBoolean(sPWeb.AllProperties["EmailWebService_CreateApproval"]);
			}
			return true;
		}
		set
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_CreateApproval"))
			{
				sPWeb.AllProperties["EmailWebService_CreateApproval"] = Convert.ToInt32(value);
			}
			else
			{
				sPWeb.AllProperties.Add("EmailWebService_CreateApproval", Convert.ToInt32(value));
			}
			sPWeb.Update();
		}
	}

	internal bool RequireDeleteDLApproval
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_DeleteApproval"))
			{
				return Convert.ToBoolean(sPWeb.AllProperties["EmailWebService_DeleteApproval"]);
			}
			return true;
		}
		set
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_DeleteApproval"))
			{
				sPWeb.AllProperties["EmailWebService_DeleteApproval"] = Convert.ToInt32(value);
			}
			else
			{
				sPWeb.AllProperties.Add("EmailWebService_DeleteApproval", Convert.ToInt32(value));
			}
			sPWeb.Update();
		}
	}

	internal bool RequireRenameDLApproval
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_RenameApproval"))
			{
				return Convert.ToBoolean(sPWeb.AllProperties["EmailWebService_RenameApproval"]);
			}
			return false;
		}
		set
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_RenameApproval"))
			{
				sPWeb.AllProperties["EmailWebService_RenameApproval"] = Convert.ToInt32(value);
			}
			else
			{
				sPWeb.AllProperties.Add("EmailWebService_RenameApproval", Convert.ToInt32(value));
			}
			sPWeb.Update();
		}
	}

	internal bool RequireModifyDLApproval
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_ModifyApproval"))
			{
				return Convert.ToBoolean(sPWeb.AllProperties["EmailWebService_ModifyApproval"]);
			}
			return false;
		}
		set
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_ModifyApproval"))
			{
				sPWeb.AllProperties["EmailWebService_ModifyApproval"] = Convert.ToInt32(value);
			}
			else
			{
				sPWeb.AllProperties.Add("EmailWebService_ModifyApproval", Convert.ToInt32(value));
			}
			sPWeb.Update();
		}
	}

	private SPList GetApprovalList(SPWeb web)
	{
		SPListCollection lists = web.Lists;
		if (lists == null)
		{
			return null;
		}
		foreach (SPList item in lists)
		{
			if (item != null)
			{
				int baseTemplate = (int)item.BaseTemplate;
				if (baseTemplate == 1210)
				{
					return item;
				}
			}
		}
		return null;
	}

	private RequestStatus CreateDistributionGroupInAD(SPListItem listItem)
	{
		using SPEWSADManager sPEWSADManager = new SPEWSADManager();
		string alias = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
		string name = ((listItem["Title"] == null) ? string.Empty : listItem["Title"].ToString());
		string description = ((listItem["Description"] == null) ? string.Empty : listItem["Description"].ToString());
		string contactCN = ((listItem["ContactCN"] == null) ? string.Empty : listItem["ContactCN"].ToString());
		DistributionGroupFlags flags = DistributionGroupFlags.None;
		if (listItem["Flags"] != null)
		{
			flags = SPEWSUtil.ConvertIntegerToDistributionGroupFlags((int)listItem["Flags"]);
		}
		RequestStatus requestStatus = sPEWSADManager.CreateDistributionGroup(alias, name, description, contactCN, flags);
		if (requestStatus == RequestStatus.Success)
		{
			listItem["JobStatus"] = JobStatus.Success;
		}
		else
		{
			listItem["ErrorCode"] = (int)requestStatus;
			listItem["JobStatus"] = JobStatus.Error;
		}
		return requestStatus;
	}

	private RequestStatus DeleteDistributionGroupInAD(SPListItem listItem)
	{
		using SPEWSADManager sPEWSADManager = new SPEWSADManager();
		string alias = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
		RequestStatus requestStatus = sPEWSADManager.DeleteDistributionGroup(alias);
		if (requestStatus == RequestStatus.Success)
		{
			listItem["JobStatus"] = JobStatus.Success;
		}
		else
		{
			listItem["ErrorCode"] = (int)requestStatus;
			listItem["JobStatus"] = JobStatus.Error;
		}
		return requestStatus;
	}

	private RequestStatus RenameDistributionGroupInAD(SPListItem listItem)
	{
		using SPEWSADManager sPEWSADManager = new SPEWSADManager();
		string oldAlias = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
		string newAlias = ((listItem["NewAlias"] == null) ? string.Empty : listItem["NewAlias"].ToString());
		RequestStatus requestStatus = sPEWSADManager.RenameDistributionGroup(oldAlias, newAlias);
		if (requestStatus == RequestStatus.Success)
		{
			listItem["JobStatus"] = JobStatus.Success;
		}
		else
		{
			listItem["ErrorCode"] = (int)requestStatus;
			listItem["JobStatus"] = JobStatus.Error;
		}
		return requestStatus;
	}

	private RequestStatus ModifyDistributionGroupInAD(SPListItem listItem)
	{
		using SPEWSADManager sPEWSADManager = new SPEWSADManager();
		string alias = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
		string name = ((listItem["Title"] == null) ? string.Empty : listItem["Title"].ToString());
		string description = ((listItem["Description"] == null) ? string.Empty : listItem["Description"].ToString());
		string contactCN = ((listItem["ContactCN"] == null) ? string.Empty : listItem["ContactCN"].ToString());
		DistributionGroupFlags flags = DistributionGroupFlags.None;
		if (listItem["Flags"] != null)
		{
			flags = SPEWSUtil.ConvertIntegerToDistributionGroupFlags((int)listItem["Flags"]);
		}
		RequestStatus requestStatus = sPEWSADManager.ModifyDistributionGroup(alias, name, description, contactCN, flags);
		if (requestStatus == RequestStatus.Success)
		{
			listItem["JobStatus"] = JobStatus.Success;
		}
		else
		{
			listItem["ErrorCode"] = (int)requestStatus;
			listItem["JobStatus"] = JobStatus.Error;
		}
		return requestStatus;
	}

	private SPListItem FindListItem(string Alias, SPListItemCollection items)
	{
		SPListItem result = null;
		if (items != null && items.Count > 0)
		{
			foreach (SPListItem item in items)
			{
				if (string.Compare(Alias, item["Alias"].ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	private SPListItemCollection GetListItemsByAlias(string alias, bool includePendingItems)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef Name=\"Alias\"></FieldRef><Value Type=\"Text\">");
		stringBuilder.Append(alias);
		stringBuilder.AppendLine("</Value></Eq></Where>");
		stringBuilder.Append("<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		if (includePendingItems)
		{
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		}
		else
		{
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		}
		sPQuery.RowLimit = 20u;
		sPQuery.MeetingInstanceId = -2;
		return ApprovalList.GetItems(sPQuery);
	}

	internal RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		RequestResponse requestResponse = new RequestResponse();
		requestResponse.Alias = Alias;
		try
		{
			SPEWSUtil.SPEWSLog(("Create request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Name: " + Name == null) ? string.Empty : ((Name + " Description: " + Description == null) ? string.Empty : ((Description + " Contact: " + ContactCN == null) ? string.Empty : ((ContactCN + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : (Info.RequestorEmail + " Flags: " + Flags)))))));
			using (SPEWSADManager sPEWSADManager = new SPEWSADManager())
			{
				if (string.IsNullOrEmpty(sPEWSADManager.ADContainer))
				{
					SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
					requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
					return requestResponse;
				}
			}
			if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
			{
				requestResponse.JobStatus = RequestStatus.InvalidArgument;
				return requestResponse;
			}
			SPListItemCollection listItemsByAlias = GetListItemsByAlias(Alias, includePendingItems: true);
			SPListItem sPListItem = FindListItem(Alias, listItemsByAlias);
			if (sPListItem != null)
			{
				requestResponse.JobStatus = RequestStatus.DuplicateAlias;
				return requestResponse;
			}
			SPListItem sPListItem2 = listItemsByAlias.Add();
			sPListItem2["Alias"] = Alias;
			sPListItem2["Title"] = Name;
			sPListItem2["Description"] = Description;
			sPListItem2["ContactCN"] = ContactCN;
			sPListItem2["Justification"] = Info.Justification;
			sPListItem2["OwnerEmail"] = Info.RequestorEmail;
			sPListItem2["RequestType"] = RequestType.Create.ToString();
			Guid guid = Guid.NewGuid();
			sPListItem2["JobID"] = guid;
			sPListItem2["Flags"] = (int)Flags;
			Info.RequestId = guid;
			if (RequireCreateDLApproval)
			{
				sPListItem2["JobStatus"] = JobStatus.PendingApproval.ToString();
				sPListItem2["_ModerationStatus"] = 2;
				sPListItem2.Update();
				requestResponse.JobID = sPListItem2.ID;
				requestResponse.JobStatus = RequestStatus.PendingApproval;
				return requestResponse;
			}
			RequestStatus jobStatus = CreateDistributionGroupInAD(sPListItem2);
			sPListItem2.Update();
			sPListItem2.ModerationInformation.Status = SPModerationStatusType.Approved;
			sPListItem2.Update();
			requestResponse.JobStatus = jobStatus;
			return requestResponse;
		}
		catch (Exception ex)
		{
			SPEWSUtil.LogException("SPEWSApprovalManager::CreateDistributionGroup", ex);
			requestResponse.JobStatus = RequestStatus.InternalError;
			return requestResponse;
		}
	}

	internal RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info)
	{
		RequestResponse requestResponse = new RequestResponse();
		requestResponse.Alias = Alias;
		try
		{
			SPEWSUtil.SPEWSLog(("Delete request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : Info.RequestorEmail)));
			using (SPEWSADManager sPEWSADManager = new SPEWSADManager())
			{
				if (string.IsNullOrEmpty(sPEWSADManager.ADContainer))
				{
					SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
					requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
					return requestResponse;
				}
			}
			if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
			{
				requestResponse.JobStatus = RequestStatus.InvalidArgument;
				return requestResponse;
			}
			SPListItemCollection listItemsByAlias = GetListItemsByAlias(Alias, includePendingItems: false);
			SPListItem sPListItem = FindListItem(Alias, listItemsByAlias);
			if (sPListItem == null)
			{
				listItemsByAlias = GetListItemsByAlias(Alias, includePendingItems: true);
				SPListItem sPListItem2 = FindListItem(Alias, listItemsByAlias);
				if (sPListItem2 != null && sPListItem2.ModerationInformation.Status == SPModerationStatusType.Pending && string.Compare(sPListItem2["RequestType"].ToString(), RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					sPListItem2.Delete();
					requestResponse.JobStatus = RequestStatus.Success;
					return requestResponse;
				}
				requestResponse.JobStatus = RequestStatus.ObjectNotFound;
				return requestResponse;
			}
			SPListItem sPListItem3 = listItemsByAlias.Add();
			sPListItem3["Title"] = sPListItem["Title"];
			sPListItem3["Alias"] = Alias;
			sPListItem3["Justification"] = Info.Justification;
			sPListItem3["OwnerEmail"] = Info.RequestorEmail;
			sPListItem3["RequestType"] = RequestType.Delete.ToString();
			Guid guid = Guid.NewGuid();
			sPListItem3["JobID"] = guid;
			Info.RequestId = guid;
			if (RequireDeleteDLApproval)
			{
				sPListItem3["JobStatus"] = JobStatus.PendingApproval.ToString();
				sPListItem3["_ModerationStatus"] = 2;
				sPListItem3.Update();
				requestResponse.JobID = sPListItem3.ID;
				requestResponse.JobStatus = RequestStatus.PendingApproval;
				return requestResponse;
			}
			sPListItem3["RequestType"] = RequestType.None.ToString();
			RequestStatus requestStatus = DeleteDistributionGroupInAD(sPListItem3);
			if (requestStatus == RequestStatus.Success)
			{
				sPListItem.Delete();
			}
			requestResponse.JobStatus = requestStatus;
			return requestResponse;
		}
		catch (Exception ex)
		{
			SPEWSUtil.LogException("SPEWSApprovalManager::DeleteDistributionGroup", ex);
			requestResponse.JobStatus = RequestStatus.InternalError;
			return requestResponse;
		}
	}

	internal RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info)
	{
		RequestResponse requestResponse = new RequestResponse();
		requestResponse.Alias = OldAlias;
		try
		{
			SPEWSUtil.SPEWSLog(("Rename request for NewAlias: " + NewAlias == null) ? string.Empty : ((NewAlias + " OldAlias: " + OldAlias == null) ? string.Empty : ((OldAlias + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : Info.RequestorEmail))));
			using (SPEWSADManager sPEWSADManager = new SPEWSADManager())
			{
				if (string.IsNullOrEmpty(sPEWSADManager.ADContainer))
				{
					SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
					requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
					return requestResponse;
				}
			}
			if (!SPEWSUtil.IsValidDistributionGroupAlias(OldAlias) || !SPEWSUtil.IsValidDistributionGroupAlias(NewAlias) || Info.RequestorEmail == null)
			{
				requestResponse.JobStatus = RequestStatus.InvalidArgument;
				return requestResponse;
			}
			SPListItemCollection listItemsByAlias = GetListItemsByAlias(OldAlias, includePendingItems: false);
			SPListItem sPListItem = FindListItem(OldAlias, listItemsByAlias);
			if (sPListItem == null)
			{
				requestResponse.JobStatus = RequestStatus.ObjectNotFound;
				return requestResponse;
			}
			listItemsByAlias = GetListItemsByAlias(NewAlias, includePendingItems: false);
			SPListItem sPListItem2 = FindListItem(NewAlias, listItemsByAlias);
			if (sPListItem2 != null)
			{
				requestResponse.JobStatus = RequestStatus.DuplicateAlias;
				return requestResponse;
			}
			SPListItem sPListItem3 = listItemsByAlias.Add();
			sPListItem3["Title"] = sPListItem["Title"];
			sPListItem3["Alias"] = OldAlias;
			sPListItem3["Justification"] = Info.Justification;
			sPListItem3["OwnerEmail"] = Info.RequestorEmail;
			sPListItem3["RequestType"] = RequestType.Rename.ToString();
			Guid guid = Guid.NewGuid();
			sPListItem3["JobID"] = guid;
			Info.RequestId = guid;
			sPListItem3["NewAlias"] = NewAlias;
			if (RequireRenameDLApproval)
			{
				sPListItem3["JobStatus"] = JobStatus.PendingApproval.ToString();
				sPListItem3["_ModerationStatus"] = 2;
				sPListItem3.Update();
				requestResponse.JobID = sPListItem3.ID;
				requestResponse.JobStatus = RequestStatus.PendingApproval;
				return requestResponse;
			}
			RequestStatus requestStatus = RenameDistributionGroupInAD(sPListItem3);
			if (requestStatus == RequestStatus.Success)
			{
				sPListItem["Alias"] = sPListItem3["NewAlias"];
				sPListItem.Update();
				sPListItem.ModerationInformation.Status = SPModerationStatusType.Approved;
				sPListItem.Update();
			}
			requestResponse.JobStatus = requestStatus;
			return requestResponse;
		}
		catch (Exception ex)
		{
			SPEWSUtil.LogException("SPEWSApprovalManager::RenameDistributionGroup", ex);
			requestResponse.JobStatus = RequestStatus.InternalError;
			return requestResponse;
		}
	}

	internal RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		RequestResponse requestResponse = new RequestResponse();
		requestResponse.Alias = Alias;
		try
		{
			SPEWSUtil.SPEWSLog(("Modify request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Name: " + Name == null) ? string.Empty : ((Name + " Description: " + Description == null) ? string.Empty : ((Description + " Contact: " + ContactCN == null) ? string.Empty : ((ContactCN + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : (Info.RequestorEmail + " Flags: " + Flags)))))));
			using (SPEWSADManager sPEWSADManager = new SPEWSADManager())
			{
				if (string.IsNullOrEmpty(sPEWSADManager.ADContainer))
				{
					SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
					requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
					return requestResponse;
				}
			}
			if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
			{
				requestResponse.JobStatus = RequestStatus.InvalidArgument;
				return requestResponse;
			}
			SPListItemCollection listItemsByAlias = GetListItemsByAlias(Alias, includePendingItems: false);
			SPListItem sPListItem = FindListItem(Alias, listItemsByAlias);
			if (sPListItem == null)
			{
				requestResponse.JobStatus = RequestStatus.ObjectNotFound;
				return requestResponse;
			}
			SPListItem sPListItem2 = listItemsByAlias.Add();
			sPListItem2["Alias"] = Alias;
			sPListItem2["Title"] = Name;
			sPListItem2["Description"] = Description;
			sPListItem2["ContactCN"] = ContactCN;
			sPListItem2["Justification"] = Info.Justification;
			sPListItem2["OwnerEmail"] = Info.RequestorEmail;
			sPListItem2["RequestType"] = RequestType.Modify.ToString();
			sPListItem2["Flags"] = (int)Flags;
			Guid guid = Guid.NewGuid();
			sPListItem2["JobID"] = guid;
			Info.RequestId = guid;
			if (RequireModifyDLApproval)
			{
				sPListItem2["JobStatus"] = JobStatus.PendingApproval.ToString();
				sPListItem2["_ModerationStatus"] = 2;
				sPListItem2.Update();
				requestResponse.JobID = sPListItem2.ID;
				requestResponse.JobStatus = RequestStatus.PendingApproval;
				return requestResponse;
			}
			sPListItem2["RequestType"] = RequestType.None.ToString();
			RequestStatus jobStatus = ModifyDistributionGroupInAD(sPListItem2);
			sPListItem["Alias"] = sPListItem2["Alias"];
			sPListItem["Title"] = sPListItem2["Title"];
			sPListItem["Description"] = sPListItem2["Description"];
			sPListItem["ContactCN"] = sPListItem2["ContactCN"];
			sPListItem["Flags"] = sPListItem2["Flags"];
			sPListItem.Update();
			sPListItem.ModerationInformation.Status = SPModerationStatusType.Approved;
			sPListItem.Update();
			requestResponse.JobStatus = jobStatus;
			return requestResponse;
		}
		catch (Exception ex)
		{
			SPEWSUtil.LogException("SPEWSApprovalManager::ModifyDistributionGroup", ex);
			requestResponse.JobStatus = RequestStatus.InternalError;
			return requestResponse;
		}
	}

	internal RequestStatus ExecuteJobInAD(int listItemID)
	{
		SPListItem itemById = ApprovalList.GetItemById(listItemID);
		string alias = itemById["Alias"].ToString();
		if (string.Compare(itemById["RequestType"].ToString(), RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			RequestStatus requestStatus = CreateDistributionGroupInAD(itemById);
			itemById.Update();
			if (requestStatus == RequestStatus.Success)
			{
				itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
				itemById.Update();
			}
			return requestStatus;
		}
		if (string.Compare(itemById["RequestType"].ToString(), RequestType.Delete.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			RequestStatus requestStatus2 = DeleteDistributionGroupInAD(itemById);
			itemById.Update();
			if (requestStatus2 == RequestStatus.Success)
			{
				SPListItemCollection listItemsByAlias = GetListItemsByAlias(alias, includePendingItems: false);
				SPListItem sPListItem = FindListItem(alias, listItemsByAlias);
				if (sPListItem == null)
				{
					return RequestStatus.InvalidArgument;
				}
				sPListItem.Delete();
				itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
				itemById.Update();
			}
			return requestStatus2;
		}
		if (string.Compare(itemById["RequestType"].ToString(), RequestType.Rename.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			RequestStatus requestStatus3 = RenameDistributionGroupInAD(itemById);
			itemById.Update();
			if (requestStatus3 == RequestStatus.Success)
			{
				SPListItemCollection listItemsByAlias2 = GetListItemsByAlias(alias, includePendingItems: false);
				SPListItem sPListItem2 = FindListItem(alias, listItemsByAlias2);
				if (sPListItem2 == null)
				{
					return RequestStatus.InvalidArgument;
				}
				sPListItem2["Alias"] = itemById["NewAlias"].ToString();
				sPListItem2.Update();
				sPListItem2.ModerationInformation.Status = SPModerationStatusType.Approved;
				sPListItem2.Update();
				itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
				itemById.Update();
			}
			return requestStatus3;
		}
		if (string.Compare(itemById["RequestType"].ToString(), RequestType.Modify.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			RequestStatus requestStatus4 = ModifyDistributionGroupInAD(itemById);
			itemById.Update();
			if (requestStatus4 == RequestStatus.Success)
			{
				SPListItemCollection listItemsByAlias3 = GetListItemsByAlias(alias, includePendingItems: false);
				SPListItem sPListItem3 = FindListItem(alias, listItemsByAlias3);
				if (sPListItem3 == null)
				{
					return RequestStatus.InvalidArgument;
				}
				sPListItem3["Alias"] = itemById["Alias"];
				sPListItem3["Title"] = itemById["Title"];
				sPListItem3["Description"] = itemById["Description"];
				sPListItem3["ContactCN"] = itemById["ContactCN"];
				sPListItem3.Update();
				sPListItem3.ModerationInformation.Status = SPModerationStatusType.Approved;
				sPListItem3.Update();
				itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
				itemById.Update();
			}
			return requestStatus4;
		}
		itemById["JobStatus"] = JobStatus.Error.ToString();
		itemById.Update();
		return RequestStatus.InternalError;
	}

	internal RequestResponse GetJobStatus(int JobID)
	{
		RequestResponse requestResponse = new RequestResponse();
		if (JobID <= 0)
		{
			requestResponse.JobID = JobID;
			requestResponse.JobStatus = RequestStatus.InvalidArgument;
			return requestResponse;
		}
		SPListItem itemById = ApprovalList.GetItemById(JobID);
		requestResponse.JobID = itemById.ID;
		requestResponse.Comment = string.Empty;
		requestResponse.Alias = itemById["Alias"].ToString();
		if (itemById["_ModerationStatus"].ToString().Equals("1"))
		{
			requestResponse.JobStatus = RequestStatus.ApprovalDenied;
			if (itemById["_ModerationComments"] != null)
			{
				requestResponse.Comment = itemById["_ModerationComments"].ToString();
			}
			else
			{
				requestResponse.Comment = string.Empty;
			}
			itemById.Delete();
			return requestResponse;
		}
		if (string.Compare(itemById["JobStatus"].ToString(), JobStatus.PendingApproval.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			requestResponse.JobStatus = RequestStatus.PendingApproval;
			return requestResponse;
		}
		if (string.Compare(itemById["JobStatus"].ToString(), JobStatus.Success.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.Compare(itemById["RequestType"].ToString(), RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) != 0)
			{
				itemById.Delete();
			}
			requestResponse.JobStatus = RequestStatus.Success;
			return requestResponse;
		}
		requestResponse.JobStatus = RequestStatus.InternalError;
		if (itemById["ErrorCode"] != null)
		{
			requestResponse.JobStatus = SPEWSUtil.ConvertIntegerToErrorRequestStatus((int)itemById["ErrorCode"]);
		}
		itemById.Delete();
		return requestResponse;
	}

	internal RequestStatus AdminForceDelete(int Id)
	{
		if (Id <= 0)
		{
			return RequestStatus.InvalidArgument;
		}
		SPListItem itemById = ApprovalList.GetItemById(Id);
		RequestStatus requestStatus = DeleteDistributionGroupInAD(itemById);
		if (requestStatus == RequestStatus.Success)
		{
			itemById.Delete();
		}
		else
		{
			itemById.Update();
		}
		return requestStatus;
	}
}
