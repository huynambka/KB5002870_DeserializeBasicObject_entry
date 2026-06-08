using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200327B RID: 12923
	[TargetSchemaVersion("4.0.5.0")]
	internal class UpdateServerCommentForAdminWebApp : SPWebApplicationAction
	{
		// Token: 0x17009E10 RID: 40464
		// (get) Token: 0x0601E9A1 RID: 125345 RVA: 0x00A87E86 File Offset: 0x00A86086
		public override string Description
		{
			get
			{
				return "Update server comment in the SPIisSettings objects on admin web application.";
			}
		}

		// Token: 0x0601E9A2 RID: 125346 RVA: 0x00A87E90 File Offset: 0x00A86090
		public override void Upgrade()
		{
			if (base.WssWebApplication is SPAdministrationWebApplication)
			{
				foreach (SPIisSettings spiisSettings in base.WssWebApplication.IisSettings.Values)
				{
					if (string.Compare(spiisSettings.ServerComment, SPConstants.AdminSiteNamePreviousVersion, StringComparison.OrdinalIgnoreCase) == 0)
					{
						base.Log.DebugTag(2458719U, string.Format(CultureInfo.InvariantCulture, "Updating server comment in the SPIisSettings objects on admin web application", new object[0]));
						spiisSettings.UpdateServerComment(SPConstants.AdminSiteName);
						base.WssWebApplication.Update();
					}
				}
			}
		}
	}
}
