using System;
using System.Net;

namespace Microsoft.SharePoint.Utilities;

internal class SPWebClient : WebClient
{
	private int m_timeout = -1;

	public int Timeout
	{
		get
		{
			return m_timeout;
		}
		set
		{
			m_timeout = value;
		}
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		WebRequest webRequest = base.GetWebRequest(uri);
		webRequest.Timeout = m_timeout;
		return webRequest;
	}
}
