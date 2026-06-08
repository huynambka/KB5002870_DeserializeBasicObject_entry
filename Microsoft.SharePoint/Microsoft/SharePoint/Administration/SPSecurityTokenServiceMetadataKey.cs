using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003AD RID: 941
	[DataContract]
	internal sealed class SPSecurityTokenServiceMetadataKey
	{
		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x001F24DC File Offset: 0x001F06DC
		// (set) Token: 0x06002D21 RID: 11553 RVA: 0x001F24E4 File Offset: 0x001F06E4
		[DataMember(Name = "usage", EmitDefaultValue = false)]
		public string Usage { get; set; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x001F24ED File Offset: 0x001F06ED
		// (set) Token: 0x06002D23 RID: 11555 RVA: 0x001F24F5 File Offset: 0x001F06F5
		[DataMember(Name = "keyValue", EmitDefaultValue = false)]
		public SPSecurityTokenServiceMetadataKeyValue KeyValue { get; set; }
	}
}
