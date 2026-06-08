using System;
using System.Text;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A65 RID: 6757
	internal class SPEWSApprovalManager
	{
		// Token: 0x1700538D RID: 21389
		// (get) Token: 0x06010EFE RID: 69374 RVA: 0x0068F9A0 File Offset: 0x0068DBA0
		internal SPList ApprovalList
		{
			get
			{
				if (this.mApprovalList == null)
				{
					SPWeb rootWeb = SPControl.GetContextSite(HttpContext.Current).RootWeb;
					this.mApprovalList = this.GetApprovalList(rootWeb);
				}
				return this.mApprovalList;
			}
		}

		// Token: 0x06010EFF RID: 69375 RVA: 0x0068F9D8 File Offset: 0x0068DBD8
		private SPList GetApprovalList(SPWeb web)
		{
			SPListCollection lists = web.Lists;
			if (lists == null)
			{
				return null;
			}
			foreach (object obj in lists)
			{
				SPList splist = (SPList)obj;
				if (splist != null)
				{
					int baseTemplate = (int)splist.BaseTemplate;
					if (baseTemplate == 1210)
					{
						return splist;
					}
				}
			}
			return null;
		}

		// Token: 0x06010F00 RID: 69376 RVA: 0x0068FA54 File Offset: 0x0068DC54
		private RequestStatus CreateDistributionGroupInAD(SPListItem listItem)
		{
			RequestStatus requestStatus2;
			using (SPEWSADManager spewsadmanager = new SPEWSADManager())
			{
				string text = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
				string text2 = ((listItem["Title"] == null) ? string.Empty : listItem["Title"].ToString());
				string text3 = ((listItem["Description"] == null) ? string.Empty : listItem["Description"].ToString());
				string text4 = ((listItem["ContactCN"] == null) ? string.Empty : listItem["ContactCN"].ToString());
				DistributionGroupFlags distributionGroupFlags = DistributionGroupFlags.None;
				if (listItem["Flags"] != null)
				{
					distributionGroupFlags = SPEWSUtil.ConvertIntegerToDistributionGroupFlags((int)listItem["Flags"]);
				}
				RequestStatus requestStatus = spewsadmanager.CreateDistributionGroup(text, text2, text3, text4, distributionGroupFlags);
				if (requestStatus == RequestStatus.Success)
				{
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Success;
				}
				else
				{
					listItem["ErrorCode"] = (int)requestStatus;
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Error;
				}
				requestStatus2 = requestStatus;
			}
			return requestStatus2;
		}

		// Token: 0x06010F01 RID: 69377 RVA: 0x0068FB9C File Offset: 0x0068DD9C
		private RequestStatus DeleteDistributionGroupInAD(SPListItem listItem)
		{
			RequestStatus requestStatus2;
			using (SPEWSADManager spewsadmanager = new SPEWSADManager())
			{
				string text = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
				RequestStatus requestStatus = spewsadmanager.DeleteDistributionGroup(text);
				if (requestStatus == RequestStatus.Success)
				{
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Success;
				}
				else
				{
					listItem["ErrorCode"] = (int)requestStatus;
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Error;
				}
				requestStatus2 = requestStatus;
			}
			return requestStatus2;
		}

		// Token: 0x06010F02 RID: 69378 RVA: 0x0068FC34 File Offset: 0x0068DE34
		private RequestStatus RenameDistributionGroupInAD(SPListItem listItem)
		{
			RequestStatus requestStatus2;
			using (SPEWSADManager spewsadmanager = new SPEWSADManager())
			{
				string text = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
				string text2 = ((listItem["NewAlias"] == null) ? string.Empty : listItem["NewAlias"].ToString());
				RequestStatus requestStatus = spewsadmanager.RenameDistributionGroup(text, text2);
				if (requestStatus == RequestStatus.Success)
				{
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Success;
				}
				else
				{
					listItem["ErrorCode"] = (int)requestStatus;
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Error;
				}
				requestStatus2 = requestStatus;
			}
			return requestStatus2;
		}

		// Token: 0x06010F03 RID: 69379 RVA: 0x0068FCF4 File Offset: 0x0068DEF4
		private RequestStatus ModifyDistributionGroupInAD(SPListItem listItem)
		{
			RequestStatus requestStatus2;
			using (SPEWSADManager spewsadmanager = new SPEWSADManager())
			{
				string text = ((listItem["Alias"] == null) ? string.Empty : listItem["Alias"].ToString());
				string text2 = ((listItem["Title"] == null) ? string.Empty : listItem["Title"].ToString());
				string text3 = ((listItem["Description"] == null) ? string.Empty : listItem["Description"].ToString());
				string text4 = ((listItem["ContactCN"] == null) ? string.Empty : listItem["ContactCN"].ToString());
				DistributionGroupFlags distributionGroupFlags = DistributionGroupFlags.None;
				if (listItem["Flags"] != null)
				{
					distributionGroupFlags = SPEWSUtil.ConvertIntegerToDistributionGroupFlags((int)listItem["Flags"]);
				}
				RequestStatus requestStatus = spewsadmanager.ModifyDistributionGroup(text, text2, text3, text4, distributionGroupFlags);
				if (requestStatus == RequestStatus.Success)
				{
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Success;
				}
				else
				{
					listItem["ErrorCode"] = (int)requestStatus;
					listItem["JobStatus"] = SPEWSApprovalManager.JobStatus.Error;
				}
				requestStatus2 = requestStatus;
			}
			return requestStatus2;
		}

		// Token: 0x06010F04 RID: 69380 RVA: 0x0068FE3C File Offset: 0x0068E03C
		private SPListItem FindListItem(string Alias, SPListItemCollection items)
		{
			SPListItem splistItem = null;
			if (items != null && items.Count > 0)
			{
				foreach (object obj in items)
				{
					SPListItem splistItem2 = (SPListItem)obj;
					if (string.Compare(Alias, splistItem2["Alias"].ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						splistItem = splistItem2;
						break;
					}
				}
			}
			return splistItem;
		}

		// Token: 0x06010F05 RID: 69381 RVA: 0x0068FEB8 File Offset: 0x0068E0B8
		private SPListItemCollection GetListItemsByAlias(string alias, bool includePendingItems)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><Eq><FieldRef Name=\"Alias\"></FieldRef><Value Type=\"Text\">");
			stringBuilder.Append(alias);
			stringBuilder.AppendLine("</Value></Eq></Where>");
			stringBuilder.Append("<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />");
			SPQuery spquery = new SPQuery();
			spquery.Query = stringBuilder.ToString();
			if (includePendingItems)
			{
				spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			}
			else
			{
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			}
			spquery.RowLimit = 20U;
			spquery.MeetingInstanceId = -2;
			return this.ApprovalList.GetItems(spquery);
		}

		// Token: 0x1700538E RID: 21390
		// (get) Token: 0x06010F06 RID: 69382 RVA: 0x0068FF40 File Offset: 0x0068E140
		// (set) Token: 0x06010F07 RID: 69383 RVA: 0x0068FF98 File Offset: 0x0068E198
		internal bool RequireCreateDLApproval
		{
			get
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				return !spweb.AllProperties.ContainsKey("EmailWebService_CreateApproval") || Convert.ToBoolean(spweb.AllProperties["EmailWebService_CreateApproval"]);
			}
			set
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				if (spweb.AllProperties.ContainsKey("EmailWebService_CreateApproval"))
				{
					spweb.AllProperties["EmailWebService_CreateApproval"] = Convert.ToInt32(value);
				}
				else
				{
					spweb.AllProperties.Add("EmailWebService_CreateApproval", Convert.ToInt32(value));
				}
				spweb.Update();
			}
		}

		// Token: 0x1700538F RID: 21391
		// (get) Token: 0x06010F08 RID: 69384 RVA: 0x00690018 File Offset: 0x0068E218
		// (set) Token: 0x06010F09 RID: 69385 RVA: 0x00690070 File Offset: 0x0068E270
		internal bool RequireDeleteDLApproval
		{
			get
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				return !spweb.AllProperties.ContainsKey("EmailWebService_DeleteApproval") || Convert.ToBoolean(spweb.AllProperties["EmailWebService_DeleteApproval"]);
			}
			set
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				if (spweb.AllProperties.ContainsKey("EmailWebService_DeleteApproval"))
				{
					spweb.AllProperties["EmailWebService_DeleteApproval"] = Convert.ToInt32(value);
				}
				else
				{
					spweb.AllProperties.Add("EmailWebService_DeleteApproval", Convert.ToInt32(value));
				}
				spweb.Update();
			}
		}

		// Token: 0x17005390 RID: 21392
		// (get) Token: 0x06010F0A RID: 69386 RVA: 0x006900F0 File Offset: 0x0068E2F0
		// (set) Token: 0x06010F0B RID: 69387 RVA: 0x00690148 File Offset: 0x0068E348
		internal bool RequireRenameDLApproval
		{
			get
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				return spweb.AllProperties.ContainsKey("EmailWebService_RenameApproval") && Convert.ToBoolean(spweb.AllProperties["EmailWebService_RenameApproval"]);
			}
			set
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				if (spweb.AllProperties.ContainsKey("EmailWebService_RenameApproval"))
				{
					spweb.AllProperties["EmailWebService_RenameApproval"] = Convert.ToInt32(value);
				}
				else
				{
					spweb.AllProperties.Add("EmailWebService_RenameApproval", Convert.ToInt32(value));
				}
				spweb.Update();
			}
		}

		// Token: 0x17005391 RID: 21393
		// (get) Token: 0x06010F0C RID: 69388 RVA: 0x006901C8 File Offset: 0x0068E3C8
		// (set) Token: 0x06010F0D RID: 69389 RVA: 0x00690220 File Offset: 0x0068E420
		internal bool RequireModifyDLApproval
		{
			get
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				return spweb.AllProperties.ContainsKey("EmailWebService_ModifyApproval") && Convert.ToBoolean(spweb.AllProperties["EmailWebService_ModifyApproval"]);
			}
			set
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				if (spweb.AllProperties.ContainsKey("EmailWebService_ModifyApproval"))
				{
					spweb.AllProperties["EmailWebService_ModifyApproval"] = Convert.ToInt32(value);
				}
				else
				{
					spweb.AllProperties.Add("EmailWebService_ModifyApproval", Convert.ToInt32(value));
				}
				spweb.Update();
			}
		}

		// Token: 0x06010F0E RID: 69390 RVA: 0x006902A0 File Offset: 0x0068E4A0
		internal RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
		{
			RequestResponse requestResponse = new RequestResponse();
			requestResponse.Alias = Alias;
			RequestResponse requestResponse2;
			try
			{
				SPEWSUtil.SPEWSLog(("Create request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Name: " + Name == null) ? string.Empty : ((Name + " Description: " + Description == null) ? string.Empty : ((Description + " Contact: " + ContactCN == null) ? string.Empty : ((ContactCN + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : (Info.RequestorEmail + " Flags: " + Flags.ToString())))))));
				using (SPEWSADManager spewsadmanager = new SPEWSADManager())
				{
					if (string.IsNullOrEmpty(spewsadmanager.ADContainer))
					{
						SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
						requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
						return requestResponse;
					}
				}
				if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
				{
					requestResponse.JobStatus = RequestStatus.InvalidArgument;
					requestResponse2 = requestResponse;
				}
				else
				{
					SPListItemCollection listItemsByAlias = this.GetListItemsByAlias(Alias, true);
					SPListItem splistItem = this.FindListItem(Alias, listItemsByAlias);
					if (splistItem != null)
					{
						requestResponse.JobStatus = RequestStatus.DuplicateAlias;
						requestResponse2 = requestResponse;
					}
					else
					{
						SPListItem splistItem2 = listItemsByAlias.Add();
						splistItem2["Alias"] = Alias;
						splistItem2["Title"] = Name;
						splistItem2["Description"] = Description;
						splistItem2["ContactCN"] = ContactCN;
						splistItem2["Justification"] = Info.Justification;
						splistItem2["OwnerEmail"] = Info.RequestorEmail;
						splistItem2["RequestType"] = SPEWSApprovalManager.RequestType.Create.ToString();
						Guid guid = Guid.NewGuid();
						splistItem2["JobID"] = guid;
						splistItem2["Flags"] = (int)Flags;
						Info.RequestId = guid;
						if (this.RequireCreateDLApproval)
						{
							splistItem2["JobStatus"] = SPEWSApprovalManager.JobStatus.PendingApproval.ToString();
							splistItem2["_ModerationStatus"] = 2;
							splistItem2.Update();
							requestResponse.JobID = splistItem2.ID;
							requestResponse.JobStatus = RequestStatus.PendingApproval;
							requestResponse2 = requestResponse;
						}
						else
						{
							RequestStatus requestStatus = this.CreateDistributionGroupInAD(splistItem2);
							splistItem2.Update();
							splistItem2.ModerationInformation.Status = SPModerationStatusType.Approved;
							splistItem2.Update();
							requestResponse.JobStatus = requestStatus;
							requestResponse2 = requestResponse;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPEWSUtil.LogException("SPEWSApprovalManager::CreateDistributionGroup", ex);
				requestResponse.JobStatus = RequestStatus.InternalError;
				requestResponse2 = requestResponse;
			}
			return requestResponse2;
		}

		// Token: 0x06010F0F RID: 69391 RVA: 0x0069057C File Offset: 0x0068E77C
		internal RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info)
		{
			RequestResponse requestResponse = new RequestResponse();
			requestResponse.Alias = Alias;
			RequestResponse requestResponse2;
			try
			{
				SPEWSUtil.SPEWSLog(("Delete request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : Info.RequestorEmail)));
				using (SPEWSADManager spewsadmanager = new SPEWSADManager())
				{
					if (string.IsNullOrEmpty(spewsadmanager.ADContainer))
					{
						SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
						requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
						return requestResponse;
					}
				}
				if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
				{
					requestResponse.JobStatus = RequestStatus.InvalidArgument;
					requestResponse2 = requestResponse;
				}
				else
				{
					SPListItemCollection splistItemCollection = this.GetListItemsByAlias(Alias, false);
					SPListItem splistItem = this.FindListItem(Alias, splistItemCollection);
					if (splistItem == null)
					{
						splistItemCollection = this.GetListItemsByAlias(Alias, true);
						SPListItem splistItem2 = this.FindListItem(Alias, splistItemCollection);
						if (splistItem2 != null && splistItem2.ModerationInformation.Status == SPModerationStatusType.Pending && string.Compare(splistItem2["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
						{
							splistItem2.Delete();
							requestResponse.JobStatus = RequestStatus.Success;
							requestResponse2 = requestResponse;
						}
						else
						{
							requestResponse.JobStatus = RequestStatus.ObjectNotFound;
							requestResponse2 = requestResponse;
						}
					}
					else
					{
						SPListItem splistItem3 = splistItemCollection.Add();
						splistItem3["Title"] = splistItem["Title"];
						splistItem3["Alias"] = Alias;
						splistItem3["Justification"] = Info.Justification;
						splistItem3["OwnerEmail"] = Info.RequestorEmail;
						splistItem3["RequestType"] = SPEWSApprovalManager.RequestType.Delete.ToString();
						Guid guid = Guid.NewGuid();
						splistItem3["JobID"] = guid;
						Info.RequestId = guid;
						if (this.RequireDeleteDLApproval)
						{
							splistItem3["JobStatus"] = SPEWSApprovalManager.JobStatus.PendingApproval.ToString();
							splistItem3["_ModerationStatus"] = 2;
							splistItem3.Update();
							requestResponse.JobID = splistItem3.ID;
							requestResponse.JobStatus = RequestStatus.PendingApproval;
							requestResponse2 = requestResponse;
						}
						else
						{
							splistItem3["RequestType"] = SPEWSApprovalManager.RequestType.None.ToString();
							RequestStatus requestStatus = this.DeleteDistributionGroupInAD(splistItem3);
							if (requestStatus == RequestStatus.Success)
							{
								splistItem.Delete();
							}
							requestResponse.JobStatus = requestStatus;
							requestResponse2 = requestResponse;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPEWSUtil.LogException("SPEWSApprovalManager::DeleteDistributionGroup", ex);
				requestResponse.JobStatus = RequestStatus.InternalError;
				requestResponse2 = requestResponse;
			}
			return requestResponse2;
		}

		// Token: 0x06010F10 RID: 69392 RVA: 0x00690834 File Offset: 0x0068EA34
		internal RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info)
		{
			RequestResponse requestResponse = new RequestResponse();
			requestResponse.Alias = OldAlias;
			RequestResponse requestResponse2;
			try
			{
				SPEWSUtil.SPEWSLog(("Rename request for NewAlias: " + NewAlias == null) ? string.Empty : ((NewAlias + " OldAlias: " + OldAlias == null) ? string.Empty : ((OldAlias + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : Info.RequestorEmail))));
				using (SPEWSADManager spewsadmanager = new SPEWSADManager())
				{
					if (string.IsNullOrEmpty(spewsadmanager.ADContainer))
					{
						SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
						requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
						return requestResponse;
					}
				}
				if (!SPEWSUtil.IsValidDistributionGroupAlias(OldAlias) || !SPEWSUtil.IsValidDistributionGroupAlias(NewAlias) || Info.RequestorEmail == null)
				{
					requestResponse.JobStatus = RequestStatus.InvalidArgument;
					requestResponse2 = requestResponse;
				}
				else
				{
					SPListItemCollection splistItemCollection = this.GetListItemsByAlias(OldAlias, false);
					SPListItem splistItem = this.FindListItem(OldAlias, splistItemCollection);
					if (splistItem == null)
					{
						requestResponse.JobStatus = RequestStatus.ObjectNotFound;
						requestResponse2 = requestResponse;
					}
					else
					{
						splistItemCollection = this.GetListItemsByAlias(NewAlias, false);
						SPListItem splistItem2 = this.FindListItem(NewAlias, splistItemCollection);
						if (splistItem2 != null)
						{
							requestResponse.JobStatus = RequestStatus.DuplicateAlias;
							requestResponse2 = requestResponse;
						}
						else
						{
							SPListItem splistItem3 = splistItemCollection.Add();
							splistItem3["Title"] = splistItem["Title"];
							splistItem3["Alias"] = OldAlias;
							splistItem3["Justification"] = Info.Justification;
							splistItem3["OwnerEmail"] = Info.RequestorEmail;
							splistItem3["RequestType"] = SPEWSApprovalManager.RequestType.Rename.ToString();
							Guid guid = Guid.NewGuid();
							splistItem3["JobID"] = guid;
							Info.RequestId = guid;
							splistItem3["NewAlias"] = NewAlias;
							if (this.RequireRenameDLApproval)
							{
								splistItem3["JobStatus"] = SPEWSApprovalManager.JobStatus.PendingApproval.ToString();
								splistItem3["_ModerationStatus"] = 2;
								splistItem3.Update();
								requestResponse.JobID = splistItem3.ID;
								requestResponse.JobStatus = RequestStatus.PendingApproval;
								requestResponse2 = requestResponse;
							}
							else
							{
								RequestStatus requestStatus = this.RenameDistributionGroupInAD(splistItem3);
								if (requestStatus == RequestStatus.Success)
								{
									splistItem["Alias"] = splistItem3["NewAlias"];
									splistItem.Update();
									splistItem.ModerationInformation.Status = SPModerationStatusType.Approved;
									splistItem.Update();
								}
								requestResponse.JobStatus = requestStatus;
								requestResponse2 = requestResponse;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPEWSUtil.LogException("SPEWSApprovalManager::RenameDistributionGroup", ex);
				requestResponse.JobStatus = RequestStatus.InternalError;
				requestResponse2 = requestResponse;
			}
			return requestResponse2;
		}

		// Token: 0x06010F11 RID: 69393 RVA: 0x00690AEC File Offset: 0x0068ECEC
		internal RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
		{
			RequestResponse requestResponse = new RequestResponse();
			requestResponse.Alias = Alias;
			RequestResponse requestResponse2;
			try
			{
				SPEWSUtil.SPEWSLog(("Modify request for Alias: " + Alias == null) ? string.Empty : ((Alias + " Name: " + Name == null) ? string.Empty : ((Name + " Description: " + Description == null) ? string.Empty : ((Description + " Contact: " + ContactCN == null) ? string.Empty : ((ContactCN + " Justification: " + Info == null || Info.Justification == null) ? string.Empty : ((Info.Justification + " Email: " + Info == null || Info.RequestorEmail == null) ? string.Empty : (Info.RequestorEmail + " Flags: " + Flags.ToString())))))));
				using (SPEWSADManager spewsadmanager = new SPEWSADManager())
				{
					if (string.IsNullOrEmpty(spewsadmanager.ADContainer))
					{
						SPEWSUtil.SPEWSLog("Directory Management Service is not configured");
						requestResponse.JobStatus = RequestStatus.ServiceNotConfigured;
						return requestResponse;
					}
				}
				if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias) || Info.RequestorEmail == null)
				{
					requestResponse.JobStatus = RequestStatus.InvalidArgument;
					requestResponse2 = requestResponse;
				}
				else
				{
					SPListItemCollection listItemsByAlias = this.GetListItemsByAlias(Alias, false);
					SPListItem splistItem = this.FindListItem(Alias, listItemsByAlias);
					if (splistItem == null)
					{
						requestResponse.JobStatus = RequestStatus.ObjectNotFound;
						requestResponse2 = requestResponse;
					}
					else
					{
						SPListItem splistItem2 = listItemsByAlias.Add();
						splistItem2["Alias"] = Alias;
						splistItem2["Title"] = Name;
						splistItem2["Description"] = Description;
						splistItem2["ContactCN"] = ContactCN;
						splistItem2["Justification"] = Info.Justification;
						splistItem2["OwnerEmail"] = Info.RequestorEmail;
						splistItem2["RequestType"] = SPEWSApprovalManager.RequestType.Modify.ToString();
						splistItem2["Flags"] = (int)Flags;
						Guid guid = Guid.NewGuid();
						splistItem2["JobID"] = guid;
						Info.RequestId = guid;
						if (this.RequireModifyDLApproval)
						{
							splistItem2["JobStatus"] = SPEWSApprovalManager.JobStatus.PendingApproval.ToString();
							splistItem2["_ModerationStatus"] = 2;
							splistItem2.Update();
							requestResponse.JobID = splistItem2.ID;
							requestResponse.JobStatus = RequestStatus.PendingApproval;
							requestResponse2 = requestResponse;
						}
						else
						{
							splistItem2["RequestType"] = SPEWSApprovalManager.RequestType.None.ToString();
							RequestStatus requestStatus = this.ModifyDistributionGroupInAD(splistItem2);
							splistItem["Alias"] = splistItem2["Alias"];
							splistItem["Title"] = splistItem2["Title"];
							splistItem["Description"] = splistItem2["Description"];
							splistItem["ContactCN"] = splistItem2["ContactCN"];
							splistItem["Flags"] = splistItem2["Flags"];
							splistItem.Update();
							splistItem.ModerationInformation.Status = SPModerationStatusType.Approved;
							splistItem.Update();
							requestResponse.JobStatus = requestStatus;
							requestResponse2 = requestResponse;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPEWSUtil.LogException("SPEWSApprovalManager::ModifyDistributionGroup", ex);
				requestResponse.JobStatus = RequestStatus.InternalError;
				requestResponse2 = requestResponse;
			}
			return requestResponse2;
		}

		// Token: 0x06010F12 RID: 69394 RVA: 0x00690E54 File Offset: 0x0068F054
		internal RequestStatus ExecuteJobInAD(int listItemID)
		{
			SPListItem itemById = this.ApprovalList.GetItemById(listItemID);
			string text = itemById["Alias"].ToString();
			if (string.Compare(itemById["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				RequestStatus requestStatus = this.CreateDistributionGroupInAD(itemById);
				itemById.Update();
				if (requestStatus == RequestStatus.Success)
				{
					itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
					itemById.Update();
				}
				return requestStatus;
			}
			if (string.Compare(itemById["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Delete.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				RequestStatus requestStatus2 = this.DeleteDistributionGroupInAD(itemById);
				itemById.Update();
				if (requestStatus2 == RequestStatus.Success)
				{
					SPListItemCollection listItemsByAlias = this.GetListItemsByAlias(text, false);
					SPListItem splistItem = this.FindListItem(text, listItemsByAlias);
					if (splistItem == null)
					{
						return RequestStatus.InvalidArgument;
					}
					splistItem.Delete();
					itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
					itemById.Update();
				}
				return requestStatus2;
			}
			if (string.Compare(itemById["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Rename.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				RequestStatus requestStatus3 = this.RenameDistributionGroupInAD(itemById);
				itemById.Update();
				if (requestStatus3 == RequestStatus.Success)
				{
					SPListItemCollection listItemsByAlias2 = this.GetListItemsByAlias(text, false);
					SPListItem splistItem2 = this.FindListItem(text, listItemsByAlias2);
					if (splistItem2 == null)
					{
						return RequestStatus.InvalidArgument;
					}
					splistItem2["Alias"] = itemById["NewAlias"].ToString();
					splistItem2.Update();
					splistItem2.ModerationInformation.Status = SPModerationStatusType.Approved;
					splistItem2.Update();
					itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
					itemById.Update();
				}
				return requestStatus3;
			}
			if (string.Compare(itemById["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Modify.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				RequestStatus requestStatus4 = this.ModifyDistributionGroupInAD(itemById);
				itemById.Update();
				if (requestStatus4 == RequestStatus.Success)
				{
					SPListItemCollection listItemsByAlias3 = this.GetListItemsByAlias(text, false);
					SPListItem splistItem3 = this.FindListItem(text, listItemsByAlias3);
					if (splistItem3 == null)
					{
						return RequestStatus.InvalidArgument;
					}
					splistItem3["Alias"] = itemById["Alias"];
					splistItem3["Title"] = itemById["Title"];
					splistItem3["Description"] = itemById["Description"];
					splistItem3["ContactCN"] = itemById["ContactCN"];
					splistItem3.Update();
					splistItem3.ModerationInformation.Status = SPModerationStatusType.Approved;
					splistItem3.Update();
					itemById.ModerationInformation.Status = SPModerationStatusType.Approved;
					itemById.Update();
				}
				return requestStatus4;
			}
			itemById["JobStatus"] = SPEWSApprovalManager.JobStatus.Error.ToString();
			itemById.Update();
			return RequestStatus.InternalError;
		}

		// Token: 0x06010F13 RID: 69395 RVA: 0x006910D0 File Offset: 0x0068F2D0
		internal RequestResponse GetJobStatus(int JobID)
		{
			RequestResponse requestResponse = new RequestResponse();
			if (JobID <= 0)
			{
				requestResponse.JobID = JobID;
				requestResponse.JobStatus = RequestStatus.InvalidArgument;
				return requestResponse;
			}
			SPListItem itemById = this.ApprovalList.GetItemById(JobID);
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
			if (string.Compare(itemById["JobStatus"].ToString(), SPEWSApprovalManager.JobStatus.PendingApproval.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				requestResponse.JobStatus = RequestStatus.PendingApproval;
				return requestResponse;
			}
			if (string.Compare(itemById["JobStatus"].ToString(), SPEWSApprovalManager.JobStatus.Success.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.Compare(itemById["RequestType"].ToString(), SPEWSApprovalManager.RequestType.Create.ToString(), StringComparison.OrdinalIgnoreCase) != 0)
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

		// Token: 0x06010F14 RID: 69396 RVA: 0x00691244 File Offset: 0x0068F444
		internal RequestStatus AdminForceDelete(int Id)
		{
			if (Id <= 0)
			{
				return RequestStatus.InvalidArgument;
			}
			SPListItem itemById = this.ApprovalList.GetItemById(Id);
			RequestStatus requestStatus = this.DeleteDistributionGroupInAD(itemById);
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

		// Token: 0x0400AD95 RID: 44437
		private const string ALIAS_LIST_FIELD_NAME = "Alias";

		// Token: 0x0400AD96 RID: 44438
		private const string TITLE_LIST_FIELD_NAME = "Title";

		// Token: 0x0400AD97 RID: 44439
		private const string DESC_LIST_FIELD_NAME = "Description";

		// Token: 0x0400AD98 RID: 44440
		private const string CONTACT_LIST_FIELD_NAME = "ContactCN";

		// Token: 0x0400AD99 RID: 44441
		private const string JUST_LIST_FIELD_NAME = "Justification";

		// Token: 0x0400AD9A RID: 44442
		private const string OEMAIL_LIST_FIELD_NAME = "OwnerEmail";

		// Token: 0x0400AD9B RID: 44443
		private const string REQTYPE_LIST_FIELD_NAME = "RequestType";

		// Token: 0x0400AD9C RID: 44444
		private const string JOBSTAT_LIST_FIELD_NAME = "JobStatus";

		// Token: 0x0400AD9D RID: 44445
		private const string JOBID_LIST_FIELD_NAME = "JobID";

		// Token: 0x0400AD9E RID: 44446
		private const string MODSTAT_LIST_FIELD_NAME = "_ModerationStatus";

		// Token: 0x0400AD9F RID: 44447
		private const string NEWALIAS_LIST_FIELD_NAME = "NewAlias";

		// Token: 0x0400ADA0 RID: 44448
		private const string MODCOM_LIST_FIELD_NAME = "_ModerationComments";

		// Token: 0x0400ADA1 RID: 44449
		private const string FLAGS_LIST_FIELD_NAME = "Flags";

		// Token: 0x0400ADA2 RID: 44450
		private const string ERRORCODE_LIST_FIELD_NAME = "ErrorCode";

		// Token: 0x0400ADA3 RID: 44451
		private const string EMAILWEBSERVICE_CREATEAPPROVAL_KEY = "EmailWebService_CreateApproval";

		// Token: 0x0400ADA4 RID: 44452
		private const string EMAILWEBSERVICE_DELETEAPPROVAL_KEY = "EmailWebService_DeleteApproval";

		// Token: 0x0400ADA5 RID: 44453
		private const string EMAILWEBSERVICE_RENAMEAPPROVAL_KEY = "EmailWebService_RenameApproval";

		// Token: 0x0400ADA6 RID: 44454
		private const string EMAILWEBSERVICE_MODIFYAPPROVAL_KEY = "EmailWebService_ModifyApproval";

		// Token: 0x0400ADA7 RID: 44455
		private SPList mApprovalList;

		// Token: 0x02001A66 RID: 6758
		private enum RequestType
		{
			// Token: 0x0400ADA9 RID: 44457
			Create,
			// Token: 0x0400ADAA RID: 44458
			Modify,
			// Token: 0x0400ADAB RID: 44459
			Delete,
			// Token: 0x0400ADAC RID: 44460
			Rename,
			// Token: 0x0400ADAD RID: 44461
			None
		}

		// Token: 0x02001A67 RID: 6759
		private enum JobStatus
		{
			// Token: 0x0400ADAF RID: 44463
			PendingApproval,
			// Token: 0x0400ADB0 RID: 44464
			Success,
			// Token: 0x0400ADB1 RID: 44465
			Error
		}
	}
}
