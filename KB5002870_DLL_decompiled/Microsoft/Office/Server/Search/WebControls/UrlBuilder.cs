using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal class UrlBuilder : IUrlBuilder
{
	private CURLBuilder m_urlbld;

	public string URL => m_urlbld.URL;

	public UrlBuilder(string str)
	{
		m_urlbld = new CURLBuilder(str);
	}

	public string GetParam(string str)
	{
		return CURLBuilder.GetParam(str);
	}

	public void CopyAllParams()
	{
		m_urlbld.CopyAllParams();
	}

	public void RemoveParam(string str)
	{
		m_urlbld.RemoveParam(str);
	}

	public void SetParam(string name, string value)
	{
		m_urlbld.SetParam(name, value);
	}
}
