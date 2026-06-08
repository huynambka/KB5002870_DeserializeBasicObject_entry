using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0")]
internal class UpdateServerCommentForAdminWebApp : SPWebApplicationAction
{
	public override string Description => "Update server comment in the SPIisSettings objects on admin web application.";

	public override void Upgrade()
	{
		if (!(base.WssWebApplication is SPAdministrationWebApplication))
		{
			return;
		}
		foreach (SPIisSettings value in base.WssWebApplication.IisSettings.Values)
		{
			if (string.Compare(value.ServerComment, SPConstants.AdminSiteNamePreviousVersion, StringComparison.OrdinalIgnoreCase) == 0)
			{
				base.Log.DebugTag(2458719u, string.Format(CultureInfo.InvariantCulture, "Updating server comment in the SPIisSettings objects on admin web application"));
				value.UpdateServerComment(SPConstants.AdminSiteName);
				base.WssWebApplication.Update();
			}
		}
	}
}
