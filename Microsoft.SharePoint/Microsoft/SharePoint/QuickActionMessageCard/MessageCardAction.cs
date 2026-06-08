using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011DF RID: 4575
	[ClientCallableType(ServerTypeId = "{7EE91CD1-E281-48CA-B5A7-06D7036FAC3F}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class MessageCardAction
	{
		// Token: 0x170036FC RID: 14076
		// (get) Token: 0x0600B69F RID: 46751 RVA: 0x0049575F File Offset: 0x0049395F
		[JsonProperty(PropertyName = "@type")]
		[ClientCallableProperty(Name = "type")]
		public string Type
		{
			get
			{
				return "HttpPOST";
			}
		}

		// Token: 0x170036FD RID: 14077
		// (get) Token: 0x0600B6A0 RID: 46752 RVA: 0x00495766 File Offset: 0x00493966
		[JsonProperty(PropertyName = "bodyContentType")]
		[ClientCallableProperty(Name = "bodyContentType")]
		public string BodyContentType
		{
			get
			{
				return "application/json";
			}
		}

		// Token: 0x170036FE RID: 14078
		// (get) Token: 0x0600B6A1 RID: 46753 RVA: 0x0049576D File Offset: 0x0049396D
		// (set) Token: 0x0600B6A2 RID: 46754 RVA: 0x00495775 File Offset: 0x00493975
		[JsonProperty(PropertyName = "name")]
		[ClientCallableProperty(Name = "name")]
		public string Name { get; set; }

		// Token: 0x170036FF RID: 14079
		// (get) Token: 0x0600B6A3 RID: 46755 RVA: 0x0049577E File Offset: 0x0049397E
		// (set) Token: 0x0600B6A4 RID: 46756 RVA: 0x00495786 File Offset: 0x00493986
		[JsonProperty(PropertyName = "target")]
		[ClientCallableProperty(Name = "target")]
		public string Target { get; set; }

		// Token: 0x17003700 RID: 14080
		// (get) Token: 0x0600B6A5 RID: 46757 RVA: 0x0049578F File Offset: 0x0049398F
		// (set) Token: 0x0600B6A6 RID: 46758 RVA: 0x00495797 File Offset: 0x00493997
		[ClientCallableProperty(Name = "body")]
		[JsonProperty(PropertyName = "body")]
		public string Body { get; set; }
	}
}
