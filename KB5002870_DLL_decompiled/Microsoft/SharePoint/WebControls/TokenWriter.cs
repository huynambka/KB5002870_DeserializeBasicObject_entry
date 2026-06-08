using System.Collections;
using System.Text;

namespace Microsoft.SharePoint.WebControls;

internal class TokenWriter
{
	private readonly StringBuilder m_sb;

	public int Length => m_sb.Length;

	public TokenWriter()
	{
		m_sb = new StringBuilder();
	}

	public TokenWriter(StringBuilder sb)
	{
		m_sb = sb;
		Reset();
	}

	public void Reset()
	{
		m_sb.Remove(0, m_sb.Length);
	}

	public void Write(string s)
	{
		if (m_sb.Length != 0)
		{
			m_sb.Append("|t");
		}
		if (s.IndexOf("|") >= 0)
		{
			m_sb.Append(s.Replace("|", "||"));
		}
		else
		{
			m_sb.Append(s);
		}
	}

	public override string ToString()
	{
		return m_sb.ToString();
	}

	public static string[] GetTokens(string s)
	{
		ArrayList arrayList = new ArrayList();
		if (!string.IsNullOrEmpty(s))
		{
			int num = -2;
			for (int i = 0; i < s.Length - 1; i++)
			{
				if (s[i] == '|' && s[i + 1] == 't' && IsTokenDelimitingPipe(s, i))
				{
					arrayList.Add(s.Substring(num + 2, i - (num + 2)).Replace("||", "|"));
					num = i;
					i++;
				}
			}
			if (num + 2 < s.Length)
			{
				arrayList.Add(s.Substring(num + 2, s.Length - (num + 2)).Replace("||", "|"));
			}
		}
		return (string[])arrayList.ToArray(typeof(string));
	}

	private static bool IsTokenDelimitingPipe(string s, int i)
	{
		if (string.IsNullOrEmpty(s) || i < 0)
		{
			return false;
		}
		int num = 0;
		while (i > 0 && s[i--] == '|')
		{
			num++;
		}
		return num % 2 == 1;
	}
}
