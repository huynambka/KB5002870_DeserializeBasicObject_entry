using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NavOptions : LayoutsPageBase
{
	protected CheckBox chkEnableQuickLaunch;

	protected CheckBox chkEnableTreeView;

	protected CheckBox chkEnableConnectedGroupsNav;

	protected Button btnOk;

	private Guid connectedGroupsNavFeature = new Guid("0702B62D-CEAA-4C1A-8F06-A72A0D4C792A");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			btnOk.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			chkEnableQuickLaunch.Checked = ((UnsecuredLayoutsPageBase)this).Web.QuickLaunchEnabled;
			chkEnableTreeView.Checked = ((UnsecuredLayoutsPageBase)this).Web.TreeViewEnabled;
			if (chkEnableConnectedGroupsNav != null)
			{
				chkEnableConnectedGroupsNav.Checked = ((UnsecuredLayoutsPageBase)this).Web.Features != null && ((UnsecuredLayoutsPageBase)this).Web.Features[connectedGroupsNavFeature] != null;
			}
		}
	}

	protected void btnOk_OnClick(object sender, EventArgs e)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).Web.QuickLaunchEnabled = chkEnableQuickLaunch.Checked;
		((UnsecuredLayoutsPageBase)this).Web.TreeViewEnabled = chkEnableTreeView.Checked;
		if (chkEnableTreeView.Checked)
		{
			SQM.DpIncrementOne((SQMDP)6700);
		}
		else
		{
			SQM.DpIncrementOne((SQMDP)6702);
		}
		if (((UnsecuredLayoutsPageBase)this).Web.Features != null && chkEnableConnectedGroupsNav != null)
		{
			SPFeatureCollection features = ((UnsecuredLayoutsPageBase)this).Web.Features;
			bool flag = chkEnableConnectedGroupsNav.Checked;
			if (features[connectedGroupsNavFeature] == null && flag)
			{
				features.Add(connectedGroupsNavFeature, true);
			}
			else if (features[connectedGroupsNavFeature] != null && !flag)
			{
				features.Remove(connectedGroupsNavFeature, true);
			}
		}
		SPBasePermissions val = (SPBasePermissions)(((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) ? 262144 : 0);
		GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope(val);
		try
		{
			((UnsecuredLayoutsPageBase)this).Web.Update();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
