using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CEA RID: 3306
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class AuditLog
	{
		// Token: 0x17002A6C RID: 10860
		// (get) Token: 0x06008DDB RID: 36315 RVA: 0x003E1B21 File Offset: 0x003DFD21
		// (set) Token: 0x06008DDC RID: 36316 RVA: 0x003E1B29 File Offset: 0x003DFD29
		[DataMember(IsRequired = false)]
		public int Id { get; set; }

		// Token: 0x17002A6D RID: 10861
		// (get) Token: 0x06008DDD RID: 36317 RVA: 0x003E1B32 File Offset: 0x003DFD32
		// (set) Token: 0x06008DDE RID: 36318 RVA: 0x003E1B3A File Offset: 0x003DFD3A
		[DataMember(IsRequired = false)]
		public string User { get; set; }

		// Token: 0x17002A6E RID: 10862
		// (get) Token: 0x06008DDF RID: 36319 RVA: 0x003E1B43 File Offset: 0x003DFD43
		// (set) Token: 0x06008DE0 RID: 36320 RVA: 0x003E1B4B File Offset: 0x003DFD4B
		[DataMember(IsRequired = false)]
		public string UserAddress { get; set; }

		// Token: 0x17002A6F RID: 10863
		// (get) Token: 0x06008DE1 RID: 36321 RVA: 0x003E1B54 File Offset: 0x003DFD54
		// (set) Token: 0x06008DE2 RID: 36322 RVA: 0x003E1B5C File Offset: 0x003DFD5C
		[DataMember(IsRequired = false)]
		public DateTime Logged { get; set; }

		// Token: 0x17002A70 RID: 10864
		// (get) Token: 0x06008DE3 RID: 36323 RVA: 0x003E1B65 File Offset: 0x003DFD65
		// (set) Token: 0x06008DE4 RID: 36324 RVA: 0x003E1B6D File Offset: 0x003DFD6D
		[DataMember(IsRequired = false)]
		public string Protocol { get; set; }

		// Token: 0x17002A71 RID: 10865
		// (get) Token: 0x06008DE5 RID: 36325 RVA: 0x003E1B76 File Offset: 0x003DFD76
		// (set) Token: 0x06008DE6 RID: 36326 RVA: 0x003E1B7E File Offset: 0x003DFD7E
		[DataMember(IsRequired = false)]
		public int Level { get; set; }

		// Token: 0x17002A72 RID: 10866
		// (get) Token: 0x06008DE7 RID: 36327 RVA: 0x003E1B87 File Offset: 0x003DFD87
		// (set) Token: 0x06008DE8 RID: 36328 RVA: 0x003E1B8F File Offset: 0x003DFD8F
		[DataMember(IsRequired = false)]
		public string Source { get; set; }

		// Token: 0x17002A73 RID: 10867
		// (get) Token: 0x06008DE9 RID: 36329 RVA: 0x003E1B98 File Offset: 0x003DFD98
		// (set) Token: 0x06008DEA RID: 36330 RVA: 0x003E1BA0 File Offset: 0x003DFDA0
		[DataMember(IsRequired = false)]
		public string MessageIdentifier { get; set; }

		// Token: 0x17002A74 RID: 10868
		// (get) Token: 0x06008DEB RID: 36331 RVA: 0x003E1BA9 File Offset: 0x003DFDA9
		// (set) Token: 0x06008DEC RID: 36332 RVA: 0x003E1BB1 File Offset: 0x003DFDB1
		[DataMember(IsRequired = false)]
		public string Message { get; set; }

		// Token: 0x17002A75 RID: 10869
		// (get) Token: 0x06008DED RID: 36333 RVA: 0x003E1BBA File Offset: 0x003DFDBA
		// (set) Token: 0x06008DEE RID: 36334 RVA: 0x003E1BC2 File Offset: 0x003DFDC2
		[DataMember(IsRequired = false)]
		public string Details { get; set; }
	}
}
