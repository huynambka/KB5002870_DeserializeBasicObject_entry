using System;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal class SharePointThrottlingRulesProvider : IThrottlingRulesProvider
{
	private BdcServiceApplicationProxy proxy;

	public SharePointThrottlingRulesProvider(BdcServiceApplicationProxy proxy)
	{
		if (proxy == null)
		{
			throw new ArgumentNullException("proxy");
		}
		this.proxy = proxy;
	}

	SafetyNetStruct[] IThrottlingRulesProvider.GetThrottlingRules()
	{
		return proxy.GetThrottlingRules();
	}

	void IThrottlingRulesProvider.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		proxy.RemoveThrottlingRule(safetyNetStruct);
	}

	void IThrottlingRulesProvider.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		proxy.AddThrottlingRule(safetyNetStruct);
	}
}
