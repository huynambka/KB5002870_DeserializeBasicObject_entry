using System;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029C RID: 668
	internal class AffectedPrincipal
	{
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x001D94DA File Offset: 0x001D76DA
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x001D94E2 File Offset: 0x001D76E2
		public string LoginName { get; private set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x001D94EB File Offset: 0x001D76EB
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x001D94F3 File Offset: 0x001D76F3
		public TargetUserOrGroupType Type { get; private set; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x001D94FC File Offset: 0x001D76FC
		// (set) Token: 0x06002128 RID: 8488 RVA: 0x001D9504 File Offset: 0x001D7704
		public int PrincipalId { get; private set; }

		// Token: 0x06002129 RID: 8489 RVA: 0x001D950D File Offset: 0x001D770D
		public AffectedPrincipal()
		{
			this.PrincipalId = 0;
			this.LoginName = null;
			this.Type = TargetUserOrGroupType.NotAvailable;
			this.UpdatePrincipalInfo(null);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x001D9531 File Offset: 0x001D7731
		public AffectedPrincipal(SPPrincipal principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			this.PrincipalId = 0;
			this.UpdatePrincipalInfo(principal);
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x001D9558 File Offset: 0x001D7758
		public AffectedPrincipal(string loginName, TargetUserOrGroupType type)
		{
			if (string.IsNullOrEmpty(loginName))
			{
				throw new ArgumentNullException("loginName");
			}
			this.PrincipalId = 0;
			if (SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
			{
				this.LoginName = AffectedPrincipal.Anonymous.LoginName;
				this.Type = AffectedPrincipal.Anonymous.Type;
				return;
			}
			if (SPShareByLinkHelper.IsShareByLinkUser(loginName))
			{
				this.LoginName = AffectedPrincipal.Anonymous.LoginName;
				this.Type = AffectedPrincipal.Anonymous.Type;
				return;
			}
			this.LoginName = loginName;
			this.Type = type;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x001D95E5 File Offset: 0x001D77E5
		public AffectedPrincipal(int principalId)
		{
			this.PrincipalId = principalId;
			this.LoginName = string.Empty;
			this.Type = TargetUserOrGroupType.NotAvailable;
			this.UpdatePrincipalInfo(null);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x001D9610 File Offset: 0x001D7810
		public AffectedPrincipal(string loginName)
		{
			if (string.IsNullOrEmpty(loginName))
			{
				throw new ArgumentNullException("loginName");
			}
			this.PrincipalId = 0;
			if (SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
			{
				this.LoginName = AffectedPrincipal.Anonymous.LoginName;
				this.Type = AffectedPrincipal.Anonymous.Type;
				return;
			}
			if (SPShareByLinkHelper.IsShareByLinkUser(loginName))
			{
				this.LoginName = AffectedPrincipal.Anonymous.LoginName;
				this.Type = AffectedPrincipal.Anonymous.Type;
				return;
			}
			this.LoginName = loginName;
			this.Type = TargetUserOrGroupType.NotAvailable;
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x001D96A0 File Offset: 0x001D78A0
		private static string GetLoginName(SPPrincipal principal)
		{
			string text = string.Empty;
			if (principal == null)
			{
				return text;
			}
			SPUser spuser = principal as SPUser;
			if (spuser != null && spuser.IsDomainGroup)
			{
				text = principal.Name;
			}
			else
			{
				text = principal.LoginName;
			}
			return text;
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x001D96DC File Offset: 0x001D78DC
		private static TargetUserOrGroupType GetType(SPPrincipal principal)
		{
			if (principal == null)
			{
				return TargetUserOrGroupType.NotAvailable;
			}
			bool flag = false;
			bool flag2 = false;
			SPUser spuser = principal as SPUser;
			if (spuser != null)
			{
				flag = spuser.IsShareByEmailGuestUser;
				flag2 = spuser.IsShareByLinkGuestUser;
			}
			return AffectedPrincipal.GetType(principal.PrincipalType, flag, flag2);
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x001D9718 File Offset: 0x001D7918
		private static TargetUserOrGroupType GetType(SPPrincipalType principalType, bool isGuest, bool isShareByLinkUser)
		{
			TargetUserOrGroupType targetUserOrGroupType;
			if (isGuest)
			{
				targetUserOrGroupType = TargetUserOrGroupType.Guest;
			}
			else if (isShareByLinkUser)
			{
				targetUserOrGroupType = TargetUserOrGroupType.Anonymous;
			}
			else
			{
				switch (principalType)
				{
				case SPPrincipalType.User:
					return TargetUserOrGroupType.Member;
				case SPPrincipalType.DistributionList:
					return TargetUserOrGroupType.Guest;
				case SPPrincipalType.User | SPPrincipalType.DistributionList:
					break;
				case SPPrincipalType.SecurityGroup:
					return TargetUserOrGroupType.SecurityGroup;
				default:
					if (principalType == SPPrincipalType.SharePointGroup)
					{
						return TargetUserOrGroupType.SharePointGroup;
					}
					break;
				}
				targetUserOrGroupType = TargetUserOrGroupType.NotAvailable;
			}
			return targetUserOrGroupType;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x001D9768 File Offset: 0x001D7968
		private void UpdatePrincipalInfo(SPPrincipal principal)
		{
			if (principal != null)
			{
				this.Type = AffectedPrincipal.GetType(principal);
				if (this.Type == TargetUserOrGroupType.Anonymous)
				{
					this.LoginName = AffectedPrincipal.Anonymous.LoginName;
				}
				else
				{
					this.LoginName = AffectedPrincipal.GetLoginName(principal);
				}
				this.PrincipalId = 0;
				return;
			}
			if (this.PrincipalId > 0)
			{
				if (string.IsNullOrEmpty(this.LoginName))
				{
					this.LoginName = "<Name not available>";
				}
				this.Type = TargetUserOrGroupType.NotAvailable;
				return;
			}
			if (string.IsNullOrEmpty(this.LoginName))
			{
				this.LoginName = "<Name not available>";
				this.Type = TargetUserOrGroupType.NotAvailable;
				ULS.SendTraceTag(17326209U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "UpdatePrincipalInfo: Invalid PrincipalId: '{0}'.", new object[] { this.PrincipalId });
			}
		}

		// Token: 0x040016A5 RID: 5797
		internal const string DefaultLoginName = "<Name not available>";

		// Token: 0x040016A6 RID: 5798
		internal static readonly AffectedPrincipal Anonymous = new AffectedPrincipal(SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.Name, TargetUserOrGroupType.Anonymous);
	}
}
