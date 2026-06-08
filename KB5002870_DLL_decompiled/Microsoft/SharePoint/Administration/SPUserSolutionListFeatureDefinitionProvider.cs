using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPUserSolutionListFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
{
	private List<SPUserSolution> m_solutions;

	private int m_siteCompatibilityLevel;

	protected override int SiteCompatibilityLevel => m_siteCompatibilityLevel;

	internal SPUserSolutionListFeatureDefinitionProvider(List<SPUserSolution> solutions, int siteCompatibilityLevel)
	{
		if (solutions == null)
		{
			throw new ArgumentNullException("solutions");
		}
		m_solutions = solutions;
		m_siteCompatibilityLevel = siteCompatibilityLevel;
	}

	protected override IEnumerable GetSolutions()
	{
		return m_solutions;
	}

	protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
	{
		ULS.SendTraceTag(2238423u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPUserSolutinListFeatureDefinitionProvider.GetUserSolutionForDelay shoud not be called.");
		throw new NotImplementedException();
	}
}
