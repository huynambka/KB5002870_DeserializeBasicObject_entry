using System;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationPages;

public class AccReqPersPermDataSource
{
	private SPWeb m_web;

	public AccReqPersPermDataSource(SPWeb web)
	{
		m_web = web;
	}

	public DataView ListRequests(string sortExpression)
	{
		DataTable dataTable = InitDataTableSource();
		GetDataForPendingRequestsForUser(dataTable);
		DataView defaultView = dataTable.DefaultView;
		if (!string.IsNullOrEmpty(sortExpression))
		{
			defaultView.Sort = sortExpression;
		}
		return defaultView;
	}

	private DataTable InitDataTableSource()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add("ItemId", typeof(string));
		dataTable.Columns.Add("User", typeof(string));
		dataTable.Columns.Add("ReqForId", typeof(string));
		dataTable.Columns.Add("Request Date", typeof(string));
		dataTable.Columns.Add("Status", typeof(string));
		dataTable.Columns.Add("RequestedObjectTitle", typeof(string));
		dataTable.Columns.Add("RequestedObjectUrl", typeof(string));
		return dataTable;
	}

	private void GetDataForPendingRequestsForUser(DataTable requestsDataTable)
	{
		//IL_003c: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		try
		{
			SPQuery oQuery = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Expected O, but got Unknown
				SPSite val = new SPSite(SPFarm.Local, new Uri(m_web.Site.Url), true, SPSecurity.GetDefaultUserToken());
				try
				{
					SPWeb val2 = val.OpenWeb(m_web.ServerRelativeUrl);
					try
					{
						SPList val3 = null;
						if (SPAccessRequestsUtility.TryGetAccessRequestList(val2, ref val3))
						{
							SPUser val4 = null;
							try
							{
								val4 = SPContext.Current.Web.CurrentUser;
							}
							catch (SPException)
							{
								throw;
							}
							catch (ArgumentException)
							{
								throw;
							}
							InitSPQuery(val3, val4, out oQuery);
							SPListItemCollection items = val3.GetItems(oQuery);
							{
								foreach (SPListItem item in (SPBaseCollection)items)
								{
									SPListItem val5 = item;
									string text = (string)val5[FieldIds.RequestedForDisplayName];
									int num = (int)val5[FieldIds.RequestedForUserId];
									string text2 = DateTime.SpecifyKind((DateTime)val5[FieldIds.CreatedId], DateTimeKind.Local).ToString("g", CultureInfo.CurrentCulture);
									int num2 = (int)val5[FieldIds.Status];
									string text3 = SPAccessRequestsUtility.IntToStatus[num2];
									string text4 = (string)val5[FieldIds.RequestedObjectTitle];
									string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(val5[FieldIds.RequestedObjectUrl] as string);
									requestsDataTable.Rows.Add(((SPItem)val5).ID, text, num, text2, text3, text4, urlFromFieldUrlValueString);
								}
								return;
							}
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
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(378187u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception while querying access request list for pendingRequestsForUsers: {0}.", new object[1] { ((Exception)(object)ex2).Message });
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(378188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Exception while querying access request list for pendingRequestsForUsers: {0}.", new object[1] { ex3.Message });
		}
	}

	private void InitSPQuery(SPList accReqList, SPUser reqBy, out SPQuery oQuery)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		oQuery = new SPQuery();
		string internalName = accReqList.Fields[FieldIds.Status].InternalName;
		string internalName2 = accReqList.Fields[FieldIds.RequestedByUserId].InternalName;
		string internalName3 = accReqList.Fields[FieldIds.RequestedForUserId].InternalName;
		string internalName4 = accReqList.Fields[FieldIds.RequestedForDisplayName].InternalName;
		string internalName5 = accReqList.Fields[FieldIds.CreatedId].InternalName;
		string internalName6 = accReqList.Fields[FieldIds.IsInvitation].InternalName;
		string internalName7 = accReqList.Fields[FieldIds.RequestedObjectTitle].InternalName;
		string internalName8 = accReqList.Fields[FieldIds.RequestedObjectUrl].InternalName;
		oQuery.RowLimit = 2000u;
		oQuery.ViewFieldsOnly = true;
		oQuery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' /><FieldRef Name='{1}' /><FieldRef Name='{2}' /><FieldRef Name='{3}' /><FieldRef Name='{4}' /><FieldRef Name='{5}' />", internalName5, internalName4, internalName, internalName3, internalName7, internalName8);
		oQuery.Query = string.Format(CultureInfo.InvariantCulture, SPAccessRequestsUtility.GetCAMLWhereClause(3, (string)null), internalName, "Integer", 0, internalName2, "Integer", ((SPMember)reqBy).ID, internalName6, "Boolean", "0");
	}
}
