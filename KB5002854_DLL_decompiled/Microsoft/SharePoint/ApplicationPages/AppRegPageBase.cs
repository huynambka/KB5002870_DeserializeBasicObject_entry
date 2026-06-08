using System;
using System.Globalization;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRegPageBase : LayoutsPageBase
{
	private const string AppRegistrationFeatureId = "FDC6383E-3F1D-4599-8B7C-C515E99CBF18";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 2);

	protected override void OnLoad(EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Site.Features[new Guid("FDC6383E-3F1D-4599-8B7C-C515E99CBF18")] == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRegistrationFeatureNotEnabled", new object[0]));
		}
	}
}
