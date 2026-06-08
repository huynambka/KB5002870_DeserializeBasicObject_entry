using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PeopleDisplayStyle
{
	private int m_maxrows = 1;

	private bool m_showCaption = true;

	public int MaxRows
	{
		get
		{
			return m_maxrows;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("MaxRows");
			}
			m_maxrows = value;
		}
	}

	public bool ShowCaption
	{
		get
		{
			return m_showCaption;
		}
		set
		{
			m_showCaption = value;
		}
	}
}
