using System;
using System.IO;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeleteSitePage : ApplicationsManagementPage
{
	protected Label LabelErrorMessage;

	protected Button BtnDelete;

	protected Label LabelWebUrl;

	protected Label LabelWebTitle;

	protected Label LabelWebDescription;

	protected Label LabelMessage;

	protected SiteAdministrationSelector Selector;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (base.GlobalAdmin.AccountCreationModeEnabled)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADMode", new object[0]));
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		if (((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem == null)
		{
			BtnDelete.Enabled = false;
			LabelWebUrl.Text = string.Empty;
			LabelWebTitle.Text = string.Empty;
			LabelWebDescription.Text = string.Empty;
		}
		else
		{
			BtnDelete.Enabled = true;
			SPSiteAdministration currentItem = ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem;
			LabelWebUrl.Text = SPHttpUtility.HtmlEncode(currentItem.Url);
			LabelWebTitle.Text = SPHttpUtility.HtmlEncode(currentItem.Title);
			LabelWebDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(currentItem.Description);
		}
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		BeginOperation val = null;
		SPSiteAdministration site = ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem;
		if (site != null)
		{
			if (val == null)
			{
				val = (BeginOperation)delegate(SPLongOperation longOperation)
				{
					site.Delete(false, true);
					((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentId = string.Empty;
					longOperation.End(PageToRedirectOnOK, (SPRedirectFlags)16, Context, (string)null);
				};
			}
			SPLongOperation.Begin(val);
			return;
		}
		throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[1] { ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentId }));
	}
}
