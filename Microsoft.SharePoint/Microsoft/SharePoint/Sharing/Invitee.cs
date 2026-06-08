using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E98 RID: 7832
	internal abstract class Invitee : IEquatable<Invitee>
	{
		// Token: 0x17005DD4 RID: 24020
		// (get) Token: 0x06013585 RID: 79237
		public abstract InviteeType Type { get; }

		// Token: 0x17005DD5 RID: 24021
		// (get) Token: 0x06013586 RID: 79238 RVA: 0x0077023C File Offset: 0x0076E43C
		// (set) Token: 0x06013587 RID: 79239 RVA: 0x00770244 File Offset: 0x0076E444
		public int InvitedBy { get; set; }

		// Token: 0x17005DD6 RID: 24022
		// (get) Token: 0x06013588 RID: 79240 RVA: 0x0077024D File Offset: 0x0076E44D
		// (set) Token: 0x06013589 RID: 79241 RVA: 0x00770255 File Offset: 0x0076E455
		public DateTime? InvitedOn { get; set; }

		// Token: 0x0601358A RID: 79242 RVA: 0x00770260 File Offset: 0x0076E460
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Invitee invitee = obj as Invitee;
			return this.Equals(invitee);
		}

		// Token: 0x0601358B RID: 79243
		public abstract bool Equals(Invitee other);

		// Token: 0x0601358C RID: 79244
		public abstract override int GetHashCode();
	}
}
