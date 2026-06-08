using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.ActivityManagement;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.PeopleHandler;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[DataContract]
[Serializable]
public abstract class BaseDocument : ILoadBalancerSessionIdentifier, IPerfCorrelatable
{
	public enum SafeLinksEnabledStatus
	{
		Unknown,
		True,
		False
	}

	public enum ContactsResolutionMode
	{
		Unknown,
		Exo,
		Wopi,
		Test
	}

	private static readonly Dictionary<string, string> EmptyHostNotes = new Dictionary<string, string>(0);

	[IgnoreDataMember]
	[NonSerialized]
	private string _logId;

	[IgnoreDataMember]
	[NonSerialized]
	private string _idAssociatedWithLogId;

	[IgnoreDataMember]
	[NonSerialized]
	private OfficeApplicationId _applicationId;

	[IgnoreDataMember]
	[NonSerialized]
	private string _applicationIdFromFrameUrl;

	[IgnoreDataMember]
	[NonSerialized]
	private string _uiCultureFromFrameUrl;

	[IgnoreDataMember]
	[NonSerialized]
	private BaseDocumentMeasurements _measurements;

	[IgnoreDataMember]
	[NonSerialized]
	private NameValueCollection _miniCheckParams = new NameValueCollection();

	public abstract string Id { get; }

	public abstract bool IsUserPinned { get; }

	public abstract bool IsChecked { get; }

	public virtual bool IsMiniChecked => false;

	public abstract bool IsVersionLocked { get; }

	public abstract string QuerySignatureWithoutVersion { get; }

	public virtual long AuthenticationExpiry => 0L;

	public abstract bool CanUseGetLock { get; }

	public abstract string CloseUrl { get; }

	protected virtual bool MakeLogIdSafeForLogging => Config.GetClusterSpecificValueWithFallback("BaseDocumentMakeLogIdSafeForLogging", defaultValue: true);

	public string LogId
	{
		get
		{
			if (!MakeLogIdSafeForLogging)
			{
				return Id;
			}
			if (Id == null)
			{
				return Id;
			}
			if (_logId != null && _idAssociatedWithLogId == Id)
			{
				return _logId;
			}
			_logId = GenerateHashCodeForId(Id);
			_idAssociatedWithLogId = Id;
			return _logId;
		}
	}

	public string PrivacyUrl => Config.GetValue("PrivacyUrl", string.Empty);

	public string TermsOfUseUrl => Config.GetValue("TermsOfUseUrl", string.Empty);

	public OfficeApplicationId ApplicationId
	{
		get
		{
			return _applicationId;
		}
		set
		{
			_applicationId = value;
		}
	}

	public string ApplicationIdFromFrameUrl
	{
		get
		{
			return _applicationIdFromFrameUrl;
		}
		set
		{
			_applicationIdFromFrameUrl = value;
		}
	}

	public string UiCultureFromFrameUrl
	{
		get
		{
			return _uiCultureFromFrameUrl;
		}
		set
		{
			_uiCultureFromFrameUrl = value;
		}
	}

	public virtual string QuerySignatureWithoutVersionWithSessionContext => QuerySignatureWithoutVersion;

	protected virtual string HostPageStatResponseHeader => null;

	public abstract PageStatsFlag PageStatsFlags { get; set; }

	public BaseDocumentMeasurements Measurements
	{
		get
		{
			return _measurements;
		}
		set
		{
			_measurements = value;
		}
	}

	public virtual string FileSource => string.Empty;

	public virtual int FileSourceId => 0;

	public virtual int ClusterId => 0;

	public virtual byte[] SHA256Hash => null;

	public abstract BaseUser PinnedUser { get; }

	string ILoadBalancerSessionIdentifier.LoadBalancerSessionId => CacheKey;

	public virtual string InternalExtraErrorInfo => string.Empty;

	public abstract string Version { get; }

	public abstract string QuerySignatureWithVersion { get; }

	public abstract string SubscriberId { get; }

	public abstract string QuerySignatureWithSubscriberId { get; }

	public abstract string RestPathPrefix { get; }

	public abstract bool Exists { get; }

	public abstract bool IsFolder { get; }

	public abstract string FileName { get; }

	public abstract CultureInfo Culture { get; }

	public abstract string ClientUrl { get; }

	public abstract string HostViewUrl { get; }

	public abstract string HostEditUrl { get; }

	public abstract BaseDocumentRights PinnedUsersRights { get; }

	public abstract bool WebEditingEnabled { get; }

	public abstract bool HideFormulas { get; }

	public abstract long Size { get; }

	public abstract bool SupportsCobalt { get; }

	public abstract bool SupportsViewing { get; }

	public abstract bool SupportsEditing { get; }

