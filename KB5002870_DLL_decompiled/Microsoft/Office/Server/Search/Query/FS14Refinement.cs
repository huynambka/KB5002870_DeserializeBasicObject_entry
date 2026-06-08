using System;

namespace Microsoft.Office.Server.Search.Query;

internal class FS14Refinement : IFS14Refinement
{
	private const byte VERSION = 1;

	private string m_name;

	private string m_field;

	private string m_value;

	public string Token => Serialize();

	public string Name => m_name;

	public string Field => m_field;

	public string Value => m_value;

	public FS14Refinement(string name, string field, string value)
	{
		m_name = name;
		m_field = field;
		m_value = value;
	}

	public FS14Refinement(string token)
	{
		Deserialize(token);
	}

	private string Serialize()
	{
		RefinementSerializer refinementSerializer = new RefinementSerializer();
		refinementSerializer.WriteInt(1);
		refinementSerializer.WriteString(m_name);
		refinementSerializer.WriteString(m_field);
		int num = m_value.IndexOf(m_name, StringComparison.Ordinal);
		if (m_name.Length > 0 && num >= 0)
		{
			refinementSerializer.WriteInt(1);
			refinementSerializer.WriteString(m_value.Substring(0, num));
			refinementSerializer.WriteString(m_value.Substring(num + m_name.Length));
		}
		else
		{
			refinementSerializer.WriteInt(0);
			refinementSerializer.WriteString(m_value);
		}
		return refinementSerializer.Token;
	}

	private void Deserialize(string token)
	{
		RefinementSerializer refinementSerializer = new RefinementSerializer(token);
		try
		{
			int num = refinementSerializer.ReadInt();
			if (num != 1)
			{
				throw new ArgumentException("Token is not a valid refinement token.");
			}
			m_name = refinementSerializer.ReadString();
			m_field = refinementSerializer.ReadString();
			if (refinementSerializer.ReadInt() == 1)
			{
				m_value = refinementSerializer.ReadString() + m_name + refinementSerializer.ReadString();
			}
			else
			{
				m_value = refinementSerializer.ReadString();
			}
		}
		catch (FormatException)
		{
			throw new ArgumentException("Token is not a valid refinement token.");
		}
		if (!refinementSerializer.IsAtEnd())
		{
			throw new ArgumentException("Token is not a valid refinement token.");
		}
	}
}
