using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9C RID: 7836
	internal class InviteeTypeAndUniqueIdentifierComparer : IEqualityComparer<Invitee>
	{
		// Token: 0x060135A0 RID: 79264 RVA: 0x0077042C File Offset: 0x0076E62C
		public bool Equals(Invitee x, Invitee y)
		{
			if (x.Type == y.Type)
			{
				bool flag;
				switch (x.Type)
				{
				case InviteeType.UserInvitee:
				{
					UserInvitee userInvitee = x as UserInvitee;
					UserInvitee userInvitee2 = y as UserInvitee;
					flag = userInvitee.PrincipalId == userInvitee2.PrincipalId;
					break;
				}
				case InviteeType.GroupInvitee:
				{
					GroupInvitee groupInvitee = x as GroupInvitee;
					GroupInvitee groupInvitee2 = y as GroupInvitee;
					flag = groupInvitee.PrincipalId == groupInvitee2.PrincipalId;
					break;
				}
				case InviteeType.EmailInvitee:
				{
					EmailInvitee emailInvitee = x as EmailInvitee;
					EmailInvitee emailInvitee2 = y as EmailInvitee;
					if (SPKillSwitch.IsActivated(InviteeTypeAndUniqueIdentifierComparer.UseOrdinalInviteeComparisonsKillswitchId, "2/18/2018", "Sharing_UseOrdinalInviteeComparisons"))
					{
						flag = emailInvitee.EmailAddress.Equals(emailInvitee2.EmailAddress, StringComparison.InvariantCultureIgnoreCase);
					}
					else
					{
						flag = emailInvitee.EmailAddress.Equals(emailInvitee2.EmailAddress, StringComparison.OrdinalIgnoreCase);
					}
					break;
				}
				default:
					flag = false;
					break;
				}
				return flag;
			}
			return false;
		}

		// Token: 0x060135A1 RID: 79265 RVA: 0x00770505 File Offset: 0x0076E705
		public int GetHashCode(Invitee obj)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400CA0B RID: 51723
		private static readonly Guid UseOrdinalInviteeComparisonsKillswitchId = new Guid("04F39E6A-06B2-4F9C-AB5E-C099457D2FFE");
	}
}
