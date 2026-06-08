using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002FB RID: 763
	[DataContract]
	public class LocalQueueADLookupInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x001E9767 File Offset: 0x001E7967
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x001E976F File Offset: 0x001E796F
		[DataMember(EmitDefaultValue = false)]
		public string Puid { get; set; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x001E9778 File Offset: 0x001E7978
		// (set) Token: 0x06002553 RID: 9555 RVA: 0x001E9780 File Offset: 0x001E7980
		[DataMember(EmitDefaultValue = false)]
		public string OrgIdPuid { get; set; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x001E9789 File Offset: 0x001E7989
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x001E9791 File Offset: 0x001E7991
		[DataMember(EmitDefaultValue = false)]
		public string Smtp { get; set; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x001E979A File Offset: 0x001E799A
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x001E97A2 File Offset: 0x001E79A2
		[DataMember(EmitDefaultValue = false)]
		public string SearchScope { get; set; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x001E97AB File Offset: 0x001E79AB
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x001E97B3 File Offset: 0x001E79B3
		[DataMember(EmitDefaultValue = false)]
		public bool? ConsumerMailbox { get; set; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x001E97BC File Offset: 0x001E79BC
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x001E97C4 File Offset: 0x001E79C4
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600255C RID: 9564 RVA: 0x001E97CD File Offset: 0x001E79CD
		public virtual void Initialize()
		{
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x001E97CF File Offset: 0x001E79CF
		public virtual void Validate()
		{
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x001E97D1 File Offset: 0x001E79D1
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
