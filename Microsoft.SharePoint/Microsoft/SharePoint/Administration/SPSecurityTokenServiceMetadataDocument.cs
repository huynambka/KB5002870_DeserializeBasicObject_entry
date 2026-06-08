using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003AA RID: 938
	[DataContract]
	internal class SPSecurityTokenServiceMetadataDocument
	{
		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x001F21FC File Offset: 0x001F03FC
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x001F2204 File Offset: 0x001F0404
		public Uri AuthorizationUri { get; set; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x001F220D File Offset: 0x001F040D
		// (set) Token: 0x06002D03 RID: 11523 RVA: 0x001F2215 File Offset: 0x001F0415
		public Uri EndSessionUri { get; set; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x001F221E File Offset: 0x001F041E
		// (set) Token: 0x06002D05 RID: 11525 RVA: 0x001F2226 File Offset: 0x001F0426
		public Uri TokenUri { get; set; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x001F222F File Offset: 0x001F042F
		// (set) Token: 0x06002D07 RID: 11527 RVA: 0x001F2237 File Offset: 0x001F0437
		[DataMember(Name = "serviceName", EmitDefaultValue = false)]
		public string ServiceName { get; set; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002D08 RID: 11528 RVA: 0x001F2240 File Offset: 0x001F0440
		// (set) Token: 0x06002D09 RID: 11529 RVA: 0x001F2248 File Offset: 0x001F0448
		[DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002D0A RID: 11530 RVA: 0x001F2251 File Offset: 0x001F0451
		// (set) Token: 0x06002D0B RID: 11531 RVA: 0x001F2259 File Offset: 0x001F0459
		[DataMember(Name = "realm", EmitDefaultValue = false)]
		public string Realm { get; set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x001F2262 File Offset: 0x001F0462
		// (set) Token: 0x06002D0D RID: 11533 RVA: 0x001F226A File Offset: 0x001F046A
		[DataMember(Name = "issuer", EmitDefaultValue = false)]
		public string Issuer { get; set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x001F2273 File Offset: 0x001F0473
		// (set) Token: 0x06002D0F RID: 11535 RVA: 0x001F227B File Offset: 0x001F047B
		[DataMember(Name = "endpoints", EmitDefaultValue = false)]
		public List<SPSecurityTokenServiceMetadataEndpoint> Endpoints { get; set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002D10 RID: 11536 RVA: 0x001F2284 File Offset: 0x001F0484
		// (set) Token: 0x06002D11 RID: 11537 RVA: 0x001F228C File Offset: 0x001F048C
		[DataMember(Name = "keys", EmitDefaultValue = false)]
		public List<SPSecurityTokenServiceMetadataKey> Keys { get; set; }

		// Token: 0x06002D12 RID: 11538 RVA: 0x001F2298 File Offset: 0x001F0498
		internal virtual SPSecurityTokenServiceMetadataDocument Clone()
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = javaScriptSerializer.Serialize(this);
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = javaScriptSerializer.Deserialize<SPSecurityTokenServiceMetadataDocument>(text);
			if (spsecurityTokenServiceMetadataDocument == null)
			{
				throw new InvalidOperationException();
			}
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x001F22C8 File Offset: 0x001F04C8
		public virtual string CreateIssuerOrIssuerTemplate()
		{
			string text = this.Issuer;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(4478214U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Issuer name is empty for Trusted Access Provider '{0}'. Defaulting to ServiceName@* wildcard format. This doesn't indicate a problem if the document belongs to a trust broker", new object[] { this.Name });
				if (string.IsNullOrWhiteSpace(this.ServiceName))
				{
					ULS.SendTraceTag(4478215U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: ServiceName in metadata document is empty for Trusted Access Provider '{0}'", new object[] { this.Name });
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ServiceNameIsNotAvailableInMetadataDocument", new object[0]));
				}
				text = this.ServiceName + "@*";
			}
			return text;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x001F2370 File Offset: 0x001F0570
		public bool IsValid()
		{
			bool flag = true;
			if (this.Keys == null)
			{
				flag = false;
			}
			else if (this.Keys.Count == 0)
			{
				flag = false;
			}
			else if (string.IsNullOrWhiteSpace(this.Issuer) && string.IsNullOrWhiteSpace(this.ServiceName))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400209C RID: 8348
		private const string ContextIdTemplateWildCard = "@*";
	}
}
