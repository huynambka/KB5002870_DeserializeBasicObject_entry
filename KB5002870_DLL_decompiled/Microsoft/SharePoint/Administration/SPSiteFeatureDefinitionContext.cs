using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPSiteFeatureDefinitionContext : SPUserCodeFeatureDefinitionContext
{
	internal override SPFeatureDefinitionScope FeatureDefinitionScope => SPFeatureDefinitionScope.Site;

	internal SPSiteFeatureDefinitionContext(SPUserSolution solution, Guid solutionId, string signature)
		: base(solution, solutionId, signature)
	{
	}
}
