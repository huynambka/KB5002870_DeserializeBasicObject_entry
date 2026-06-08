using System;

namespace Microsoft.SharePoint.Sharing;

internal abstract class Invitee : IEquatable<Invitee>
{
	public abstract InviteeType Type { get; }

	public int InvitedBy { get; set; }

	public DateTime? InvitedOn { get; set; }

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Invitee other = obj as Invitee;
		return Equals(other);
	}

	public abstract bool Equals(Invitee other);

	public abstract override int GetHashCode();
}
