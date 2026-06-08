using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002146 RID: 8518
	internal class SPHttpWebClient : SPWebClient
	{
		// Token: 0x1700640F RID: 25615
		// (get) Token: 0x06014DA3 RID: 85411 RVA: 0x0080959E File Offset: 0x0080779E
		// (set) Token: 0x06014DA4 RID: 85412 RVA: 0x008095A6 File Offset: 0x008077A6
		internal X509Certificate2 ClientCertificate { get; set; }

		// Token: 0x17006410 RID: 25616
		// (get) Token: 0x06014DA5 RID: 85413 RVA: 0x008095AF File Offset: 0x008077AF
		// (set) Token: 0x06014DA6 RID: 85414 RVA: 0x008095B7 File Offset: 0x008077B7
		internal bool? PreAuthenticate { get; set; }

		// Token: 0x06014DA7 RID: 85415 RVA: 0x008095C0 File Offset: 0x008077C0
		internal SPHttpWebClient()
		{
		}

		// Token: 0x06014DA8 RID: 85416 RVA: 0x008095C8 File Offset: 0x008077C8
		protected override WebRequest GetWebRequest(Uri uri)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)base.GetWebRequest(uri);
			if (this.ClientCertificate != null)
			{
				httpWebRequest.ClientCertificates.Add(this.ClientCertificate);
			}
			if (!SPKillSwitch.IsActivated(SPHttpWebClient.PreAuthenticateKillSwitch, "11/15/2017", "PreAuthenticateKillSwitch") && this.PreAuthenticate != null)
			{
				httpWebRequest.PreAuthenticate = this.PreAuthenticate.Value;
			}
			return httpWebRequest;
		}

		// Token: 0x0400D93D RID: 55613
		private static readonly Guid PreAuthenticateKillSwitch = new Guid("D3CE0111-A9C8-4985-A4F4-293B78CD2E3F");
	}
}
