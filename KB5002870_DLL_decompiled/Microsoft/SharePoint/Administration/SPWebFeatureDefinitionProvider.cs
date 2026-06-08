using System;
using System.Collections;

namespace Microsoft.SharePoint.Administration;

internal class SPWebFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
{
	private SPWeb m_web;

	internal SPWeb SPWeb => m_web;

	protected override int SiteCompatibilityLevel => m_web.Site.CompatibilityLevel;

	internal SPWebFeatureDefinitionProvider(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	protected override IEnumerable GetSolutions()
	{
		return m_web.Solutions;
	}

	protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
	{
		return m_web.Solutions?.GetUserSolutionForDelayLoad(feature);
	}
}
