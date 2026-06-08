using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.ServerAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FeaturePushdownPage : GlobalAdminPageBase
{
	private const string ProgressRedirectPage = "/_admin/enablingfeatures.aspx";

	protected CheckBox EnableFeaturesCheckBox;

	protected Literal EncodedLiteral3;

	protected Label EnableFeaturesList;

	protected Button BtnOkBottom;

	protected Label LastSuccessfulRunLabel;

	protected PageHeadTags PageHeader;

	protected static FeaturePushdownJob TimerJob
	{
		get
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PortalService>(string.Empty);
			return ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<FeaturePushdownJob>("FeaturePushdownJob");
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(SkuUpgradePage.HideSiteContentsKillSwitch, "8/4/2017", "HideSiteContentsLink"))
		{
			((GlobalAdminPageBase)this).OnLoad(e);
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)TimerJob)
			{
				SPUtility.Redirect("/_admin/enablingfeatures.aspx", (SPRedirectFlags)1, HttpContext.Current);
			}
			DateTime lastSuccessfulRun = FeaturePushdownJob.LastSuccessfulRun;
			if (!lastSuccessfulRun.Equals(DateTime.MinValue))
			{
				LastSuccessfulRunLabel.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7026), new object[1] { lastSuccessfulRun.ToLocalTime() }));
			}
			EnableFeaturesCheckBox.Checked = false;
			BtnOkBottom.Enabled = false;
			string format = "<a href=javascript:HelpWindowKey(\"PushdownFeatures\")>{0}</a>";
			if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium))
			{
				EnableFeaturesList.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, format, new object[1] { StringResourceManager.GetString((LocStringId)7019) }));
			}
			else
			{
				EnableFeaturesList.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, format, new object[1] { StringResourceManager.GetString((LocStringId)7018) }));
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		((Page)(object)this).Validate();
		if (((Page)this).IsValid)
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)TimerJob)
			{
				SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PortalService>(string.Empty);
				FeaturePushdownJob featurePushdownJob = new FeaturePushdownJob(value);
				((SPJobDefinition)featurePushdownJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
				((SPPersistedObject)featurePushdownJob).Update();
			}
			SPUtility.Redirect("/_admin/enablingfeatures.aspx", (SPRedirectFlags)1, HttpContext.Current);
		}
	}
}
