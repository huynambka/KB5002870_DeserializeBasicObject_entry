using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFB RID: 3323
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	internal class PublicAzureWebSpace
	{
		// Token: 0x17002A92 RID: 10898
		// (get) Token: 0x06008E43 RID: 36419 RVA: 0x003E1F05 File Offset: 0x003E0105
		// (set) Token: 0x06008E44 RID: 36420 RVA: 0x003E1F0D File Offset: 0x003E010D
		[DataMember(IsRequired = false)]
		public string GeoRegion { get; set; }

		// Token: 0x17002A93 RID: 10899
		// (get) Token: 0x06008E45 RID: 36421 RVA: 0x003E1F16 File Offset: 0x003E0116
		// (set) Token: 0x06008E46 RID: 36422 RVA: 0x003E1F1E File Offset: 0x003E011E
		[DataMember(IsRequired = false)]
		public string Name { get; set; }

		// Token: 0x17002A94 RID: 10900
		// (get) Token: 0x06008E47 RID: 36423 RVA: 0x003E1F27 File Offset: 0x003E0127
		// (set) Token: 0x06008E48 RID: 36424 RVA: 0x003E1F2F File Offset: 0x003E012F
		[DataMember(IsRequired = false)]
		public string Plan { get; set; }
	}
}
