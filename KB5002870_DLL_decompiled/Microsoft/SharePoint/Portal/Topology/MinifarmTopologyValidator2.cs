using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class MinifarmTopologyValidator2 : TopologyValidatorBase
{
	internal MinifarmTopologyValidator2()
		: base(TopologyClassification.Minifarm)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService, new HitcountRule(1, 1));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
		AddRule(ValidatedPortalService.DatabaseService, new HitcountRule(1, int.MaxValue));
	}
}
