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

namespace Microsoft.SharePoint
{
	// Token: 0x02001EBB RID: 7867
	internal class SPSharingEmailDataProvider
	{
		// Token: 0x17005E73 RID: 24179
		// (get) Token: 0x06013763 RID: 79715 RVA: 0x0077F28C File Offset: 0x0077D48C
		internal string CustomMessage
		{
			get
			{
				if (string.IsNullOrEmpty(this.customMessage))
				{
					this.EnsureMessageComponents();
					this.customMessage = SPResource.GetString(this.defaultEmailCulture, this.sharingDefaultMessageResource, new object[] { this.SenderFullName });
				}
				return this.customMessage;
			}
		}

		// Token: 0x17005E74 RID: 24180
		// (get) Token: 0x06013764 RID: 79716 RVA: 0x0077F2DA File Offset: 0x0077D4DA
		internal string CustomMessageHtml
		{
			get
			{
				if (string.IsNullOrEmpty(this.customMessageHtml))
				{
					this.customMessageHtml = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.CustomMessage, false);
				}
				return this.customMessageHtml;
			}
		}

		// Token: 0x17005E75 RID: 24181
		// (get) Token: 0x06013765 RID: 79717 RVA: 0x0077F301 File Offset: 0x0077D501
		internal string SharedObjectTitle
		{
			get
			{
				this.EnsureMessageComponents();
				return this.sharedObjectTitle;
			}
		}

		// Token: 0x17005E76 RID: 24182
		// (get) Token: 0x06013766 RID: 79718 RVA: 0x0077F30F File Offset: 0x0077D50F
		internal string SenderFullName
		{
			get
			{
				return this.sender.Name;
			}
		}

		// Token: 0x17005E77 RID: 24183
		// (get) Token: 0x06013767 RID: 79719 RVA: 0x0077F31C File Offset: 0x0077D51C
		internal string DirectUrl
		{
			get
			{
				this.EnsureMessageComponents();
				return this.directUrl;
			}
		}

		// Token: 0x17005E78 RID: 24184
		// (get) Token: 0x06013768 RID: 79720 RVA: 0x0077F32A File Offset: 0x0077D52A
		internal string FileExtension
		{
			get
			{
				if (!this.fileExtensionInitialized)
				{
					this.fileExtension = SPSharingEmailDataProvider.GetFileExtension(this.sharedItem);
					this.fileExtensionInitialized = true;
				}
				return this.fileExtension;
			}
		}

