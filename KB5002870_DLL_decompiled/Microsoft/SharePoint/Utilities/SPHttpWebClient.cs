using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal class SPHttpWebClient : SPWebClient
{
	private static readonly Guid PreAuthenticateKillSwitch = new Guid("D3CE0111-A9C8-4985-A4F4-293B78CD2E3F");

	internal X509Certificate2 ClientCertificate { get; set; }

	internal bool? PreAuthenticate { get; set; }

	internal SPHttpWebClient()
	{
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)base.GetWebRequest(uri);
		if (ClientCertificate != null)
		{
			httpWebRequest.ClientCertificates.Add(ClientCertificate);
		}
		if (!SPKillSwitch.IsActivated(PreAuthenticateKillSwitch, "11/15/2017", "PreAuthenticateKillSwitch") && PreAuthenticate.HasValue)
		{
			httpWebRequest.PreAuthenticate = PreAuthenticate.Value;
		}
		return httpWebRequest;
	}
}
