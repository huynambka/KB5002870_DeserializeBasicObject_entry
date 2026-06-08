using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint;

internal class SPSharingEmailDataProvider
{
	private SPWeb web;

	private SPUser sender;

	private SPListItem sharedItem;

	private string customMessage;

	private string customMessageHtml;

	private string anonymousUrl;

	private CultureInfo defaultEmailCulture;

	private string sharedObjectTitle;

	private string itemDirectLinkText;

	private string resourceLinkToUse;

	private string directUrl;

	private string followUrl;

	private string previewUrl;

	private string sharingDefaultMessageResource;

	private string sharingDirectLinkResource;

	private string sharingFollowLinkResource;

	private bool isSiteShare;

	private bool usefollowOrDelveFooter;

	private bool emailComponentInitialized;

	private string fileExtension;

	private bool fileExtensionInitialized;

	private string thumbnailUrl;

	private bool thumbnailUrlInitialized;

	private Uri delveUri;

	private string mySiteHostUrl;

	private List<SPUser> internalRecipients = new List<SPUser>();

	private List<string> externalRecipientEmails = new List<string>();

	private List<string> ccRecipientEmails = new List<string>();

	private List<string> bccRecipientEmails = new List<string>();

	private SharingLinkInfo sharingLinkInfo;

	private string clickThroughId;

	internal string CustomMessage
	{
		get
		{
			if (string.IsNullOrEmpty(customMessage))
			{
				EnsureMessageComponents();
				customMessage = SPResource.GetString(defaultEmailCulture, sharingDefaultMessageResource, SenderFullName);
			}
			return customMessage;
		}
	}

	internal string CustomMessageHtml
	{
		get
		{
			if (string.IsNullOrEmpty(customMessageHtml))
			{
				customMessageHtml = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(CustomMessage, allowHtmlTags: false);
			}
			return customMessageHtml;
		}
	}

	internal string SharedObjectTitle
	{
		get
		{
			EnsureMessageComponents();
			return sharedObjectTitle;
		}
	}

	internal string SenderFullName => sender.Name;

	internal string DirectUrl
	{
		get
		{
			EnsureMessageComponents();
			return directUrl;
		}
	}

	internal string FileExtension
	{
		get
		{
			if (!fileExtensionInitialized)
			{
				fileExtension = GetFileExtension(sharedItem);
				fileExtensionInitialized = true;
			}
			return fileExtension;
		}
	}

	internal string ThumbnailUrl
	{
		get
		{
			if (!thumbnailUrlInitialized)
			{
				using (new SPMonitoredScope("SPSharingEmailDataProvider:ThumbnailUrl", TraceSeverity.High, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
				{
					if (sharedItem.File != null && IsPreviewSupported(FileExtension))
					{
						thumbnailUrl = sharedItem.File.GetImagePreviewUri(320, 180, "EmailClient").AbsoluteUri;
					}
				}
				thumbnailUrlInitialized = true;
			}
			return thumbnailUrl;
		}
	}

	internal Uri DelveUrl
	{
		get
		{
			if (delveUri == null)
			{
				delveUri = GenerateDelveUri();
			}
			return delveUri;
		}
	}

	internal string MySiteHostUrl
	{
		get
		{
			if (string.IsNullOrEmpty(mySiteHostUrl))
			{
				mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
			}
			return mySiteHostUrl;
		}
	}

	internal List<ActivityIdentity> Recipients
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			List<ActivityIdentity> list = SPSharingEmailHelper.SpUserListToActivityIdentityList(internalRecipients);
			foreach (string externalRecipientEmail in externalRecipientEmails)
			{
				EmailIdentity val = new EmailIdentity();
				val.Email = externalRecipientEmail;
				list.Add((ActivityIdentity)(object)val);
			}
			return list;
		}
	}

	internal List<string> CcRecipients => ccRecipientEmails;

	internal List<string> BccRecipients => bccRecipientEmails;

	internal LinkAccessLevel? SharingLinkAccessLevel
	{
		get
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			if (sharingLinkInfo == null)
			{
				if (!string.IsNullOrEmpty(anonymousUrl))
				{
					return (LinkAccessLevel)1;
				}
				if (!string.IsNullOrEmpty(resourceLinkToUse))
				{
					ULS.SendTraceTag(24241184u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Not enough information to determine link access level.");
					return null;
				}
				return (LinkAccessLevel)0;
			}
			return GetLinkAccessLevel(sharingLinkInfo);
		}
	}

