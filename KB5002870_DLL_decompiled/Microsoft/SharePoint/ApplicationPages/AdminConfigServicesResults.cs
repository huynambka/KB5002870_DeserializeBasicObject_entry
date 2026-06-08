using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigServicesResults : GlobalAdminPageBase
{
	protected Button BtnOkBottom;

	protected Button BtnCancelBottom;

	protected Label LabelResultsText;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
		HandleJob();
		if (!Page.IsPostBack)
		{
			if (context != null)
			{
				Control master = Page.Master;
				Control control = master.FindControl("PlaceHolderPageTitleInTitleArea");
				if (control.Controls.Count > 1 && control.Controls[1] is Literal)
				{
					Literal literal = control.Controls[1] as Literal;
					literal.Text = context.ScenarioTitle;
				}
			}
			BtnOkBottom.Text = SPResource.GetString("ButtonTextNextPage", new object[0]);
		}
		if (!string.IsNullOrEmpty(configData.Results))
		{
			LabelResultsText.Text = configData.Results;
		}
		else
		{
			SPAdminConfigUtil.TransitionToNextPage((Page)this, true, configData);
		}
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		SPAdminConfigUtil.TransitionToNextPage((Page)this, true);
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		SPScenarioContext val = null;
		try
		{
			val = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		}
		catch (SPException)
		{
		}
		if (val != null)
		{
			val.TransitionToCancelPage(true);
		}
		else
		{
			SPUtility.Redirect("/configurationwizards.aspx", (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private void HandleJob()
	{
		SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
		Guid jobId = configData.JobId;
		if (JobExist(jobId))
		{
			WaitForJob(jobId);
		}
	}

	private void WaitForJob(Guid jobId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			HttpContext.Current.Response.Cache.SetNoStore();
			HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
			HttpContext.Current.Response.Cache.SetMaxAge(TimeSpan.Zero);
			HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1.0));
			HttpContext.Current.Response.Cache.SetValidUntilExpires(validUntilExpires: false);
			HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
			val.Begin();
			while (JobExist(jobId))
			{
				Thread.Sleep(1000);
			}
			val.End("adminconfigservicesresults.aspx?scenarioid=adminconfig&instanceid=" + SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "instanceId"));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool JobExist(Guid jobId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPAdminConfigServicesJob val = null;
		SPSite val2 = new SPSite(SPContext.Current.Site.Url);
		try
		{
			val = ((SPPersistedObjectCollection<SPJobDefinition>)(object)val2.WebApplication.JobDefinitions).GetValue<SPAdminConfigServicesJob>(jobId);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				SPSite.InvalidateCacheEntry(new Uri(val2.Url), val2.ID);
			}
			return (SPPersistedObject)(object)val != (SPPersistedObject)null;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
