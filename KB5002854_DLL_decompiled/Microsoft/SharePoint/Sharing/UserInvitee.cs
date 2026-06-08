namespace Microsoft.SharePoint.Sharing;

internal class UserInvitee : Invitee
{
	public int PrincipalId;

	public bool IsShareByEmailGuest;

	public override InviteeType Type => InviteeType.UserInvitee;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Invitee other = obj as UserInvitee;
		return Equals(other);
	}

	public override bool Equals(Invitee other)
	{
		if (other == null)
		{
			return false;
		}
		if (!Type.Equals(other.Type))
		{
			return false;
		}
		return Equals(other as UserInvitee);
	}

	public bool Equals(UserInvitee other)
	{
		if (other == null)
		{
			return false;
		}
		return PrincipalId.Equals(other.PrincipalId);
	}

	public override int GetHashCode()
	{
		return PrincipalId;
	}
}
