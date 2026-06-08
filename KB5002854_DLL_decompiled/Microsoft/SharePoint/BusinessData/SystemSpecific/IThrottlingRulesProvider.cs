using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal interface IThrottlingRulesProvider
{
	SafetyNetStruct[] GetThrottlingRules();

	void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct);

	void AddThrottlingRule(SafetyNetStruct safetyNetStruct);
}
