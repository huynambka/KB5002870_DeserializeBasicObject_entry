namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal static class Constants
{
	internal const string Contact = "Contact";

	internal const string ContactFilter = "(objectClass=contact)";

	internal const string Group = "Group";

	internal const string GroupFilter = "(objectClass=group)";

	public const string IsSharePointOnlineObject = "SPO-IsSharePointOnlineObject";

	internal const string MSCcsDesiredCapability = "msCCS-DesiredCapability";

	internal const string MSCcsProvisionStatusCode = "msCCS-ProvisionStatusCode";

	internal const string MSCcsProvisionStatusDetail = "msCCS-ProvisionStatusDetail";

	internal const string MSCcsProvisionedCapability = "msCCS-ProvisionedCapability";

	internal const string MSCcsProvisionedInfo = "msCCS-ProvisionedInfo";

	internal const string MSCcsServiceInstance = "msCCS-ServiceInstance";

	internal const string MSCcsServiceType = "msCCS-ServiceType";

	internal const string MSCcsSubscriptionUser = "msCCS-SubscriptionUser";

	internal const string MSCcsWindowsLiveId = "msCCS-WindowsLiveId";

	internal const string MSExchHideFromAddressLists = "msExchHideFromAddressLists";

	internal const string MSExchRecipientTypeDetails = "msExchRecipientTypeDetails";

	internal const string MSOnlineAccountEnabled = "msOnline-AccountEnabled";

	internal const string MSOnlineAlias = "msOnline-Alias";

	internal const string MSOnlineAssignedPlan = "msOnline-AssignedPlan";

	internal const string MSOnlineCapability = "msOnline-Capability";

	internal const string MSOnlineGroupType = "msOnline-GroupType";

	internal const string MSOnlineIsPublic = "msOnline-IsPublic";

	internal const string MSOnlineMaximumOverageUnits = "msOnline-MaximumOverageUnits";

	internal const string MSOnlineObjectId = "msOnline-ObjectID";

	internal const string MSOnlinePendingDeletion = "msOnline-PendingDeletion";

	internal const string MSOnlinePlaceholder = "msOnline-Placeholder";

	internal const string MSOnlinePreferredDataLocation = "msOnline-PreferredDataLocation";

	internal const string MSOnlinePrepaidUnits = "msOnline-PrepaidUnits";

	internal const string MSOnlineProvisionedPlan = "msOnline-ProvisionedPlan";

	internal const string MSOnlineProvisioningDue = "msOnline-ProvisioningDue";

	internal const string MSOnlineProvisioningStamp = "msOnline-ProvisioningStamp";

	internal const string MSOnlinePublishingStamp = "msOnline-PublishingStamp";

	internal const string MSOnlineReportingStamp = "msOnline-ReportingStamp";

	internal const string MSOnlineServiceInfo = "msOnline-ServiceInfo";

	internal const string MSOnlineServiceType = "msOnline-ServiceType";

	internal const string MSOnlineSoftDeletionTimestamp = "msOnline-SoftDeletionTimestamp";

	internal const string MSOnlineSubscribedPlan = "msOnline-SubscribedPlan";

	internal const string MSOnlineSyncCookie = "msOnline-SyncCookie";

	internal const string MSOnlineUsageLocation = "msOnline-UsageLocation";

	internal const string MSOnlineUserPrincipalName = "msOnline-UserPrincipalName";

	internal const string MSOnlineUserType = "msOnline-UserType";

	internal const string MSOnlineVerifiedDomain = "msOnline-VerifiedDomain";

	internal const string MSOnlineWellKnownObject = "msOnline-WellKnownObject";

	internal const string MSOnlineWindowsLiveNetId = "msOnline-WindowsLiveNetId";

	internal const string OrganizationalUnit = "organizationalUnit";

	internal const string PartnerFPO = "msOnline-ForeignPrincipal";

	internal const string PreferredLanguage = "preferredLanguage";

	internal const string ShareByEmailFPO = "SPO-ExtranetUserForeignPrincipal";

	internal const string SourceObjectDN = "msDS-SourceObjectDN";

	internal const string User = "User";

	internal const string UserDisabledItemFilter = "(objectClass=user)(!userAccountControl:1.2.840.113556.1.4.803:=2)";

	internal const string UserFilter = "(objectClass=user)";

	internal const string UserGroupfilter = "(|(objectClass=user)(objectClass=group))";

	internal const string UserPDLFilter = "(&(objectClass=user)(msOnline-PreferredDataLocation=*))";
}
