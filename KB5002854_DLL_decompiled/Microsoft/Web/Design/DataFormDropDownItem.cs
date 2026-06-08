namespace Microsoft.Web.Design;

internal class DataFormDropDownItem
{
	private int m_iPreview;

	private string m_content;

	internal int PreviewIndex
	{
		get
		{
			return m_iPreview;
		}
		set
		{
			m_iPreview = value;
		}
	}

	internal DataFormDropDownItem(int iPreview, string Content)
	{
		m_iPreview = iPreview;
		m_content = Content;
	}

	public static bool operator ==(DataFormDropDownItem lhs, DataFormDropDownItem rhs)
	{
		if ((object)lhs == null)
		{
			return (object)rhs == null;
		}
		if ((object)rhs == null)
		{
			return false;
		}
		return lhs.m_iPreview == rhs.m_iPreview;
	}

	public static bool operator !=(DataFormDropDownItem lhs, DataFormDropDownItem rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object o)
	{
		if (!(o is DataFormDropDownItem))
		{
			return false;
		}
		return this == (DataFormDropDownItem)o;
	}

	public override int GetHashCode()
	{
		return m_iPreview;
	}

	internal string GetDisplayName()
	{
		return m_content;
	}
}
