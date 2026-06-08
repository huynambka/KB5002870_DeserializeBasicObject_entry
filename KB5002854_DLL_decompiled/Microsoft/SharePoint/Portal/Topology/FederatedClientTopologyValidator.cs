using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class FederatedClientTopologyValidator : TopologyValidatorBase
{
	internal FederatedClientTopologyValidator()
		: base(TopologyClassification.FederatedClient)
	{
		AddRule(GlobalSetting.IsStandalone, new BooleanRule(expected: false));
		AddRule(GlobalSetting.IsFederated, new BooleanRule(expected: true));
		AddRule(GlobalSetting.IsCentral, new BooleanRule(expected: false));
		AddRule(ValidatedPortalService.WebService, new HitcountRule(1, int.MaxValue));
		AddRule(ValidatedPortalService.DocumentService, new HitcountRule(0, 1));
		AddRule(ValidatedPortalService.DatabaseService, new HitcountRule(1, int.MaxValue));
	}
}
