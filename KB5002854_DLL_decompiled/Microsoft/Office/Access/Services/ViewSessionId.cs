using System;

namespace Microsoft.Office.Access.Services;

internal sealed class ViewSessionId : SessionId
{
	private const string UnnamedWorkbookString = "U";

	private const string NamedWorkbookString = "N";

	private const int PartCount = 5;

	private const int UnnamedIndex = 4;

	private bool m_unnamedWorkbook;

	internal override bool EditMode => false;

	internal override bool UnnamedWorkbook
	{
		get
		{
			return m_unnamedWorkbook;
		}
		set
		{
			m_unnamedWorkbook = value;
		}
	}

	internal override string CollaborationUserId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal ViewSessionId(string identifier)
		: base(identifier)
	{
	}

	public override string ToString()
	{
		string[] elementsToEncode = new string[5]
		{
			"V",
			base.Identifier,
			base.RegionalSettings.ToString(),
			base.SubscriberId,
			UnnamedWorkbook ? "U" : "N"
		};
		return HelperMethods.LengthEncodeStrings(elementsToEncode);
	}

	internal override bool TryParseInternal(string[] elements)
	{
		if (elements.Length != 5)
		{
			return false;
		}
		string a = elements[4];
		if (string.Equals(a, "U"))
		{
			UnnamedWorkbook = true;
		}
		else
		{
			if (!string.Equals(a, "N"))
			{
				return false;
			}
			UnnamedWorkbook = false;
		}
		return true;
	}

	internal override void VerifyThreadCultures()
	{
		ExcelServerRegionalSettings.VerifyThreadCultures(base.RegionalSettings.UICulture.Name, base.RegionalSettings.DataCulture.Name);
	}

	protected override bool IsIdentifierEqual(string otherIdentifier)
	{
		return string.Equals(base.Identifier, otherIdentifier, StringComparison.Ordinal);
	}

	protected override int GetInternalHashCode()
	{
		return base.Identifier.GetHashCode();
	}
}
