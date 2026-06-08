using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F1 RID: 4593
	[ClientCallableType(ServerTypeId = "{19E49AB8-90D1-44e1-B186-FACE114707F5}")]
	internal class AlternateUrl
	{
		// Token: 0x0600B71C RID: 46876 RVA: 0x0049815B File Offset: 0x0049635B
		public AlternateUrl(string incomingUrl, SPUrlZone urlZone)
			: this(new Uri(incomingUrl), urlZone)
		{
		}

		// Token: 0x0600B71D RID: 46877 RVA: 0x0049816A File Offset: 0x0049636A
		public AlternateUrl(Uri requestUri, SPUrlZone zone)
		{
			if (!AlternateUrl.IsValidUrl(requestUri) || !AlternateUrl.IsValidUrlZone(zone))
			{
				throw new ArgumentException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
			}
			this.m_requestUri = requestUri;
			this.m_zone = zone;
		}

		// Token: 0x17003722 RID: 14114
		// (get) Token: 0x0600B71E RID: 46878 RVA: 0x004981A6 File Offset: 0x004963A6
		[ClientCallableProperty]
		public Uri Uri
		{
			get
			{
				return this.m_requestUri;
			}
		}

		// Token: 0x17003723 RID: 14115
		// (get) Token: 0x0600B71F RID: 46879 RVA: 0x004981AE File Offset: 0x004963AE
		[ClientCallableProperty]
		public SPUrlZone UrlZone
		{
			get
			{
				return this.m_zone;
			}
		}

		// Token: 0x0600B720 RID: 46880 RVA: 0x004981B6 File Offset: 0x004963B6
		private static bool IsValidUrl(Uri uri)
		{
			return !(uri.PathAndQuery != "/");
		}

		// Token: 0x0600B721 RID: 46881 RVA: 0x004981CD File Offset: 0x004963CD
		private static bool IsValidUrlZone(SPUrlZone urlZone)
		{
			return urlZone >= SPUrlZone.Default && urlZone <= SPUrlZone.Extranet;
		}

		// Token: 0x04006BD8 RID: 27608
		private Uri m_requestUri;

		// Token: 0x04006BD9 RID: 27609
		private SPUrlZone m_zone;
	}
}
