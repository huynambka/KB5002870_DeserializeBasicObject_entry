using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

internal interface IStorageProvider
{
	SiteScriptMetadata GetSiteScriptMetadata(Guid id);

	SiteScriptMetadata CreateSiteScript(SiteScriptCreationInfo info);

	void DeleteSiteScript(Guid id);

	SiteScriptMetadata[] GetSiteScripts();

	SiteDesignMetadata GetSiteDesignMetadata(Guid id);

	SiteDesignMetadata GetDefaultSiteDesign(SPWeb web);

	SiteDesignMetadata CreateSiteDesign(SiteDesignCreationInfo info);

	void DeleteSiteDesign(Guid id);

	SiteDesignMetadata[] GetSiteDesigns();

	SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo);

	SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo);

	void GrantSiteDesignRights(Guid id, IEnumerable<string> principalNames, SiteDesignPrincipalRights grantedRights);

	void RevokeSiteDesignRights(Guid id, IEnumerable<string> principalNames);

	SiteDesignPrincipal[] GetSiteDesignRights(Guid id);

	SiteDesignMetadata[] GetFilteredSiteDesigns();
}
