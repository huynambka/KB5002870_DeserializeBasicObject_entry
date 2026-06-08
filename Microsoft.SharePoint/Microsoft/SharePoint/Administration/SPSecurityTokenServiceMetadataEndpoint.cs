using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003AC RID: 940
	[DataContract]
	internal sealed class SPSecurityTokenServiceMetadataEndpoint
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x001F24A1 File Offset: 0x001F06A1
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x001F24A9 File Offset: 0x001F06A9
		[DataMember(Name = "location", EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x001F24B2 File Offset: 0x001F06B2
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x001F24BA File Offset: 0x001F06BA
		[DataMember(Name = "protocol", EmitDefaultValue = false)]
		public string Protocol { get; set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x001F24C3 File Offset: 0x001F06C3
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x001F24CB File Offset: 0x001F06CB
		[DataMember(Name = "usage", EmitDefaultValue = false)]
		public string Usage { get; set; }
	}
}
