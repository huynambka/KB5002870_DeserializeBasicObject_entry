using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EnableSearchConfigSettings : LayoutsPageBase
{
	protected Literal pageTitle;

	protected Literal pageTitleInTitleArea;

	protected Label enableMessage;

	private Guid searchSettingsFieldsGuid = new Guid("41DFB393-9EB6-4FE4-AF77-28E4AFCE8CDC");

	private Guid searchSettingsContentTypeGuid = new Guid("48A243CB-7B16-4B5A-B1B5-07B809B43F47");

	private Guid searchSettingsListTemplateGuid = new Guid("E47705EC-268D-4C41-AA4E-0D8727985EBC");

	private Guid searchSettingsListGuid = new Guid("ACB15743-F07B-4C83-8AF3-FFCFDF354965");

	public EnableSearchConfigSettings()
	{
		((Control)this).Init += DoAccessControl;
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(args);
		if (((Page)this).IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		string text = ((Control)(object)this).Page.Request["Status"];
		if (text != null)
		{
			enableMessage.Text = SPHttpUtility.HtmlEncode(text);
		}
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EnableSearchConfigSettings_PageTitle_Text));
		pageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EnableSearchConfigSettings_PageTitle_Text));
		if (SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(2364700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SPContext.Current.Web is null");
			throw new SPException("SPContext.Current.Web is null");
		}
		bool allowUnsafeUpdates = SPContext.Current.Web.AllowUnsafeUpdates;
		try
		{
			SPContext.Current.Web.AllowUnsafeUpdates = true;
			ActivateSearchConfigFeatures();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2364701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnLoad failed: exception {0}", Logs.ExceptionInfo(ex));
		}
		finally
		{
			SPContext.Current.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private void DoAccessControl(object sender, EventArgs e)
	{
		SPSite site = SPContext.Current.Site;
		if (site != null && !IsCentralAdministrationSite(site) && !UserVerification.IsSiteAuditor(site) && !IsTenantAdminSite(site))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected static bool IsCentralAdministrationSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return site.WebApplication is SPAdministrationWebApplication;
	}

	protected static bool IsTenantAdminSite(SPSite site)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return (int)site.AdministrationSiteType == 1;
	}

	private void ActivateSearchConfigFeatures()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		try
		{
			bool flag = true;
			ULS.SendTraceTag(2364702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Verifying if SearchConfig List feature is activated..");
			SPFeatureDefinitionCollection installedFeatures = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				SPFarm local = SPFarm.Local;
				if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
				{
					installedFeatures = local.FeatureDefinitions;
				}
				else
				{
					ULS.SendTraceTag(2364703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search config settings - SPFarm.Local returned null!");
				}
			});
			if (installedFeatures == null)
			{
				ULS.SendTraceTag(2364704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Could not retrieve installed features for the Farm.");
			}
			else if ((SPPersistedObject)(object)installedFeatures[searchSettingsFieldsGuid] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchSettingsContentTypeGuid] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchSettingsListTemplateGuid] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchSettingsListGuid] != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(2364705u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings features are installed. Verifying activation.");
				SPFeatureCollection features = web.Features;
				flag = ActivateFeature(features, searchSettingsFieldsGuid);
				if (flag)
				{
					flag = ActivateFeature(features, searchSettingsContentTypeGuid);
				}
				if (flag)
				{
					flag = ActivateFeature(features, searchSettingsListTemplateGuid);
				}
				if (flag)
				{
					flag = ActivateFeature(features, searchSettingsListGuid);
				}
				if (flag)
				{
					enableMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EnableSearchConfigSettings_ActivationSuccessful));
				}
				else
				{
					enableMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EnableSearchConfigSettings_ActivationFailed));
				}
			}
			else
			{
				enableMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EnableSearchConfigSettings_ActivationFailed));
				ULS.SendTraceTag(2364706u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings features are not installed. Ignoring search settings.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2364707u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ActivateSearchConfigFeatures failed: exception {0}", Logs.ExceptionInfo(ex));
			throw;
		}
	}

	protected void OnClickClose(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	public static bool ActivateFeature(SPFeatureCollection activatedFeatures, Guid searchSettingsGuid)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (activatedFeatures[searchSettingsGuid] == null)
		{
			try
			{
				ULS.SendTraceTag(2364736u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings feature {0} was not activated. Activating ...", searchSettingsGuid);
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						activatedFeatures.Add(searchSettingsGuid);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				ULS.SendTraceTag(2364737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings feature {0} activated.", searchSettingsGuid);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2364738u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings feature {0} could not be activated. Activation failed with message {0}", searchSettingsGuid, Logs.ExceptionInfo(ex));
				return false;
			}
		}
		return true;
	}
}
