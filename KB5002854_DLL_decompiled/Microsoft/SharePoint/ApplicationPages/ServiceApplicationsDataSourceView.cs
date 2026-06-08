using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ServiceApplicationsDataSourceView : DataTableDataSourceView
{
	internal const string ManageCommandName = "manage";

	internal const string DeleteCommandName = "delete";

	internal const string PropertiesCommandName = "edit";

	internal const string PublishCommandName = "publish";

	internal const string AdministratorsCommandName = "admins";

	internal const string PermissionsCommandName = "perms";

	protected override string[] ColumnNames => new string[11]
	{
		"Id", "Name", "TypeName", "Status", "Indent", "manage", "delete", "edit", "publish", "admins",
		"perms"
	};

	public ServiceApplicationsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			return;
		}
		bool flag = local.CurrentUserIsAdministrator();
		SortedList<string, SPServiceApplication> sortedList = new SortedList<string, SPServiceApplication>(StringComparer.CurrentCultureIgnoreCase);
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
			{
				try
				{
					if (flag || item2.InternalCheckAdministrationAccess((SPCentralAdministrationRights)72057594037927936L))
					{
						sortedList.Add(GetObjectLookupKey((SPPersistedObject)(object)item2), item2);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1664643686u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add service application '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
					{
						((SPPersistedObject)item2).Name,
						((SPPersistedObject)item2).Id,
						((object)item2).GetType().FullName,
						ex.ToString()
					});
				}
			}
		}
		SortedList<string, SPServiceApplicationProxy> sortedList2 = new SortedList<string, SPServiceApplicationProxy>(StringComparer.CurrentCultureIgnoreCase);
		if (flag)
		{
			foreach (SPServiceProxy item3 in (SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies)
			{
				foreach (SPServiceApplicationProxy item4 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)item3.ApplicationProxies)
				{
					try
					{
						sortedList2.Add(GetObjectLookupKey((SPPersistedObject)(object)item4), item4);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1664643687u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add service application proxy '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
						{
							((SPPersistedObject)item4).Name,
							((SPPersistedObject)item4).Id,
							((object)item4).GetType().FullName,
							ex2.ToString()
						});
					}
				}
			}
		}
		foreach (SPServiceApplication value in sortedList.Values)
		{
			table.Rows.Add(GetRowFromApplication(table, value));
			List<SPServiceApplicationProxy> list = new List<SPServiceApplicationProxy>();
			foreach (SPServiceApplicationProxy value2 in sortedList2.Values)
			{
				bool flag2 = false;
				try
				{
					flag2 = value.IsConnected(value2);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1664643688u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed connected service application '{0}' ({1}) of type '{2}' test for proxy '{3}' ({4}) of type '{5}' (skipping). Exception: {6}", new object[7]
					{
						((SPPersistedObject)value).Name,
						((SPPersistedObject)value).Id,
						((object)value).GetType().FullName,
						((SPPersistedObject)value2).Name,
						((SPPersistedObject)value2).Id,
						((object)value2).GetType().FullName,
						ex3.ToString()
					});
				}
				if (flag2)
				{
					list.Add(value2);
				}
			}
			foreach (SPServiceApplicationProxy item5 in list)
			{
				table.Rows.Add(GetRowFromApplicationProxy(table, item5, indent: true));
				sortedList2.Remove(GetObjectLookupKey((SPPersistedObject)(object)item5));
			}
		}
		foreach (SPServiceApplicationProxy value3 in sortedList2.Values)
		{
			table.Rows.Add(GetRowFromApplicationProxy(table, value3, indent: false));
		}
	}

	private static DataRow GetRowFromApplication(DataTable table, SPServiceApplication serviceApplication)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = table.NewRow();
		dataRow["Id"] = ((SPPersistedObject)serviceApplication).Id.ToString("N");
		string text;
		try
		{
			text = SPAdministrationLink.GetUrl(serviceApplication.ManageLink);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1664643689u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add Manage Url for service application '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)serviceApplication).Name,
				((SPPersistedObject)serviceApplication).Id,
				((object)serviceApplication).GetType().FullName,
				ex.ToString()
			});
			text = null;
		}
		string text2;
		try
		{
			text2 = ((SPPersistedObject)serviceApplication).DisplayName;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1664643690u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add DisplayName for service application '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)serviceApplication).Name,
				((SPPersistedObject)serviceApplication).Id,
				((object)serviceApplication).GetType().FullName,
				ex2.ToString()
			});
			text2 = ((SPPersistedObject)serviceApplication).Id.ToString();
		}
		if (text != null)
		{
			dataRow["Name"] = "<a href=\"" + SPHttpUtility.HtmlEncode(text) + "\" onclick=\"window.location.href='" + SPHttpUtility.HtmlEncode(text) + "';\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		}
		else
		{
			dataRow["Name"] = "<a tabindex=\"0\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		}
		try
		{
			dataRow["TypeName"] = ((SPPersistedObject)serviceApplication).TypeName;
			dataRow["Status"] = AdminUtil.GetStatusDisplayName(((SPPersistedObject)serviceApplication).Status);
			dataRow["manage"] = text;
			dataRow["delete"] = true;
			dataRow["edit"] = SPAdministrationLink.GetUrl(serviceApplication.PropertiesLink);
			dataRow["publish"] = serviceApplication is ISharedServiceApplication;
			dataRow["admins"] = text != null;
			dataRow["perms"] = SPAdministrationLink.GetUrl(serviceApplication.PermissionsLink);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1664643691u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add details for service application '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)serviceApplication).Name,
				((SPPersistedObject)serviceApplication).Id,
				((object)serviceApplication).GetType().FullName,
				ex3.ToString()
			});
		}
		return dataRow;
	}

	private static DataRow GetRowFromApplicationProxy(DataTable table, SPServiceApplicationProxy applicationProxy, bool indent)
	{
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = table.NewRow();
		dataRow["Id"] = ((SPPersistedObject)applicationProxy).Id.ToString("N");
		string text;
		try
		{
			text = SPAdministrationLink.GetUrl(applicationProxy.ManageLink);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1664643692u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add Manage Url for service application proxy '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)applicationProxy).Name,
				((SPPersistedObject)applicationProxy).Id,
				((object)applicationProxy).GetType().FullName,
				ex.ToString()
			});
			text = null;
		}
		string text2;
		try
		{
			text2 = ((SPPersistedObject)applicationProxy).DisplayName;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1664643693u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add DisplayName for service application proxy '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)applicationProxy).Name,
				((SPPersistedObject)applicationProxy).Id,
				((object)applicationProxy).GetType().FullName,
				ex2.ToString()
			});
			text2 = ((SPPersistedObject)applicationProxy).Id.ToString();
		}
		if (text != null)
		{
			dataRow["Name"] = "<a href=\"" + SPHttpUtility.HtmlEncode(text) + "\" onclick=\"window.location.href='" + SPHttpUtility.HtmlEncode(text) + "';\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		}
		else
		{
			dataRow["Name"] = "<a tabindex=\"0\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		}
		try
		{
			dataRow["Indent"] = indent.ToString();
			dataRow["TypeName"] = ((SPPersistedObject)applicationProxy).TypeName;
			dataRow["Status"] = AdminUtil.GetStatusDisplayName(((SPPersistedObject)applicationProxy).Status);
			dataRow["manage"] = text;
			dataRow["delete"] = bool.TrueString;
			dataRow["edit"] = SPAdministrationLink.GetUrl(applicationProxy.PropertiesLink);
			dataRow["publish"] = null;
			dataRow["admins"] = null;
			dataRow["perms"] = null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1664643694u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add details for service application proxy '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
			{
				((SPPersistedObject)applicationProxy).Name,
				((SPPersistedObject)applicationProxy).Id,
				((object)applicationProxy).GetType().FullName,
				ex3.ToString()
			});
		}
		return dataRow;
	}

	private static string GetObjectLookupKey(SPPersistedObject persistedObject)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}_{1}", new object[2]
		{
			persistedObject.DisplayName,
			persistedObject.Id.ToString()
		});
	}
}
