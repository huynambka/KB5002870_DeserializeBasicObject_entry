using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001245 RID: 4677
	internal sealed class SPCachedItemEventProperties
	{
		// Token: 0x17003773 RID: 14195
		// (get) Token: 0x0600B950 RID: 47440 RVA: 0x004B5455 File Offset: 0x004B3655
		private Dictionary<Guid, object> AfterPropertyFieldValues
		{
			get
			{
				if (this.afterPropertyFieldValues == null)
				{
					this.afterPropertyFieldValues = new Dictionary<Guid, object>();
				}
				return this.afterPropertyFieldValues;
			}
		}

		// Token: 0x0600B951 RID: 47441 RVA: 0x004B5470 File Offset: 0x004B3670
		internal SPCachedItemEventProperties()
			: this(null)
		{
		}

		// Token: 0x0600B952 RID: 47442 RVA: 0x004B5479 File Offset: 0x004B3679
		internal SPCachedItemEventProperties(SPListItem actualItem)
		{
			this.listItem = actualItem;
			this.sendInvitationEmail = true;
		}

		// Token: 0x0600B953 RID: 47443 RVA: 0x004B548F File Offset: 0x004B368F
		private object GetAfterFieldValue(Guid fieldId)
		{
			return this.AfterPropertyFieldValues[fieldId];
		}

		// Token: 0x0600B954 RID: 47444 RVA: 0x004B549D File Offset: 0x004B369D
		private void SetAfterFieldValue(Guid fieldId, object value)
		{
			this.AfterPropertyFieldValues[fieldId] = value;
		}

		// Token: 0x17003774 RID: 14196
		// (get) Token: 0x0600B955 RID: 47445 RVA: 0x004B54AC File Offset: 0x004B36AC
		// (set) Token: 0x0600B956 RID: 47446 RVA: 0x004B54B4 File Offset: 0x004B36B4
		internal SPUser RequestedFor
		{
			get
			{
				return this.requestedFor;
			}
			set
			{
				this.requestedFor = value;
			}
		}

		// Token: 0x17003775 RID: 14197
		// (get) Token: 0x0600B957 RID: 47447 RVA: 0x004B54BD File Offset: 0x004B36BD
		// (set) Token: 0x0600B958 RID: 47448 RVA: 0x004B54C5 File Offset: 0x004B36C5
		internal SPUser RequestedBy
		{
			get
			{
				return this.requestedBy;
			}
			set
			{
				this.requestedBy = value;
			}
		}

		// Token: 0x17003776 RID: 14198
		// (get) Token: 0x0600B959 RID: 47449 RVA: 0x004B54CE File Offset: 0x004B36CE
		// (set) Token: 0x0600B95A RID: 47450 RVA: 0x004B54D6 File Offset: 0x004B36D6
		internal SPWeb Web
		{
			get
			{
				return this.web;
			}
			set
			{
				this.web = value;
			}
		}

		// Token: 0x17003777 RID: 14199
		// (get) Token: 0x0600B95B RID: 47451 RVA: 0x004B54DF File Offset: 0x004B36DF
		// (set) Token: 0x0600B95C RID: 47452 RVA: 0x004B54E7 File Offset: 0x004B36E7
		internal SPSite Site
		{
			get
			{
				return this.site;
			}
			set
			{
				this.site = value;
			}
		}

		// Token: 0x17003778 RID: 14200
		// (get) Token: 0x0600B95D RID: 47453 RVA: 0x004B54F0 File Offset: 0x004B36F0
		// (set) Token: 0x0600B95E RID: 47454 RVA: 0x004B54F8 File Offset: 0x004B36F8
		internal SPList List
		{
			get
			{
				return this.list;
			}
			set
			{
				this.list = value;
			}
		}

		// Token: 0x17003779 RID: 14201
		// (get) Token: 0x0600B95F RID: 47455 RVA: 0x004B5501 File Offset: 0x004B3701
		// (set) Token: 0x0600B960 RID: 47456 RVA: 0x004B5509 File Offset: 0x004B3709
		internal bool SendInvitationEmail
		{
			get
			{
				return this.sendInvitationEmail;
			}
			set
			{
				this.sendInvitationEmail = value;
			}
		}

		// Token: 0x1700377A RID: 14202
		// (get) Token: 0x0600B961 RID: 47457 RVA: 0x004B5512 File Offset: 0x004B3712
		internal SPListItem ListItem
		{
			get
			{
				return this.listItem;
			}
		}

		// Token: 0x1700377B RID: 14203
		// (get) Token: 0x0600B962 RID: 47458 RVA: 0x004B551A File Offset: 0x004B371A
		internal SPCachedItemProperties AfterProperties
		{
			get
			{
				if (this.afterProperties == null)
				{
					this.afterProperties = new SPCachedItemProperties(new SPCachedItemProperties.GetFieldValueCallback(this.GetAfterFieldValue), new SPCachedItemProperties.SetFieldValueCallback(this.SetAfterFieldValue));
				}
				return this.afterProperties;
			}
		}

		// Token: 0x1700377C RID: 14204
		// (get) Token: 0x0600B963 RID: 47459 RVA: 0x004B554D File Offset: 0x004B374D
		internal CachedSenderInformation SenderInfo
		{
			get
			{
				if (this.cachedSenderInfo == null)
				{
					this.cachedSenderInfo = new CachedSenderInformation();
				}
				return this.cachedSenderInfo;
			}
		}

		// Token: 0x0600B964 RID: 47460 RVA: 0x004B5568 File Offset: 0x004B3768
		internal void CacheSenderInfo(string fullName, string pictureUrl)
		{
			this.SenderInfo.CacheSenderInfo(fullName, pictureUrl);
		}

		// Token: 0x1700377D RID: 14205
		// (get) Token: 0x0600B965 RID: 47461 RVA: 0x004B5577 File Offset: 0x004B3777
		internal bool SenderInfoCached
		{
			get
			{
				return this.SenderInfo.SenderInfoCached;
			}
		}

		// Token: 0x1700377E RID: 14206
		// (get) Token: 0x0600B966 RID: 47462 RVA: 0x004B5584 File Offset: 0x004B3784
		internal string SenderFullName
		{
			get
			{
				return this.SenderInfo.SenderFullName;
			}
		}

		// Token: 0x1700377F RID: 14207
		// (get) Token: 0x0600B967 RID: 47463 RVA: 0x004B5591 File Offset: 0x004B3791
		internal string SenderPictureUrl
		{
			get
			{
				return this.SenderInfo.SenderPictureUrl;
			}
		}

		// Token: 0x17003780 RID: 14208
		// (get) Token: 0x0600B968 RID: 47464 RVA: 0x004B559E File Offset: 0x004B379E
		// (set) Token: 0x0600B969 RID: 47465 RVA: 0x004B55A6 File Offset: 0x004B37A6
		internal bool PropagateAcl { get; set; }

		// Token: 0x17003781 RID: 14209
		// (get) Token: 0x0600B96A RID: 47466 RVA: 0x004B55AF File Offset: 0x004B37AF
		// (set) Token: 0x0600B96B RID: 47467 RVA: 0x004B55B7 File Offset: 0x004B37B7
		internal string AnonymousLink { get; set; }

		// Token: 0x17003782 RID: 14210
		// (get) Token: 0x0600B96C RID: 47468 RVA: 0x004B55C0 File Offset: 0x004B37C0
		// (set) Token: 0x0600B96D RID: 47469 RVA: 0x004B55C8 File Offset: 0x004B37C8
		internal string RequestedForEmail { get; set; }

		// Token: 0x17003783 RID: 14211
		// (get) Token: 0x0600B96E RID: 47470 RVA: 0x004B55D1 File Offset: 0x004B37D1
		// (set) Token: 0x0600B96F RID: 47471 RVA: 0x004B55D9 File Offset: 0x004B37D9
		internal SharingLinkInfo SharingLinkInfo { get; set; }

		// Token: 0x17003784 RID: 14212
		// (get) Token: 0x0600B970 RID: 47472 RVA: 0x004B55E2 File Offset: 0x004B37E2
		// (set) Token: 0x0600B971 RID: 47473 RVA: 0x004B55EA File Offset: 0x004B37EA
		internal bool CanSendReminderIfEnabled { get; set; }

		// Token: 0x04006D92 RID: 28050
		private SPUser requestedBy;

		// Token: 0x04006D93 RID: 28051
		private SPUser requestedFor;

		// Token: 0x04006D94 RID: 28052
		private CachedSenderInformation cachedSenderInfo;

		// Token: 0x04006D95 RID: 28053
		private SPSite site;

		// Token: 0x04006D96 RID: 28054
		private SPWeb web;

		// Token: 0x04006D97 RID: 28055
		private SPList list;

		// Token: 0x04006D98 RID: 28056
		private SPListItem listItem;

		// Token: 0x04006D99 RID: 28057
		private SPCachedItemProperties afterProperties;

		// Token: 0x04006D9A RID: 28058
		private bool sendInvitationEmail;

		// Token: 0x04006D9B RID: 28059
		private Dictionary<Guid, object> afterPropertyFieldValues;
	}
}
