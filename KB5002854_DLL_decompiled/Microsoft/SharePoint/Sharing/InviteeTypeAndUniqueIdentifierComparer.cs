using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing;

internal class InviteeTypeAndUniqueIdentifierComparer : IEqualityComparer<Invitee>
{
	private static readonly Guid UseOrdinalInviteeComparisonsKillswitchId = new Guid("04F39E6A-06B2-4F9C-AB5E-C099457D2FFE");

	public bool Equals(Invitee x, Invitee y)
	{
		if (x.Type == y.Type)
		{
			switch (x.Type)
			{
			case InviteeType.UserInvitee:
			{
				UserInvitee userInvitee = x as UserInvitee;
				UserInvitee userInvitee2 = y as UserInvitee;
				return userInvitee.PrincipalId == userInvitee2.PrincipalId;
			}
			case InviteeType.GroupInvitee:
			{
				GroupInvitee groupInvitee = x as GroupInvitee;
				GroupInvitee groupInvitee2 = y as GroupInvitee;
				return groupInvitee.PrincipalId == groupInvitee2.PrincipalId;
			}
			case InviteeType.EmailInvitee:
			{
				EmailInvitee emailInvitee = x as EmailInvitee;
				EmailInvitee emailInvitee2 = y as EmailInvitee;
				if (SPKillSwitch.IsActivated(UseOrdinalInviteeComparisonsKillswitchId, "2/18/2018", "Sharing_UseOrdinalInviteeComparisons"))
				{
					return emailInvitee.EmailAddress.Equals(emailInvitee2.EmailAddress, StringComparison.InvariantCultureIgnoreCase);
				}
				return emailInvitee.EmailAddress.Equals(emailInvitee2.EmailAddress, StringComparison.OrdinalIgnoreCase);
			}
			default:
				return false;
			}
		}
		return false;
	}

	public int GetHashCode(Invitee obj)
	{
		throw new NotImplementedException();
	}
}
