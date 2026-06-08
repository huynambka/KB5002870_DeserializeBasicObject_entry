using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E8 RID: 744
	[DataContract]
	public class ExchangeMetaDataInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x001E8CDC File Offset: 0x001E6EDC
		// (set) Token: 0x06002435 RID: 9269 RVA: 0x001E8CE4 File Offset: 0x001E6EE4
		[DataMember(EmitDefaultValue = false)]
		public string MessageID { get; set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x001E8CED File Offset: 0x001E6EED
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x001E8CF5 File Offset: 0x001E6EF5
		[DataMember(EmitDefaultValue = false)]
		public string From { get; set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002438 RID: 9272 RVA: 0x001E8CFE File Offset: 0x001E6EFE
		// (set) Token: 0x06002439 RID: 9273 RVA: 0x001E8D06 File Offset: 0x001E6F06
		[DataMember(EmitDefaultValue = false)]
		public List<string> To { get; set; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x001E8D0F File Offset: 0x001E6F0F
		// (set) Token: 0x0600243B RID: 9275 RVA: 0x001E8D17 File Offset: 0x001E6F17
		[DataMember(EmitDefaultValue = false)]
		public List<string> CC { get; set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x001E8D20 File Offset: 0x001E6F20
		// (set) Token: 0x0600243D RID: 9277 RVA: 0x001E8D28 File Offset: 0x001E6F28
		[DataMember(EmitDefaultValue = false)]
		public List<string> BCC { get; set; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600243E RID: 9278 RVA: 0x001E8D31 File Offset: 0x001E6F31
		// (set) Token: 0x0600243F RID: 9279 RVA: 0x001E8D39 File Offset: 0x001E6F39
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002440 RID: 9280 RVA: 0x001E8D42 File Offset: 0x001E6F42
		// (set) Token: 0x06002441 RID: 9281 RVA: 0x001E8D4A File Offset: 0x001E6F4A
		[DataMember(EmitDefaultValue = false)]
		public DateTime? Sent { get; set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002442 RID: 9282 RVA: 0x001E8D53 File Offset: 0x001E6F53
		// (set) Token: 0x06002443 RID: 9283 RVA: 0x001E8D5B File Offset: 0x001E6F5B
		[DataMember(EmitDefaultValue = false)]
		public int? RecipientCount { get; set; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002444 RID: 9284 RVA: 0x001E8D64 File Offset: 0x001E6F64
		// (set) Token: 0x06002445 RID: 9285 RVA: 0x001E8D6C File Offset: 0x001E6F6C
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002446 RID: 9286 RVA: 0x001E8D75 File Offset: 0x001E6F75
		public virtual void Initialize()
		{
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x001E8D77 File Offset: 0x001E6F77
		public virtual void Validate()
		{
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x001E8D79 File Offset: 0x001E6F79
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
