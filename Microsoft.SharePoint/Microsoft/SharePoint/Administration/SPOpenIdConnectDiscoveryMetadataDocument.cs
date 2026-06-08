using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B0 RID: 944
	[DataContract]
	internal class SPOpenIdConnectDiscoveryMetadataDocument
	{
		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x001F2530 File Offset: 0x001F0730
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x001F2538 File Offset: 0x001F0738
		[DataMember(Name = "issuer", EmitDefaultValue = false)]
		public string Issuer
		{
			get
			{
				return this.m_Issuer;
			}
			set
			{
				this.m_Issuer = value;
				this.m_Issuer = this.m_Issuer.Replace("{tenantid}", "*");
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x001F255C File Offset: 0x001F075C
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x001F2564 File Offset: 0x001F0764
		[DataMember(Name = "jwks_uri", EmitDefaultValue = false)]
		public string KeysUriString { get; set; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x001F256D File Offset: 0x001F076D
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x001F2575 File Offset: 0x001F0775
		[DataMember(Name = "response_types_supported", EmitDefaultValue = false)]
		public string[] ResponseTypesSupported { get; set; }

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x001F257E File Offset: 0x001F077E
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x001F2586 File Offset: 0x001F0786
		[DataMember(Name = "subject_types_supported", EmitDefaultValue = false)]
		public string[] SubjectTypesSupported { get; set; }

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x001F258F File Offset: 0x001F078F
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x001F2597 File Offset: 0x001F0797
		[DataMember(Name = "id_token_signing_alg_values_supported", EmitDefaultValue = false)]
		public string[] IdTokenSigningAlgorithmsValuesSupported { get; set; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x001F25A0 File Offset: 0x001F07A0
		// (set) Token: 0x06002D35 RID: 11573 RVA: 0x001F25A8 File Offset: 0x001F07A8
		[DataMember(Name = "authorization_endpoint", EmitDefaultValue = false)]
		public string AuthorizationEndPoint { get; set; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x001F25B1 File Offset: 0x001F07B1
		// (set) Token: 0x06002D37 RID: 11575 RVA: 0x001F25B9 File Offset: 0x001F07B9
		[DataMember(Name = "token_endpoint", EmitDefaultValue = false)]
		public string TokenEndPoint { get; set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x001F25C2 File Offset: 0x001F07C2
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x001F25CA File Offset: 0x001F07CA
		[DataMember(Name = "end_session_endpoint", EmitDefaultValue = false)]
		public string EndSessionEndPoint { get; set; }

		// Token: 0x06002D3A RID: 11578 RVA: 0x001F25D4 File Offset: 0x001F07D4
		private Uri CreateKeysUri()
		{
			Uri uri = null;
			if (!Uri.TryCreate(this.KeysUriString, UriKind.Absolute, out uri))
			{
				uri = null;
			}
			return uri;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x001F25F8 File Offset: 0x001F07F8
		public Uri CreateAuthorizationEndPointUri()
		{
			Uri uri = null;
			if (!Uri.TryCreate(this.AuthorizationEndPoint, UriKind.Absolute, out uri))
			{
				uri = null;
			}
			return uri;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x001F261C File Offset: 0x001F081C
		public Uri CreateEndSessionEndPointUri()
		{
			Uri uri = null;
			if (!Uri.TryCreate(this.EndSessionEndPoint, UriKind.Absolute, out uri))
			{
				uri = null;
			}
			return uri;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x001F2640 File Offset: 0x001F0840
		public Uri CreateTokenEndPointUri()
		{
			Uri uri = null;
			if (!Uri.TryCreate(this.TokenEndPoint, UriKind.Absolute, out uri))
			{
				uri = null;
			}
			return uri;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x001F2664 File Offset: 0x001F0864
		public SPJsonWebKeyMetadataDocument RetrieveKeys()
		{
			SPJsonWebKeyMetadataDocument spjsonWebKeyMetadataDocument = null;
			Uri uri = null;
			if (string.IsNullOrWhiteSpace(this.KeysUriString))
			{
				ULS.SendTraceTag(4478176U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOpenIdConnectDiscoveryMetadataDocument: There is no KeysUri defined on the document.");
			}
			else if (null != (uri = this.CreateKeysUri()))
			{
				ULS.SendTraceTag(4478177U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOpenIdConnectDiscoveryMetadataDocument: Downloading keys from Uri:'{0}'.", new object[] { uri });
				string text = null;
				using (WebClient webClient = new WebClient())
				{
					text = webClient.DownloadString(uri);
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					ULS.SendTraceTag(4478178U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOpenIdConnectDiscoveryMetadataDocument: No contents retrieved from keys Uri:'{0}'.", new object[] { uri });
				}
				else
				{
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPJsonWebKeyMetadataDocument));
					using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(text)))
					{
						spjsonWebKeyMetadataDocument = dataContractJsonSerializer.ReadObject(memoryStream) as SPJsonWebKeyMetadataDocument;
					}
				}
			}
			return spjsonWebKeyMetadataDocument;
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x001F2780 File Offset: 0x001F0980
		public bool IsValid()
		{
			bool flag = true;
			Uri uri = this.CreateKeysUri();
			if (string.IsNullOrWhiteSpace(this.Issuer))
			{
				flag = false;
			}
			else if (null == uri)
			{
				flag = false;
			}
			else if (!uri.IsAbsoluteUri)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x040020B1 RID: 8369
		private const string TenantIdWildCardPattern = "{tenantid}";

		// Token: 0x040020B2 RID: 8370
		private const string TrustedIssuerWildCardPattern = "*";

		// Token: 0x040020B3 RID: 8371
		private string m_Issuer;
	}
}
