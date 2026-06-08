using System;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002C0 RID: 704
	internal class SPDocumentLibraryRestoreJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06002313 RID: 8979 RVA: 0x001E7056 File Offset: 0x001E5256
		public SPDocumentLibraryRestoreJobDefinition()
		{
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x001E705E File Offset: 0x001E525E
		public SPDocumentLibraryRestoreJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x001E7069 File Offset: 0x001E5269
		public override string DisplayName
		{
			get
			{
				return SPDocumentLibraryRestoreJobDefinition.DefaultName;
			}
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x001E7070 File Offset: 0x001E5270
		public override Guid WorkItemType()
		{
			return SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId;
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x001E7078 File Offset: 0x001E5278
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
				using (SPSite spsite = new SPSite(workItem.SiteId, this.GetRestoreCreatorUserToken(workItem.SiteId, workItem.WebId, workItem.UserId)))
				{
					using (SPWeb spweb = spsite.OpenWeb(workItem.WebId))
					{
						SPList splist = spweb.Lists[workItem.ParentId];
						if (splist == null)
						{
							ULS.SendTraceTag(25428544U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Process restore work item failed: list is null.", new object[0]);
							workItem.Delete();
							return true;
						}
						string text = (string)splist.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"];
						bool flag = false;
						if (string.IsNullOrEmpty(text))
						{
							splist.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"] = workItem.Id.ToString();
							splist.RootFolder.Update();
							flag = true;
						}
						else if (workItem.Id.Equals(Guid.Parse(text)))
						{
							flag = true;
						}
						if (flag)
						{
							SPDocumentLibraryRestoreWorkItemState spdocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.UnKnown;
							string text2 = string.Empty;
							RestoreStatusHandler restoreStatusHandler = new RestoreStatusHandler(workItems, workItem, splist);
							try
							{
								bool flag2 = SPDocumentLibraryRestoreUtility.ProcessSPDocumentLibraryRestoreWorkItem(splist, restoreStatusHandler);
								if (!flag2)
								{
									workItem.DeliveryDate = DateTime.UtcNow;
									workItem.Update();
									return true;
								}
								spdocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.Completed;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(25428545U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProcessSPDocumentLibraryRestoreWorkItem error:{0}", new object[] { ex.ToString() });
								spdocumentLibraryRestoreWorkItemState = SPDocumentLibraryRestoreWorkItemState.Failed;
								text2 = "UnKnownError";
							}
							splist.RootFolder.Properties["vti_currentLockedRestoreWorkItemId"] = string.Empty;
							splist.RootFolder.Properties["vti_restoreRecord"] = SPDocumentLibraryRestoreRecord.GenerateRecordString(workItem.Id, spdocumentLibraryRestoreWorkItemState, DateTime.UtcNow);
							splist.RootFolder.Update();
							restoreStatusHandler.UpdateRestoreLogWithSummary(spdocumentLibraryRestoreWorkItemState, text2);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25428546U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Process restore work item failed: {0}", new object[] { ex2.ToString() });
			}
			workItem.Delete();
			return true;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x001E7324 File Offset: 0x001E5524
		private SPUserToken GetRestoreCreatorUserToken(Guid siteId, Guid webId, int userId)
		{
			if (SPKillSwitch.IsActivated(new Guid("62653fd8-f4b7-4809-a43b-c56deea2f7f4"), "01/25/2018", "SNAP_ContentStore_Restore_GetCreatorUserToken"))
			{
				return SPUserToken.SystemAccount;
			}
			SPUserToken spuserToken;
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						SPUser byID = spweb.SiteUsers.GetByID(userId);
						spuserToken = byID.UserToken;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRestoreCreatorUserTokenProcess failed: {0}", new object[] { ex.ToString() });
				spuserToken = SPUserToken.SystemAccount;
			}
			return spuserToken;
		}

		// Token: 0x04001770 RID: 6000
		public static readonly string DefaultName = "job-doclib-restore";

		// Token: 0x04001771 RID: 6001
		public static readonly Guid WorkItemTypeId = new Guid("200abc24-a5a8-482e-8a6d-8e11f70b4603");
	}
}
