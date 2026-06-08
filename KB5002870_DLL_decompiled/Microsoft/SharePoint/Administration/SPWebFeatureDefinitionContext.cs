using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPWebFeatureDefinitionContext : SPUserCodeFeatureDefinitionContext
{
	private Guid? m_solutionWebId;

	private SPSolutionLevel m_SolutionLevel;

	internal override Guid? SolutionWebId => m_solutionWebId;

	internal override SPSolutionLevel SolutionLevel => m_SolutionLevel;

	internal override SPFeatureDefinitionScope FeatureDefinitionScope => SPFeatureDefinitionScope.Web;

	internal SPWebFeatureDefinitionContext(SPUserSolution solution, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, string signature)
		: base(solution, solutionId, signature)
	{
		m_solutionWebId = solutionWebId;
		m_SolutionLevel = solutionLevel;
	}
}
