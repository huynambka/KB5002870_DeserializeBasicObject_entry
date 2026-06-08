using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class DeveloperTopologyValidator : TopologyValidatorBase
{
	internal DeveloperTopologyValidator()
		: base(TopologyClassification.Developer)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		HitcountRule rule = new HitcountRule(1, 1);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService, rule);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService | ValidatedPortalService.DocumentService, rule);
	}
}
