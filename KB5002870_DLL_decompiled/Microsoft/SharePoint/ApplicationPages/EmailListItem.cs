namespace Microsoft.SharePoint.ApplicationPages;

public class EmailListItem
{
	private string m_strInput = "";

	private string m_strId = "";

	private string m_strEmail = "";

	private string m_strDN = "";

	private string m_strZone = "";

	private int m_nFlags;

	private int m_nIndex;

	public bool IsEmail
	{
		get
		{
			return FTestFlag(1);
		}
		set
		{
			SetFlag(1, value);
		}
	}

	public bool IsLogin
	{
		get
		{
			return FTestFlag(2);
		}
		set
		{
			SetFlag(2, value);
		}
	}

	public bool IsGroup
	{
		get
		{
			return FTestFlag(3);
		}
		set
		{
			SetFlag(3, value);
		}
	}

	public bool IsSiteUser
	{
		get
		{
			return FTestFlag(4);
		}
		set
		{
			SetFlag(4, value);
		}
	}

	public bool IsNewUser
	{
		get
		{
			return FTestFlag(5);
		}
		set
		{
			SetFlag(5, value);
		}
	}

	public bool IsInvalidUser
	{
		get
		{
			return FTestFlag(6);
		}
		set
		{
			SetFlag(6, value);
		}
	}

	public bool IsValidGroup
	{
		get
		{
			return FTestFlag(7);
		}
		set
		{
			SetFlag(7, value);
		}
	}

	public bool IsInvalidGroup
	{
		get
		{
			return FTestFlag(8);
		}
		set
		{
			SetFlag(8, value);
		}
	}

	public bool EditableEmail
	{
		get
		{
			return FTestFlag(9);
		}
		set
		{
			SetFlag(9, value);
		}
	}

	public bool EditableLogin
	{
		get
		{
			return FTestFlag(10);
		}
		set
		{
			SetFlag(10, value);
		}
	}

	public bool EditableDN
	{
		get
		{
			return FTestFlag(11);
		}
		set
		{
			SetFlag(11, value);
		}
	}

	public bool IsAmbigGroup
	{
		get
		{
			return FTestFlag(12);
		}
		set
		{
			SetFlag(12, value);
		}
	}

	public bool IsDL
	{
		get
		{
			return FTestFlag(14);
		}
		set
		{
			SetFlag(14, value);
		}
	}

	public string Input
	{
		get
		{
			return m_strInput;
		}
		set
		{
			m_strInput = value;
		}
	}

	public string Id
	{
		get
		{
			return m_strId;
		}
		set
		{
			m_strId = value;
		}
	}

	public string Email
	{
		get
		{
			return m_strEmail;
		}
		set
		{
			m_strEmail = value;
		}
	}

	public string DN
	{
		get
		{
			return m_strDN;
		}
		set
		{
			m_strDN = value;
		}
	}

	public string ZoneName
	{
		get
		{
			return m_strZone;
		}
		set
		{
			m_strZone = value;
		}
	}

	public int Flags
	{
		get
		{
			return m_nFlags;
		}
		set
		{
			m_nFlags = value;
		}
	}

	public int Index
	{
		get
		{
			return m_nIndex;
		}
		set
		{
			m_nIndex = value;
		}
	}

	internal static string EscapeSemicolon(string input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			return input.Replace("\\", "\\x5C").Replace(";", "\\x3B");
		}
		return string.Empty;
	}

	internal static string UnescapeSemicolon(string input)
	{
		return input.Replace("\\x3B", ";").Replace("\\x5C", "\\");
	}

	public override string ToString()
	{
		return EscapeSemicolon(m_strInput) + ";" + EscapeSemicolon(m_strId) + ";" + EscapeSemicolon(m_strEmail) + ";" + EscapeSemicolon(m_strDN) + ";" + EscapeSemicolon(m_strZone) + ";" + m_nFlags + ";";
	}

	private bool FTestFlag(int bit)
	{
		if ((m_nFlags & (1 << bit)) == 0)
		{
			return false;
		}
		return true;
	}

	private void SetFlag(int bit, bool state)
	{
		if (state)
		{
			m_nFlags |= 1 << bit;
		}
		else
		{
			m_nFlags &= ~(1 << bit);
		}
	}
}
