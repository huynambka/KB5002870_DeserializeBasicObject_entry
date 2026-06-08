using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class DivisionalTopologyValidator : TopologyValidatorBase
{
	internal DivisionalTopologyValidator()
		: base(TopologyClassification.Divisional)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService, new HitcountRule(1, 2));
		AddRule(ValidatedPortalService.DatabaseService, new HitcountRule(1, int.MaxValue));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
	}
}
