using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class StandaloneTopologyValidator : TopologyValidatorBase
{
	internal StandaloneTopologyValidator()
		: base(TopologyClassification.Standalone)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: true));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		HitcountRule rule = new HitcountRule(1, 1);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService, rule);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService | ValidatedPortalService.DocumentService, rule);
	}
}
