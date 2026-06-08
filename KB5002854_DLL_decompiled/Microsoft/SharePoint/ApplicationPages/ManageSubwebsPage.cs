using System;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageSubwebsPage : WebAdminPageBase
{
	internal enum ViewType
	{
		all,
		subwebs,
		dws,
		mws
	}

	private ViewType m_view;

	private string m_strWebType;

	protected Repeater MainList;

	protected Repeater MWSList;

	protected Repeater DWSList;

	protected Label MainEmptyText;

	protected Label MWSEmptyText;

	protected Label DWSEmptyText;

	protected Label MainTitle;

	protected Label PageDescription;

	protected PlaceHolder SectionActions;

	protected ToolBarButton ManageWorkspace;

	protected string strFolderUrl;

	internal static string[] DataColumns = new string[9] { "Name", "UrlEncodedName", "FullAccessUrl", "Title", "Description", "DeleteLink", "TimeLastModified", "ImageUrl", "ImageAlt" };

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)8388608;

	internal void InitDataTable(ref DataTable dt)
	{
		dt = new DataTable();
		string[] dataColumns = DataColumns;
		foreach (string columnName in dataColumns)
		{
			dt.Columns.Add(new DataColumn(columnName, typeof(string)));
		}
	}

	internal string GetWebTypeText(ViewType viewType)
	{
		string text = "Subwebs";
		switch (viewType)
		{
		case ViewType.mws:
			text = "MeetingWorkspaces";
			break;
		case ViewType.dws:
			text = "DocumentWorkspaces";
			break;
		}
		return SPResource.GetString(text, new object[0]);
	}

	internal string GetEmptyText(ViewType viewType)
	{
		return SPResource.GetString("NoWebsText", new object[1] { GetWebTypeText(viewType) });
	}

	private void UpdateSubwebList()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		DataTable dt = null;
		DataTable dt2 = null;
		DataTable dt3 = null;
		InitDataTable(ref dt);
		if (m_view == ViewType.all)
		{
			InitDataTable(ref dt2);
			InitDataTable(ref dt3);
		}
		SPWebCollection val = ((m_view == ViewType.mws) ? ((UnsecuredLayoutsPageBase)this).Web.GetSubwebsForCurrentUser(2) : ((m_view != ViewType.dws) ? ((UnsecuredLayoutsPageBase)this).Web.GetSubwebsForCurrentUser() : ((UnsecuredLayoutsPageBase)this).Web.GetSubwebsForCurrentUser(1, (short)2)));
		DateTime utcNow = DateTime.UtcNow;
		foreach (SPWeb item in (SPBaseCollection)val)
		{
			SPWeb val2 = item;
			if (val2.IsAppWeb)
			{
				continue;
			}
			DataTable dataTable = dt;
			bool flag = val2.WebTemplateId == 1 && val2.Configuration == 2;
			bool flag2 = val2.WebTemplateId == 2;
			if (m_view == ViewType.all)
			{
				if (flag)
				{
					dataTable = dt3;
				}
				else if (flag2)
				{
					dataTable = dt2;
				}
			}
			if (m_view != ViewType.subwebs || (!flag2 && !flag))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = SPHttpUtility.HtmlEncode(val2.Name);
				dataRow["UrlEncodedName"] = SPHttpUtility.UrlKeyValueEncode(val2.Name);
				dataRow["FullAccessUrl"] = SPHttpUtility.UrlPathEncode(val2.Url + "/", true);
				dataRow["Description"] = SPHttpUtility.HtmlEncode(val2.Description);
				dataRow["TimeLastModified"] = SPHttpUtility.HtmlEncode(SPUtility.TimeDeltaAsString(val2.LastItemUserModifiedDate, utcNow));
				Pair pair = SPUtility.MapWebToIcon(val2);
				dataRow["ImageUrl"] = (string)pair.First;
				dataRow["ImageAlt"] = (string)pair.Second;
				string text = val2.Title;
				if (text.Length == 0)
				{
					text = val2.Url;
				}
				if (35 < text.Length)
				{
					text = text.Substring(0, 32) + "...";
				}
				else if (text.Length == 0)
				{
					text = "...";
				}
				dataRow["Title"] = SPHttpUtility.HtmlEncode(text);
				if (val2.UserIsWebAdmin)
				{
					dataRow["DeleteLink"] = "<a id='delete" + dataRow["Name"].ToString() + "' href=\"deleteweb.aspx?Subweb=" + dataRow["UrlEncodedName"].ToString() + "&view=" + SPHttpUtility.NoEncode(m_strWebType) + "\"><img alt=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("DeleteTooltip", new object[0])) + "\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif\" border=0></a>";
				}
				else
				{
					dataRow["DeleteLink"] = string.Empty;
				}
				dataTable.Rows.Add(dataRow);
			}
		}
		MainList.DataSource = dt;
		MainList.DataBind();
		MainTitle.Text = SPHttpUtility.HtmlEncode(GetWebTypeText(m_view));
		if (dt.Rows.Count == 0)
		{
			MainEmptyText.Text = SPHttpUtility.HtmlEncode(GetEmptyText(m_view));
		}
		if (m_view == ViewType.all)
		{
			MWSList.DataSource = dt2;
			MWSList.DataBind();
			if (dt2.Rows.Count == 0)
			{
				MWSEmptyText.Text = SPHttpUtility.HtmlEncode(GetEmptyText(ViewType.mws));
			}
			DWSList.DataSource = dt3;
			DWSList.DataBind();
			if (dt3.Rows.Count == 0)
			{
				DWSEmptyText.Text = SPHttpUtility.HtmlEncode(GetEmptyText(ViewType.dws));
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			string text = null;
			m_strWebType = SPRequestParameterUtility.GetValue(((Page)(object)this).Request, "View", new string[4] { "sites", "dws", "mws", "all" }, StringComparison.OrdinalIgnoreCase);
			if (m_strWebType == "sites")
			{
				m_view = ViewType.subwebs;
				text = "SubwebsViewDesc";
			}
			else if (m_strWebType == "dws")
			{
				m_view = ViewType.dws;
				text = "DWSViewDesc";
			}
			else if (m_strWebType == "mws")
			{
				m_view = ViewType.mws;
				text = "MWSViewDesc";
			}
			else
			{
				m_strWebType = "all";
				m_view = ViewType.all;
				text = "AllWebsViewDesc";
			}
			PageDescription.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(text, new object[0]));
			((Control)(object)ManageWorkspace).Visible = ((UnsecuredLayoutsPageBase)this).Web.UserIsWebAdmin && ((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions;
			UpdateSubwebList();
			strFolderUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
		}
	}
}
