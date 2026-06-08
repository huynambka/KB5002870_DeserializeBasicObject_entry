using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003AE RID: 942
	[DataContract]
	internal sealed class SPSecurityTokenServiceMetadataKeyValue
	{
		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x001F2506 File Offset: 0x001F0706
		// (set) Token: 0x06002D26 RID: 11558 RVA: 0x001F250E File Offset: 0x001F070E
		[DataMember(Name = "type", EmitDefaultValue = false)]
		public string Type { get; set; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x001F2517 File Offset: 0x001F0717
		// (set) Token: 0x06002D28 RID: 11560 RVA: 0x001F251F File Offset: 0x001F071F
		[DataMember(Name = "value", EmitDefaultValue = false)]
		public string Value { get; set; }
	}
}
