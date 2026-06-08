using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Office.Server.Search.Query;

public sealed class SummarizerResult
{
	private byte[] m_DecompressedBlob;

	private string m_Summary;

	private string m_Title;

	private string m_Path;

	private SummarizerResultProperty[] m_Properties;

	private int m_TotalWordCount;

	private int m_hhTitleWbMarker1;

	private int m_hhTitleWbMarker2;

	public int HHTitleWbMarker2 => m_hhTitleWbMarker2;

	public int HHTitleWbMarker1 => m_hhTitleWbMarker1;

	public int TotalWordCount => m_TotalWordCount;

	public string Path
	{
		get
		{
			return m_Path;
		}
		set
		{
			m_Path = value;
		}
	}

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public string Summary
	{
		get
		{
			return m_Summary;
		}
		set
		{
			m_Summary = value;
		}
	}

	public byte[] GetDecompressedBlob()
	{
		return m_DecompressedBlob;
	}

	public SummarizerResultProperty[] GetProperties()
	{
		return m_Properties;
	}

	public SummarizerResult(byte[] decompressedBlob, string title, string path, SummarizerResultProperty[] properties, int hhTitleWbMarker1, int hhTitleWbMarker2)
	{
		m_DecompressedBlob = decompressedBlob;
		m_Title = title;
		m_Path = path;
		m_TotalWordCount = 0;
		m_hhTitleWbMarker1 = hhTitleWbMarker1;
		m_hhTitleWbMarker2 = hhTitleWbMarker2;
		if (properties != null)
		{
			m_Properties = properties;
			int num = 0;
			if (0 >= (nint)properties.LongLength)
			{
				return;
			}
			do
			{
				SummarizerResultProperty summarizerResultProperty = properties[num];
				if (summarizerResultProperty != null)
				{
					WordBreakerOutput[] words = summarizerResultProperty.GetWords();
					if (words != null)
					{
						m_TotalWordCount = (int)(m_TotalWordCount + (nint)words.LongLength);
					}
				}
				num++;
			}
			while (num < (nint)properties.LongLength);
		}
		else
		{
			m_Properties = new SummarizerResultProperty[0];
		}
	}
}
