using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectListPage : SelectPage
{
	protected const string URL_COLUMN_NAME = "Url";

	protected DetailsView DvSite;

	protected Label LabelErrorMessage;

	protected TextBox TxtTitleSearch;

	protected Button BtnOk;

	private bool m_SearchClicked;

	protected override string IdDataKeyName => "Url";

	protected Guid SiteId
	{
		get
		{
			Guid result = Guid.Empty;
			try
			{
				result = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "SiteId").Value;
			}
			catch
			{
			}
			return result;
		}
	}

	protected Guid WebId
	{
		get
		{
			Guid result = Guid.Empty;
			try
			{
				result = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "WebId").Value;
			}
			catch
			{
			}
			return result;
		}
	}

	protected override string Key => "ListId";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected void SearchClick(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(TxtTitleSearch.Text))
		{
			Guid bestMatchListId;
			int listOffset = GetListOffset(TxtTitleSearch.Text, SiteId, WebId, out bestMatchListId);
			if (bestMatchListId != Guid.Empty)
			{
				GvItems.Sort("Url", SortDirection.Ascending);
				GvItems.PageIndex = listOffset / GvItems.PageSize;
				GvItems.SelectedIndex = listOffset % GvItems.PageSize;
			}
			else
			{
				GvItems.SelectedIndex = -1;
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(string.Format(AdminUtil.GetResource("SiteNotFoundInSearch"), TxtTitleSearch.Text));
			}
		}
		else
		{
			GvItems.SelectedIndex = -1;
		}
		m_SearchClicked = true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!m_SearchClicked && base.IsPostBack)
		{
			TxtTitleSearch.Text = string.Empty;
		}
		base.OnPreRender(e);
	}

	protected void OnSiteListDataBound(object sender, EventArgs e)
	{
		if (GvItems.SelectedIndex < 0 && GvItems.Rows.Count > 0)
		{
			GvItems.SelectedIndex = 0;
			BtnOk.Enabled = true;
		}
		DvSite.DataBind();
	}

	internal int GetListOffset(string pathSearch, Guid siteId, Guid webId, out Guid bestMatchListId)
	{
		bestMatchListId = Guid.Empty;
		if (siteId == Guid.Empty || webId == Guid.Empty)
		{
			return 0;
		}
		SPContentDatabase contentDatabase = UnattachedDbSelectPage.GetContentDatabase(Context.Request, SiteId);
		SqlParameter sqlParameter = default(SqlParameter);
		SqlParameter sqlParameter2 = default(SqlParameter);
		SPSqlCommand val = SPStoredProceduresContent.proc_GetListBestMatch((Guid?)webId, pathSearch, ref sqlParameter, ref sqlParameter2);
		try
		{
			((SPDatabase)contentDatabase).SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val));
			bestMatchListId = ((sqlParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter.Value));
			return (int)sqlParameter2.Value;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
