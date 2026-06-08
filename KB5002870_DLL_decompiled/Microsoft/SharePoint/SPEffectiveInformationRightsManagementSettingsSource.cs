using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SPEffectiveInformationRightsManagementSettingsSource", ServerTypeId = "DBDB3171-0128-47C0-BA12-F6D7AAC09B9D")]
public enum SPEffectiveInformationRightsManagementSettingsSource
{
	None,
	File,
	List,
	Rule
}
