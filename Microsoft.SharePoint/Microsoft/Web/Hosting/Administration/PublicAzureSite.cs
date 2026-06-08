using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF9 RID: 3321
	[DataContract(Name = "Site", Namespace = "http://schemas.microsoft.com/windowsazure")]
	internal class PublicAzureSite
	{
		// Token: 0x17002A8F RID: 10895
		// (get) Token: 0x06008E3A RID: 36410 RVA: 0x003E1EB9 File Offset: 0x003E00B9
		// (set) Token: 0x06008E3B RID: 36411 RVA: 0x003E1EC1 File Offset: 0x003E00C1
		[DataMember(IsRequired = false)]
		public string Name { get; set; }

		// Token: 0x17002A90 RID: 10896
		// (get) Token: 0x06008E3C RID: 36412 RVA: 0x003E1ECA File Offset: 0x003E00CA
		// (set) Token: 0x06008E3D RID: 36413 RVA: 0x003E1ED2 File Offset: 0x003E00D2
		[DataMember(IsRequired = false)]
		public string[] HostNames { get; set; }

		// Token: 0x17002A91 RID: 10897
		// (get) Token: 0x06008E3E RID: 36414 RVA: 0x003E1EDB File Offset: 0x003E00DB
		// (set) Token: 0x06008E3F RID: 36415 RVA: 0x003E1EE3 File Offset: 0x003E00E3
		[DataMember(IsRequired = false)]
		public PublicAzureWebSpace WebSpaceToCreate { get; set; }
	}
}
