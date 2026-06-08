using System;
using System.Net;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2013;

internal class SiteDataImpl : Microsoft.Office.Server.Search.Internal.Protocols.SiteData.SiteData
{
	protected CProtocolHelper m_ProtocolHelper;

	internal SiteDataImpl(CProtocolHelper protocolHelper)
	{
		m_ProtocolHelper = protocolHelper;
		base.Timeout = m_ProtocolHelper.Timeout;
		if (m_ProtocolHelper.UseCertificate())
		{
			base.ClientCertificates.Clear();
			base.ClientCertificates.Add(m_ProtocolHelper.Certificate);
		}
	}

	protected sealed override WebRequest GetWebRequest(Uri uri)
	{
		return m_ProtocolHelper.CreateWebRequest(uri, base.GetWebRequest);
	}

	protected override WebResponse GetWebResponse(WebRequest request)
	{
		WebResponse webResponse = base.GetWebResponse(request);
		m_ProtocolHelper.ProcessResponse(webResponse);
		return webResponse;
	}
}
