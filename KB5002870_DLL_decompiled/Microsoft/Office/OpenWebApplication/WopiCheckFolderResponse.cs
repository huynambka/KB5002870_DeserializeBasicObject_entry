using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckFolderResponse
{
	[DataMember]
	public string FolderName { get; set; }

	[DataMember]
	public string OwnerId { get; set; }

	[DataMember]
	public string AppCatalogUrl { get; set; }

	[DataMember]
	public string ClientUrl { get; set; }

	[DataMember]
	public bool ClosePostMessage { get; set; }

	[DataMember]
	public string CloseUrl { get; set; }

	[DataMember]
	public string PostMessageOrigin { get; set; }

	[DataMember]
	public bool EditNotificationPostMessage { get; set; }

	[DataMember]
	public bool FileSharingPostMessage { get; set; }

	[DataMember]
	public string FileSharingUrl { get; set; }

	[DataMember]
	public bool CloseButtonClosesWindow { get; set; }

	[DataMember]
	public bool UserCanReview { get; set; }

	[DataMember]
	public bool UserCanWrite { get; set; }

	[DataMember]
	public bool WebEditingDisabled { get; set; }

	[DataMember]
	public string HostViewUrl { get; set; }

	[DataMember]
	public string HostEditUrl { get; set; }

	[DataMember]
	public string HostEmbeddedViewUrl { get; set; }

	[DataMember]
	public string HostEmbeddedEditUrl { get; set; }

	[DataMember]
	public string PrivacyUrl { get; set; }

	[DataMember]
	public string TermsOfUseUrl { get; set; }

	[DataMember]
	public string BreadcrumbBrandName { get; set; }

	[DataMember]
	public string BreadcrumbBrandUrl { get; set; }

	[DataMember]
	public string BreadcrumbBrandIconUrl { get; set; }

	[DataMember]
	public string BreadcrumbFolderUrl { get; set; }

	[DataMember]
	public string BreadcrumbFolderName { get; set; }

	[DataMember]
	public string BreadcrumbDocName { get; set; }

	[DataMember]
	public string SignoutUrl { get; set; }

	[DataMember]
	public string HostName { get; set; }

	[DataMember]
	public string UserId { get; set; }

	[DataMember]
	public string UserFriendlyName { get; set; }

	[DataMember]
	public bool SupportsSecureStore { get; set; }

	[DataMember]
	public string PresenceUserId { get; set; }

	[DataMember]
	public string PresenceProvider { get; set; }

	[DataMember]
	public string HostAuthenticationId { get; set; }

	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public string HostNotes { get; set; }

	[DataMember]
	public string UserPrincipalName { get; set; }

	[DataMember]
	public string AADUserObjectId { get; set; }

	[DataMember]
	public string[] WorkflowType { get; set; }

	[DataMember]
	public bool WorkflowPostMessage { get; set; }

	[DataMember]
	public string WorkflowUrl { get; set; }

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
	public bool DisablePrint { get; set; }

	[DataMember]
	public bool ProtectInClient { get; set; }

	[DataMember]
	public string IrmPolicyTitle { get; set; }

	[DataMember]
	public bool AllowExternalMarketplace { get; set; }

	[DataMember]
	public bool ReportAbusePostMessage { get; set; }

	[DataMember]
	public string ReportAbuseUrl { get; set; }

	[DataMember]
	public bool AllowEarlyFeatures { get; set; }

	[DataMember]
	public string IrmPolicyDescription { get; set; }

	[DataMember]
	public string SafeLinksStatus { get; set; }

	[DataMember]
	public bool SupportsFileUserValue { get; set; }

	[DataMember]
	public long AccessTokenExpiry { get; set; }

	public WopiCheckFolderResponse()
	{
		FolderName = string.Empty;
		OwnerId = string.Empty;
		AppCatalogUrl = string.Empty;
		ClosePostMessage = false;
		CloseUrl = string.Empty;
		CloseButtonClosesWindow = false;
		UserCanReview = false;
		UserCanWrite = false;
		WebEditingDisabled = false;
		HostViewUrl = string.Empty;
		HostEditUrl = string.Empty;
		HostEmbeddedViewUrl = string.Empty;
		HostEmbeddedEditUrl = string.Empty;
		PostMessageOrigin = string.Empty;
		FileSharingPostMessage = false;
		EditNotificationPostMessage = false;
		PrivacyUrl = string.Empty;
		TermsOfUseUrl = string.Empty;
		BreadcrumbBrandName = string.Empty;
		BreadcrumbBrandUrl = string.Empty;
		BreadcrumbFolderUrl = string.Empty;
		BreadcrumbFolderName = string.Empty;
		HostName = string.Empty;
		UserId = string.Empty;
		UserFriendlyName = string.Empty;
		SupportsSecureStore = false;
		PresenceUserId = string.Empty;
		PresenceProvider = string.Empty;
		HostAuthenticationId = string.Empty;
		TenantId = string.Empty;
		HostNotes = string.Empty;
		UserPrincipalName = string.Empty;
		AADUserObjectId = string.Empty;
		WorkflowType = new string[0];
		WorkflowPostMessage = false;
		WorkflowUrl = string.Empty;
		IsAnonymousUser = false;
		FileVersionPostMessage = false;
		FileVersionUrl = string.Empty;
		HostAuthenticationIdType = string.Empty;
		OpenInClientPostMessage = false;
		OpenInClientCommandUrl = string.Empty;
		DirectInvokeDAVUrl = string.Empty;
		DisablePrint = false;
		ProtectInClient = false;
		AllowExternalMarketplace = false;
		ReportAbusePostMessage = false;
		ReportAbuseUrl = string.Empty;
		AllowEarlyFeatures = false;
		IrmPolicyDescription = string.Empty;
		SafeLinksStatus = string.Empty;
		SupportsFileUserValue = false;
		AccessTokenExpiry = 0L;
	}
}
