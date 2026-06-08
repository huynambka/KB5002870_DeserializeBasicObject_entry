using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.ReputationModel;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(Name = "CommunityModeration", ServerTypeId = "{2007E496-DB6F-4808-A8BF-9EB98EB6D0F3}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class CommunityModeration
{
	[ClientCallable]
	public static int ReportAbuse(string listID, int itemID, string comment)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		SPListItem val = CommunityUtils.TryGetItem(listID, itemID);
		if (val != null)
		{
			return ReportAbuse(val, comment);
		}
		throw new SPException(StringResourceManager.GetString((LocStringId)8110));
	}

	[ClientCallable]
	public static void ApproveReportedItems(string listID, string itemIDs)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!CommunityUtils.HasModeratorRights())
		{
			throw new SecurityException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
		}
		SPWeb web = SPContext.Current.Web;
		string[] array = itemIDs.Split(',');
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (int.TryParse(s, out var result))
			{
				list.Add(result);
				continue;
			}
			throw new SPException(StringResourceManager.GetString((LocStringId)8110));
		}
		DeleteAbuseReports(web, new Guid(listID), list, clearAbuseReportsFields: true);
	}

	internal static void DeleteAbuseReports(SPWeb web, Guid listId, List<int> discussionItemIds, bool clearAbuseReportsFields = false)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					SPList communityList = FunctionalityEnablers.GetCommunityList(val2, FunctionalityEnablers.CommunityListType.AbuseReportsList);
					SPList val3 = val2.Lists[listId];
					if (val3 != null && communityList != null)
					{
						foreach (int discussionItemId in discussionItemIds)
						{
							SPListItem itemById = val3.GetItemById(discussionItemId);
							if (itemById != null)
							{
								StringBuilder stringBuilder = new StringBuilder();
								object obj = itemById[CommunitiesConstants.AbuseReports_Lookup_FieldId];
								SPFieldLookupValueCollection val4 = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
								foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val4)
								{
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<Method>\r\n                <SetList Scope=\"Request\">{0}</SetList>\r\n                <SetVar Name=\"ID\">{1}</SetVar>\r\n                <SetVar Name=\"Cmd\">Delete</SetVar>\r\n              </Method>", new object[2]
									{
										communityList.ID,
										item.LookupId.ToString(CultureInfo.InvariantCulture)
									}));
								}
								string text = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch>{0}</Batch>", new object[1] { stringBuilder.ToString() });
								val2.ProcessBatchData(text);
								if (clearAbuseReportsFields)
								{
									itemById[CommunitiesConstants.AbuseReports_Count_FieldId] = 0;
									itemById[CommunitiesConstants.AbuseReports_Lookup_FieldId] = (object)new SPFieldLookupValueCollection();
									itemById.SystemUpdate();
								}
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
	}

	internal static int ReportAbuse(SPListItem discussionItem, string comment)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (discussionItem == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8112));
		}
		SPContext val = SPContext.Current;
		if (val == null)
		{
			val = SPContext.GetContext(discussionItem.ParentList.ParentWeb);
		}
		SPWeb web = val.Web;
		VerifyReportAbuse(web, discussionItem);
		int abuseReportsCount = 0;
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.AbuseReportsList);
		if (communityList != null)
		{
			SPListItem abuseReportItem = GetAbuseReportForUser(communityList, discussionItem, web.CurrentUser);
			if (abuseReportItem != null)
			{
				abuseReportItem[CommunitiesConstants.AbuseReports_Comments_FieldId] = comment;
				((SPItem)abuseReportItem).Update();
			}
			else
			{
				abuseReportItem = GetAbuseReportForUser(communityList, discussionItem, web.CurrentUser);
				if (abuseReportItem == null)
				{
					abuseReportItem = communityList.AddItem();
					abuseReportItem[CommunitiesConstants.AbuseReports_Comments_FieldId] = comment;
					abuseReportItem[CommunitiesConstants.AbuseReports_Reporter_FieldId] = ((SPMember)web.CurrentUser).ID.ToString(CultureInfo.InvariantCulture);
					abuseReportItem[CommunitiesConstants.AbuseReports_DiscussionItemId_FieldId] = ((SPItem)discussionItem).ID;
					((SPItem)abuseReportItem).Update();
					ElevatedPrivilegesHelper.RunElevated(discussionItem, checked(delegate
					{
						//IL_004e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0054: Expected O, but got Unknown
						if (discussionItem != null)
						{
							object obj = discussionItem[CommunitiesConstants.AbuseReports_Lookup_FieldId];
							SPFieldLookupValueCollection val2 = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
							SPFieldLookupValue item = new SPFieldLookupValue(((SPItem)abuseReportItem).ID, ((SPItem)abuseReportItem).ID.ToString(CultureInfo.InvariantCulture));
							((List<SPFieldLookupValue>)(object)val2).Add(item);
							discussionItem[CommunitiesConstants.AbuseReports_Lookup_FieldId] = val2;
							object obj2 = discussionItem[CommunitiesConstants.AbuseReports_Count_FieldId];
							if (obj2 != null)
							{
								abuseReportsCount = BaseCommunityEventHandler.ParseAsInt(obj2);
							}
							abuseReportsCount++;
							discussionItem[CommunitiesConstants.AbuseReports_Count_FieldId] = abuseReportsCount;
							discussionItem.SystemUpdate();
						}
					}));
				}
			}
		}
		return abuseReportsCount;
	}

	private static void VerifyReportAbuse(SPWeb web, SPListItem item)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!CommunityUtils.IsReportAbuseEnabled(web))
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8177));
		}
		if (!((SPItem)item).Fields.Contains(CommunitiesConstants.AbuseReports_Count_FieldId) || !((SPItem)item).Fields.Contains(CommunitiesConstants.AbuseReports_Lookup_FieldId))
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8120));
		}
	}

	private static SPListItem GetAbuseReportForUser(SPList abuseReportsList, SPListItem discussionItem, SPUser user)
	{
		//IL_00c6: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		SPListItem result = null;
		string internalName = abuseReportsList.Fields[CommunitiesConstants.AbuseReports_Reporter_FieldId].InternalName;
		string internalName2 = abuseReportsList.Fields[CommunitiesConstants.AbuseReports_DiscussionItemId_FieldId].InternalName;
		string text = ((user != null) ? ((SPMember)user).ID.ToString(CultureInfo.InvariantCulture) : string.Empty);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.Query = string.Format(CultureInfo.InvariantCulture, CommunitiesConstants.camlWhereClause2, internalName, "Text", text, internalName2, "Number", ((SPItem)discussionItem).ID.ToString(CultureInfo.InvariantCulture));
		SPListItemCollection val2 = null;
		try
		{
			val2 = abuseReportsList.GetItems(val);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(895105u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "Exception while trying to get abuse report from abuse reports list {0}.", ((Exception)(object)ex2).Message);
		}
		if (val2 != null && ((SPBaseCollection)val2).Count > 0)
		{
			result = val2[0];
		}
		return result;
	}
}
