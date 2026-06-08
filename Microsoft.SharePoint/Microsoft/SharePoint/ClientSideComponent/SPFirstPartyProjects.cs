using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001070 RID: 4208
	[DataContract]
	internal class SPFirstPartyProjects : SPManifestServerQueryResult
	{
		// Token: 0x170033C7 RID: 13255
		// (get) Token: 0x0600AA65 RID: 43621 RVA: 0x00448A6B File Offset: 0x00446C6B
		// (set) Token: 0x0600AA66 RID: 43622 RVA: 0x00448A74 File Offset: 0x00446C74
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
					this.projectMap = JsonConvert.DeserializeObject<Dictionary<string, SPClientSideManifestQueryResult>>(value);
					this.manifestJson = value;
				}
				catch (JsonException ex)
				{
					throw new ArgumentException("Object is not of type Dictionary<string, SPClientSideManifestQueryResult>", "value", ex);
				}
			}
		}

		// Token: 0x0600AA67 RID: 43623 RVA: 0x00448AB8 File Offset: 0x00446CB8
		internal SPClientSideManifestQueryResult GetManifest(string project)
		{
			SPClientSideManifestQueryResult spclientSideManifestQueryResult;
			if (!this.projectMap.TryGetValue(project, out spclientSideManifestQueryResult))
			{
				spclientSideManifestQueryResult = null;
			}
			return spclientSideManifestQueryResult;
		}

		// Token: 0x040061AF RID: 25007
		private string manifestJson = string.Empty;

		// Token: 0x040061B0 RID: 25008
		private Dictionary<string, SPClientSideManifestQueryResult> projectMap;
	}
}
