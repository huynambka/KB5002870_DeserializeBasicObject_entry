using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteUpgradePage : LayoutsPageBase
{
	protected PlaceHolder PlaceHolderTable2;

	protected PlaceHolder PlaceHolderAboutSiteUpgrades;

	protected PlaceHolder PlaceHolderEvalSite;

	protected PlaceHolder PlaceHolderStartUpgrade;

	protected PlaceHolder PlaceHolderReviewUpgrade;

	protected PlaceHolder PlaceHolderUpgradeNow;

	protected PlaceHolder PlaceHolderScheduledUpgrade;

	protected Literal StartUpgrade_Text;

	protected Literal ScheduledUpgrade_Text;

	protected string StyleSheetElement;

	private static readonly Guid WriteCommentSwitch = new Guid("41fb2064-6ff0-4cd0-bb68-55921af422dc");

	private static readonly Guid AutoReserve_Feature_KillSwitch = new Guid("d833c27a-6387-4ee5-bf57-0be7505da319");

	private static readonly Guid FakeFlight2_Feature_KillSwitch = new Guid("55ea4e0d-ba93-4ac1-8dce-98a84d87dc00");

	private static readonly Guid FakeFlight6_Feature_KillSwitch = new Guid("71491f01-7a11-4bcf-b655-4aa683144c51");

	protected override bool RequireSiteAdministrator => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			PlaceHolderReviewUpgrade.Visible = true;
			PlaceHolderStartUpgrade.Visible = false;
			PlaceHolderTable2.Visible = false;
			try
			{
				if (KillSwitch.IsActivated(WriteCommentSwitch, "9/19/2016", "CommentsInSiteUpgradePage"))
				{
					((Control)(object)this).Page.Response.Write(string.Format(CultureInfo.InvariantCulture, "<!-- switch [{0}] is activated. -->", new object[1] { WriteCommentSwitch.ToString() }));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9278801u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SiteUpgradePage: Exception when writing comments in http response: '{0}'", new object[1] { ex });
			}
			TestFakeSPOFlight();
			return;
		}
		string format = "\r\n<Style>\r\n  .upgrade-body {{font-family:{0};font-size:{1};color:#444444}}\r\n  .upgrade-h1 {{font-size:{2};font-weight:{3};color:#777777}}\r\n  .upgrade-h2 {{font-size:{4};font-weight:{5};}}\r\n  .upgrade-link {{font-size:{6};color:#666666;text-transform:{7};}}\r\n  .upgrade-link:hover {{text-decoration:underline;}}\r\n  .upgrade-button {{border: 1px solid #0067B0;background:#0072C6;color:#fff;font-size:{8};padding:7px 10px;}}\r\n  .upgrade-button:hover {{border: 1px solid #004D85;background: #0067B0;}}\r\n  .upgrade-button:focus {{border: 1px solid #2A8DD4;background: #92c0e0;}}\r\n  input[type=submit][disabled],\r\n  button[disabled]  {{border: 1px solid #E1E1E1;color: #B1B1B1;}}\r\n</Style>";
		StyleSheetElement = string.Format(CultureInfo.InvariantCulture, format, ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_BodyFontFamily", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_BodyFontSize", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_H1_FontSize", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_H1_FontWeight", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_H2_FontSize", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_H2_FontWeight", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_Link_FontSize", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_Link_TextTransform", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_css_Button_FontSize", new object[0]));
		bool flag = SiteUpgradeHelper.MissingLanguagePack(((UnsecuredLayoutsPageBase)this).Site);
		if (((UnsecuredLayoutsPageBase)this).Site.IsEvalSite || !((UnsecuredLayoutsPageBase)this).Site.AllowSelfServiceUpgradeEvaluation || !((UnsecuredLayoutsPageBase)this).Site.AllowSelfServiceUpgrade || !((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin || flag)
		{
			PlaceHolderEvalSite.Visible = false;
		}
		PlaceHolderAboutSiteUpgrades.Visible = false;
		if (((UnsecuredLayoutsPageBase)this).Site.AllowSelfServiceUpgrade && ((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin)
		{
			if (((UnsecuredLayoutsPageBase)this).Site.UpgradeScheduled)
			{
				StartUpgrade_Text.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_ScheduledUpgradeText", new object[1] { ((UnsecuredLayoutsPageBase)this).Site.UpgradeScheduledDate.ToString("m", CultureInfo.CurrentCulture) });
				PlaceHolderAboutSiteUpgrades.Visible = true;
			}
			else
			{
				StartUpgrade_Text.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_StartUpgradeText", new object[0]);
			}
			if (((Page)this).IsPostBack)
			{
				if (!((UnsecuredLayoutsPageBase)this).Web.ValidateFormDigest())
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
				}
				SiteUpgradeHelper.PerformPreUpgradeSiteHealthCheck(((UnsecuredLayoutsPageBase)this).Site);
			}
		}
		else
		{
			StartUpgrade_Text.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("siteupgrade_UpgradeDisabledText", new object[0]);
			PlaceHolderUpgradeNow.Visible = false;
		}
	}

	private void TestFakeSPOFlight()
	{
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight1, new KeyValuePair<string, string>[0]);
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FakeTestSPOFlight1);
			if (!KillSwitch.IsActivated(AutoReserve_Feature_KillSwitch, "2/22/2018", "AutoReserve_Feature_KillSwitch"))
			{
				VariantConfigurationSnapshot globalSnapshot2 = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature2 = globalSnapshot2.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.Reserved_Server_ExpFeature30000, new KeyValuePair<string, string>[0]);
				if (expFeature2 != null && expFeature2.Enabled)
				{
					((Control)(object)this).Page.Response.Write("<!-- featureToggle30000 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- featureToggle30000 disabled. -->");
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.Reserved_Server_ExpFeature30000))
				{
					((Control)(object)this).Page.Response.Write("<!-- isGlobalExpFeatureEnabled30000 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- isGlobalExpFeatureEnabled30000 disabled. -->");
				}
				KeyValuePair<string, string>[] globalContext = VariantConfiguration.GetGlobalContext();
				VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(globalContext);
				IExpFeatureToggle expFeature3 = newSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.Reserved_Server_ExpFeature30000, globalContext);
				if (expFeature3 != null && expFeature3.Enabled)
				{
					((Control)(object)this).Page.Response.Write("<!-- fakeToggle30000 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- fakeToggle30000 disabled. -->");
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Reserved_Server_ExpFeature30000))
				{
					((Control)(object)this).Page.Response.Write("<!-- isFakeTestSPOFlightEnabled30000 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- isFakeTestSPOFlightEnabled30000 disabled. -->");
				}
			}
			if (!KillSwitch.IsActivated(FakeFlight2_Feature_KillSwitch, "2/22/2018", "FakeFlight2_Feature_KillSwitch"))
			{
				VariantConfigurationSnapshot globalSnapshot3 = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature4 = globalSnapshot3.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight2, new KeyValuePair<string, string>[0]);
				if (expFeature4 != null && expFeature4.Enabled)
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 featureToggle2 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 featureToggle2 disabled. -->");
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FakeTestSPOFlight2))
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isGlobalExpFeatureEnabledFake2 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isGlobalExpFeatureEnabledFake2 disabled. -->");
				}
				KeyValuePair<string, string>[] globalContext2 = VariantConfiguration.GetGlobalContext();
				VariantConfigurationSnapshot newSnapshot2 = VariantConfiguration.GetNewSnapshot(globalContext2);
				IExpFeatureToggle expFeature5 = newSnapshot2.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight2, globalContext2);
				if (expFeature5 != null && expFeature5.Enabled)
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 fakeToggle2 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 fakeToggle2 disabled. -->");
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FakeTestSPOFlight2))
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlightEnabledFake2 enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlightEnabledFake2 disabled. -->");
				}
				bool flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.FakeTestSPOFlight2, ((UnsecuredLayoutsPageBase)this).Site.SiteSubscription);
				bool flag3 = VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.FakeTestSPOFlight2, (((UnsecuredLayoutsPageBase)this).Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(((UnsecuredLayoutsPageBase)this).Site.SiteSubscription.Id) : Guid.Empty);
				if (flag2)
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlight2SubscriptionEnabled enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlight2SubscriptionEnabled disabled. -->");
				}
				if (flag3)
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlight2SubscriptionIdEnabled enabled. -->");
				}
				else
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight2 isFakeTestSPOFlight2SubscriptionEnabled disabled. -->");
				}
			}
			KeyValuePair<string, string>[] globalContext3 = VariantConfiguration.GetGlobalContext();
			VariantConfigurationSnapshot newSnapshot3 = VariantConfiguration.GetNewSnapshot(globalContext3);
			IExpFeatureToggle expFeature6 = newSnapshot3.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight1, globalContext3);
			bool flag4 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FakeTestSPOFlight1);
			if (expFeature.Enabled && flag && expFeature6.Enabled && flag4)
			{
				((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight1 enabled. -->");
			}
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FakeTestSPOFlight5))
			{
				((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight5 is disabled. -->");
			}
			if (!KillSwitch.IsActivated(FakeFlight6_Feature_KillSwitch, "3/22/2018", "FakeFlight6_Feature_KillSwitch"))
			{
				VariantConfigurationSnapshot globalSnapshot4 = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature7 = globalSnapshot4.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight6, new KeyValuePair<string, string>[0]);
				bool flag5 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FakeTestSPOFlight6);
				KeyValuePair<string, string>[] globalContext4 = VariantConfiguration.GetGlobalContext();
				VariantConfigurationSnapshot newSnapshot4 = VariantConfiguration.GetNewSnapshot(globalContext4);
				IExpFeatureToggle expFeature8 = newSnapshot4.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.FakeTestSPOFlight6, globalContext4);
				bool flag6 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FakeTestSPOFlight6);
				if (expFeature7.Enabled && flag5 && expFeature8.Enabled && flag6)
				{
					((Control)(object)this).Page.Response.Write("<!-- FakeTestSPOFlight6 enabled. -->");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18440289u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SiteUpgradePage: Flight on rails SPO Flight Exception when writing comments in http response: '{0}'", new object[1] { ex });
		}
	}
}
