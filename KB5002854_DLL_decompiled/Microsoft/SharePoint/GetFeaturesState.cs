using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class GetFeaturesState
{
	private Guid m_featureId;

	private Version m_featureVersion;

	private SPFeatureScope m_featureScope;

	private Guid m_solutionId;

	private Guid? m_solutionWebId;

	private SPSolutionLevel m_solutionLevel;

	private bool m_needsUpgrade;

	private bool m_filterOnId;

	private bool m_filterOnVersion;

	private bool m_filterOnNeedsUpgrade;

	private bool m_filterOnSolution;

	internal Guid FeatureId => m_featureId;

	internal Version FeatureVersion => m_featureVersion;

	internal SPFeatureScope FeatureScope => m_featureScope;

	internal Guid SolutionId => m_solutionId;

	internal Guid? SolutionWebId => m_solutionWebId;

	internal SPSolutionLevel SolutionLevel => m_solutionLevel;

	internal bool NeedsUpgrade => m_needsUpgrade;

	internal bool FilterOnId => m_filterOnId;

	internal bool FilterOnVersion => m_filterOnVersion;

	internal bool FilterOnNeedsUpgrade => m_filterOnNeedsUpgrade;

	internal bool FilterOnSolution => m_filterOnSolution;

	internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel)
	{
		if (SPFeatureScope.ScopeInvalid == featureScope)
		{
			throw new ArgumentOutOfRangeException("featureScope");
		}
		if (Guid.Empty == featureId)
		{
			throw new ArgumentOutOfRangeException("featureId");
		}
		m_featureScope = featureScope;
		m_filterOnId = true;
		m_featureId = featureId;
		m_solutionLevel = solutionLevel;
	}

	internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel, Version featureVersion)
	{
		if (SPFeatureScope.ScopeInvalid == featureScope)
		{
			throw new ArgumentOutOfRangeException("featureScope");
		}
		if (Guid.Empty == featureId)
		{
			throw new ArgumentOutOfRangeException("featureId");
		}
		if (null == featureVersion)
		{
			throw new ArgumentNullException("featureVersion");
		}
		if (featureVersion.Major < 0 || featureVersion.Minor < 0 || featureVersion.Build < 0 || featureVersion.Revision < 0)
		{
			throw new ArgumentOutOfRangeException("version");
		}
		m_featureScope = featureScope;
		m_filterOnId = true;
		m_filterOnVersion = true;
		m_featureId = featureId;
		m_featureVersion = featureVersion;
		m_solutionLevel = solutionLevel;
	}

	internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel, bool needsUpgrade)
	{
		if (SPFeatureScope.ScopeInvalid == featureScope)
		{
			throw new ArgumentOutOfRangeException("featureScope");
		}
		if (Guid.Empty == featureId)
		{
			throw new ArgumentOutOfRangeException("featureId");
		}
		m_featureScope = featureScope;
		m_filterOnId = true;
		m_filterOnNeedsUpgrade = true;
		m_featureId = featureId;
		m_solutionLevel = solutionLevel;
		m_needsUpgrade = needsUpgrade;
	}

	internal GetFeaturesState(SPFeatureScope featureScope, SPSolutionLevel solutionLevel, bool needsUpgrade)
	{
		if (SPFeatureScope.ScopeInvalid == featureScope)
		{
			throw new ArgumentOutOfRangeException("featureScope");
		}
		m_featureScope = featureScope;
		m_solutionLevel = solutionLevel;
		m_filterOnNeedsUpgrade = true;
		m_needsUpgrade = needsUpgrade;
	}

	internal GetFeaturesState(SPFeatureScope scope, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel)
	{
		if (SPFeatureScope.Web != scope)
		{
			ULS.SendTraceTag(2154712u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState on solutions only support Web scoped features.");
			throw new ArgumentOutOfRangeException("scope");
		}
		if (solutionWebId.HasValue)
		{
			ULS.SendTraceTag(2154713u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState is not supported for Solutions associated with a Web.");
			throw new ArgumentOutOfRangeException("solutionWebId");
		}
		if (SPSolutionLevel.Active != solutionLevel)
		{
			ULS.SendTraceTag(2154714u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState is not supported for a solutionlevel other than SPSolutionLevel.Active.");
			throw new ArgumentOutOfRangeException("solutionLevel");
		}
		m_featureScope = scope;
		m_solutionLevel = solutionLevel;
		m_solutionId = solutionId;
		m_solutionWebId = solutionWebId;
		m_filterOnSolution = true;
	}
}
