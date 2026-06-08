using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class BrowserCeipSection : UserControl
{
	protected internal RadioButton BrowserCeipEnabled;

	protected internal RadioButton BrowserCeipDisabled;

	protected internal Label FarmBrowserCeipDisabledWarning;

	public bool Enabled => BrowserCeipEnabled.Checked;

	public void InitFromNewWebApplication()
	{
		SPFarm local = SPFarm.Local;
		SPDiagnosticsService local2 = SPDiagnosticsService.Local;
		BrowserCeipDisabled.Checked = true;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && (SPPersistedObject)(object)local2 != (SPPersistedObject)null && (!local2.CEIPEnabled || !((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>().BrowserCEIPEnabled))
		{
			FarmBrowserCeipDisabledWarning.Visible = true;
		}
	}

	public void InitFromExistingWebApplication(SPWebApplication webApp)
	{
		if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null)
		{
			SPFarm local = SPFarm.Local;
			SPDiagnosticsService local2 = SPDiagnosticsService.Local;
			if (webApp.BrowserCEIPEnabled)
			{
				BrowserCeipEnabled.Checked = true;
			}
			else
			{
				BrowserCeipDisabled.Checked = true;
			}
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && (SPPersistedObject)(object)local2 != (SPPersistedObject)null && (!local2.CEIPEnabled || !((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>().BrowserCEIPEnabled))
			{
				FarmBrowserCeipDisabledWarning.Visible = true;
			}
		}
	}
}
