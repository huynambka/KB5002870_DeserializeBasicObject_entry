using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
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
public class FeaturePushdownStatusPage : GlobalAdminPageBase
{
	protected const string WebApplicationColumnName = "WebApplicationStatus";

	protected const string SiteColumnName = "SiteStatus";

	protected const string WebColumnName = "WebStatus";

	private const string ResumeRedirectPage = "/_admin/enablingfeatures.aspx";

	protected Panel PnlJobInProgress;

	protected DetailsView DvPushdownStatus;

	protected Literal JobStatusLiteral;

	protected Button BtnResumePushdown;

	protected Button BtnCloseBottom;

	private static readonly string[] ColumnNames = new string[3] { "WebApplicationStatus", "SiteStatus", "WebStatus" };

	private static Guid FeaturePushdownJobId = Guid.Empty;

	private static FeaturePushdownJob PushdownFeaturesJob;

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
		if (!((Page)this).IsPostBack)
		{
			RefreshPageView();
		}
	}

	protected void BtnResumePushdownJob_Click(object sender, EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PortalService>(string.Empty);
		FeaturePushdownJob featurePushdownJob = new FeaturePushdownJob(value);
		((SPJobDefinition)featurePushdownJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		((SPPersistedObject)featurePushdownJob).Update();
		SPUtility.Redirect("/_admin/enablingfeatures.aspx", (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	protected void BtnClose_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(((GlobalAdminPageBase)this).PageToRedirectOnCancel, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void RefreshPageView()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		if ((SPPersistedObject)null == (SPPersistedObject)(object)PushdownFeaturesJob)
		{
			PushdownFeaturesJob = TimerJob;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)PushdownFeaturesJob)
			{
				FeaturePushdownJobId = ((SPPersistedObject)PushdownFeaturesJob).Id;
			}
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)PushdownFeaturesJob)
		{
			BtnResumePushdown.Visible = false;
			PnlJobInProgress.Visible = false;
			DateTime lastSuccessfulRun = FeaturePushdownJob.LastSuccessfulRun;
			if (lastSuccessfulRun.Equals(DateTime.MinValue))
			{
				JobStatusLiteral.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7027));
				return;
			}
			JobStatusLiteral.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7025), new object[1] { lastSuccessfulRun.ToLocalTime() }));
			return;
		}
		((Page)this).Response.AppendHeader("Refresh", "30");
		BtnResumePushdown.Visible = false;
		PnlJobInProgress.Visible = true;
		FeaturePushdownJob featurePushdownJob = SPFarm.Local.GetObject(FeaturePushdownJobId) as FeaturePushdownJob;
		bool flag = false;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)featurePushdownJob)
		{
			foreach (SPJobHistory historyEntry in ((SPJobDefinition)PushdownFeaturesJob).HistoryEntries)
			{
				if ((int)historyEntry.Status == 3)
				{
					flag = true;
					break;
				}
			}
			PushdownFeaturesJob = null;
		}
		else
		{
			DataTable dataTable = CreateAndFillDataTable(featurePushdownJob);
			DataView defaultView = dataTable.DefaultView;
			DvPushdownStatus.DataSource = defaultView;
			DvPushdownStatus.DataBind();
			JobStatusLiteral.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7024), new object[1] { GetOfficeServerFeaturesBeingInstalledString() }));
		}
		if (flag)
		{
			PnlJobInProgress.Visible = false;
			BtnResumePushdown.Visible = true;
			JobStatusLiteral.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7023));
		}
		else if ((SPPersistedObject)null == (SPPersistedObject)(object)PushdownFeaturesJob)
		{
			BtnResumePushdown.Visible = false;
			PnlJobInProgress.Visible = false;
			JobStatusLiteral.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7029), new object[1] { GetOfficeServerFeaturesBeingInstalledString() }));
		}
	}

	private static DataTable CreateAndFillDataTable(FeaturePushdownJob job)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentCulture;
		string[] columnNames = ColumnNames;
		foreach (string columnName in columnNames)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(string);
			dataColumn.ColumnName = columnName;
			dataTable.Columns.Add(dataColumn);
		}
		DataRow dataRow = dataTable.NewRow();
		dataTable.Rows.Add(dataRow);
		dataRow["WebApplicationStatus"] = job.WebApplicationStatus;
		dataRow["SiteStatus"] = job.SiteStatus;
		dataRow["WebStatus"] = job.WebStatus;
		return dataTable;
	}

	private static string GetOfficeServerFeaturesBeingInstalledString()
	{
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium))
		{
			return StringResourceManager.GetString((LocStringId)7019);
		}
		return StringResourceManager.GetString((LocStringId)7018);
	}
}
