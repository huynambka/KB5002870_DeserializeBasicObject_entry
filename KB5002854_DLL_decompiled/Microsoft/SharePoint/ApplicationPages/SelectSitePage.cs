using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectSitePage : SelectPage
{
	protected const string URL_COLUMN_NAME = "Url";

	protected DetailsView DvSite;

	protected Label LabelErrorMessage;

	protected WebApplicationSelector WebApplicationSelector;

	protected TextBox TxtUrlSearch;

	protected Button BtnOk;

	protected Button BtnCancel;

	private bool m_SearchClicked;

	protected override string IdDataKeyName => "Url";

	protected override string Key => "SiteId";

	protected override void OnLoad(EventArgs e)
	{
		if (!Page.IsPostBack && SPRequestParameterUtility.QueryStringEquals(base.Request, "View", "List", StringComparison.OrdinalIgnoreCase))
		{
			BtnOk.Visible = false;
			BtnCancel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ButtonTextClose", new object[0]));
		}
		bool? value = SPRequestParameterUtility.GetValue<bool?>(Page.Request, "AllowAdministrationWebApplication");
		if (value.HasValue)
		{
			WebApplicationSelector.AllowAdministrationWebApplication = value.Value;
		}
		((Control)(object)WebApplicationSelector).Visible = !UnattachedDbSelectPage.UseContentDatabase(base.Request);
		base.OnLoad(e);
	}

	protected void SearchClick(object sender, EventArgs e)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(TxtUrlSearch.Text) && (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem != (SPPersistedObject)null)
		{
			int num = 0;
			Guid bestMatchSiteId;
			if (UnattachedDbSelectPage.UseContentDatabase(Context.Request))
			{
				SPContentDatabase unattachedContentDatabase = UnattachedDbSelectPage.UnattachedContentDatabase;
				if ((SPPersistedObject)(object)unattachedContentDatabase == (SPPersistedObject)null)
				{
					throw new SPException(SPResource.GetString("UnattachedDBNotFound", new object[0]));
				}
				num = SelectSiteHelper.GetSiteOffsetUnattachedDB(TxtUrlSearch.Text, out bestMatchSiteId, unattachedContentDatabase);
				unattachedContentDatabase.SetUnattachedDatabase(true);
			}
			else
			{
				CollectionType siteCollectionType = (CollectionType)0;
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Mode");
				if (!string.IsNullOrEmpty(value))
				{
					siteCollectionType = (CollectionType)Enum.Parse(typeof(CollectionType), value);
				}
				num = SelectSiteHelper.GetSiteOffset(TxtUrlSearch.Text, ((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem).Id, Guid.Empty, searchAllDatabases: true, SelectSiteHelper.Scope.WebApplication, siteCollectionType, out bestMatchSiteId, out var _, out var _);
			}
			if (bestMatchSiteId != Guid.Empty)
			{
				GvItems.Sort("Url", SortDirection.Ascending);
				GvItems.PageIndex = num / GvItems.PageSize;
				GvItems.SelectedIndex = num % GvItems.PageSize;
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
}
