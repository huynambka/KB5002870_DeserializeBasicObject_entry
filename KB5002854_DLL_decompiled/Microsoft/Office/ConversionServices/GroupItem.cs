using System.Text;

namespace Microsoft.Office.ConversionServices;

internal class GroupItem
{
	private string m_url;

	private int m_byteCount;

	internal string Url => m_url;

	internal int ByteCount => m_byteCount;

	internal GroupItem(string url)
	{
		m_url = url;
		m_byteCount = Encoding.UTF8.GetByteCount(url);
	}
}
