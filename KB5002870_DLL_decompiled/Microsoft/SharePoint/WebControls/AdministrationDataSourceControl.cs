using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
public class AdministrationDataSourceControl : DataSourceControl
{
	private static string[] m_viewNames = new string[31]
	{
		"AlternateUrls", "ApplicationAssociationsView", "AuthenticationProviders", "AllDatabases", "ContentDatabases", "JobDefinitions", "JobHistory", "JobHistoryDetail", "ListDetail", "ManagedAccounts",
		"ManageTrustMapping", "ManageWebApplications", "PatchStatus", "Policy", "RoleConversionView", "RunningJobs", "SelectAlternateUrlCollection", "SelectSite", "SelectWeb", "SelectList",
		"SelectService", "SelectWebApplication", "ServiceApplications", "ServiceApplicationProxies", "ScheduledJobs", "SiteDetail", "WebDetail", "Solutions", "TopologyView", "UpgradeStatus",
		"UpgradeDetail"
	};

	private string m_viewName;

	private AdministrationDataSourceView m_view;

	public string ViewName
	{
		get
		{
			return m_viewName;
		}
		set
		{
			bool flag = false;
			foreach (string viewName in GetViewNames())
			{
				if (value == viewName)
				{
					flag = true;
					break;
				}
			}
			if (!flag && (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
			{
				SPHealthReportStore reportCreationData = SPHealthReportFactory.ReportCreationData;
				if ((SPPersistedObject)(object)reportCreationData != (SPPersistedObject)null)
				{
					flag = reportCreationData.Contains(value);
				}
			}
			if (!flag)
			{
				throw new ArgumentException();
			}
			if (m_viewName != value)
			{
				m_view = null;
				m_viewName = value;
			}
		}
	}

	public AdministrationDataSourceView View
	{
		get
		{
			if (m_view == null)
			{
				m_view = CreateView();
				if (base.IsTrackingViewState)
				{
					((IStateManager)m_view).TrackViewState();
				}
			}
			return m_view;
		}
	}

	[DefaultValue(null)]
	[MergableProperty(false)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => View.SelectParameters;

	protected override void LoadViewState(object savedState)
	{
		Pair pair = (Pair)savedState;
		if (savedState == null)
		{
			base.LoadViewState(null);
			return;
		}
		base.LoadViewState(pair.First);
		if (pair.Second != null)
		{
			((IStateManager)View).LoadViewState(pair.Second);
		}
	}

	protected override object SaveViewState()
	{
		Pair pair = new Pair();
		pair.First = base.SaveViewState();
		if (m_view != null)
		{
			pair.Second = ((IStateManager)m_view).SaveViewState();
		}
		if (pair.First == null && pair.Second == null)
		{
			return null;
		}
		return pair;
	}

	protected override void TrackViewState()
	{
		base.TrackViewState();
		if (m_view != null)
		{
			((IStateManager)m_view).TrackViewState();
		}
	}

	private void LoadCompleteEventHandler(object sender, EventArgs e)
	{
		SelectParameters.UpdateValues(Context, this);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.LoadComplete += LoadCompleteEventHandler;
	}

	protected virtual AdministrationDataSourceView CreateView()
	{
		switch (ViewName)
		{
		case "AlternateUrls":
			return (AdministrationDataSourceView)(object)new AlternateUrlDataSourceView(this, ViewName, Context);
		case "ApplicationAssociationsView":
			return (AdministrationDataSourceView)(object)new ApplicationAssociationsDataSourceView(this, ViewName, Context);
		case "AuthenticationProviders":
			return (AdministrationDataSourceView)(object)new AuthenticationProvidersDataSourceView(this, ViewName, Context);
		case "AllDatabases":
			return (AdministrationDataSourceView)(object)new DatabasesDataSourceView(this, ViewName, Context);
		case "ContentDatabases":
			return (AdministrationDataSourceView)(object)new ContentDatabasesDataSourceView(this, ViewName, Context);
		case "JobDefinitions":
			return (AdministrationDataSourceView)(object)new JobDefinitionsDataSourceView(this, ViewName, Context);
		case "JobHistory":
			return (AdministrationDataSourceView)(object)new JobHistoryDataSourceView(this, ViewName, Context);
		case "JobHistoryDetail":
			return (AdministrationDataSourceView)(object)new JobHistoryDetailDataSourceView(this, ViewName, Context);
		case "ManagedAccounts":
			return (AdministrationDataSourceView)(object)new ManagedAccountsDataSourceView(this, ViewName, Context);
		case "ManageTrustMapping":
			return (AdministrationDataSourceView)(object)new ManageTrustDataSourceView(this, ViewName, Context);
		case "ManageWebApplications":
			return (AdministrationDataSourceView)(object)new ManageWebApplicationsDataSourceView(this, ViewName, Context);
		case "PatchStatus":
			return (AdministrationDataSourceView)(object)new PatchStatusDataSourceView(this, ViewName, Context);
		case "Policy":
			return (AdministrationDataSourceView)(object)new PolicyDataSourceView(this, ViewName, Context);
		case "RoleConversionView":
			return (AdministrationDataSourceView)(object)RoleConversionPage.GetDataSourceView(this, ViewName, Context);
		case "RunningJobs":
			return (AdministrationDataSourceView)(object)new RunningJobsDataSourceView(this, ViewName, Context);
		case "SelectAlternateUrlCollection":
			return (AdministrationDataSourceView)(object)new SelectAlternateUrlCollectionDataSourceView(this, ViewName, Context);
		case "SelectSite":
			return (AdministrationDataSourceView)(object)new SelectSiteDataSourceView(this, ViewName, Context);
		case "SelectWeb":
			return (AdministrationDataSourceView)(object)new SelectWebDataSourceView(this, ViewName, Context);
		case "SelectList":
			return (AdministrationDataSourceView)(object)new SelectListDataSourceView(this, ViewName, Context);
		case "SelectService":
			return (AdministrationDataSourceView)(object)new SelectServiceDataSourceView(this, ViewName, Context);
		case "SelectWebApplication":
			return (AdministrationDataSourceView)(object)new SelectWebApplicationDataSourceView(this, ViewName, Context);
		case "ServiceApplications":
			return (AdministrationDataSourceView)(object)new ServiceApplicationsDataSourceView(this, ViewName, Context);
		case "ServiceApplicationProxies":
			return (AdministrationDataSourceView)(object)new ServiceApplicationProxiesDataSourceView(this, ViewName, Context);
		case "ScheduledJobs":
			return (AdministrationDataSourceView)(object)new ScheduledJobsDataSourceView(this, ViewName, Context);
		case "SiteDetail":
			return (AdministrationDataSourceView)(object)new SiteDetailDataSourceView(this, ViewName, Context);
		case "WebDetail":
			return (AdministrationDataSourceView)(object)new WebDetailDataSourceView(this, ViewName, Context);
		case "ListDetail":
			return (AdministrationDataSourceView)(object)new ListDetailDataSourceView(this, ViewName, Context);
		case "Solutions":
			return (AdministrationDataSourceView)(object)new SolutionsDataSourceView(this, ViewName, Context);
		case "TopologyView":
			return (AdministrationDataSourceView)(object)new TopologyDataSourceView(this, ViewName, Context);
		case "UpgradeStatus":
			return (AdministrationDataSourceView)(object)new UpgradeStatusDataSourceView(this, ViewName, Context);
		case "UpgradeDetail":
			return (AdministrationDataSourceView)(object)new UpgradeDetailDataSourceView(this, ViewName, Context);
		default:
		{
			SPHealthReportStore reportCreationData = SPHealthReportFactory.ReportCreationData;
			if ((SPPersistedObject)(object)reportCreationData != (SPPersistedObject)null && reportCreationData.Contains(ViewName))
			{
				return (AdministrationDataSourceView)(object)new HealthDataSourceView(this, ViewName, Context);
			}
			return null;
		}
		}
	}

	protected override ICollection GetViewNames()
	{
		return m_viewNames;
	}

	protected override DataSourceView GetView(string viewName)
	{
		return (DataSourceView)(object)View;
	}
}
