namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class TaxonomySessionContext
{
	private SPSite site;

	private SPServiceContext serviceContext;

	internal SPServiceContext ServiceContext
	{
		get
		{
			SPServiceContext val = null;
			if (site != null)
			{
				return SPServiceContext.GetContext(site);
			}
			return serviceContext;
		}
	}

	internal string UrlOrEmpty
	{
		get
		{
			string result = string.Empty;
			if (site != null)
			{
				result = site.Url;
			}
			return result;
		}
	}

	internal SPWeb RootWebOrNull
	{
		get
		{
			SPWeb result = null;
			if (site != null)
			{
				result = site.RootWeb;
			}
			return result;
		}
	}

	internal SPSite SiteOrNull => site;

	internal TaxonomySessionContext()
	{
	}

	internal TaxonomySessionContext(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		this.site = site;
	}

	internal TaxonomySessionContext(SPServiceContext serviceContext)
	{
		CommonUtilities.ConfirmNotNull(serviceContext, "serviceContext");
		this.serviceContext = serviceContext;
	}
}