	public SPSharingEmailDataProvider(SPWeb web, SPUser sender, List<SPUser> internalUserList, List<string> externalEmailList, List<string> ccEmailList, List<string> bccEmailList, SPListItem sharedItem, string customMessage, CultureInfo defaultCulture, string anonymousUrl, string resourceLinkToUse, string clickThroughId = null)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (sharedItem == null)
		{
			throw new ArgumentNullException("sharedItem");
		}
		this.web = web;
		this.sender = sender ?? web.CurrentUser;
		this.sharedItem = sharedItem;
		this.customMessage = customMessage;
		this.anonymousUrl = anonymousUrl;
		defaultEmailCulture = defaultCulture;
		this.resourceLinkToUse = resourceLinkToUse;
		if (internalUserList != null)
		{
			internalRecipients.AddRange(internalUserList);
		}
		if (externalEmailList != null)
		{
			externalRecipientEmails.AddRange(externalEmailList);
		}
		if (ccEmailList != null)
		{
			ccRecipientEmails.AddRange(ccEmailList);
		}
		if (bccEmailList != null)
		{
			bccRecipientEmails.AddRange(bccEmailList);
		}
		if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && !string.IsNullOrEmpty(resourceLinkToUse))
		{
			ULS.SendTraceTag(24241185u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink should call the constructor that takes SharingLinkInfo object.");
		}
		if (clickThroughId != null)
		{
			this.clickThroughId = clickThroughId;
		}
	}

	public SPSharingEmailDataProvider(SPWeb web, SPUser sender, List<SPUser> internalUserList, List<string> externalEmailList, List<string> ccEmailList, List<string> bccEmailList, SPListItem sharedItem, string customMessage, CultureInfo defaultCulture, SharingLinkInfo sharingLinkInfo, string clickThroughId)
		: this(web, sender, internalUserList, externalEmailList, ccEmailList, bccEmailList, sharedItem, customMessage, defaultCulture, null, null, clickThroughId)
	{
		if (sharingLinkInfo != null)
		{
			resourceLinkToUse = sharingLinkInfo.Url;
		}
		this.sharingLinkInfo = sharingLinkInfo;
	}

	internal void ConfigShareEventForSendingEmail(ShareActivityEvent shareEvent)
	{
		((ActivityEvent)shareEvent).SendEmail = true;
		if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
		{
			((ActivityEvent)shareEvent).CommentText = CustomMessageHtml;
			shareEvent.OpenButtonLink = (string.IsNullOrEmpty(anonymousUrl) ? DirectUrl : anonymousUrl);
			shareEvent.LinkAccess = SharingLinkAccessLevel;
			((ActivityEvent)shareEvent).Object.Name = SharedObjectTitle;
			shareEvent.Thumbnail = ThumbnailUrl;
			((ActivityEvent)shareEvent).Object.LastModified = GetLastModifiedDate(sharedItem, defaultEmailCulture);
			((ActivityEvent)shareEvent).Object.FileType = GetFileType(((ActivityEvent)shareEvent).Object);
			((ActivityEvent)shareEvent).Object.FileExtension = FileExtension;
		}
		else
		{
			((ActivityEvent)shareEvent).CommentText = CustomMessageHtml;
			PopulateEmailProperties(((ActivityEvent)shareEvent).Object);
		}
		if (!string.IsNullOrEmpty(anonymousUrl))
		{
			ULS.SendTraceTag(33609346u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Send anonymous url to micro service");
			return;
		}
		ULS.SendTraceTag(33609347u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Send directUrl to micro service: {0}", DirectUrl);
	}

	private static LinkAccessLevel GetLinkAccessLevel(SharingLinkInfo sharingLinkInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		LinkAccessLevel result = (LinkAccessLevel)0;
		if (sharingLinkInfo != null)
		{
			if (!sharingLinkInfo.AllowsAnonymousAccess)
			{
				result = ((!sharingLinkInfo.RestrictedShareMembership) ? ((LinkAccessLevel)2) : ((LinkAccessLevel)0));
			}
			else
			{
				if (sharingLinkInfo.RestrictedShareMembership)
				{
					ULS.SendTraceTag(24241186u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Unexpected share property: AllowAnonymousAccess: {0} and RestrictedShareMembership: {1}", sharingLinkInfo.AllowsAnonymousAccess, sharingLinkInfo.RestrictedShareMembership);
				}
				result = (LinkAccessLevel)1;
			}
		}
		return result;
	}

	private void EnsureMessageComponents()
	{
		if (!emailComponentInitialized)
		{
			SPSharingEmailHelper.GetNotificationMessageComponents(web, sharedItem, SPSharingEmailTemplateVersion.V2, out sharedObjectTitle, out itemDirectLinkText, out directUrl, out followUrl, out previewUrl, out sharingDefaultMessageResource, out sharingDirectLinkResource, out sharingFollowLinkResource, out isSiteShare, out usefollowOrDelveFooter, resourceLinkToUse, clickThroughId);
			if (sharedItem.Folder != null && SPSharingEmailHelper.IsOneNoteFile(sharedItem))
			{
				sharingDefaultMessageResource = "SharingDefaultMessageDocument";
			}
			emailComponentInitialized = true;
		}
	}

	private bool IsPreviewSupported(string extension)
	{
		if (string.IsNullOrEmpty(extension))
		{
			return false;
		}
		SPWebService webService = web.Site.WebApplication.WebService;
		SPAlternateStreamProviderKey key = new SPAlternateStreamProviderKey(extension.TrimStart('.'), PartitionDefinition.DocVizPreview.Id.ToString("D"));
		return webService.AlternateStreamProviders.ContainsKey(key);
	}

	private static string GetLastModifiedDate(SPListItem item, CultureInfo cultureInfo)
	{
		using (new SPMonitoredScope("SPSharingEmailDataProvider:GetLastModifiedDate", TraceSeverity.High, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
		{
			DateTime date = (DateTime)item[SPBuiltInFieldId.Modified];
			if (item.ListItems != null && item.ListItems.SourceQuery != null)
			{
				if (item.ListItems.SourceQuery.DatesInUtc)
				{
					if (SPContext.Current != null)
					{
						date = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(date);
					}
					else
					{
						ULS.SendTraceTag(24381185u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPContext.Current is null and fall back to use SPWeb.RegionalSettings to convert to local time.");
						date = item.Web.RegionalSettings.TimeZone.UTCToLocalTime(date);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24381186u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "item.ListItems or item.ListItem.SourceQuery is null, and assume the last modified time is local time.");
			}
			return date.ToString(cultureInfo);
		}
	}

	private Uri GenerateDelveUri()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport))
		{
			DelegateControl delegateControl = new DelegateControl();
			try
			{
				delegateControl.ControlId = "SharingEmailDelveLinkGeneratorControl";
				delegateControl.CreateChildControlsInternal();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("MainThreadCall", true);
				delegateControl.CallFormInitForChildren(dictionary);
				string userName = (string)dictionary["UserName"];
				HttpWebRequest aadHttpWebRequest = (HttpWebRequest)dictionary["AadHttpWebRequest"];
				Guid tenantId = (Guid)dictionary["CurrentTenantId"];
				bool availabilityCheckOff = (bool)dictionary["AvailabilityCheckOff"];
				string uriString = SPSharingEmailHelper.GenerateMyDelveUrl(MySiteHostUrl, Guid.Empty, aadHttpWebRequest, delegateControl, isAadObjectSupportEnabled: true, userName, tenantId, availabilityCheckOff);
				return new Uri(uriString);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20324684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception using Delve Link delegate control in main thread: {0}", ex);
			}
		}
		return null;
	}

	private void PopulateEmailProperties(ActivityObject activityObject)
	{
		if (activityObject.CustomProperties == null)
		{
			activityObject.CustomProperties = new Dictionary<string, string>();
		}
		activityObject.CustomProperties["Name"] = SharedObjectTitle;
		activityObject.CustomProperties["OpenButtonLink"] = (string.IsNullOrEmpty(anonymousUrl) ? DirectUrl : anonymousUrl);
		activityObject.CustomProperties["Thumbnail"] = ThumbnailUrl;
		activityObject.CustomProperties["LastModified"] = GetLastModifiedDate(sharedItem, defaultEmailCulture);
		activityObject.CustomProperties["FileType"] = GetFileType(activityObject);
		activityObject.CustomProperties["FileExtension"] = FileExtension;
	}

	private static string GetFileType(ActivityObject activityObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if ((int)activityObject.OfficeType != 0)
		{
			return ((object)activityObject.OfficeType).ToString();
		}
		return ((object)activityObject.ItemType).ToString();
	}

	private static string GetFileExtension(SPListItem listItem)
	{
		string text = null;
		if (listItem.File != null)
		{
			text = Path.GetExtension(listItem.File.Url);
			if (text != null)
			{
				text = text.ToLower();
			}
		}
		return text;
	}
}
