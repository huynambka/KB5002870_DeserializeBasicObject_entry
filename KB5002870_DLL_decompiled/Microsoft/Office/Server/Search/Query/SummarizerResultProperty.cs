using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Office.Server.Search.Query;

public sealed class SummarizerResultProperty
{
	private string m_Name;

	private string m_Value;

	private WordBreakerOutput[] m_Words;

	public string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public string Name => m_Name;

	public WordBreakerOutput[] GetWords()
	{
		return m_Words;
	}

	public SummarizerResultProperty(string propertyName, string propertyValue, WordBreakerOutput[] words)
	{
		m_Name = propertyName;
		m_Value = propertyValue;
		m_Words = words;
	}
}
