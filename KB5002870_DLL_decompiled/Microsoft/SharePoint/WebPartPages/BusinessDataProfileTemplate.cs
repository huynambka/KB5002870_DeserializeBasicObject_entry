using System;

namespace Microsoft.SharePoint.WebPartPages;

public class BusinessDataProfileTemplate : WebPartPage
{
	protected override void OnLoad(EventArgs e)
	{
		SPContext.Current.Web.CheckPermissions(SPBasePermissions.ViewFormPages);
		base.OnLoad(e);
	}
}
