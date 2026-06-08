using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106F RID: 4207
	[DataContract]
	internal class SPFirstPartyProjectIndex : SPManifestServerQueryResult
	{
		// Token: 0x170033C5 RID: 13253
		// (get) Token: 0x0600AA61 RID: 43617 RVA: 0x00448A04 File Offset: 0x00446C04
		// (set) Token: 0x0600AA62 RID: 43618 RVA: 0x00448A0C File Offset: 0x00446C0C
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
					this.projectMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
					this.manifestJson = value;
				}
				catch (JsonException ex)
				{
					throw new ArgumentException("Object is not of type Dictionary<string, string>", "value", ex);
				}
			}
		}

		// Token: 0x170033C6 RID: 13254
		// (get) Token: 0x0600AA63 RID: 43619 RVA: 0x00448A50 File Offset: 0x00446C50
		internal Dictionary<string, string> ProjectMap
		{
			get
			{
				return this.projectMap;
			}
		}

		// Token: 0x040061AD RID: 25005
		private string manifestJson = string.Empty;

		// Token: 0x040061AE RID: 25006
		private Dictionary<string, string> projectMap;
	}
}
