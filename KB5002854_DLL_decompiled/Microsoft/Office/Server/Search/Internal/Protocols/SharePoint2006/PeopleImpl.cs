using System;
using System.Net;
using Microsoft.Office.Server.Search.Internal.Protocols.PeopleSoapProxy;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class PeopleImpl : People
{
	private CProtocolHelper m_ProtocolHelper;

	internal PeopleImpl(CProtocolHelper ProtocolHelper)
	{
		m_ProtocolHelper = ProtocolHelper;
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
}
