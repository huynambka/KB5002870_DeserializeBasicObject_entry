using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class FederatedDeveloperTopologyValidator : TopologyValidatorBase
{
	internal FederatedDeveloperTopologyValidator()
		: base(TopologyClassification.FederatedDeveloper)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: true));
		AddRule(GlobalSetting.IsCentral, new BooleanRule(expected: false));
		HitcountRule rule = new HitcountRule(1, 1);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService, rule);
		AddRule(ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService | ValidatedPortalService.DocumentService, rule);
	}
}
