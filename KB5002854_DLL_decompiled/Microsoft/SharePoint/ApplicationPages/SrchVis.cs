using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SrchVis : LayoutsPageBase
{
	protected RadioButton radIndexSiteContentYes;

	protected RadioButton radIndexSiteContentNo;

	protected RadioButton radIndexAspxContentForce;

	protected RadioButton radIndexAspxContentAuto;

	protected RadioButton radIndexAspxContentDont;

	protected Button btnOk;

	protected Label labelIndexAspxContentMsg;

	protected InputFormControl IndexAspxContentControl;

	protected RadioButton RadAllowSyncYes;

	protected RadioButton RadAllowSyncNo;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			btnOk.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			if (((UnsecuredLayoutsPageBase)this).Web.NoCrawl)
			{
				radIndexSiteContentNo.Checked = true;
			}
			else
			{
				radIndexSiteContentYes.Checked = true;
			}
			if ((int)((UnsecuredLayoutsPageBase)this).Web.ASPXPageIndexMode == 1)
			{
				radIndexAspxContentForce.Checked = true;
			}
			else if ((int)((UnsecuredLayoutsPageBase)this).Web.ASPXPageIndexMode == 2)
			{
				radIndexAspxContentDont.Checked = true;
			}
			else
			{
				radIndexAspxContentAuto.Checked = true;
			}
			string arg = (((UnsecuredLayoutsPageBase)this).Web.AllowAutomaticASPXPageIndexing ? ((UnsecuredLayoutsPageBase)this).GetResourceString("srchvis_indexaspxcontent_fgp_false", new object[0]) : ((UnsecuredLayoutsPageBase)this).GetResourceString("srchvis_indexaspxcontent_fgp_true", new object[0]));
			IndexAspxContentControl.LabelText = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("srchvis_indexaspxcontent_shortq", new object[0]), arg);
			if (((UnsecuredLayoutsPageBase)this).Web.SiteSubscriptionSettingsCache.ExcludeOfflineClient)
			{
				RadioButton radAllowSyncYes = RadAllowSyncYes;
				bool enabled = (RadAllowSyncNo.Enabled = false);
				radAllowSyncYes.Enabled = enabled;
				RadAllowSyncYes.Checked = false;
				RadAllowSyncNo.Checked = true;
			}
			else
			{
				RadAllowSyncYes.Checked = !((UnsecuredLayoutsPageBase)this).Web.ExcludeFromOfflineClient;
				RadAllowSyncNo.Checked = ((UnsecuredLayoutsPageBase)this).Web.ExcludeFromOfflineClient;
			}
		}
	}

	protected void btnOk_OnClick(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		if (radIndexSiteContentYes.Checked)
		{
			((UnsecuredLayoutsPageBase)this).Web.NoCrawl = false;
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.NoCrawl = true;
		}
		if (radIndexAspxContentForce.Checked)
		{
			((UnsecuredLayoutsPageBase)this).Web.ASPXPageIndexMode = (WebASPXPageIndexMode)1;
		}
		else if (radIndexAspxContentDont.Checked)
		{
			((UnsecuredLayoutsPageBase)this).Web.ASPXPageIndexMode = (WebASPXPageIndexMode)2;
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.ASPXPageIndexMode = (WebASPXPageIndexMode)0;
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.SiteSubscriptionSettingsCache.ExcludeOfflineClient && RadAllowSyncYes.Enabled)
		{
			((UnsecuredLayoutsPageBase)this).Web.ExcludeFromOfflineClient = !RadAllowSyncYes.Checked;
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			((UnsecuredLayoutsPageBase)this).Web.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
