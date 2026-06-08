using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330B RID: 13067
	[TargetSchemaVersion("15.0.14.0")]
	internal class EnsureDesignGallery : SPWebWssAction
	{
		// Token: 0x17009EA7 RID: 40615
		// (get) Token: 0x0601EB42 RID: 125762 RVA: 0x00A8BE62 File Offset: 0x00A8A062
		public override string Description
		{
			get
			{
				return "Adds the Design Gallery to the web.";
			}
		}

		// Token: 0x0601EB43 RID: 125763 RVA: 0x00A8BE6C File Offset: 0x00A8A06C
		public override void Upgrade()
		{
			this.Web.Site.AdministratorOperationMode = true;
			base.Log.InfoTag(2458648U, "Provisioning the Design Gallery in site: {0}", new object[] { this.Web.Url });
			if (this.Web.GetCatalog(SPListTemplateType.DesignCatalog) == null)
			{
				try
				{
					this.Web.Request.AddOnProvision(this.Web.Url, 0, 6, false);
					this.Web.InvalidateCatalogsCache();
				}
				catch (SPException ex)
				{
					base.Log.ErrorTag(2458649U, string.Format(CultureInfo.InvariantCulture, "Failed to add the Design Gallery to site with URL \"{0}\", error code {1:x}. Exception thrown: {2}", new object[]
					{
						this.Web.Url,
						ex.ErrorCode,
						ex.ToString()
					}));
				}
			}
		}
	}
}
