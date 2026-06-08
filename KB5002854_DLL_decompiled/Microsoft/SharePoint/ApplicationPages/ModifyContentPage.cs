using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ModifyContentPage : WebAdminPageBase
{
	protected Repeater RptListOfLists;

	private void UpdateListOfLists()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Href", typeof(string)));
		string text = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		string text2 = text;
		text = text + SPUtility.ContextLayoutsFolder + "/ListEdit.aspx?List=";
		text2 = text2 + SPUtility.ContextLayoutsFolder + "/SurvEdit.aspx?List=";
		foreach (SPList item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.Lists)
		{
			SPList val = item;
			if (!val.Hidden)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Title"] = SPHttpUtility.HtmlEncode(val.Title);
				if ((int)val.BaseType == 4)
				{
					dataRow["Href"] = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2 + val.ID.ToString("B").ToUpper(), true));
				}
				else
				{
					dataRow["Href"] = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text + val.ID.ToString("B").ToUpper(), true));
				}
				dataTable.Rows.Add(dataRow);
			}
		}
		RptListOfLists.DataSource = dataTable;
		RptListOfLists.DataBind();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			UpdateListOfLists();
		}
	}
}
