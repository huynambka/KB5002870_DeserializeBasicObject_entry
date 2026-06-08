using System;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPDocumentLibraryRestoreJobDefinition : SPWorkItemJobDefinition
{
	public static readonly string DefaultName = "job-doclib-restore";

	public static readonly Guid WorkItemTypeId = new Guid("200abc24-a5a8-482e-8a6d-8e11f70b4603");

	public override string DisplayName => DefaultName;

	public SPDocumentLibraryRestoreJobDefinition()
	{
	}

	public SPDocumentLibraryRestoreJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.ContentDatabase)
	{
	}

	public override Guid WorkItemType()
	{
		return WorkItemTypeId;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		if (workItem == null)
		{
			throw new ArgumentNullException("Invalid workItem.");
		}
		if (SPKillSwitch.IsActivated(new Guid("5172c2e0-a32b-4b96-ad96-398ab51fa1ee"), "11/02/2017", "SNAP_ContentStore_Restore"))
		{
			workItem.Delete();
			return true;
		}
		try
		{
			using SPSite sPSite = new SPSite(workItem.SiteId, GetRestoreCreatorUserToken(workItem.SiteId, workItem.WebId, workItem.UserId));
			using SPWeb sPWeb = sPSite.OpenWeb(workItem.WebId);
			SPList sPList = sPWeb.Lists[workItem.ParentId];
			if (sPList == null)
			{
				ULS.SendTraceTag(25428544u, (ULSCat)0, (ULSTraceLevel)10, "Process restore work item failed: list is null.", new object[0]);
				workItem.Delete();
				return true;
			}
			string text = (string)sPList.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"];
			bool flag = false;
			if (string.IsNullOrEmpty(text))
			{
				sPList.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"] = workItem.Id.ToString();
				sPList.RootFolder.Update();
				flag = true;
			}
			else if (workItem.Id.Equals(Guid.Parse(text)))
			{
				flag = true;
			}
			if (flag)
			{
				SPDocumentLibraryRestoreWorkItemState sPDocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.UnKnown;
				string stateDetail = string.Empty;
				RestoreStatusHandler restoreStatusHandler = new RestoreStatusHandler(workItems, workItem, sPList);
				try
				{
					if (!SPDocumentLibraryRestoreUtility.ProcessSPDocumentLibraryRestoreWorkItem(sPList, restoreStatusHandler))
					{
						workItem.DeliveryDate = DateTime.UtcNow;
						workItem.Update();
						return true;
					}
					sPDocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.Completed;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25428545u, (ULSCat)0, (ULSTraceLevel)10, "ProcessSPDocumentLibraryRestoreWorkItem error:{0}", new object[1] { ex.ToString() });
					sPDocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.Failed;
					stateDetail = "UnKnownError";
				}
				sPList.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"] = string.Empty;
				sPList.RootFolder.Properties["vti_restoreRecord"] = SPDocumentLibraryRestoreRecord.GenerateRecordString(workItem.Id, sPDocumentLibraryRestoreWorkItemState, DateTime.UtcNow);
				sPList.RootFolder.Update();
				restoreStatusHandler.UpdateRestoreLogWithSummary(sPDocumentLibraryRestoreWorkItemState, stateDetail);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25428546u, (ULSCat)0, (ULSTraceLevel)10, "Process restore work item failed: {0}", new object[1] { ex2.ToString() });
		}
		workItem.Delete();
		return true;
	}

	private SPUserToken GetRestoreCreatorUserToken(Guid siteId, Guid webId, int userId)
	{
		if (SPKillSwitch.IsActivated(new Guid("62653fd8-f4b7-4809-a43b-c56deea2f7f4"), "01/25/2018", "SNAP_ContentStore_Restore_GetCreatorUserToken"))
		{
			return SPUserToken.SystemAccount;
		}
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			SPUser byID = sPWeb.SiteUsers.GetByID(userId);
			return byID.UserToken;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35726938u, (ULSCat)0, (ULSTraceLevel)10, "GetRestoreCreatorUserTokenProcess failed: {0}", new object[1] { ex.ToString() });
			return SPUserToken.SystemAccount;
		}
	}
}
