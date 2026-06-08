using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003311 RID: 13073
	[TargetSchemaVersion("15.0.24.0")]
	internal class UpgradeToMDSFeature : SPWebWssAction
	{
		// Token: 0x17009EAD RID: 40621
		// (get) Token: 0x0601EB54 RID: 125780 RVA: 0x00A8C460 File Offset: 0x00A8A660
		public override string Description
		{
			get
			{
				return "Activate MDS Feature if MDS is enabled for this web.";
			}
		}

		// Token: 0x0601EB55 RID: 125781 RVA: 0x00A8C468 File Offset: 0x00A8A668
		public override void Upgrade()
		{
			try
			{
				base.Log.InfoTag(2458692U, "Activating MDS Feature for for web: {0}\r\nSite Url: {1}", new object[]
				{
					this.Web.Name,
					this.Web.Url
				});
				if (this.Web.EnableMinimalDownload)
				{
					Guid guid = new Guid("87294C72-F260-42f3-A41B-981A2FFCE37A");
					if (this.Web.Features.GetFeature(guid) == null)
					{
						this.Web.Features.Add(guid);
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458693U, "Error when upgrading MDS to use Feature implementation on Web: {0}\r\nSite Url: {1}\r\nErrorMessage: {2}", new object[]
				{
					this.Web.Name,
					this.Web.Url,
					ex.Message
				});
			}
		}
	}
}
