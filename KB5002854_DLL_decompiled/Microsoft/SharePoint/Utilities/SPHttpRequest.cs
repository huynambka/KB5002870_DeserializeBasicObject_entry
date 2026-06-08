using System.Collections.Specialized;
using System.Web;

namespace Microsoft.SharePoint.Utilities;

internal class SPHttpRequest : ISPHttpRequest
{
	private HttpRequest m_Request;

	public string HttpMethod => m_Request.HttpMethod;

	public string UserAgent => m_Request.UserAgent;

	public string Url
	{
		get
		{
			string result = string.Empty;
			if (m_Request.Url != null)
			{
				result = m_Request.Url.OriginalString;
			}
			return result;
		}
	}

	public NameValueCollection Headers => m_Request.Headers;

	public string FilePath => m_Request.FilePath;

	public SPHttpRequest(HttpRequest request)
	{
		m_Request = request;
	}
}
