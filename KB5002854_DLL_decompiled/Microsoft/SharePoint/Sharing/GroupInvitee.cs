namespace Microsoft.SharePoint.Sharing;

internal class GroupInvitee : Invitee
{
	public int PrincipalId;

	public override InviteeType Type => InviteeType.GroupInvitee;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Invitee other = obj as GroupInvitee;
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
		return Equals(other as GroupInvitee);
	}

	public bool Equals(GroupInvitee other)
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