	public abstract bool SupportsCellStorage { get; }

	public abstract bool SupportsPublishing { get; }

	public abstract bool SupportsRename { get; }

	public abstract bool RequiresCheckout { get; }

	public abstract bool OpenInClientEditOnly { get; }

	public abstract HostTier HostTier { get; }

	public abstract string CacheKey { get; }

	public abstract string BreadcrumbBrandName { get; }

	public abstract string BreadcrumbBrandUrl { get; }

	public abstract string BreadcrumbFolderName { get; }

	public abstract string BreadcrumbFolderUrl { get; }

	public abstract string BreadcrumbDocName { get; }

	public abstract string SignoutUrl { get; }

	public abstract string FlightId { get; }

	public virtual string HostNameToIncludeInSavedStatus => null;

	public virtual bool UserCanWriteRelative
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserCanWriteRelative");
			return true;
		}
	}

	public virtual bool UserCanRename
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserCanRename");
			return false;
		}
	}

	public virtual bool SupportsVersioning
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsVersioning");
			return false;
		}
	}

	public virtual bool SupportsSecureStore
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsSecureStore");
			return false;
		}
	}

	public virtual bool SupportsPolicyCheck
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsPolicyCheck");
			return false;
		}
	}

	public virtual bool SupportsForms
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsForms");
			return false;
		}
	}

	public virtual bool SupportsRestrictedLinks
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsRestrictedLinks");
			return false;
		}
	}

	public virtual bool SupportsEditingWithLocks
	{
		get
		{
			ThrowIfNotMiniCheckedNorChecked("SupportsEditingWithLocks");
			return false;
		}
	}

	public virtual bool SupportsReviewing
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsReviewing");
			return false;
		}
	}

	public virtual bool SuppressSilverlightPrompt
	{
		get
		{
			ThrowIfNotCheckedNorExists("SuppressSilverlightPrompt");
			return false;
		}
	}

	public virtual bool SuppressHelp
	{
		get
		{
			ThrowIfNotCheckedNorExists("SuppressHelp");
			return false;
		}
	}

	public virtual bool SuppressFeedback => false;

	public virtual bool CloseButtonClosesWindow => false;

	public virtual bool SupportsFileCreation => false;

	public virtual string NewDocumentDestinationHost => string.Empty;

	public virtual bool IsFileUploadAllowed => false;

	public virtual bool NewDocumentTemplateUIEnabled => false;

	public virtual bool SupportsMruServiceRead => false;

	public virtual bool SupportsMruServiceHandlerRequestsForRead => false;

	public virtual bool SupportsMruServiceWrite => false;

	public virtual bool SupportsMruServiceHandlerRequestsForWrite => false;

	public bool DownloadCopyOnOpenInClient
	{
		get
		{
			if (!OpenInClientPostMessage && string.IsNullOrEmpty(ClientUrl) && string.IsNullOrEmpty(OpenInClientCommandUrl))
			{
				return !string.IsNullOrEmpty(DownloadACopyUrl);
			}
			return false;
		}
	}

	public virtual string FileExtension => GetFileExtensionFromFileName();

	public virtual string FeedbackDescription
	{
		get
		{
			ThrowIfNotCheckedNorExists("FeedbackDescription");
			return "";
		}
	}

	public virtual bool IsUnsanitizedDownloadACopyUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsUnsanitizedDownloadACopyUrl");
			return false;
		}
	}

	public virtual string SessionContext => string.Empty;

	public virtual string ReplyWithChangesUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("ReplyWithChangesUrl");
			return string.Empty;
		}
	}

	public virtual string HostEmbeddedViewUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostEmbeddedViewUrl");
			return string.Empty;
		}
	}

	public virtual string HostEmbeddedViewAuthKey
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostEmbeddedViewAuthKey");
			return string.Empty;
		}
	}

	public virtual string HostDivSyndicationViewUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostDivSyndicationViewUrl");
			return string.Empty;
		}
	}

	public virtual string HostRestUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostRestUrl");
			return string.Empty;
		}
	}

	public virtual string FileVersionUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileVersionUrl");
			return string.Empty;
		}
	}

	public virtual string FileEmbedCommandUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileEmbedCommandUrl");
			return string.Empty;
		}
	}

	public virtual string ReportAbuseUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("ReportAbuseUrl");
			return string.Empty;
		}
	}

	public virtual bool AllowEarlyFeatures
	{
		get
		{
			ThrowIfNotCheckedNorExists("AllowEarlyFeatures");
			return false;
		}
	}

	public virtual string OpenInClientCommandUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("OpenInClientCommandUrl");
			return string.Empty;
		}
	}

	public virtual bool ClosePostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("ClosePostMessage");
			return false;
		}
	}

	public virtual bool ReplyWithChangesPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("ReplyWithChangesPostMessage");
			return false;
		}
	}

	public virtual bool AllowBrowserToStoreUserContent
	{
		get
		{
			ThrowIfNotCheckedNorExists("AllowBrowserToStoreUserContent");
			return true;
		}
	}

	public virtual bool PrintingEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("PrintingEnabled");
			return true;
		}
	}

	public virtual bool TranslationEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("TranslationEnabled");
			return true;
		}
	}

	public virtual bool ProtectInClient
	{
		get
		{
			ThrowIfNotCheckedNorExists("ProtectInClient");
			return false;
		}
	}

	public virtual string IrmPolicyTitle
	{
		get
		{
			ThrowIfNotCheckedNorExists("IrmPolicyTitle");
			return string.Empty;
		}
	}

	public virtual string IrmPolicyDescription
	{
		get
		{
			ThrowIfNotCheckedNorExists("IrmPolicyDescription");
			return string.Empty;
		}
	}

	public virtual string BestGuessUserId
	{
		get
		{
			ThrowIfNotCheckedNorExists("BestGuessUserId");
			return string.Empty;
		}
	}

	public virtual string BestGuessUserFriendlyName
	{
		get
		{
			ThrowIfNotCheckedNorExists("BestGuessUserFriendlyName");
			return GuestUserName;
		}
	}

	public virtual string UserIdForAttribution
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserIdForAttribution");
			return string.Empty;
		}
	}

	public virtual bool UserNameUnknown
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserNameUnknown");
			return true;
		}
	}

	public virtual bool IsAnonymousUser
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsAnonymousUser");
			return false;
		}
	}

	public virtual bool IsCommercialUser
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsCommercialUser");
			return false;
		}
	}

	public virtual bool IsEduUser
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsEduUser");
			return false;
		}
	}

	public virtual string PresenceUserId
	{
		get
		{
			ThrowIfNotCheckedNorExists("PresenceUserId");
			return string.Empty;
		}
	}

	public virtual string HostActivityCreatorId
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostActivityCreatorId");
			return string.Empty;
		}
	}

	public virtual string HostActivityIdProvider
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostActivityIdProvider");
			return string.Empty;
		}
	}

	public virtual string PresenceProvider
	{
		get
		{
			ThrowIfNotCheckedNorExists("PresenceProvider");
			return string.Empty;
		}
	}

	public virtual string UserPrincipalName
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserPrincipalName");
			return string.Empty;
		}
	}

	public virtual string AADUserObjectId
	{
		get
		{
			ThrowIfNotCheckedNorExists("AADUserObjectId");
			return string.Empty;
		}
	}

	public virtual TimeZoneData BestGuessTimeZone
	{
		get
		{
			ThrowIfNotCheckedNorExists("BestGuessTimeZone");
			return null;
		}
	}

	public virtual string HostAuthenticationId
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostAuthenticationId");
			return string.Empty;
		}
	}

	public virtual HostAuthenticationIdType HostAuthenticationIdType
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostAuthenticationIdType");
			return HostAuthenticationIdType.None;
		}
	}

	public virtual UserIdFieldType UserIdField => UserIdFieldType.UserId;

	public virtual string LoggableUserId
	{
		get
		{
			ThrowIfNotCheckedNorExists("LoggableUserId");
			return string.Empty;
		}
	}

	public virtual string UserIdDoNotLog
	{
		get
		{
			ThrowIfNotCheckedNorExists("UserIdDoNotLog");
			return string.Empty;
		}
	}

	public virtual string Puid
	{
		get
		{
			ThrowIfNotCheckedNorExists("Puid");
			return string.Empty;
		}
	}

	public virtual string Cid
	{
		get
		{
			ThrowIfNotCheckedNorExists("Cid");
			return string.Empty;
		}
	}

	public virtual string LoggableOwnerId
	{
		get
		{
			ThrowIfNotCheckedNorExists("LoggableOwnerId");
			return string.Empty;
		}
	}

	public virtual string TenantId
	{
		get
		{
			ThrowIfNotCheckedNorExists("TenantId");
			return string.Empty;
		}
	}

	public virtual bool AllowExternalMarketplace
	{
		get
		{
			ThrowIfNotCheckedNorExists("AllowExternalMarketplace");
			return true;
		}
	}

	public virtual bool OpenInClientPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("OpenInClientPostMessage");
			return false;
		}
	}

	public virtual bool FileVersionPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileVersionPostMessage");
			return false;
		}
	}

	public virtual bool FileEmbedCommandPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileEmbedCommandPostMessage");
			return false;
		}
	}

	public virtual bool FilePropertiesPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("FilePropertiesPostMessage");
			return false;
		}
	}

	public virtual bool FileSharingPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileSharingPostMessage");
			return false;
		}
	}

	public virtual bool WorkflowPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("WorkflowPostMessage");
			return false;
		}
	}

	public virtual bool InsertOnlinePicturePostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("InsertOnlinePicturePostMessage");
			return false;
		}
	}

	public virtual bool CopyAndEditPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("CopyAndEditPostMessage");
			return false;
		}
	}

	public virtual bool EditNotificationPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("EditNotificationPostMessage");
			return false;
		}
	}

	public virtual bool EditModePostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("EditModePostMessage");
			return false;
		}
	}

	public virtual string PostMessageOrigin
	{
		get
		{
			ThrowIfNotCheckedNorExists("PostMessageOrigin");
			return string.Empty;
		}
	}

	public virtual string AccessTokenParamName => "access_token";

	public virtual string SignInUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("SignInUrl");
			return string.Empty;
		}
	}

	public virtual bool ReportAbusePostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("ReportAbusePostMessage");
			return false;
		}
	}

	public virtual bool PolicyCheckPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("PolicyCheckPostMessage");
			return false;
		}
	}

	public virtual bool RedeemForCommentingPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("RedeemForCommentingPostMessage");
			return false;
		}
	}

	public virtual bool SignInCommandPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("SignInCommandPostMessage");
			return false;
		}
	}

	public virtual bool ShareFormCommandPostMessage
	{
		get
		{
			ThrowIfNotCheckedNorExists("ShareFormCommandPostMessage");
			return false;
		}
	}

	public virtual string ShareFormCommandUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("ShareFormCommandUrl");
			return string.Empty;
		}
	}

	public virtual bool HostBIEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostBIEnabled");
			return false;
		}
	}

	public virtual bool HostExtendedBIEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostExtendedBIEnabled");
			return false;
		}
	}

	public virtual bool HostMsFormEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostMsFormEnabled");
			return false;
		}
	}

	public virtual Dictionary<string, string> HostNotes
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostNotes");
			return EmptyHostNotes;
		}
	}

	public virtual bool LimitedEdit
	{
		get
		{
			ThrowIfNotCheckedNorExists("LimitedEdit");
			return false;
		}
	}

	public virtual bool HostAuthenticatesUsersDuringOpenInClient => false;

	public virtual bool IsPdfAllowed => false;

	public virtual bool IsVisioEditSupportedOnHost => false;

	public virtual bool IsVisioExternalDataRefreshSupportedOnHost => false;

	public virtual bool IsVisioSupportedOnHost => false;

	public virtual bool IsLargeWorkbookSupported => false;

	public virtual bool IsThumbnailAllowed
	{
		get
		{
			if (!Config.IsProductionEnvironment() || !Config.GetValue("UseThumbnailHostAllowList", defaultValue: true))
			{
				return true;
			}
			if (!Config.TryGetValue<List<string>>("ThumbnailHostAllowList", out var value) || value.Count < 1)
			{
				return false;
			}
			foreach (string item in value)
			{
				if (item.Equals(FileSource, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
	}

	public virtual bool GetDataLossPreventionEnabledStatus
	{
		get
		{
			ThrowIfNotCheckedNorExists("GetDataLossPreventionEnabledStatus");
			return false;
		}
	}

	public virtual bool IsResumeAssistantTargettedForUser
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsResumeAssistantTargettedForUser");
			return false;
		}
	}

	public virtual SafeLinksEnabledStatus GetSafeLinksEnabledStatus
	{
		get
		{
			ThrowIfNotCheckedNorExists("GetSafeLinksEnabledStatus");
			return SafeLinksEnabledStatus.False;
		}
	}

	public string GetSafeLinksHashedLoggableUserId
	{
		get
		{
			ThrowIfNotCheckedNorExists("GetSafeLinksHashedLoggableUserId");
			return GenerateHashCodeForId(LoggableUserId);
		}
	}

	public virtual ContactsResolutionMode HostContactsResolutionMode
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostContactsResolutionMode");
			return ContactsResolutionMode.Unknown;
		}
	}

	public virtual bool IsAppsForOfficeSingleSignOnSupportedOnHost
	{
		get
		{
			ThrowIfNotCheckedNorExists("IsAppsForOfficeSingleSignOnSupportedOnHost");
			if (ConfigSettingsUtil.ListValueContainsEntry("AppsForOfficeSingleSignOnHostAllowList", FileSource))
			{
				if (Config.IsProductionEnvironment())
				{
					return !DogfoodUtil.IsDogfoodEnvironment();
				}
				return false;
			}
			return false;
		}
	}

	public virtual bool SupportsPolicies
	{
		get
		{
			ThrowIfNotCheckedNorExists("SupportsPolicies");
			return false;
		}
	}

	public virtual string AppliedPolicyId
	{
		get
		{
			ThrowIfNotCheckedNorExists("AppliedPolicyId");
			return string.Empty;
		}
	}

	public virtual bool ProtectedFile
	{
		get
		{
			ThrowIfNotCheckedNorExists("ProtectedFile");
			return false;
		}
	}

	public virtual int FileNameMaxLength
	{
		get
		{
			ThrowIfNotCheckedNorExists("FileNameMaxLength");
			return -1;
		}
	}

	public virtual bool SwitcherEnabledForHost => false;

	public virtual bool NotebooksButtonEnabledForHost => false;

	public virtual bool NotebookSearchIsEnabledForHost => false;

	public virtual bool WordViewerFocusIsDisabled => false;

	public virtual string AuthParamForHost => string.Empty;

	public virtual bool EditingCannotSave
	{
		get
		{
			ThrowIfNotChecked("EditingCannotSave");
			return false;
		}
	}

	public virtual bool IsYammerEnabled => false;

	public virtual string OfficeCollaborationServiceEndpointUrl
	{
		get
		{
			ThrowIfNotChecked("OfficeCollaborationServiceEndpointUrl");
			return string.Empty;
		}
	}

	public virtual bool LicenseCheckForEditIsEnabled
	{
		get
		{
			ThrowIfNotCheckedNorExists("LicenseCheckForEditIsEnabled");
			return false;
		}
	}

	public virtual DateTime LicenseTokenGoodUntil => DateTime.MinValue;

	public virtual string LicensedOrganization => string.Empty;

	public virtual uint? PrivacyNoticeVersionSeen
	{
		get
		{
			ThrowIfNotChecked("PrivacyNoticeVersionSeen");
			return null;
		}
	}

	public virtual bool AllowAdditionalMicrosoftServices => false;

	public virtual bool AllowErrorReportPrompt
	{
		get
		{
			ThrowIfNotMiniCheckedNorChecked("AllowErrorReportPrompt");
			return false;
		}
	}

	public virtual string OneNoteCaptureIFrameUrl => null;

	public virtual bool SupportsUserInfo => false;

	public virtual bool CanUseRoamingSettings => false;

	public virtual bool SupportsContactsResolution => false;

	public virtual bool SupportsContainers => false;

	public virtual bool SupportsEcosystem => false;

	public virtual bool SupportsGetLock => false;

	public virtual bool SupportsExtendedLockLength => false;

	public virtual bool SupportsDeleteFile => false;

	public virtual bool AllowAddActivitiesUserBatching => false;

	public virtual bool SupportsAddActivities => false;

	public virtual bool SupportsGetActivities => false;

	public virtual bool SupportsCheckUserAccess => false;

	public virtual bool SupportsGrantUserAccess => false;

	public virtual bool SupportsFileUserValue => false;

	public virtual bool PermissionsPostMessage => false;

	public virtual ShareUrlType SupportedShareUrlTypes { get; set; }

	public virtual bool SendDatacenterPrefix { get; set; }

	public virtual bool AllowHttpWriteStreamBuffering { get; set; }

	public virtual bool WordEditorFEHardAffinityIsAllowed => false;

	public virtual bool IsTellMeUpSellEnterpriseAllowed => false;

	public virtual bool IsOICEncodeUrlAllowed => false;

	public virtual string EmbeddingPageOrigin => string.Empty;

	public virtual string EmbeddingPageSessionInfo => string.Empty;

	public string SessionId { get; set; }

	public bool IsHostRequestLoggingActivated { get; protected set; }

	public abstract string FilePropertiesUrl { get; }

	public abstract string FileSharingUrl { get; }

	public abstract string CopyAndEditUrl { get; }

	public abstract string BinaryConversionSuccessUrl { get; }

	public abstract string BinaryConversionErrorUrl { get; }

	public abstract string BinaryConversionErrorNoRetryUrl { get; }

	public abstract string BinaryConversionTargetQuerySignature { get; }

	public abstract string DownloadACopyUrl { get; }

	public abstract string DirectInvokeDAVUrl { get; }

	public virtual WorkflowType WorkflowType
	{
		get
		{
			ThrowIfNotCheckedNorExists("WorkflowType");
			return WorkflowType.None;
		}
	}

	public virtual string WorkflowUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("WorkflowUrl");
			return string.Empty;
		}
	}

	public virtual string AppCatalogUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("AppCatalogUrl");
			return string.Empty;
		}
	}

	public virtual string HostCreateFormUrl
	{
		get
		{
			ThrowIfNotCheckedNorExists("HostCreateFormUrl");
			return string.Empty;
		}
	}

	protected virtual string GuestUserName => AApplication.GetResourceString("Guest", PinnedUser.RegionalSettings.UICultureForResx);

	public virtual bool IsEditAndReplyFlow => false;

	public virtual bool IsShowAdvertisementPaneAllowed => false;

	public virtual Guid? ServerDocId => null;

	public virtual string LastModifiedTime => null;

	public NameValueCollection MiniCheckParams => _miniCheckParams;

	public bool IsEmpty => Size <= 1;

	public string HideAppsExtensionUrl
	{
		get
		{
			string text = Config.GetValue("HideAppsExtensionUrl", string.Empty) + "?authType=";
			if (FileSource.Equals("OneDriveWOPI", StringComparison.OrdinalIgnoreCase))
			{
				return text + "1";
			}
			if (FileSource.Equals("SharePointOnline", StringComparison.OrdinalIgnoreCase))
			{
				return text + "2";
			}
			return text + "0";
		}
	}

	public static void PerfMeasurementForRequest(HttpRequestAsyncResult asyncResult, HttpRequestAsyncException delayedException)
	{
		try
		{
			if (asyncResult == null)
			{
				Log.TraceTag(21542817u, (LogCategory)670, Log.Level.Verbose, "PerfMeasurementForRequest: asyncResult is null, do nothing");
				return;
			}
			long timestamp = Stopwatch.GetTimestamp();
			long startedStopwatchTick = asyncResult.StartedStopwatchTick;
			Log.ShipAssertTag(21542818u, (LogCategory)670, startedStopwatchTick != 0, "beginStopwatchTick should not be zero");
			if (asyncResult.ResponseHeaders != null)
			{
				string text = asyncResult.LogPrefix.ToPerfString();
				int num = ((text.IndexOf("PutFile", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("PutRelativeFile", StringComparison.OrdinalIgnoreCase) >= 0) ? asyncResult.BytesWritten : asyncResult.BytesRead);
				PerfLogger.TraceOperation(Log.Level.Info, text, asyncResult.StatusCode == HttpStatusCode.OK && delayedException == null, string.Empty, asyncResult.StartedUtc, DateUtil.StopwatchTicksToMilliSeconds(checked(timestamp - startedStopwatchTick)), num);
			}
			else
			{
				Log.TraceTag(21542819u, (LogCategory)670, Log.Level.Warning, "headers in PerfMeasurementForRequest is null");
			}
		}
		catch (Exception exception)
		{
			ExceptionReporting.ReportExceptionTag(21542848u, (LogCategory)670, exception, "PerfMeasurementForRequest threw exception.");
		}
	}

	protected virtual string GenerateHashCodeForId(string id)
	{
		using HashAlgorithm hashAlgorithm = new SHA256CryptoServiceProvider();
		byte[] bytes = hashAlgorithm.ComputeHash(Encoding.ASCII.GetBytes(id));
		return CreateHexadecimalRepresentation(bytes);
	}

	private string CreateHexadecimalRepresentation(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b in bytes)
		{
			stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	protected bool IsPageStatsOnForServer()
	{
		return PageStats.CheckFlag(PageStatsFlags, PageStatsFlag.CollectOnServer);
	}

	protected bool IsPageStatsOnForHost()
	{
		return PageStats.CheckFlag(PageStatsFlags, PageStatsFlag.CollectFromHost);
	}

	public override bool Equals(object other)
	{
		if (other == null)
		{
			return false;
		}
		return string.Compare(((BaseDocument)other).QuerySignatureWithoutVersion, QuerySignatureWithoutVersion, StringComparison.Ordinal) == 0;
	}

	public override int GetHashCode()
	{
		return QuerySignatureWithoutVersion.GetHashCode();
	}

	string IPerfCorrelatable.GetPerfCorrelationKey()
	{
		return FileSource;
	}

	protected void ThrowIfNotChecked([CallerMemberName] string memberName = "")
	{
		if (!IsChecked)
		{
			Log.TraceTag(21542849u, (LogCategory)670, Log.Level.Error, "ThrowIfNotChecked: CheckFileInfo not called yet but tried to access member {0}", memberName);
			throw new CheckFileNeverCalledException();
		}
	}

	protected void ThrowIfNotMiniCheckedNorChecked([CallerMemberName] string memberName = "")
	{
		if (!IsMiniChecked && !IsChecked)
		{
			Log.TraceTag(21542850u, (LogCategory)670, Log.Level.Error, "ThrowIfNotMiniCheckedNorChecked: Mini/CheckFileInfo not called yet but tried to access member {0}", memberName);
			throw new CheckFileNeverCalledException();
		}
	}

	private void ThrowIfNotCheckedNorExists([CallerMemberName] string memberName = "")
	{
		if (!IsChecked)
		{
			Log.TraceTag(21542851u, (LogCategory)670, Log.Level.Error, "ThrowIfNotCheckedNorExists: CheckFileInfo not called yet but tried to access member {0}", memberName);
			throw new CheckFileNeverCalledException();
		}
		if (!Exists)
		{
			throw new FileUnknownException();
		}
	}

	protected virtual string GetFileExtensionFromFileName()
	{
		ThrowIfNotCheckedNorExists("GetFileExtensionFromFileName");
		if (FileName == null)
		{
			return null;
		}
		int num = FileName.LastIndexOf('.');
		if (num != -1 && num != checked(FileName.Length - 1))
		{
			return FileName.Substring(num);
		}
		return "";
	}

	protected bool IsOneNoteCaptureIframeForConsumerHostAllowList(string host)
	{
		if (!Config.TryGetValue<List<string>>("OneNoteCaptureIframeForConsumerHostAllowList", out var value))
		{
			return false;
		}
		return value.Any((string d) => d.Equals(host, StringComparison.OrdinalIgnoreCase));
	}

	protected bool IsOneNoteCaptureIframeForEnterpriseHostAllowList(string host)
	{
		if (!Config.TryGetValue<List<string>>("OneNoteCaptureIframeForEnterpriseHostAllowList", out var value))
		{
			return false;
		}
		return value.Any((string d) => d.Equals(host, StringComparison.OrdinalIgnoreCase));
	}

	public void ActivateHostRequestLogging(string sessionId)
	{
		SessionId = sessionId;
		IsHostRequestLoggingActivated = true;
	}

	public void CopyEphemeralStateFrom(BaseDocument that)
	{
		PageStatsFlags = that.PageStatsFlags;
		SessionId = that.SessionId;
		IsHostRequestLoggingActivated = that.IsHostRequestLoggingActivated;
		if (that.IsChecked && that.LimitedEdit)
		{
			DeclareRestrictedUse("LimitedEdit");
		}
	}

	public virtual bool ApplicationFeatureIsEnabled(string featureName)
	{
		return false;
	}

	public abstract byte[] SerializeBaseDocument();

	public abstract string CreateFullScreenUrl(string wacHostName, WacAppMode mode, string wacData);

	public abstract void LockCurrentVersion();

	public abstract void CloneCheckedInfo(BaseDocument doc);

	public abstract void PinUser(BaseUser user);

	public abstract void CheckInfo();

	public virtual Task CheckInfoAsync()
	{
		CheckInfo();
		return Task.FromResult(result: true);
	}

	public abstract void CheckInfoWithCanary(string canary);

	public virtual Task CheckInfoWithCanaryAsync(string canary)
	{
		CheckInfoWithCanary(canary);
		return Task.FromResult(result: true);
	}

	public abstract void ValidateCanary(string canary);

	public virtual string GetLock()
	{
		throw new NotImplementedException();
	}

	public virtual string Lock(string newLock)
	{
		throw new NotImplementedException();
	}

	public virtual void Unlock(string expectedLock)
	{
		throw new NotImplementedException();
	}

	public virtual void RefreshLock(string expectedLock)
	{
		throw new NotImplementedException();
	}

	public virtual void UnlockAndRelock(string expectedLock, string newLock)
	{
		throw new NotImplementedException();
	}

	public virtual void DeleteFromHost()
	{
		throw new NotImplementedException();
	}

	public virtual string RenameFile(string requestedName, string expectedLock)
	{
		throw new NotImplementedException();
	}

	public virtual void UpdateFileInfoAfterTemplateUpload(Stream templateStream)
	{
		throw new NotImplementedException();
	}

	public virtual ReadSecureStoreResult ReadSecureStore(string applicationId)
	{
		throw new NotImplementedException();
	}

	public virtual GetMoreInfoResult GetMoreInfo()
	{
		throw new NotImplementedException();
	}

	public virtual void PutUserInfo(string userInfo)
	{
		throw new NotImplementedException();
	}

	public abstract IAsyncResult BeginRead(Stream outputStream, int bytesToRead, AsyncCallback callback, object state);

	public abstract ReadRangeResult EndRead(IAsyncResult asyncResult);

	public virtual IAsyncResult BeginWrite(Stream inputStream, string expectedLock, AsyncCallback callback, object state, HostMetadata hostMetadata)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginPutSuggestedRelativeFile(Stream inputStream, long streamLength, string name, PutRelativeOptions options, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginPutSpecificRelativeFile(Stream inputStream, long streamLength, string name, PutRelativeOptions options, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual PutRelativeFileResult EndPutRelativeFile(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual void EndWrite(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginCobaltRequest(Stream inputStream, Stream outputStream, string rootOperation, AsyncCallback callback, object state, HostMetadata hostMetadata, int? timeout = null)
	{
		throw new NotImplementedException();
	}

	public virtual void EndCobaltRequest(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginRelativeCobaltRequest(string relativePath, Stream inputStream, Stream outputStream, string rootOperation, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual string EndRelativeCobaltRequest(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual List<FolderItem> EnumerateFolderContents()
	{
		throw new NotImplementedException();
	}

	public virtual List<FolderItem> EnumerateFolderContents(string targetPath)
	{
		throw new NotImplementedException();
	}

	public virtual Task<FileUserValueOperationStatusCode> SetFileUserValueAsync(string key, string value)
	{
		throw new NotImplementedException();
	}

	public virtual Task<GetFileUserValueResult> GetFileUserValueAsync(string key)
	{
		throw new NotImplementedException();
	}

	public virtual ICollection<AddActivityResult> AddActivities(ICollection<Activity> activities)
	{
		throw new NotImplementedException();
	}

	public virtual GetActivitiesResult GetActivities(int top, string skipToken, DateTime? olderThan, DateTime? newerThan, ICollection<string> allowedTypes)
	{
		throw new NotImplementedException();
	}

	public virtual ICollection<CheckUserAccessResult> CheckUserAccess(ICollection<CheckUserAccessPerson> persons)
	{
		throw new NotImplementedException();
	}

	public virtual ICollection<GrantUserAccessResult> GrantUserAccess(ICollection<CheckUserAccessPerson> persons, string scenario, bool grantReadAccess, bool grantWriteAccess, bool grantReviewAccess)
	{
		throw new NotImplementedException();
	}

	public virtual void DeclareRestrictedUse(string scenario)
	{
	}

	public virtual RestrictedLinkResult GetRestrictedLink(string scenario)
	{
		throw new NotImplementedException();
	}

	public virtual RevokeRestrictedLinkResult RevokeRestrictedLink(string scenario)
	{
		throw new NotImplementedException();
	}

	public virtual CheckPolicyResult CheckPolicy(string[] fragments, string loggingString)
	{
		throw new NotImplementedException();
	}

	public virtual void SetFormsKnowledge(string id, string title, bool exists)
	{
	}

	protected void LogSessionMetrics()
	{
		try
		{
			LogSessionMetricsInternal();
		}
		catch (Exception ex)
		{
			Log.TraceTag(21542852u, (LogCategory)385, Log.Level.Warning, "Exception calling LogSessionMetrics. Exception: {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
	}

	private void LogSessionMetricsInternal()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (PinnedUser != null)
		{
			RegionalSettings regionalSettings = PinnedUser.RegionalSettings;
			string value = string.Empty;
			try
			{
				if (regionalSettings.RequestedUILcid > 0)
				{
					value = CultureInfo.GetCultureInfo(regionalSettings.RequestedUILcid).ToString();
				}
			}
			catch (CultureNotFoundException)
			{
			}
			dictionary["ApplicationLCID"] = regionalSettings.UICulture.ToString();
			dictionary["BrowserLCID"] = value;
			dictionary["DataLCID"] = regionalSettings.DataCulture.ToString();
		}
		if (IsChecked && Exists)
		{
			dictionary["FileSize"] = Size;
			dictionary["FileExtension"] = ((Size > 0) ? FileExtension : string.Empty);
			dictionary["CacheID"] = CacheKey?.GetHashCode();
			if (!string.IsNullOrEmpty(TenantId))
			{
				dictionary["TenantId"] = TenantId;
			}
			if (PinnedUser != null)
			{
				dictionary["UserRights"] = PinnedUsersRights.ToString();
			}
		}
		string traceMessage = DataMiningLoggingUtils.FormatValues("BaseDocument::LogSessionMetrics", dictionary);
		Log.TraceTag(21542853u, (LogCategory)385, Log.Level.Info, traceMessage);
	}

	public abstract T GetFlightedSetting<T>();

	public abstract T GetFlightedSetting<T>(string flightId);

	public virtual void SetMiniCheckParams(HttpRequestBase request)
	{
	}

	public virtual void RunSecurityCheck(HttpRequestBase request)
	{
	}

	public virtual MiniCheckKeySet GetMiniCheckKey()
	{
		return null;
	}

	public virtual bool TryVerifyMiniCheck(BaseUser user)
	{
		return false;
	}

	public virtual void ReduceCheckedToMiniChecked()
	{
	}

	public virtual bool TryGetHostEcosystem(out HostEcosystem eco)
	{
		eco = null;
		return false;
	}

	public virtual void TryInitFlightIdBeforeFullCheck()
	{
	}
}
