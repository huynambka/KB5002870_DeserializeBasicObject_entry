namespace Microsoft.SharePoint.ApplicationPages;

public sealed class JobRecurrenceLexer
{
	public enum Token
	{
		TOKEN_NULL,
		TOKEN_DAILY,
		TOKEN_WEEKLY,
		TOKEN_MONTHLY,
		TOKEN_AT,
		TOKEN_SUN,
		TOKEN_MON,
		TOKEN_TUE,
		TOKEN_WED,
		TOKEN_THU,
		TOKEN_FRI,
		TOKEN_SAT,
		TOKEN_NUMBER
	}

	private int m_iCur;

	private Token m_token;

	private string[] m_rgwzInput;

	public Token CurrentToken => m_token;

	public string Value
	{
		get
		{
			if (m_iCur >= 0 && m_iCur <= m_rgwzInput.GetUpperBound(0))
			{
				return m_rgwzInput[m_iCur];
			}
			return "";
		}
	}

	public JobRecurrenceLexer(string wzInput)
	{
		m_token = Token.TOKEN_NULL;
		m_rgwzInput = wzInput.Split(' ');
		m_iCur = -1;
	}

	public Token NextToken()
	{
		if (m_iCur < m_rgwzInput.GetUpperBound(0))
		{
			string text = m_rgwzInput[++m_iCur];
			if (string.Compare(text, "daily", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_DAILY;
			}
			if (string.Compare(text, "weekly", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_WEEKLY;
			}
			if (string.Compare(text, "monthly", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_MONTHLY;
			}
			if (string.Compare(text, "at", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_AT;
			}
			if (string.Compare(text, "Sun", ignoreCase: true) == 0 || string.Compare(text, "Su", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_SUN;
			}
			if (string.Compare(text, "Mon", ignoreCase: true) == 0 || string.Compare(text, "Mo", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_MON;
			}
			if (string.Compare(text, "Tue", ignoreCase: true) == 0 || string.Compare(text, "Tu", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_TUE;
			}
			if (string.Compare(text, "Wed", ignoreCase: true) == 0 || string.Compare(text, "We", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_WED;
			}
			if (string.Compare(text, "Thu", ignoreCase: true) == 0 || string.Compare(text, "Th", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_THU;
			}
			if (string.Compare(text, "Fri", ignoreCase: true) == 0 || string.Compare(text, "Fr", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_FRI;
			}
			if (string.Compare(text, "Sat", ignoreCase: true) == 0 || string.Compare(text, "Sa", ignoreCase: true) == 0)
			{
				return m_token = Token.TOKEN_SAT;
			}
			if (text.IndexOfAny(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' }, 0, 1) == 0)
			{
				return m_token = Token.TOKEN_NUMBER;
			}
		}
		return m_token = Token.TOKEN_NULL;
	}
}
