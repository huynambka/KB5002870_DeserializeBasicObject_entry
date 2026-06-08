using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams
{
	// Token: 0x02000354 RID: 852
	[DataContract]
	public class Member : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x001EB65E File Offset: 0x001E985E
		// (set) Token: 0x0600287F RID: 10367 RVA: 0x001EB666 File Offset: 0x001E9866
		[DataMember(EmitDefaultValue = false)]
		public string UPN { get; set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x001EB66F File Offset: 0x001E986F
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x001EB677 File Offset: 0x001E9877
		[DataMember(EmitDefaultValue = false)]
		public MemberRoleType Role { get; set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x001EB680 File Offset: 0x001E9880
		// (set) Token: 0x06002883 RID: 10371 RVA: 0x001EB688 File Offset: 0x001E9888
		[DataMember(EmitDefaultValue = false)]
		public string CurrentRole { get; set; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002884 RID: 10372 RVA: 0x001EB691 File Offset: 0x001E9891
		// (set) Token: 0x06002885 RID: 10373 RVA: 0x001EB699 File Offset: 0x001E9899
		[DataMember(EmitDefaultValue = false)]
		public string OldRole { get; set; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002886 RID: 10374 RVA: 0x001EB6A2 File Offset: 0x001E98A2
		// (set) Token: 0x06002887 RID: 10375 RVA: 0x001EB6AA File Offset: 0x001E98AA
		[DataMember(EmitDefaultValue = false)]
		public string DisplayName { get; set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002888 RID: 10376 RVA: 0x001EB6B3 File Offset: 0x001E98B3
		// (set) Token: 0x06002889 RID: 10377 RVA: 0x001EB6BB File Offset: 0x001E98BB
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600288A RID: 10378 RVA: 0x001EB6C4 File Offset: 0x001E98C4
		public virtual void Initialize()
		{
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x001EB6C6 File Offset: 0x001E98C6
		public virtual void Validate()
		{
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x001EB6C8 File Offset: 0x001E98C8
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
