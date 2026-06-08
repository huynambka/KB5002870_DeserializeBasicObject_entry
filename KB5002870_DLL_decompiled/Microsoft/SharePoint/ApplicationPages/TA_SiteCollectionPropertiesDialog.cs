using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_SiteCollectionPropertiesDialog : TenantAdminPageBase
{
	protected Label LabelUrl;

	protected Label LabelTitle;

	protected Label LabelDescription;

	protected Label LabelAdministrators;

	protected Label LabelOwner;

	protected Label LabelRootWebTemplate;

	protected Label LabelSubWebCount;

	protected Label LabelSize;

	protected Label LabelQuota;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		base.OnLoad(e);
		string siteUrl = ParseSiteUrl(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "site"));
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected O, but got Unknown
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(siteUrl);
			try
			{
				ValidateTargetSite(val);
				LabelUrl.Text = val.Url;
				LabelTitle.Text = SPEncode.HtmlEncode(val.RootWeb.Title);
				LabelDescription.Text = SPEncode.HtmlEncode(val.RootWeb.Description);
				LabelOwner.Text = SPEncode.HtmlEncode(((SPPrincipal)val.Owner).Name);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPUser item in (SPBaseCollection)val.RootWeb.SiteAdministrators)
				{
					SPUser val2 = item;
					stringBuilder.Append(SPEncode.HtmlEncode(((SPPrincipal)val2).Name));
					stringBuilder.Append("<br />");
				}
				stringBuilder.Remove(stringBuilder.Length - 6, 6);
				LabelAdministrators.Text = stringBuilder.ToString();
				LabelRootWebTemplate.Text = SPEncode.HtmlEncode(val.RootWeb.WebTemplate);
				LabelSubWebCount.Text = ((SPBaseCollection)val.RootWeb.Webs).Count.ToString();
				LabelSize.Text = SizeStringInGB(val.Usage.Storage);
				if (val.Quota.StorageMaximumLevel == 0)
				{
					LabelQuota.Text = SPResource.GetString("TenantAdmin_Dialogs_PropertiesQuotaNone", new object[0]);
				}
				else
				{
					string format = SPResource.GetString("TenantAdmin_Dialogs_PropertiesQuotaLimitFieldText", new object[0]);
					string text = SizeStringInGB(val.Quota.StorageMaximumLevel);
					string text2 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
					string format2 = SPResource.GetString("TenantAdmin_Dialogs_PropertiesQuotaWarningFieldText", new object[0]);
					string text3 = SizeStringInGB(val.Quota.StorageWarningLevel);
					string text4 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { text3 });
					LabelQuota.Text = text2 + "<br />" + text4;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private static string SizeStringInGB(long size)
	{
		string format = SPResource.GetString("TenantAdmin_Dialogs_PropertiesSize", new object[0]);
		string text = ((double)size / 1073741824.0).ToString("0.00");
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
	}
}
