using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RequiredFeaturesPage : WebAdminPageBase
{
	protected FeatureDependees featdeps;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)8388608;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}
}
