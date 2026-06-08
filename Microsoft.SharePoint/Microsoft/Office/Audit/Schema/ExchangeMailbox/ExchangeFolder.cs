using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002F9 RID: 761
	[DataContract]
	public class ExchangeFolder : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x001E9660 File Offset: 0x001E7860
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x001E9668 File Offset: 0x001E7868
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Id { get; set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x001E9671 File Offset: 0x001E7871
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x001E9679 File Offset: 0x001E7879
		[DataMember(EmitDefaultValue = false)]
		public string Path { get; set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x001E9682 File Offset: 0x001E7882
		// (set) Token: 0x06002535 RID: 9525 RVA: 0x001E968A File Offset: 0x001E788A
		[DataMember(EmitDefaultValue = false)]
		public string Name { get; set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x001E9693 File Offset: 0x001E7893
		// (set) Token: 0x06002537 RID: 9527 RVA: 0x001E969B File Offset: 0x001E789B
		[DataMember(EmitDefaultValue = false)]
		public string MemberSid { get; set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x001E96A4 File Offset: 0x001E78A4
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x001E96AC File Offset: 0x001E78AC
		[DataMember(EmitDefaultValue = false)]
		public string MemberRights { get; set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x001E96B5 File Offset: 0x001E78B5
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x001E96BD File Offset: 0x001E78BD
		[DataMember(EmitDefaultValue = false)]
		public string MemberUpn { get; set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x001E96C6 File Offset: 0x001E78C6
		// (set) Token: 0x0600253D RID: 9533 RVA: 0x001E96CE File Offset: 0x001E78CE
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600253E RID: 9534 RVA: 0x001E96D7 File Offset: 0x001E78D7
		public virtual void Initialize()
		{
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x001E96D9 File Offset: 0x001E78D9
		public virtual void Validate()
		{
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x001E96DB File Offset: 0x001E78DB
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
