using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E61301D5-EDDF-4752-BA10-09BBD7381B40")]
public enum CurrencySymbolPosition
{
	NotSpecified,
	Before,
	After,
	BeforeWithSpace,
	AfterWithSpace
}
