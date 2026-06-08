using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Author : ICloneable
{
	public string ResolutionID { get; set; }

	public string FriendlyName { get; set; }

	public string Initials { get; set; }

	public string SIPAddress { get; set; }

	public string SMTPAddress { get; set; }

	public long AuthorID { get; set; }

	public static Author Create()
	{
		return new Author();
	}

	public static bool AuthorsMatch(Author lhs, Author rhs)
	{
		if (object.ReferenceEquals(lhs, rhs))
		{
			return true;
		}
		if (lhs == null || rhs == null)
		{
			return false;
		}
		if (string.Compare(lhs.ResolutionID, rhs.ResolutionID, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(lhs.ResolutionID))
		{
			return true;
		}
		if (string.Compare(lhs.FriendlyName, rhs.FriendlyName, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		if (string.Compare(lhs.Initials, rhs.Initials, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		if (string.Compare(lhs.SIPAddress, rhs.SIPAddress, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		if (string.Compare(lhs.SMTPAddress, rhs.SMTPAddress, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		return true;
	}

	private Author()
	{
		ResolutionID = string.Empty;
		FriendlyName = string.Empty;
		Initials = string.Empty;
		SIPAddress = string.Empty;
		SMTPAddress = string.Empty;
		AuthorID = -1L;
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
