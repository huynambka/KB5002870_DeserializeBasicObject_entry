using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewContentDBPage : GlobalAdminPageBase
{
	protected Label LabelErrorMessage;

	protected Button BtnSubmit;

	protected TextBox TxtWarnSiteCount;

	protected TextBox TxtMaxSiteCount;

	protected ValidationSummary ValSummary;

	protected RequiredFieldValidator ValWarnSiteCount;

	protected RequiredFieldValidator ValMaxSiteCount;

	protected ContentDatabaseSection ContentDatabaseSection;

	protected WebApplicationSelector Selector;

	public override string PageToRedirectOnCancel => Selector.AppendWebApplicationIdToUrl("/_admin/cntdbadm.aspx");

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			TxtWarnSiteCount.Text = 2000.ToString(CultureInfo.InvariantCulture);
			TxtMaxSiteCount.Text = 5000.ToString(CultureInfo.InvariantCulture);
			ContentDatabaseSection.DatabaseName = base.DefaultContentDatabaseName;
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		BtnSubmit.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (base.IsValid)
		{
			SPLongOperation val = new SPLongOperation((Page)this);
			val.Begin();
			SPContentDatabaseCollection contentDatabases = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ContentDatabases;
			string text = ContentDatabaseSection.DatabaseServer;
			string failoverDatabaseServer = ContentDatabaseSection.FailoverDatabaseServer;
			string text2 = ContentDatabaseSection.DatabaseUserName;
			string text3 = ContentDatabaseSection.DatabasePassword;
			if (string.IsNullOrEmpty(text))
			{
				text = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = null;
			}
			if (string.IsNullOrEmpty(text3))
			{
				text3 = null;
			}
			int num = 0;
			SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)currentItem && currentItem.UseLatestDatabaseSchema)
			{
				num |= 0x80;
			}
			SPContentDatabase val2 = contentDatabases.Add(text, ContentDatabaseSection.DatabaseName, text2, text3, int.Parse(TxtWarnSiteCount.Text.Trim()), int.Parse(TxtMaxSiteCount.Text.Trim()), 0, true, Guid.Empty, num);
			if (!string.IsNullOrEmpty(failoverDatabaseServer))
			{
				((SPDatabase)val2).AddFailoverServiceInstance(failoverDatabaseServer);
			}
			val2.SearchServiceInstance = (SPServiceInstance)(object)ContentDatabaseSection.SearchServiceInstance;
			((SPPersistedObject)val2).Update();
			val.End(Selector.AppendWebApplicationIdToUrl("/_admin/cntdbadm.aspx"), (SPRedirectFlags)1, Context, (string)null);
		}
	}
}
