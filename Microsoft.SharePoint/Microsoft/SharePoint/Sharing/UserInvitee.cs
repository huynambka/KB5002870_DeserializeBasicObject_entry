using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E99 RID: 7833
	internal class UserInvitee : Invitee
	{
		// Token: 0x17005DD7 RID: 24023
		// (get) Token: 0x0601358E RID: 79246 RVA: 0x00770288 File Offset: 0x0076E488
		public override InviteeType Type
		{
			get
			{
				return InviteeType.UserInvitee;
			}
		}

		// Token: 0x0601358F RID: 79247 RVA: 0x0077028C File Offset: 0x0076E48C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Invitee invitee = obj as UserInvitee;
			return this.Equals(invitee);
		}

		// Token: 0x06013590 RID: 79248 RVA: 0x007702AC File Offset: 0x0076E4AC
		public override bool Equals(Invitee other)
		{
			return other != null && this.Type.Equals(other.Type) && this.Equals(other as UserInvitee);
		}

		// Token: 0x06013591 RID: 79249 RVA: 0x007702DE File Offset: 0x0076E4DE
		public bool Equals(UserInvitee other)
		{
			return other != null && this.PrincipalId.Equals(other.PrincipalId);
		}

		// Token: 0x06013592 RID: 79250 RVA: 0x007702F6 File Offset: 0x0076E4F6
		public override int GetHashCode()
		{
			return this.PrincipalId;
		}

		// Token: 0x0400CA07 RID: 51719
		public int PrincipalId;

		// Token: 0x0400CA08 RID: 51720
		public bool IsShareByEmailGuest;
	}
}
