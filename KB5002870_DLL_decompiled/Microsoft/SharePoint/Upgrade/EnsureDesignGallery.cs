using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.14.0")]
internal class EnsureDesignGallery : SPWebWssAction
{
	public override string Description => "Adds the Design Gallery to the web.";

	public override void Upgrade()
	{
		Web.Site.AdministratorOperationMode = true;
		base.Log.InfoTag(2458648u, "Provisioning the Design Gallery in site: {0}", Web.Url);
		SPList catalog = Web.GetCatalog(SPListTemplateType.DesignCatalog);
		if (catalog == null)
		{
			try
			{
				Web.Request.AddOnProvision(Web.Url, 0, 6, bProvisionOnlyUnique: false);
				Web.InvalidateCatalogsCache();
			}
			catch (SPException ex)
			{
				base.Log.ErrorTag(2458649u, string.Format(CultureInfo.InvariantCulture, "Failed to add the Design Gallery to site with URL \"{0}\", error code {1:x}. Exception thrown: {2}", new object[3]
				{
					Web.Url,
					ex.ErrorCode,
					ex.ToString()
				}));
			}
		}
	}
}
