using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class DeveloperTopologyValidator2 : TopologyValidatorBase
{
	internal DeveloperTopologyValidator2()
		: base(TopologyClassification.Developer)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService, new HitcountRule(1, 1));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
	}
}
