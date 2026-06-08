using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class EnterpriseTopologyValidator : TopologyValidatorBase
{
	internal EnterpriseTopologyValidator()
		: base(TopologyClassification.Enterprise)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService, new HitcountRule(2, int.MaxValue));
		AddRule(ValidatedPortalService.DatabaseService, new HitcountRule(1, int.MaxValue));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
	}
}
