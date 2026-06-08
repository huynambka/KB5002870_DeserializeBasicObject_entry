using System;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class EditSessionId : SessionId
{
	private const int PartCount = 5;

	private const int CollaborationUserIdIndex = 4;

	private string m_collaborationUserId;

	internal override bool EditMode => true;

	internal override bool UnnamedWorkbook
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal override string CollaborationUserId
	{
		get
		{
			return m_collaborationUserId;
		}
		set
		{
			m_collaborationUserId = value;
		}
	}

	internal EditSessionId(string identifier)
		: base(identifier)
	{
	}

	public override string ToString()
	{
		string[] elementsToEncode = new string[5]
		{
			"E",
			base.Identifier,
			base.RegionalSettings.ToString(),
			base.SubscriberId,
			CollaborationUserId
		};
		return HelperMethods.LengthEncodeStrings(elementsToEncode);
	}

	internal override bool TryParseInternal(string[] elements)
	{
		if (elements.Length != 5)
		{
			return false;
		}
		CollaborationUserId = elements[4];
		return true;
	}

	internal EditSessionId CreateModifiedEditSessionId(string identifier)
	{
		EditSessionId editSessionId = new EditSessionId(identifier);
		editSessionId.m_collaborationUserId = m_collaborationUserId;
		editSessionId.SubscriberId = base.SubscriberId;
		return editSessionId;
	}

	protected override bool IsIdentifierEqual(string otherIdentifier)
	{
		return string.Equals(base.Identifier, otherIdentifier, StringComparison.OrdinalIgnoreCase);
	}

	protected override int GetInternalHashCode()
	{
		return StringComparer.InvariantCultureIgnoreCase.GetHashCode(base.Identifier);
	}
}
