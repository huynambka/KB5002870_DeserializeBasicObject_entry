using System;
using System.Collections;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
{
	private SPSite m_site;

	internal SPSite Site => m_site;

	protected override int SiteCompatibilityLevel => m_site.CompatibilityLevel;

	internal SPSiteFeatureDefinitionProvider(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException();
		}
		m_site = site;
	}

	protected override IEnumerable GetSolutions()
	{
		return m_site.Solutions;
	}

	protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
	{
		return m_site.Solutions?.GetUserSolutionForDelayLoad(feature);
	}
}
