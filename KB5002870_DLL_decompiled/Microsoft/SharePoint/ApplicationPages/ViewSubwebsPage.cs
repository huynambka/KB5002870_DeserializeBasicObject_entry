using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewSubwebsPage : WebAdminPageBase
{
	protected Repeater RptSubwebList;

	protected Label LabelWebUrl;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)8388608;

	private void UpdateSubwebList()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		bool flag = false;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("FullAccessUrl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		dataTable.Columns.Add(new DataColumn("FullUrlHtmlEncoded", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AdminUrl", typeof(string)));
		SPWebCollection allWebs = ((UnsecuredLayoutsPageBase)this).Web.Site.AllWebs;
		foreach (SPWeb item in (SPBaseCollection)allWebs)
		{
			SPWeb val = item;
			if (!flag && val.IsRootWeb)
			{
				flag = true;
				continue;
			}
			string url = val.Url;
			string text = ((!(((UnsecuredLayoutsPageBase)this).Web.Site.ServerRelativeUrl == "/")) ? val.ServerRelativeUrl.Substring(((UnsecuredLayoutsPageBase)this).Web.Site.ServerRelativeUrl.Length + 1) : val.ServerRelativeUrl.Substring(((UnsecuredLayoutsPageBase)this).Web.Site.ServerRelativeUrl.Length));
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = SPHttpUtility.HtmlEncode(text);
			dataRow["FullAccessUrl"] = SPHttpUtility.UrlPathEncode(url + "/", true);
			dataRow["AdminUrl"] = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(val) + "settings.aspx", true);
			dataRow["FullUrlHtmlEncoded"] = SPHttpUtility.HtmlEncode(url);
			string text2 = val.Title;
			if (35 < text2.Length)
			{
				text2 = text2.Substring(0, 32) + "...";
			}
			else if (text2.Length == 0)
			{
				text2 = "...";
			}
			dataRow["Title"] = SPHttpUtility.HtmlEncode(text2);
			dataTable.Rows.Add(dataRow);
		}
		RptSubwebList.DataSource = dataTable;
		RptSubwebList.DataBind();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		LabelWebUrl.Text = "<a href=\"" + SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.Site.Url, true) + "\">" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Site.Url) + "</a>";
		if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			throw new ArgumentException(SPResource.GetString("CantAccessRootwebResourceBySubwebUrl", new object[0]));
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			UpdateSubwebList();
		}
	}
}
