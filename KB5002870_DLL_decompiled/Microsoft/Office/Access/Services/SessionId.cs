using System;

namespace Microsoft.Office.Access.Services;

internal abstract class SessionId
{
	protected const string ViewModeString = "V";

	protected const string EditModeString = "E";

	protected const int ModeIndex = 0;

	private const int IdPartIndex = 1;

	private const int RegionalSettingsPartIndex = 2;

	private const int SubscriberIdPartIndex = 3;

	private string m_identifier;

	private string m_subscriberId;

	private ExcelServerRegionalSettings m_regionalSettings;

	internal abstract bool EditMode { get; }

	internal abstract bool UnnamedWorkbook { get; set; }

	internal abstract string CollaborationUserId { get; set; }

	internal string Identifier => m_identifier;

	internal string SubscriberId
	{
		get
		{
			return m_subscriberId;
		}
		set
		{
			m_subscriberId = value;
		}
	}

	internal ExcelServerRegionalSettings RegionalSettings
	{
		get
		{
			return m_regionalSettings;
		}
		set
		{
			m_regionalSettings = value;
		}
	}

	protected SessionId(string identifier)
	{
		ExceptionHelper.VerifyStringArgumentValid(identifier, "identifier");
		m_identifier = identifier;
		m_regionalSettings = ExcelServerRegionalSettings.Current.Clone();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is SessionId sessionId))
		{
			return false;
		}
		return IsIdentifierEqual(sessionId.m_identifier);
	}

	public override int GetHashCode()
	{
		if (Identifier == null)
		{
			return 0;
		}
		return GetInternalHashCode();
	}

	internal static bool TryParse(string s, out SessionId result)
	{
		result = null;
		ExceptionHelper.VerifyStringArgumentValid(s, "s");
		if (!HelperMethods.TryDecodeLengthEncodedString(s, allowEmpty: true, -1, out var decodedElements))
		{
			return false;
		}
		string a = decodedElements[0];
		bool flag;
		if (string.Equals(a, "V"))
		{
			flag = false;
		}
		else
		{
			if (!string.Equals(a, "E"))
			{
				return false;
			}
			flag = true;
		}
		string text = decodedElements[1];
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!ExcelServerRegionalSettings.TryParse(decodedElements[2], out var result2))
		{
			return false;
		}
		string text2 = decodedElements[3];
		if (string.IsNullOrEmpty(text2))
		{
			return false;
		}
		SessionId sessionId = null;
		if (flag)
		{
			throw new InvalidOperationException();
		}
		sessionId = new ViewSessionId(text);
		sessionId.RegionalSettings = result2;
		sessionId.SubscriberId = text2;
		bool result3 = sessionId.TryParseInternal(decodedElements);
		result = sessionId;
		return result3;
	}

	internal abstract bool TryParseInternal(string[] elements);

	internal virtual void VerifyThreadCultures()
	{
	}

	protected abstract bool IsIdentifierEqual(string otherIdentifier);

	protected abstract int GetInternalHashCode();
}
