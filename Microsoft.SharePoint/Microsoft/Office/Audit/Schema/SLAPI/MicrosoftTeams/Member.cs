using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams
{
	// Token: 0x02000358 RID: 856
	[DataContract]
	public class Member : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x001EB71F File Offset: 0x001E991F
		// (set) Token: 0x06002899 RID: 10393 RVA: 0x001EB727 File Offset: 0x001E9927
		[DataMember(EmitDefaultValue = false, Name = "<UPN>")]
		public string UPN { get; set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x001EB730 File Offset: 0x001E9930
		// (set) Token: 0x0600289B RID: 10395 RVA: 0x001EB738 File Offset: 0x001E9938
		[DataMember(EmitDefaultValue = false, Name = "<Role>")]
		public MemberRoleType Role { get; set; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x001EB741 File Offset: 0x001E9941
		// (set) Token: 0x0600289D RID: 10397 RVA: 0x001EB749 File Offset: 0x001E9949
		[DataMember(EmitDefaultValue = false)]
		public string CurrentRole { get; set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x001EB752 File Offset: 0x001E9952
		// (set) Token: 0x0600289F RID: 10399 RVA: 0x001EB75A File Offset: 0x001E995A
		[DataMember(EmitDefaultValue = false)]
		public string OldRole { get; set; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060028A0 RID: 10400 RVA: 0x001EB763 File Offset: 0x001E9963
		// (set) Token: 0x060028A1 RID: 10401 RVA: 0x001EB76B File Offset: 0x001E996B
		[DataMember(EmitDefaultValue = false, Name = "<DisplayName>")]
		public string DisplayName { get; set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x001EB774 File Offset: 0x001E9974
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x001EB77C File Offset: 0x001E997C
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060028A4 RID: 10404 RVA: 0x001EB785 File Offset: 0x001E9985
		public virtual void Initialize()
		{
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x001EB787 File Offset: 0x001E9987
		public virtual void Validate()
		{
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x001EB789 File Offset: 0x001E9989
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
