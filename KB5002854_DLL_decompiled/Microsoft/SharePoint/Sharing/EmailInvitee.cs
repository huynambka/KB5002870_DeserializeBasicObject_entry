using System;

namespace Microsoft.SharePoint.Sharing;

internal class EmailInvitee : Invitee
{
	public string EmailAddress;

	public override InviteeType Type => InviteeType.EmailInvitee;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Invitee other = obj as EmailInvitee;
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
		return Equals(other as EmailInvitee);
	}

	public bool Equals(EmailInvitee other)
	{
		if (other == null)
		{
			return false;
		}
		if (!Type.Equals(other.Type))
		{
			return false;
		}
		return EmailAddress.Equals(other.EmailAddress, StringComparison.OrdinalIgnoreCase);
	}

	public override int GetHashCode()
	{
		return EmailAddress.GetHashCode();
	}
}
