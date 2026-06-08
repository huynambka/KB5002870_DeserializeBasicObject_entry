using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectWebPage : SelectPage
{
	protected const string URL_COLUMN_NAME = "Url";

	protected DetailsView DvSite;

	protected Label LabelErrorMessage;

	protected TextBox TxtUrlSearch;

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

	protected override string Key => "WebId";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected void SearchClick(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(TxtUrlSearch.Text))
		{
			Guid bestMatchWebId;
			int webOffset = GetWebOffset(TxtUrlSearch.Text, SiteId, out bestMatchWebId);
			if (bestMatchWebId != Guid.Empty)
			{
				GvItems.Sort("Url", SortDirection.Ascending);
				GvItems.PageIndex = webOffset / GvItems.PageSize;
				GvItems.SelectedIndex = webOffset % GvItems.PageSize;
			}
			else
			{
				GvItems.SelectedIndex = -1;
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(string.Format(AdminUtil.GetResource("SiteNotFoundInSearch"), TxtUrlSearch.Text));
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
			TxtUrlSearch.Text = string.Empty;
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

	internal int GetWebOffset(string pathSearch, Guid siteId, out Guid bestMatchWebId)
	{
		bestMatchWebId = Guid.Empty;
		if (siteId == Guid.Empty)
		{
			return 0;
		}
		if (!string.IsNullOrEmpty(pathSearch) && pathSearch[0] == '/')
		{
			pathSearch = pathSearch.Substring(1);
		}
		SPContentDatabase contentDatabase = UnattachedDbSelectPage.GetContentDatabase(Context.Request, SiteId);
		SqlParameter sqlParameter = default(SqlParameter);
		SqlParameter sqlParameter2 = default(SqlParameter);
		SPSqlCommand val = SPStoredProceduresContent.proc_GetWebBestMatch((Guid?)siteId, pathSearch, ref sqlParameter, ref sqlParameter2);
		try
		{
			((SPDatabase)contentDatabase).SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val));
			bestMatchWebId = ((sqlParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter.Value));
			return (int)sqlParameter2.Value;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
