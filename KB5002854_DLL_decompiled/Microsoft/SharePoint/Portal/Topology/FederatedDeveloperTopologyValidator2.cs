using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class FederatedDeveloperTopologyValidator2 : TopologyValidatorBase
{
	internal FederatedDeveloperTopologyValidator2()
		: base(TopologyClassification.FederatedDeveloper)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: true));
		AddRule(GlobalSetting.IsCentral, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService, new HitcountRule(1, 1));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
	}
}
