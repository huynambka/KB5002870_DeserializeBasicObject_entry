using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9B RID: 7835
	internal class EmailInvitee : Invitee
	{
		// Token: 0x17005DD9 RID: 24025
		// (get) Token: 0x0601359A RID: 79258 RVA: 0x00770386 File Offset: 0x0076E586
		public override InviteeType Type
		{
			get
			{
				return InviteeType.EmailInvitee;
			}
		}

		// Token: 0x0601359B RID: 79259 RVA: 0x0077038C File Offset: 0x0076E58C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Invitee invitee = obj as EmailInvitee;
			return this.Equals(invitee);
		}

		// Token: 0x0601359C RID: 79260 RVA: 0x007703AC File Offset: 0x0076E5AC
		public override bool Equals(Invitee other)
		{
			return other != null && this.Type.Equals(other.Type) && this.Equals(other as EmailInvitee);
		}

		// Token: 0x0601359D RID: 79261 RVA: 0x007703DE File Offset: 0x0076E5DE
		public bool Equals(EmailInvitee other)
		{
			return other != null && this.Type.Equals(other.Type) && this.EmailAddress.Equals(other.EmailAddress, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601359E RID: 79262 RVA: 0x00770416 File Offset: 0x0076E616
		public override int GetHashCode()
		{
			return this.EmailAddress.GetHashCode();
		}

		// Token: 0x0400CA0A RID: 51722
		public string EmailAddress;
	}
}
