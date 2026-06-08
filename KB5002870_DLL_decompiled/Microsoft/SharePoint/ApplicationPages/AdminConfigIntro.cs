using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigIntro : GlobalAdminPageBase
{
	protected ContentPlaceHolder PlaceHolderPageTitleInTitleArea;

	protected Label WelcomeText;

	protected Label WelcomeTextBody;

	protected HiddenField HideCEIPHiddenField;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnInit(EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905479u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new SPException(SPResource.GetString("farmconfigurationwizard_standalonenotsupported", new object[0]));
		}
		if (((SPPersistedObjectCollection<SPService>)(object)SPFarm.LocalOrThrow.Services).GetValue<SPWebService>().CreateActiveDirectoryAccounts)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADMode", new object[0]));
		}
		ensureNoExistingTimerJob(GetResource("farmconfigurationwizard_timerjobexists"));
		string text = SPRequestParameterUtility.GetValue<string>(Page.Request, "welcomestringid");
		if (string.IsNullOrEmpty(text))
		{
			text = " ";
		}
		WelcomeText.Text = SPHttpUtility.HtmlDecode(GetResource(text));
		WelcomeTextBody.Text = SPHttpUtility.HtmlDecode(GetResource("farmconfigurationwizard_welcomebody"));
		if (HideCEIPHiddenField != null)
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				HideCEIPHiddenField.Value = local.CEIPandWatsonPopupSeen.ToString();
			}
			else
			{
				HideCEIPHiddenField.Value = "true";
			}
		}
		if (!Page.IsPostBack)
		{
			SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
			if (context == null)
			{
				throw new SPException(SPResource.GetString("MissingScenarioContext", new object[0]));
			}
			Control master = Page.Master;
			Control control = master.FindControl("PlaceHolderPageTitleInTitleArea");
			if (control.Controls.Count > 1 && control.Controls[1] is Literal)
			{
				Literal literal = control.Controls[1] as Literal;
				literal.Text = context.ScenarioTitle;
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			SPAdminConfigUtil.DeleteAllExistingDataObjects();
			SPAdminConfigData val = new SPAdminConfigData(Guid.NewGuid().ToString(), (SPPersistedObject)(object)SPTimerServiceInstance.Local);
			val.IsUpgrade = SPRequestParameterUtility.QueryStringEquals(Page.Request, "isupgrade", "true", StringComparison.OrdinalIgnoreCase);
			((SPPersistedObject)val).Update();
			SPAdminConfigUtil.TransitionToNextPage((Page)this, true, val);
			return;
		}
		throw new SPException(SPResource.GetString("MissingScenarioContext", new object[0]));
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			context.TransitionToCancelPage(true);
		}
	}

	internal static void ensureNoExistingTimerJob(string exceptionMessage)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		SPAdminConfigServicesJob val = null;
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances)
		{
			SPServer server = item.Server;
			string text = "Farm Configuration Wizard (" + ((SPPersistedObject)server).Name + ")";
			val = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SPFarm.Local.TimerService).JobDefinitions).GetValue<SPAdminConfigServicesJob>(text);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, exceptionMessage, new object[1] { ((SPPersistedObject)val).DisplayName });
				throw new SPException(text2);
			}
		}
	}
}
