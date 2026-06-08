using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001071 RID: 4209
	[DataContract]
	internal class SPFirstPartyWebPartIndex : SPManifestServerQueryResult
	{
		// Token: 0x170033C8 RID: 13256
		// (get) Token: 0x0600AA69 RID: 43625 RVA: 0x00448AEB File Offset: 0x00446CEB
		// (set) Token: 0x0600AA6A RID: 43626 RVA: 0x00448AF4 File Offset: 0x00446CF4
		[DataMember(Name = "Manifest")]
		public override string Manifest
		{
			get
			{
				return this.manifestJson;
			}
			set
			{
				try
				{
					this.webParts = JsonConvert.DeserializeObject<SPClientSideWebPartComponent[]>(value);
					this.manifestJson = value;
				}
				catch (JsonException ex)
				{
					throw new ArgumentException("Object is not of type SPFirstPartyWebPartIndex", "value", ex);
				}
			}
		}

		// Token: 0x170033C9 RID: 13257
		// (get) Token: 0x0600AA6B RID: 43627 RVA: 0x00448B38 File Offset: 0x00446D38
		internal SPClientSideWebPartComponent[] FirstPartyWebParts
		{
			get
			{
				return this.webParts;
			}
		}

		// Token: 0x040061B1 RID: 25009
		private string manifestJson = string.Empty;

		// Token: 0x040061B2 RID: 25010
		private SPClientSideWebPartComponent[] webParts;
	}
}