		// Token: 0x17005E79 RID: 24185
		// (get) Token: 0x06013769 RID: 79721 RVA: 0x0077F354 File Offset: 0x0077D554
		internal string ThumbnailUrl
		{
			get
			{
				if (!this.thumbnailUrlInitialized)
				{
					using (new SPMonitoredScope("SPSharingEmailDataProvider:ThumbnailUrl", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPSqlQueryTimer()
					}))
					{
						if (this.sharedItem.File != null && this.IsPreviewSupported(this.FileExtension))
						{
							this.thumbnailUrl = this.sharedItem.File.GetImagePreviewUri(320, 180, "EmailClient").AbsoluteUri;
						}
					}
					this.thumbnailUrlInitialized = true;
				}
				return this.thumbnailUrl;
			}
		}

		// Token: 0x17005E7A RID: 24186
		// (get) Token: 0x0601376A RID: 79722 RVA: 0x0077F3FC File Offset: 0x0077D5FC
		internal Uri DelveUrl
		{
			get
			{
				if (this.delveUri == null)
				{
					this.delveUri = this.GenerateDelveUri();
				}
				return this.delveUri;
			}
		}

		// Token: 0x17005E7B RID: 24187
		// (get) Token: 0x0601376B RID: 79723 RVA: 0x0077F41E File Offset: 0x0077D61E
		internal string MySiteHostUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.mySiteHostUrl))
				{
					this.mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
				}
				return this.mySiteHostUrl;
			}
		}

		// Token: 0x17005E7C RID: 24188
		// (get) Token: 0x0601376C RID: 79724 RVA: 0x0077F440 File Offset: 0x0077D640
		internal List<ActivityIdentity> Recipients
		{
			get
			{
				List<ActivityIdentity> list = SPSharingEmailHelper.SpUserListToActivityIdentityList(this.internalRecipients);
				foreach (string text in this.externalRecipientEmails)
				{
					list.Add(new EmailIdentity
					{
						Email = text
					});
				}
				return list;
			}
		}

		// Token: 0x17005E7D RID: 24189
		// (get) Token: 0x0601376D RID: 79725 RVA: 0x0077F4B0 File Offset: 0x0077D6B0
		internal List<string> CcRecipients
		{
			get
			{
				return this.ccRecipientEmails;
			}
		}

		// Token: 0x17005E7E RID: 24190
		// (get) Token: 0x0601376E RID: 79726 RVA: 0x0077F4B8 File Offset: 0x0077D6B8
		internal List<string> BccRecipients
		{
			get
			{
				return this.bccRecipientEmails;
			}
		}

		// Token: 0x17005E7F RID: 24191
		// (get) Token: 0x0601376F RID: 79727 RVA: 0x0077F4C0 File Offset: 0x0077D6C0
		internal LinkAccessLevel? SharingLinkAccessLevel
		{
			get
			{
				if (this.sharingLinkInfo != null)
				{
					return new LinkAccessLevel?(SPSharingEmailDataProvider.GetLinkAccessLevel(this.sharingLinkInfo));
				}
				if (!string.IsNullOrEmpty(this.anonymousUrl))
				{
					return new LinkAccessLevel?(LinkAccessLevel.AnonymousLink);
				}
				if (!string.IsNullOrEmpty(this.resourceLinkToUse))
				{
					ULS.SendTraceTag(24241184U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Not enough information to determine link access level.");
					return null;
				}
				return new LinkAccessLevel?(LinkAccessLevel.RestrictedLink);
			}
		}

		// Token: 0x06013770 RID: 79728 RVA: 0x0077F530 File Offset: 0x0077D730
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
			this.defaultEmailCulture = defaultCulture;
			this.resourceLinkToUse = resourceLinkToUse;
			if (internalUserList != null)
			{
				this.internalRecipients.AddRange(internalUserList);
			}
			if (externalEmailList != null)
			{
				this.externalRecipientEmails.AddRange(externalEmailList);
			}
			if (ccEmailList != null)
			{
				this.ccRecipientEmails.AddRange(ccEmailList);
			}
			if (bccEmailList != null)
			{
				this.bccRecipientEmails.AddRange(bccEmailList);
			}
			if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && !string.IsNullOrEmpty(resourceLinkToUse))
			{
				ULS.SendTraceTag(24241185U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink should call the constructor that takes SharingLinkInfo object.");
			}
			if (clickThroughId != null)
			{
				this.clickThroughId = clickThroughId;
			}
		}

		// Token: 0x06013771 RID: 79729 RVA: 0x0077F648 File Offset: 0x0077D848
		public SPSharingEmailDataProvider(SPWeb web, SPUser sender, List<SPUser> internalUserList, List<string> externalEmailList, List<string> ccEmailList, List<string> bccEmailList, SPListItem sharedItem, string customMessage, CultureInfo defaultCulture, SharingLinkInfo sharingLinkInfo, string clickThroughId)
			: this(web, sender, internalUserList, externalEmailList, ccEmailList, bccEmailList, sharedItem, customMessage, defaultCulture, null, null, clickThroughId)
		{
			if (sharingLinkInfo != null)
			{
				this.resourceLinkToUse = sharingLinkInfo.Url;
			}
			this.sharingLinkInfo = sharingLinkInfo;
		}

		// Token: 0x06013772 RID: 79730 RVA: 0x0077F688 File Offset: 0x0077D888
		internal void ConfigShareEventForSendingEmail(ShareActivityEvent shareEvent)
		{
			shareEvent.SendEmail = true;
			if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
			{
				shareEvent.CommentText = this.CustomMessageHtml;
				shareEvent.OpenButtonLink = (string.IsNullOrEmpty(this.anonymousUrl) ? this.DirectUrl : this.anonymousUrl);
				shareEvent.LinkAccess = this.SharingLinkAccessLevel;
				shareEvent.Object.Name = this.SharedObjectTitle;
				shareEvent.Thumbnail = this.ThumbnailUrl;
				shareEvent.Object.LastModified = SPSharingEmailDataProvider.GetLastModifiedDate(this.sharedItem, this.defaultEmailCulture);
				shareEvent.Object.FileType = SPSharingEmailDataProvider.GetFileType(shareEvent.Object);
				shareEvent.Object.FileExtension = this.FileExtension;
			}
			else
			{
				shareEvent.CommentText = this.CustomMessageHtml;
				this.PopulateEmailProperties(shareEvent.Object);
			}
			if (!string.IsNullOrEmpty(this.anonymousUrl))
			{
				ULS.SendTraceTag(33609346U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Send anonymous url to micro service");
				return;
			}
			ULS.SendTraceTag(33609347U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Send directUrl to micro service: {0}", new object[] { this.DirectUrl });
		}

		// Token: 0x06013773 RID: 79731 RVA: 0x0077F7AC File Offset: 0x0077D9AC
		private static LinkAccessLevel GetLinkAccessLevel(SharingLinkInfo sharingLinkInfo)
		{
			LinkAccessLevel linkAccessLevel = LinkAccessLevel.RestrictedLink;
			if (sharingLinkInfo != null)
			{
				if (sharingLinkInfo.AllowsAnonymousAccess)
				{
					if (sharingLinkInfo.RestrictedShareMembership)
					{
						ULS.SendTraceTag(24241186U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Unexpected share property: AllowAnonymousAccess: {0} and RestrictedShareMembership: {1}", new object[] { sharingLinkInfo.AllowsAnonymousAccess, sharingLinkInfo.RestrictedShareMembership });
					}
					linkAccessLevel = LinkAccessLevel.AnonymousLink;
				}
				else if (sharingLinkInfo.RestrictedShareMembership)
				{
					linkAccessLevel = LinkAccessLevel.RestrictedLink;
				}
				else
				{
					linkAccessLevel = LinkAccessLevel.CompanySharableLink;
				}
			}
			return linkAccessLevel;
		}

		// Token: 0x06013774 RID: 79732 RVA: 0x0077F81C File Offset: 0x0077DA1C
		private void EnsureMessageComponents()
		{
			if (!this.emailComponentInitialized)
			{
				SPSharingEmailHelper.GetNotificationMessageComponents(this.web, this.sharedItem, SPSharingEmailTemplateVersion.V2, out this.sharedObjectTitle, out this.itemDirectLinkText, out this.directUrl, out this.followUrl, out this.previewUrl, out this.sharingDefaultMessageResource, out this.sharingDirectLinkResource, out this.sharingFollowLinkResource, out this.isSiteShare, out this.usefollowOrDelveFooter, this.resourceLinkToUse, this.clickThroughId);
				if (this.sharedItem.Folder != null && SPSharingEmailHelper.IsOneNoteFile(this.sharedItem))
				{
					this.sharingDefaultMessageResource = "SharingDefaultMessageDocument";
				}
				this.emailComponentInitialized = true;
			}
		}

		// Token: 0x06013775 RID: 79733 RVA: 0x0077F8BC File Offset: 0x0077DABC
		private bool IsPreviewSupported(string extension)
		{
			if (string.IsNullOrEmpty(extension))
			{
				return false;
			}
			SPWebService webService = this.web.Site.WebApplication.WebService;
			SPAlternateStreamProviderKey spalternateStreamProviderKey = new SPAlternateStreamProviderKey(extension.TrimStart(new char[] { '.' }), PartitionDefinition.DocVizPreview.Id.ToString("D"));
			return webService.AlternateStreamProviders.ContainsKey(spalternateStreamProviderKey);
		}

		// Token: 0x06013776 RID: 79734 RVA: 0x0077F928 File Offset: 0x0077DB28
		private static string GetLastModifiedDate(SPListItem item, CultureInfo cultureInfo)
		{
			string text;
			using (new SPMonitoredScope("SPSharingEmailDataProvider:GetLastModifiedDate", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPSqlQueryTimer()
			}))
			{
				DateTime dateTime = (DateTime)item[SPBuiltInFieldId.Modified];
				if (item.ListItems != null && item.ListItems.SourceQuery != null)
				{
					if (item.ListItems.SourceQuery.DatesInUtc)
					{
						if (SPContext.Current != null)
						{
							dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
						}
						else
						{
							ULS.SendTraceTag(24381185U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPContext.Current is null and fall back to use SPWeb.RegionalSettings to convert to local time.");
							dateTime = item.Web.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24381186U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "item.ListItems or item.ListItem.SourceQuery is null, and assume the last modified time is local time.");
				}
				text = dateTime.ToString(cultureInfo);
			}
			return text;
		}

		// Token: 0x06013777 RID: 79735 RVA: 0x0077FA1C File Offset: 0x0077DC1C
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
					string text = (string)dictionary["UserName"];
					HttpWebRequest httpWebRequest = (HttpWebRequest)dictionary["AadHttpWebRequest"];
					Guid guid = (Guid)dictionary["CurrentTenantId"];
					bool flag = (bool)dictionary["AvailabilityCheckOff"];
					string text2 = SPSharingEmailHelper.GenerateMyDelveUrl(this.MySiteHostUrl, Guid.Empty, httpWebRequest, delegateControl, true, text, guid, flag);
					return new Uri(text2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20324684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception using Delve Link delegate control in main thread: {0}", new object[] { ex });
				}
			}
			return null;
		}

		// Token: 0x06013778 RID: 79736 RVA: 0x0077FB1C File Offset: 0x0077DD1C
		private void PopulateEmailProperties(ActivityObject activityObject)
		{
			if (activityObject.CustomProperties == null)
			{
				activityObject.CustomProperties = new Dictionary<string, string>();
			}
			activityObject.CustomProperties["Name"] = this.SharedObjectTitle;
			activityObject.CustomProperties["OpenButtonLink"] = (string.IsNullOrEmpty(this.anonymousUrl) ? this.DirectUrl : this.anonymousUrl);
			activityObject.CustomProperties["Thumbnail"] = this.ThumbnailUrl;
			activityObject.CustomProperties["LastModified"] = SPSharingEmailDataProvider.GetLastModifiedDate(this.sharedItem, this.defaultEmailCulture);
			activityObject.CustomProperties["FileType"] = SPSharingEmailDataProvider.GetFileType(activityObject);
			activityObject.CustomProperties["FileExtension"] = this.FileExtension;
		}

		// Token: 0x06013779 RID: 79737 RVA: 0x0077FBE0 File Offset: 0x0077DDE0
		private static string GetFileType(ActivityObject activityObject)
		{
			if (activityObject.OfficeType != OfficeItemType.None)
			{
				return activityObject.OfficeType.ToString();
			}
			return activityObject.ItemType.ToString();
		}

		// Token: 0x0601377A RID: 79738 RVA: 0x0077FC0C File Offset: 0x0077DE0C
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

		// Token: 0x0400CB06 RID: 51974
		private SPWeb web;

		// Token: 0x0400CB07 RID: 51975
		private SPUser sender;

		// Token: 0x0400CB08 RID: 51976
		private SPListItem sharedItem;

		// Token: 0x0400CB09 RID: 51977
		private string customMessage;

		// Token: 0x0400CB0A RID: 51978
		private string customMessageHtml;

		// Token: 0x0400CB0B RID: 51979
		private string anonymousUrl;

		// Token: 0x0400CB0C RID: 51980
		private CultureInfo defaultEmailCulture;

		// Token: 0x0400CB0D RID: 51981
		private string sharedObjectTitle;

		// Token: 0x0400CB0E RID: 51982
		private string itemDirectLinkText;

		// Token: 0x0400CB0F RID: 51983
		private string resourceLinkToUse;

		// Token: 0x0400CB10 RID: 51984
		private string directUrl;

		// Token: 0x0400CB11 RID: 51985
		private string followUrl;

		// Token: 0x0400CB12 RID: 51986
		private string previewUrl;

		// Token: 0x0400CB13 RID: 51987
		private string sharingDefaultMessageResource;

		// Token: 0x0400CB14 RID: 51988
		private string sharingDirectLinkResource;

		// Token: 0x0400CB15 RID: 51989
		private string sharingFollowLinkResource;

		// Token: 0x0400CB16 RID: 51990
		private bool isSiteShare;

		// Token: 0x0400CB17 RID: 51991
		private bool usefollowOrDelveFooter;

		// Token: 0x0400CB18 RID: 51992
		private bool emailComponentInitialized;

		// Token: 0x0400CB19 RID: 51993
		private string fileExtension;

		// Token: 0x0400CB1A RID: 51994
		private bool fileExtensionInitialized;

		// Token: 0x0400CB1B RID: 51995
		private string thumbnailUrl;

		// Token: 0x0400CB1C RID: 51996
		private bool thumbnailUrlInitialized;

		// Token: 0x0400CB1D RID: 51997
		private Uri delveUri;

		// Token: 0x0400CB1E RID: 51998
		private string mySiteHostUrl;

		// Token: 0x0400CB1F RID: 51999
		private List<SPUser> internalRecipients = new List<SPUser>();

		// Token: 0x0400CB20 RID: 52000
		private List<string> externalRecipientEmails = new List<string>();

		// Token: 0x0400CB21 RID: 52001
		private List<string> ccRecipientEmails = new List<string>();

		// Token: 0x0400CB22 RID: 52002
		private List<string> bccRecipientEmails = new List<string>();

		// Token: 0x0400CB23 RID: 52003
		private SharingLinkInfo sharingLinkInfo;

		// Token: 0x0400CB24 RID: 52004
		private string clickThroughId;
	}
}
