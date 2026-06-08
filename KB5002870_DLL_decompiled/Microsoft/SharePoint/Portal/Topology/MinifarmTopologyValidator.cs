using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class MinifarmTopologyValidator : TopologyValidatorBase
{
	internal MinifarmTopologyValidator()
		: base(TopologyClassification.Minifarm)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		HitcountRule rule = new HitcountRule(1, 1);
		AddRule(ValidatedPortalService.WebService, rule);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DocumentService, rule);
		AddRule(ValidatedPortalService.DatabaseService, new HitcountRule(1, int.MaxValue));
	}
}
