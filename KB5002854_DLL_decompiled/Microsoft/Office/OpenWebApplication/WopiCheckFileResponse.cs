using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckFileResponse
{
	[DataMember]
	public string Version { get; set; }

	[DataMember]
	public string BaseFileName { get; set; }

	[DataMember]
	public string FileExtension { get; set; }

	[DataMember]
	public string OwnerId { get; set; }

	[DataMember]
	public long Size { get; set; }

	[DataMember]
	public string SHA256 { get; set; }

	[DataMember]
	public string UniqueContentId { get; set; }

	[DataMember]
	public string AppCatalogUrl { get; set; }

	[DataMember]
	public string ClientUrl { get; set; }

	[DataMember]
	public string DownloadUrl { get; set; }

	[DataMember]
	public bool ClosePostMessage { get; set; }

	[DataMember]
	public string CloseUrl { get; set; }

	[DataMember]
	public bool CloseButtonClosesWindow { get; set; }

	[DataMember]
	public string HostViewUrl { get; set; }

	[DataMember]
	public string HostEditUrl { get; set; }

	[DataMember]
	public bool EditModePostMessage { get; set; }

	[DataMember]
	public string HostEmbeddedViewUrl { get; set; }

	[DataMember]
	public string HostEmbeddedEditUrl { get; set; }

	[DataMember]
	public string FileEmbedCommandUrl { get; set; }

	[DataMember]
	public bool FileEmbedCommandPostMessage { get; set; }

	[DataMember]
	public string HostDivSyndicationViewUrl { get; set; }

	[DataMember]
	public string HostRestUrl { get; set; }

	[DataMember]
	public string FileUrl { get; set; }

	[DataMember]
	public string PostMessageOrigin { get; set; }

	[DataMember]
	public bool EditNotificationPostMessage { get; set; }

	[DataMember]
	public bool FileSharingPostMessage { get; set; }

	[DataMember]
	public string FileSharingUrl { get; set; }

	[DataMember]
	public string PrivacyUrl { get; set; }

	[DataMember]
	public string TermsOfUseUrl { get; set; }

	[DataMember]
	public bool UserCanReview { get; set; }

	[DataMember]
	public bool SupportsReviewing { get; set; }

	[DataMember]
	public bool UserCanWrite { get; set; }

	[DataMember]
	public bool WebEditingDisabled { get; set; }

	[DataMember]
	public bool ReadOnly { get; set; }

	[DataMember]
	public bool RestrictedWebViewOnly { get; set; }

	[DataMember]
	public bool UserCanNotWriteRelative { get; set; }

	[DataMember]
	public bool UserCanPresent { get; set; }

	[DataMember]
	public bool UserCanAttend { get; set; }

	[DataMember]
	public bool UserCanRename { get; set; }

	[DataMember]
	public bool SupportsScenarioLinks { get; set; }

	[DataMember]
	public bool SupportsCheckPolicy { get; set; }

	[DataMember]
	public bool PolicyCheckPostMessage { get; set; }

	[DataMember]
	public bool SupportsUpdate { get; set; }

	[DataMember]
	public bool SupportsLocks { get; set; }

	[DataMember]
	public bool SupportsCobalt { get; set; }

	[DataMember]
	public bool SupportsFileCreation { get; set; }

	[DataMember]
	public bool SupportsFolders { get; set; }

	[DataMember]
	public bool SupportsCoauth { get; set; }

	[DataMember]
	public bool SupportsSecureStore { get; set; }

	[DataMember]
	public bool SupportsRename { get; set; }

	[DataMember]
	public bool InsertImagePostMessage { get; set; }

	[DataMember]
	public string BreadcrumbBrandName { get; set; }

	[DataMember]
	public string BreadcrumbBrandUrl { get; set; }

	[DataMember]
	public string BreadcrumbFolderUrl { get; set; }

	[DataMember]
	public string BreadcrumbFolderName { get; set; }

	[DataMember]
	public string BreadcrumbDocName { get; set; }

	[DataMember]
	public string SignoutUrl { get; set; }

	[DataMember]
	public string SignInUrl { get; set; }

	[DataMember]
	public string HostName { get; set; }

	[DataMember]
	public bool DisableBrowserCachingOfUserContent { get; set; }

	[DataMember]
	public bool DisablePrint { get; set; }

	[DataMember]
	public bool DisableTranslation { get; set; }

	[DataMember]
	public bool ProtectInClient { get; set; }

	[DataMember]
	public string IrmPolicyTitle { get; set; }

	[DataMember]
	public string IrmPolicyDescription { get; set; }

	[DataMember]
	public string UserId { get; set; }

	[DataMember]
	public string UserFriendlyName { get; set; }

	[DataMember]
	public string PresenceUserId { get; set; }

	[DataMember]
	public string TimeZone { get; set; }

	[DataMember]
	public string HostNotes { get; set; }

	[DataMember]
	public string PresenceProvider { get; set; }

	[DataMember]
	public string HostAuthenticationId { get; set; }

	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public bool AllowExternalMarketplace { get; set; }

	[DataMember]
	public int FileNameMaxLength { get; set; }

	[DataMember]
	public bool EditingCannotSave { get; set; }

	[DataMember]
	public string UserPrincipalName { get; set; }

	[DataMember]
	public bool IsYammerEnabled { get; set; }

	[DataMember]
	public string OfficeCollaborationServiceEndpointUrl { get; set; }

	[DataMember]
	public bool LicenseCheckForEditIsEnabled { get; set; }

	[DataMember]
	public bool IsEduUser { get; set; }

	[DataMember]
	public string EditAndReplyUrl { get; set; }

	[DataMember]
	public string UserInfo { get; set; }

	[DataMember]
	public string LicensedOrganization { get; set; }

	[DataMember]
	public bool SupportsUserInfo { get; set; }

	[DataMember]
	public bool SupportsContactsResolution { get; set; }

	[DataMember]
	public bool SupportsContainers { get; set; }

	[DataMember]
	public bool SupportsEcosystem { get; set; }

	[DataMember]
	public bool SupportsGetLock { get; set; }

	[DataMember]
	public bool SupportsExtendedLockLength { get; set; }

	[DataMember]
	public bool SupportsDeleteFile { get; set; }

	[DataMember]
	public string LastModifiedTime { get; set; }

	[DataMember]
	public string EmbeddingPageOrigin { get; set; }

	[DataMember]
	public string EmbeddingPageSessionInfo { get; set; }

	[DataMember]
	public string AADUserObjectId { get; set; }

	[DataMember]
	public bool AllowAdditionalMicrosoftServices { get; set; }

	[DataMember]
	public bool AllowErrorReportPrompt { get; set; }

	[DataMember]
	public string[] WorkflowType { get; set; }

	[DataMember]
	public bool WorkflowPostMessage { get; set; }

	[DataMember]
	public string WorkflowUrl { get; set; }

	[DataMember]
	public string[] SupportedShareUrlTypes { get; set; }

	[DataMember]
	public bool IsAnonymousUser { get; set; }

	[DataMember]
	public bool FileVersionPostMessage { get; set; }

	[DataMember]
	public string FileVersionUrl { get; set; }

	[DataMember]
	public string HostAuthenticationIdType { get; set; }

	[DataMember]
	public bool OpenInClientPostMessage { get; set; }

	[DataMember]
	public string OpenInClientCommandUrl { get; set; }

	[DataMember]
	public string DirectInvokeDAVUrl { get; set; }

	[DataMember]
	public bool SupportsAddActivities { get; set; }

	[DataMember]
	public bool SupportsGetActivities { get; set; }

	[DataMember]
	public bool SupportsCheckUserAccess { get; set; }

	[DataMember]
	public bool SupportsGrantUserAccess { get; set; }

	[DataMember]
	public bool PermissionsPostMessage { get; set; }

	[DataMember]
	public bool ReportAbusePostMessage { get; set; }

	[DataMember]
	public string ReportAbuseUrl { get; set; }

	[DataMember]
	public bool AllowEarlyFeatures { get; set; }

	[DataMember]
	public string SafeLinksStatus { get; set; }

	[DataMember]
	public string[] EnabledApplicationFeatures { get; set; }

	[DataMember]
	public bool SupportsFileUserValue { get; set; }

	[DataMember]
	public bool AllowAddActivitiesUserBatching { get; set; }

	[DataMember]
	public bool SupportsPolicies { get; set; }

	[DataMember]
	public string AppliedPolicyId { get; set; }

	[DataMember]
	public bool ProtectedFile { get; set; }

	[DataMember]
	public long AccessTokenExpiry { get; set; }

	public WopiCheckFileResponse()
	{
		Size = -1L;
		Version = string.Empty;
		BaseFileName = string.Empty;
		FileExtension = string.Empty;
		OwnerId = string.Empty;
		SHA256 = string.Empty;
		UniqueContentId = string.Empty;
		AppCatalogUrl = string.Empty;
		ClientUrl = string.Empty;
		ClosePostMessage = false;
		CloseUrl = string.Empty;
		CloseButtonClosesWindow = false;
		HostViewUrl = string.Empty;
		HostEditUrl = string.Empty;
		EditModePostMessage = false;
		HostEmbeddedViewUrl = string.Empty;
		HostEmbeddedEditUrl = string.Empty;
		FileEmbedCommandUrl = string.Empty;
		FileEmbedCommandPostMessage = false;
		HostDivSyndicationViewUrl = string.Empty;
		HostRestUrl = string.Empty;
		FileUrl = string.Empty;
		PostMessageOrigin = string.Empty;
		FileSharingPostMessage = false;
		EditNotificationPostMessage = false;
		PrivacyUrl = string.Empty;
		TermsOfUseUrl = string.Empty;
		UserCanReview = false;
		SupportsReviewing = false;
		UserCanWrite = false;
		WebEditingDisabled = false;
		RestrictedWebViewOnly = false;
		ReadOnly = false;
		UserCanNotWriteRelative = false;
		UserCanPresent = false;
		UserCanAttend = false;
		UserCanRename = false;
		PolicyCheckPostMessage = false;
		SupportsCheckPolicy = false;
		SupportsScenarioLinks = false;
		SupportsUpdate = false;
		SupportsLocks = false;
		SupportsCobalt = false;
		SupportsFolders = false;
		SupportsCoauth = false;
		SupportsSecureStore = false;
		SupportsRename = false;
		SupportsUserInfo = false;
		SupportsContactsResolution = false;
		BreadcrumbBrandName = string.Empty;
		BreadcrumbBrandUrl = string.Empty;
		BreadcrumbFolderUrl = string.Empty;
		BreadcrumbFolderName = string.Empty;
		HostName = string.Empty;
		DisableBrowserCachingOfUserContent = false;
		DisablePrint = false;
		DisableTranslation = false;
		ProtectInClient = false;
		IrmPolicyTitle = string.Empty;
		IrmPolicyDescription = string.Empty;
		UserId = string.Empty;
		UserFriendlyName = string.Empty;
		PresenceUserId = string.Empty;
		PresenceProvider = string.Empty;
		TimeZone = string.Empty;
		HostAuthenticationId = string.Empty;
		TenantId = string.Empty;
		AllowExternalMarketplace = false;
		HostNotes = string.Empty;
		UserPrincipalName = string.Empty;
		AADUserObjectId = string.Empty;
		IsYammerEnabled = false;
		LicenseCheckForEditIsEnabled = false;
		IsEduUser = false;
		EditAndReplyUrl = string.Empty;
		UserInfo = string.Empty;
		LicensedOrganization = string.Empty;
		SupportsContainers = false;
		SupportsEcosystem = false;
		SupportsGetLock = false;
		SupportsExtendedLockLength = false;
		SupportsDeleteFile = false;
		LastModifiedTime = string.Empty;
		InsertImagePostMessage = false;
		EmbeddingPageOrigin = string.Empty;
		EmbeddingPageSessionInfo = string.Empty;
		OfficeCollaborationServiceEndpointUrl = string.Empty;
		WorkflowType = new string[0];
		WorkflowPostMessage = false;
		WorkflowUrl = string.Empty;
		AllowAdditionalMicrosoftServices = false;
		SupportedShareUrlTypes = new string[0];
		IsAnonymousUser = false;
		FileVersionPostMessage = false;
		FileVersionUrl = string.Empty;
		HostAuthenticationIdType = string.Empty;
		OpenInClientPostMessage = false;
		OpenInClientCommandUrl = string.Empty;
		DirectInvokeDAVUrl = string.Empty;
		SupportsAddActivities = false;
		SupportsGetActivities = false;
		SupportsCheckUserAccess = false;
		SupportsGrantUserAccess = false;
		PermissionsPostMessage = false;
		ReportAbusePostMessage = false;
		ReportAbuseUrl = string.Empty;
		AllowEarlyFeatures = false;
		SafeLinksStatus = string.Empty;
		SupportsFileUserValue = false;
		AllowAddActivitiesUserBatching = false;
		AccessTokenExpiry = 0L;
		EnabledApplicationFeatures = new string[0];
		SupportsPolicies = false;
		AppliedPolicyId = string.Empty;
		ProtectedFile = false;
	}
}
