using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class SiteDesignMetadataLoader
{
	private Guid _siteDesignId;

	private SiteDesignMetadata _siteDesignMetadata;

	private bool _useSiteDesignId;

	internal SiteDesignMetadataLoader(Guid siteDesignId)
	{
		_siteDesignId = siteDesignId;
		_useSiteDesignId = true;
	}

	internal SiteDesignMetadataLoader(SiteDesignMetadata siteDesignMetadata)
	{
		_siteDesignMetadata = siteDesignMetadata;
		_useSiteDesignId = false;
	}

	internal SiteDesignMetadata LoadSiteDesignMetadata(IStorageProvider storageProvider)
	{
		if (_useSiteDesignId)
		{
			ULS.SendTraceTag(24446984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteDesignMetadataLoader: Load using siteDesign id");
			return storageProvider.GetSiteDesignMetadata(_siteDesignId);
		}
		ULS.SendTraceTag(24446985u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteDesignMetadataLoader: Load using web template");
		return _siteDesignMetadata;
	}
}
