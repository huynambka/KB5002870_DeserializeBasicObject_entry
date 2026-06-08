using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectPage : GlobalAdminPageBase
{
	protected GridView GvItems;

	protected ToolBar PagingToolBar;

	protected PlaceHolder TopLinePlaceHolder;

	private int m_previousSelectionIndex = -1;

	protected virtual string Key => "ItemId";

	protected virtual string IdDataKeyName => null;

	protected virtual string CookieCurrentId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected void RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType != DataControlRowType.DataRow)
		{
			return;
		}
		int rowIndex = e.Row.RowIndex;
		string text = ((IdDataKeyName != null) ? GvItems.DataKeys[rowIndex].Values[IdDataKeyName].ToString() : GvItems.DataKeys[rowIndex].Value.ToString());
		if (!base.IsPostBack)
		{
			string text2 = SPRequestParameterUtility.GetValue<string>(base.Request, Key);
			if (text2 == null)
			{
				text2 = CookieCurrentId;
			}
			string text3 = GvItems.DataKeys[rowIndex].Value.ToString();
			if (SPUtility.StsCompareStrings(text3, text2))
			{
				m_previousSelectionIndex = rowIndex;
				e.Row.Cells[0].Controls.Add(new LiteralControl("<label class='ms-hidden'>" + SPResource.GetString("CurrentlySelected", new object[0]) + "</label>"));
			}
		}
		((LinkButton)e.Row.Cells[0].Controls[0]).Attributes["name"] = SPHttpUtility.HtmlEncode("select" + text);
	}

	protected void GridViewDataBound(object sender, EventArgs e)
	{
		if (m_previousSelectionIndex >= 0)
		{
			GvItems.SelectedIndex = m_previousSelectionIndex;
		}
		if (PagingToolBar != null)
		{
			((Control)(object)PagingToolBar).Visible = GvItems != null && (GvItems.PageIndex > 0 || GvItems.PageIndex < GvItems.PageCount - 1);
			if (TopLinePlaceHolder != null)
			{
				TopLinePlaceHolder.Visible = !((Control)(object)PagingToolBar).Visible;
			}
		}
	}

	protected void ReturnSelectionClick(object sender, EventArgs e)
	{
		string text = (string)GvItems.SelectedValue;
		if (text != null)
		{
			CookieCurrentId = text;
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "ReturnSelectionPage");
			if (!string.IsNullOrEmpty(value))
			{
				value = SPUtilityInternal.AppendQueryStringParameterToUrl(value, Key, text);
				SPUtility.Redirect(value, (SPRedirectFlags)0, Context);
			}
			SPPageContentManager.RegisterStartupScript(Page, typeof(Page), "SelectionMade", "_spReturnSelection('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');");
		}
	}

	protected void ReturnSelectionCancelButtonClick(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "ReturnSelectionPage");
		if (!string.IsNullOrEmpty(value))
		{
			SPUtility.Redirect(value, (SPRedirectFlags)0, Context);
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(Page), "CloseWindow", "window.close();");
	}
}
