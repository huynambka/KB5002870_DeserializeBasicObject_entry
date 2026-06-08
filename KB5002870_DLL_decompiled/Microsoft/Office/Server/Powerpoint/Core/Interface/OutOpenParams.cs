using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class OutOpenParams
{
	private string m_title;

	private int m_numSlides;

	private bool m_rightToLeft;

	private bool m_compatProblems;

	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_title = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}

	public int SlideCount
	{
		get
		{
			return m_numSlides;
		}
		set
		{
			m_numSlides = value;
		}
	}

	public bool RightToLeft
	{
		get
		{
			return m_rightToLeft;
		}
		set
		{
			m_rightToLeft = value;
		}
	}

	public bool CompatProblems
	{
		get
		{
			return m_compatProblems;
		}
		set
		{
			m_compatProblems = value;
		}
	}
}
