using System.Collections;

namespace Microsoft.SharePoint.ApplicationPages;

internal class GroupNameComparer : IComparer
{
	private string m_defaultValue;

	public GroupNameComparer(string defaultValue)
	{
		m_defaultValue = defaultValue;
	}

	public int Compare(object x, object y)
	{
		string text = (string)x;
		string text2 = (string)y;
		if (text == text2)
		{
			return 0;
		}
		if (text == m_defaultValue)
		{
			return -1;
		}
		if (text2 == m_defaultValue)
		{
			return 1;
		}
		return text.CompareTo(text2);
	}
}
