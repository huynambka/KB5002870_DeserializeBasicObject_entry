using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001073 RID: 4211
	[DataContract]
	public class SPWebPartData
	{
		// Token: 0x170033CA RID: 13258
		// (get) Token: 0x0600AA6D RID: 43629 RVA: 0x00448B53 File Offset: 0x00446D53
		// (set) Token: 0x0600AA6E RID: 43630 RVA: 0x00448B5B File Offset: 0x00446D5B
		[DataMember(Name = "id")]
		public string Id { get; set; }

		// Token: 0x170033CB RID: 13259
		// (get) Token: 0x0600AA6F RID: 43631 RVA: 0x00448B64 File Offset: 0x00446D64
		// (set) Token: 0x0600AA70 RID: 43632 RVA: 0x00448B6C File Offset: 0x00446D6C
		[DataMember(Name = "instanceId")]
		public string InstanceId { get; set; }

		// Token: 0x170033CC RID: 13260
		// (get) Token: 0x0600AA71 RID: 43633 RVA: 0x00448B75 File Offset: 0x00446D75
		// (set) Token: 0x0600AA72 RID: 43634 RVA: 0x00448B7D File Offset: 0x00446D7D
		[DataMember(Name = "title")]
		public string Title { get; set; }

		// Token: 0x170033CD RID: 13261
		// (get) Token: 0x0600AA73 RID: 43635 RVA: 0x00448B86 File Offset: 0x00446D86
		// (set) Token: 0x0600AA74 RID: 43636 RVA: 0x00448B8E File Offset: 0x00446D8E
		[DataMember(Name = "description")]
		public string Description { get; set; }

		// Token: 0x170033CE RID: 13262
		// (get) Token: 0x0600AA75 RID: 43637 RVA: 0x00448B97 File Offset: 0x00446D97
		// (set) Token: 0x0600AA76 RID: 43638 RVA: 0x00448B9F File Offset: 0x00446D9F
		[DataMember(Name = "version")]
		public string Version { get; set; }

		// Token: 0x170033CF RID: 13263
		// (get) Token: 0x0600AA77 RID: 43639 RVA: 0x00448BA8 File Offset: 0x00446DA8
		// (set) Token: 0x0600AA78 RID: 43640 RVA: 0x00448BB0 File Offset: 0x00446DB0
		[DataMember(Name = "properties")]
		public object Properties { get; set; }

		// Token: 0x170033D0 RID: 13264
		// (get) Token: 0x0600AA79 RID: 43641 RVA: 0x00448BB9 File Offset: 0x00446DB9
		// (set) Token: 0x0600AA7A RID: 43642 RVA: 0x00448BC1 File Offset: 0x00446DC1
		[DataMember(Name = "htmlProperties")]
		public object HtmlProperties { get; set; }
	}
}
