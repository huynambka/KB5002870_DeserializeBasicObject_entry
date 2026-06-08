using System;

namespace Microsoft.SharePoint.Portal;

public class MyInfoPage : SiteAdminPage
{
	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
	}
}
