using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9A RID: 7834
	internal class GroupInvitee : Invitee
	{
		// Token: 0x17005DD8 RID: 24024
		// (get) Token: 0x06013594 RID: 79252 RVA: 0x00770306 File Offset: 0x0076E506
		public override InviteeType Type
		{
			get
			{
				return InviteeType.GroupInvitee;
			}
		}

		// Token: 0x06013595 RID: 79253 RVA: 0x0077030C File Offset: 0x0076E50C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Invitee invitee = obj as GroupInvitee;
			return this.Equals(invitee);
		}

		// Token: 0x06013596 RID: 79254 RVA: 0x0077032C File Offset: 0x0076E52C
		public override bool Equals(Invitee other)
		{
			return other != null && this.Type.Equals(other.Type) && this.Equals(other as GroupInvitee);
		}

		// Token: 0x06013597 RID: 79255 RVA: 0x0077035E File Offset: 0x0076E55E
		public bool Equals(GroupInvitee other)
		{
			return other != null && this.PrincipalId.Equals(other.PrincipalId);
		}

		// Token: 0x06013598 RID: 79256 RVA: 0x00770376 File Offset: 0x0076E576
		public override int GetHashCode()
		{
			return this.PrincipalId;
		}

		// Token: 0x0400CA09 RID: 51721
		public int PrincipalId;
	}
}
