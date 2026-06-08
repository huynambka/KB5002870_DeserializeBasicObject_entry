using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EmailTypeResourcePair
{
	private Guid m_emailTypeUid;

	private Guid m_resourceUid;

	internal Guid EmailTypeUid => m_emailTypeUid;

	internal Guid ResourceUid => m_resourceUid;

	public EmailTypeResourcePair(Guid emailTypeUid, Guid resourceUid)
	{
		m_emailTypeUid = emailTypeUid;
		m_resourceUid = resourceUid;
	}

	public static bool operator ==(EmailTypeResourcePair er1, EmailTypeResourcePair er2)
	{
		if (object.ReferenceEquals(er1, er2))
		{
			return true;
		}
		if ((object)er1 == null || (object)er2 == null)
		{
			return false;
		}
		if (er1.EmailTypeUid == er2.EmailTypeUid)
		{
			return er1.ResourceUid == er2.ResourceUid;
		}
		return false;
	}

	public static bool operator !=(EmailTypeResourcePair er1, EmailTypeResourcePair er2)
	{
		return !(er1 == er2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is EmailTypeResourcePair emailTypeResourcePair))
		{
			return false;
		}
		if (EmailTypeUid == emailTypeResourcePair.EmailTypeUid)
		{
			return ResourceUid == emailTypeResourcePair.ResourceUid;
		}
		return false;
	}

	public bool Equals(EmailTypeResourcePair er)
	{
		if ((object)er == null)
		{
			return false;
		}
		if (EmailTypeUid == er.EmailTypeUid)
		{
			return ResourceUid == er.ResourceUid;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return EmailTypeUid.GetHashCode() + ResourceUid.GetHashCode();
	}
}
